using System.Collections.Generic;

namespace HeyClicky.Agents;

public sealed record AgentLaunchRequest
{
	public required string Prompt { get; set; }

	public string? DisplayPrompt { get; set; }

	public IReadOnlyList<byte[]>? ImagesJpeg { get; set; }

	public IReadOnlyList<string>? AttachedFilePaths { get; set; }

	public string? ClickySlug { get; set; }

	public string? JobId { get; set; }

	public string? TargetThreadId { get; set; }

	public bool IsHudFollowUp { get; set; }

	public bool StartsNewJobConversation { get; set; }

	public string? NewClickyName { get; set; }

	public string NewClickyRole { get; set; } = "Helper";

	public string? NewClickyOneLiner { get; set; }

	public string? LaunchContext { get; set; }

	public string LaunchSource { get; set; } = "voice";

	public string UsageContext { get; set; } = "companion";

	public bool IsGeneratedTaskBrief { get; set; }

	public IReadOnlyList<(string User, string Assistant)>? PriorCompanionTurns { get; set; }

	public bool AutoApproveExtraUsage { get; set; }

	public long? ProactiveSuggestionId { get; set; }
}
