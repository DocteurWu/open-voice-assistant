using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using HeyClicky.Core.Proactive;
using Windows.Graphics;
using Windows.UI;

namespace HeyClicky.App.Proactive;

internal interface ISuggestionsTableHost
{
	IReadOnlyList<ProactiveSuggestionCard> Cards { get; }

	Guid? AdjustingCardId { get; }

	bool IsVoiceListening { get; }

	bool IsVoiceSpeaking { get; }

	string TalkKeys { get; }

	Color CursorColor { get; }

	bool PlaysSounds { get; }

	bool ExcludeFromCapture { get; }

	IReadOnlyList<AgentIntegrationInfo> Integrations { get; }

	bool TalksThroughCards { get; }

	event Action? Changed;

	void MarkGlanced(IReadOnlyList<Guid> ids);

	void MarkViewed(Guid id);

	void Approve(Guid id, string? adjustmentText);

	void Deny(Guid id);

	void BeginAdjusting(Guid id);

	void FinishAdjusting();

	ProactiveResolution? RecentDecision(ProactiveSuggestionCard card);

	void SayAtCursor(string line, double holdSeconds);

	void PlayEarcon(string name, float volume);

	void HoldNotchAtRest(bool held);

	(RectInt32 Frame, double ContentScale)? NotchSurface();

	double NotchCornerRadius(double width, double height);

	Task<IReadOnlyDictionary<int, string>?> WriteSpokenLinesAsync(string fact, CancellationToken ct);

	Task SpeakLineAsync(string line, CancellationToken ct);
}
