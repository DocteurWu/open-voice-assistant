using System;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace HeyClicky.Core.Notch;

public sealed record ChatHandOff
{
	public required string Id { get; set; }

	public required ChatHandOffKind Kind { get; set; }

	public string? JobId { get; set; }

	public string? ClickySlug { get; set; }

	public required string Title { get; set; }

	public required DateTimeOffset CreatedAt { get; set; }

	public bool IsFollowUp { get; set; }

	public ChatHandOffOutcome? Outcome { get; set; }

	public string? ReplyText { get; set; }

	public string? LessonId { get; set; }

	public string? DeliveredText { get; set; }

	public string? DeliveredToApp { get; set; }

	public bool? WasCopied { get; set; }

	public string? FullReply { get; set; }

	public IReadOnlyList<string>? ArtifactEntries { get; set; }

	public JsonObject? Answer { get; set; }

	public string? ThreadId { get; set; }

	public JsonObject? Card { get; set; }

	public bool? IsRoutineRun { get; set; }

	public string? TaskTitle { get; set; }

	public IReadOnlyList<string>? FollowUps { get; set; }

	[JsonIgnore]
	public string TargetKey => Kind switch
	{
		ChatHandOffKind.Drawing => "drawing:" + (LessonId ?? Id), 
		ChatHandOffKind.Text => "text:" + Id, 
		_ => (JobId != null) ? ("job:" + JobId) : ("clicky:" + ClickySlug), 
	};

	public static string TargetKeyFor(string? jobId, string? clickySlug)
	{
		if (jobId == null)
		{
			return "clicky:" + clickySlug;
		}
		return "job:" + jobId;
	}
}
