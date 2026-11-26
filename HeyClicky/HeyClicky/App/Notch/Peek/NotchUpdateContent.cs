using System;
using System.Collections.Generic;

namespace HeyClicky.App.Notch.Peek;

public sealed record NotchUpdateContent
{
	public string RailKey { get; set; }

	public string? ClickySlug { get; set; }

	public string? JobId { get; set; }

	public string? ThreadId { get; set; }

	public string Title { get; set; }

	public string? Summary { get; set; }

	public NotchUpdateRequest? Request { get; set; }

	public NotchUpdateReadyOutput? ReadyOutput { get; set; }

	public IReadOnlyList<string> Files { get; set; } = Array.Empty<string>();

	public bool IsStopped { get; set; }

	public string? RoutineBadge { get; set; }

	public string? RoutineTitle { get; set; }
}
