using HeyClicky.Core.Worker;

namespace HeyClicky.Core.Billing;

public sealed record PlanCardContext(bool PlansUseCredits, int AgentsCap = 0, string MaxMultiplierLabel = "5x", double MiniShareOfPro = 0.4, bool FreeCountsPerDay = false, double? ProMultipleOfFree = null, double? MaxMultiplier = null, double? MiniMultipleOfFree = null, int? FreeConnectedAppsCap = null)
{
	public static PlanCardContext From(PlanSnapshot? plan, bool plansUseCredits, int agentsCap = 0)
	{
		PlanCredits planCredits = plan?.Credits;
		double? num = planCredits?.MaxMultiplier;
		double? obj;
		if (num.HasValue)
		{
			double valueOrDefault = num.GetValueOrDefault();
			if (valueOrDefault > 0.0)
			{
				obj = valueOrDefault;
				goto IL_0053;
			}
		}
		obj = null;
		goto IL_0053;
		IL_011e:
		int? num2 = plan?.FreeConnectedAppsLimit;
		int? freeConnectedAppsCap;
		if (num2.HasValue)
		{
			int valueOrDefault2 = num2.GetValueOrDefault();
			if (valueOrDefault2 >= 0)
			{
				freeConnectedAppsCap = valueOrDefault2;
				goto IL_015f;
			}
		}
		freeConnectedAppsCap = null;
		goto IL_015f;
		IL_015f:
		object maxMultiplierLabel;
		int freeCountsPerDay;
		double? proMultipleOfFree;
		object maxMultiplier;
		double? miniMultipleOfFree;
		return new PlanCardContext(plansUseCredits, agentsCap, (string)maxMultiplierLabel, 0.4, (byte)freeCountsPerDay != 0, (double?)proMultipleOfFree, (double?)maxMultiplier, (double?)miniMultipleOfFree, freeConnectedAppsCap);
		IL_00d4:
		double? num3;
		maxMultiplier = num3;
		num = planCredits?.MiniMultipleOfFree;
		if (num.HasValue)
		{
			double valueOrDefault3 = num.GetValueOrDefault();
			if (valueOrDefault3 > 0.0)
			{
				miniMultipleOfFree = valueOrDefault3;
				goto IL_011e;
			}
		}
		miniMultipleOfFree = null;
		goto IL_011e;
		IL_0053:
		num3 = obj;
		if (num3.HasValue)
		{
			double valueOrDefault4 = num3.GetValueOrDefault();
			maxMultiplierLabel = PlanCardCopy.TimesLabel(valueOrDefault4);
		}
		else
		{
			maxMultiplierLabel = "5x";
		}
		freeCountsPerDay = ((planCredits?.FreeCountsPerDay ?? false) ? 1 : 0);
		num = planCredits?.ProMultipleOfFree;
		if (num.HasValue)
		{
			double valueOrDefault5 = num.GetValueOrDefault();
			if (valueOrDefault5 > 0.0)
			{
				proMultipleOfFree = valueOrDefault5;
				goto IL_00d4;
			}
		}
		proMultipleOfFree = null;
		goto IL_00d4;
	}
}
