using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;

namespace HeyClicky.Agents.Jobs;

public sealed record ClickyJob
{
	public required string Id { get; set; }

	public required string Title { get; set; }

	public required string Prompt { get; set; }

	public string? ThreadId { get; set; }

	public required string FolderPath { get; set; }

	public DateTimeOffset CreatedAt { get; set; }

	public DateTimeOffset? FinishedAt { get; set; }

	public ClickyJobOutcome Outcome { get; set; }

	public string? Summary { get; set; }

	public string? ReplyText { get; set; }

	public IReadOnlyList<string> ArtifactEntries { get; set; } = Array.Empty<string>();

	public IReadOnlyList<string>? LatestReplyArtifactEntries { get; set; }

	public bool IsSeen { get; set; }

	public bool IsDismissed { get; set; }

	public bool? FollowedUpOnLaterDay { get; set; }

	public bool? IsArchived { get; set; }

	public string? CloudColorName { get; set; }

	public Guid? SuggestionCardId { get; set; }

	public bool? WaitsForChrome { get; set; }

	public bool? SkipsChrome { get; set; }

	public IReadOnlyList<ClickyJobRun>? Runs { get; set; }

	public ClickyJobUserStep? WaitingStep { get; set; }

	public ClickyAnswer? ResultCard { get; set; }

	[JsonIgnore]
	public bool IsWaitingToStart
	{
		get
		{
			if (SuggestionCardId.HasValue)
			{
				return ThreadId == null;
			}
			return false;
		}
	}

	[JsonIgnore]
	public bool IsHeldForChrome
	{
		get
		{
			if (WaitsForChrome == true)
			{
				return ThreadId == null;
			}
			return false;
		}
	}

	[JsonIgnore]
	public IReadOnlyList<string> AllThreadIds
	{
		get
		{
			List<string> list = (Runs ?? Array.Empty<ClickyJobRun>()).Select((ClickyJobRun r) => r.ThreadId).OfType<string>().ToList();
			string threadId = ThreadId;
			if (threadId != null && !list.Contains(threadId))
			{
				list.Add(threadId);
			}
			return list;
		}
	}

	[JsonIgnore]
	public string RailKey => "job:" + Id;

	[JsonIgnore]
	public bool IsFinished => Outcome != ClickyJobOutcome.Working;

	[JsonIgnore]
	public bool IsQuickActionWithoutOutput
	{
		get
		{
			if (Outcome == ClickyJobOutcome.Done && ArtifactEntries.Count == 0)
			{
				return (ReplyText?.Trim().Length ?? 0) <= 160;
			}
			return false;
		}
	}

	[JsonIgnore]
	public ClickyJobKind Kind => ClickyJobKinds.Infer(ArtifactEntries, Title, Prompt);

	[JsonIgnore]
	public IReadOnlyList<string> FilesFromLatestReply => LatestReplyArtifactEntries ?? ArtifactEntries;

	public const string RailKeyPrefix = "job:";

	public static string? JobIdFromRailKey(string railKey)
	{
		if (!railKey.StartsWith("job:", StringComparison.Ordinal))
		{
			return null;
		}
		int length = "job:".Length;
		return railKey.Substring(length, railKey.Length - length);
	}
}
