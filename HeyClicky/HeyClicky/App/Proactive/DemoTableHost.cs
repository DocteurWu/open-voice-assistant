using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using HeyClicky.App.Design;
using HeyClicky.Core.Proactive;
using Windows.Graphics;
using Windows.UI;

namespace HeyClicky.App.Proactive;

internal sealed class DemoTableHost : ISuggestionsTableHost
{
	private readonly List<ProactiveSuggestionCard> queue;

	public IReadOnlyList<ProactiveSuggestionCard> Cards => queue;

	public Guid? AdjustingCardId { get; private set; }

	public bool IsVoiceListening => false;

	public bool IsVoiceSpeaking => false;

	public string TalkKeys => "ctrl + alt";

	public Color CursorColor => DS.Hex(3900150u);

	public bool PlaysSounds => false;

	public bool ExcludeFromCapture => _003CexcludeFromCapture_003EP;

	public IReadOnlyList<AgentIntegrationInfo> Integrations => Array.Empty<AgentIntegrationInfo>();

	public bool TalksThroughCards => false;

	public event Action? Changed;

	public DemoTableHost(IReadOnlyList<ProactiveSuggestionCard> cards, bool excludeFromCapture)
	{
		_003CexcludeFromCapture_003EP = excludeFromCapture;
		queue = cards.ToList();
		base._002Ector();
	}

	public void MarkGlanced(IReadOnlyList<Guid> ids)
	{
	}

	public void MarkViewed(Guid id)
	{
	}

	public void Approve(Guid id, string? adjustmentText)
	{
		Remove(id);
	}

	public void Deny(Guid id)
	{
		Remove(id);
	}

	public void BeginAdjusting(Guid id)
	{
		AdjustingCardId = id;
		this.Changed?.Invoke();
	}

	public void FinishAdjusting()
	{
		AdjustingCardId = null;
		this.Changed?.Invoke();
	}

	public ProactiveResolution? RecentDecision(ProactiveSuggestionCard card)
	{
		return null;
	}

	public void SayAtCursor(string line, double holdSeconds)
	{
		Log.Info("SuggestionsTable", "(demo) beside the cursor: " + line);
	}

	public void PlayEarcon(string name, float volume)
	{
	}

	public void HoldNotchAtRest(bool held)
	{
	}

	public (RectInt32 Frame, double ContentScale)? NotchSurface()
	{
		return null;
	}

	public double NotchCornerRadius(double width, double height)
	{
		if (!(height <= 33.0))
		{
			return Math.Min(18.0, height / 2.0);
		}
		return height / 2.0;
	}

	public Task<IReadOnlyDictionary<int, string>?> WriteSpokenLinesAsync(string fact, CancellationToken ct)
	{
		return Task.FromResult<IReadOnlyDictionary<int, string>>(null);
	}

	public Task SpeakLineAsync(string line, CancellationToken ct)
	{
		return Task.CompletedTask;
	}

	private void Remove(Guid id)
	{
		if (AdjustingCardId == id)
		{
			AdjustingCardId = null;
		}
		queue.RemoveAll((ProactiveSuggestionCard c) => c.Id == id);
		this.Changed?.Invoke();
	}
}
