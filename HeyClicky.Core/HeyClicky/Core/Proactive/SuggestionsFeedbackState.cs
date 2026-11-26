using System.Collections.Generic;

namespace HeyClicky.Core.Proactive;

public sealed class SuggestionsFeedbackState
{
	public List<SuggestionsFeedbackEntry> Entries { get; set; } = new List<SuggestionsFeedbackEntry>();

	public string? AskedDay { get; set; }

	public long LatestBatch { get; set; }

	public long AskedBatch { get; set; }
}
