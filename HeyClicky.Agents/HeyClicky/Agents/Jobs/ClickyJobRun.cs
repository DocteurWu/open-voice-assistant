using System;

namespace HeyClicky.Agents.Jobs;

public sealed record ClickyJobRun
{
	public string? ThreadId { get; set; }

	public DateTimeOffset StartedAt { get; set; }

	public required string Ask { get; set; }

	public DateTimeOffset? FinishedAt { get; set; }

	public ClickyJobOutcome Outcome { get; set; }

	public string? Summary { get; set; }
}
