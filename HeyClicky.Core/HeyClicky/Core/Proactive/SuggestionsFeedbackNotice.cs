namespace HeyClicky.Core.Proactive;

public sealed record SuggestionsFeedbackNotice(SuggestionsFeedbackStep Step, SuggestionsFeedbackRating? Rating, string Source, string LocalDay);
