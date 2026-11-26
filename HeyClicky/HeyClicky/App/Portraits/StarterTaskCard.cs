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

	public List<string>? Plan { get; set; }

	public string? Result { get; set; }

	public string? ResultWhere { get; set; }

	public string? ResultKind { get; set; }

	public int? Minutes { get; set; }

	public string? Sketch { get; set; }

	public string? Drawing { get; set; }

	public bool? NeedsBrowser { get; set; }
}
