using System.Collections.Generic;

namespace HeyClicky.App.Portraits;

public sealed record StarterTaskCard(string Title, string Description, string AgentPrompt, string? ClickySlug, string? RoutineTitle, int? RoutineEveryMinutes, int? SuggestionId, string? Deliverable)
{
	public bool IsRoutine
	{
		get
		{
			int? routineEveryMinutes = RoutineEveryMinutes;
			if (routineEveryMinutes.HasValue)
			{
				return routineEveryMinutes.GetValueOrDefault() > 0;
			}
			return false;
		}
	}

	public List<string>? Plan { get; init; }

	public string? Result { get; init; }

	public string? ResultWhere { get; init; }

	public string? ResultKind { get; init; }

	public int? Minutes { get; init; }

	public string? Sketch { get; init; }

	public string? Drawing { get; init; }

	public bool? NeedsBrowser { get; init; }
}
