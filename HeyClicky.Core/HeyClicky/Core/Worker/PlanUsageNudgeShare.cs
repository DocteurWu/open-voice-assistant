namespace HeyClicky.Core.Worker;

public sealed record PlanUsageNudgeShare(string? TitleAfterLow = null, string? TitleAfterAlmostOut = null, string? TitleAfterOut = null, string? Body = null, string? FriendLine = null, string? WaitLine = null, string? BodyAfterLow = null);
