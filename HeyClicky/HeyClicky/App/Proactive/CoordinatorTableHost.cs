using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using HeyClicky.App.Design;
using HeyClicky.App.Notch;
using HeyClicky.App.Onboarding;
using HeyClicky.App.Wiring;
using HeyClicky.Core.Proactive;
using HeyClicky.Core.Settings;
using HeyClicky.Drawing;
using Windows.Graphics;
using Windows.UI;

namespace HeyClicky.App.Proactive;

internal sealed class CoordinatorTableHost(ProactiveCoordinator p) : ISuggestionsTableHost
{
	private readonly AppHost app = p.Host;

	public ProactiveCoordinator Coordinator => p;

	public IReadOnlyList<ProactiveSuggestionCard> Cards => p.VisibleCards.Where((ProactiveSuggestionCard c) => !c.IsExpired(DateTimeOffset.Now)).ToList();

	public Guid? AdjustingCardId => p.AdjustingCardId;

	public bool IsVoiceListening => p.IsVoiceListening;

	public bool IsVoiceSpeaking
	{
		get
		{
			RealStack real = app.Real;
			if (real != null)
			{
				if (real.Companion.State != VoiceState.Responding && !real.Companion.Mouth.IsResponseInFlight)
				{
					return real.Audio.Buffered > TimeSpan.FromMilliseconds(60L, 0L);
				}
				return true;
			}
			return false;
		}
	}

	public string TalkKeys => app.Services.Settings.PushToTalkDisplay.ToLowerInvariant();

	public Color CursorColor => DS.CursorColor(app.Services.Settings.CursorColorHex);

	public bool PlaysSounds => app.Real?.Core.Settings.Read((AppSettings s) => s.DrawingSoundsEnabled) ?? true;

	public bool ExcludeFromCapture => app.ExcludeFromCapture;

	public IReadOnlyList<AgentIntegrationInfo> Integrations => p.Integrations;

	public bool TalksThroughCards => SuggestionsLab.TalksThroughCards;

	public event Action? Changed
	{
		add
		{
			p.Changed += value;
		}
		remove
		{
			p.Changed -= value;
		}
	}

	public void MarkGlanced(IReadOnlyList<Guid> ids)
	{
		p.MarkGlanced(ids);
	}

	public void MarkViewed(Guid id)
	{
		p.MarkViewed(id);
	}

	public void Approve(Guid id, string? adjustmentText)
	{
		p.Approve(id, adjustmentText, announce: false, (adjustmentText == null) ? "button" : "text");
	}

	public void Deny(Guid id)
	{
		p.Deny(id);
	}

	public void BeginAdjusting(Guid id)
	{
		p.BeginAdjusting(id, speaksOpening: false);
	}

	public void FinishAdjusting()
	{
		p.FinishAdjusting();
	}

	public ProactiveResolution? RecentDecision(ProactiveSuggestionCard card)
	{
		return p.RecentDecision(card);
	}

	public void SayAtCursor(string line, double holdSeconds)
	{
		app.SayAtCursorAsync(line, streamed: true, holdSeconds);
	}

	public void PlayEarcon(string name, float volume)
	{
		if (Environment.GetEnvironmentVariable("HEYCLICKY_MUTE_AUDIO") != "1")
		{
			app.Real?.Audio.PlayEarcon(name, volume);
		}
	}

	public void HoldNotchAtRest(bool held)
	{
		app.CorePresenter?.SetSuggestionsTableUp(held);
	}

	public (RectInt32 Frame, double ContentScale)? NotchSurface()
	{
		RectInt32? frame = NotchVisibleSurfaces.Frame;
		if (frame.HasValue)
		{
			RectInt32 valueOrDefault = frame.GetValueOrDefault();
			return (valueOrDefault, app.NotchUi.ContentScale);
		}
		return null;
	}

	public double NotchCornerRadius(double width, double height)
	{
		double contentScale = app.NotchUi.ContentScale;
		return NotchGeometry.IslandCornerRadius(app.NotchUi.Current, (W: width / contentScale, H: height / contentScale)) * contentScale;
	}

	public async Task<IReadOnlyDictionary<int, string>?> WriteSpokenLinesAsync(string fact, CancellationToken ct)
	{
		RealStack real = app.Real;
		if (real == null)
		{
			return null;
		}
		string text = await real.Companion.WriteSpokenProgramAsync(fact, ct);
		return (text == null) ? null : SayLines.ByStep(text);
	}

	public Task SpeakLineAsync(string line, CancellationToken ct)
	{
		RealStack real = app.Real;
		if (real == null)
		{
			return Task.CompletedTask;
		}
		return real.Companion.SpeakVerbatimLineAsync(line, ct);
	}
}
