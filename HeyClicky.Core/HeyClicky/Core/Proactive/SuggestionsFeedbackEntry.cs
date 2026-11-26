using System;

namespace HeyClicky.Core.Proactive;

public sealed record SuggestionsFeedbackEntry(string LocalDay, SuggestionsFeedbackRating Rating, string? Comment, DateTimeOffset RatedAt);
