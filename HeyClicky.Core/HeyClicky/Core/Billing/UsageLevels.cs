using System;
using HeyClicky.Core.Worker;

namespace HeyClicky.Core.Billing;

public static class UsageLevels
{
	public static UsageLevel From(double usedFraction)
	{
		if (!(usedFraction >= 0.9))
		{
			if (!(usedFraction >= 0.75))
			{
				return UsageLevel.Plenty;
			}
			return UsageLevel.Low;
		}
		return UsageLevel.AlmostOut;
	}

	public static double UsedFraction(PlanUsageBucket bucket)
	{
		if (bucket.Cap > 0)
		{
			return (double)Math.Max(bucket.Used, 0) / (double)bucket.Cap;
		}
		return 0.0;
	}
}
