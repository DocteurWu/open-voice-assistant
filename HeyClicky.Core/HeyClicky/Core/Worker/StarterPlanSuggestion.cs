using System.Collections.Generic;

namespace HeyClicky.Core.Worker;

public sealed record StarterPlanSuggestion(string Title, string Description, string AgentPrompt, string? Deliverable = null, string? ClickySlug = null, string? ClickyKey = null, StarterPlanRoutine? Routine = null, int? SuggestionId = null, IReadOnlyList<string>? Plan = null, string? Result = null, string? ResultWhere = null, string? ResultKind = null, int? Minutes = null, string? Sketch = null, string? Drawing = null, bool? NeedsBrowser = null);
