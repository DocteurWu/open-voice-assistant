using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace HeyClicky.Core.Proactive;

public sealed record SuggestionsLabSweep
{
	public Guid Id { get; set; } = Guid.NewGuid();

	public required string UserId { get; set; }

	public required string JobId { get; set; }

	public DateTimeOffset SavedAt { get; set; }

	public double? DurationSeconds { get; set; }

	public IReadOnlyList<ProactiveSuggestionCard> Cards { get; set; } = Array.Empty<ProactiveSuggestionCard>();

	public string? MorningHeadline { get; set; }

	public string? MorningHeadlineLine { get; set; }

	public string? CuratedEvidence { get; set; }

	public bool HasResearch => !string.IsNullOrEmpty(CuratedEvidence);

	[CompilerGenerated]
	[SetsRequiredMembers]
	private SuggestionsLabSweep(SuggestionsLabSweep original)
	{
		Id = original.Id;
		UserId = original.UserId;
		JobId = original.JobId;
		SavedAt = original.SavedAt;
		DurationSeconds = original.DurationSeconds;
		Cards = original.Cards;
		MorningHeadline = original.MorningHeadline;
		MorningHeadlineLine = original.MorningHeadlineLine;
		CuratedEvidence = original.CuratedEvidence;
	}

	public SuggestionsLabSweep()
	{
	}
}
