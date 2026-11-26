using System.Collections.Generic;

namespace HeyClicky.Core.Worker;

public sealed record PlanUsageNudgeTakeover(string? Title = null, string? Subline = null, string? PlanKey = null, string? PlanName = null, string? PlanLine = null, IReadOnlyList<string>? Features = null, string? CtaLabel = null, string? CtaAction = null, string? WaitLine = null, string? CloseOffer = null);
