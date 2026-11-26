using System.Collections.Generic;

namespace HeyClicky.Core.Worker;

public sealed record PlanPricing(string? Currency = null, bool? MiniAvailable = null, IReadOnlyDictionary<string, PlanPrice>? Plans = null, string? YearlySavingsLabel = null)
{
	public PlanPrice? PricesFor(string planKey)
	{
		if (Plans == null || !Plans.TryGetValue(planKey, out PlanPrice value))
		{
			return null;
		}
		return value;
	}
}
