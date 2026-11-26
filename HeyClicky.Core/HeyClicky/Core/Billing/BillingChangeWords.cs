using System;
using System.Collections.Generic;
using System.Linq;
using HeyClicky.Contracts;

namespace HeyClicky.Core.Billing;

public static class BillingChangeWords
{
	public static string SwitchTitle(string? currentTier, BillingChangePreview preview)
	{
		if (!(currentTier == preview.Plan))
		{
			return Strings.Billing.SwitchToName(preview.Name);
		}
		if (!(preview.Interval == "year"))
		{
			return Strings.Billing.SwitchToMonthly;
		}
		return Strings.Billing.SwitchToYearly;
	}

	public static string ConfirmLine(string? currentTier, BillingChangePreview preview)
	{
		if (TierRank(preview.Plan) <= TierRank(currentTier))
		{
			return Strings.Billing.YourNewPlanStartsRightAway;
		}
		return Strings.Billing.YourUsageGoesUpRightAway;
	}

	public static IReadOnlyList<(string Label, string Value, bool IsBold, bool IsCredit)> ConfirmFacts(BillingChangePreview preview)
	{
		List<(string, string, bool, bool)> list = new List<(string, string, bool, bool)> { (Strings.Billing.DueToday, preview.DueTodayDisplay, true, false) };
		string creditDisplay = preview.CreditDisplay;
		if (creditDisplay != null)
		{
			list.Add((Strings.Billing.CreditForYourNext, creditDisplay, false, true));
		}
		string[] obj = new string[2] { preview.PriceDisplay, null };
		string nextBillAt = preview.NextBillAt;
		obj[1] = ((nextBillAt != null) ? Strings.Billing.From(BillingDates.Long(nextBillAt)) : null);
		string item = string.Join(" ", obj.OfType<string>());
		list.Add((Strings.Billing.Then, item, false, false));
		return list;
	}

	public static int TierRank(string? tier)
	{
		return tier switch
		{
			"mini" => 1, 
			"pro" => 2, 
			"max" => 3, 
			_ => 0, 
		};
	}

	public static string InitialInterval(BillingOverview overview)
	{
		if (!overview.ChangeOptions.Any((BillingChangeOption o) => o.Interval == "year"))
		{
			return "month";
		}
		return "year";
	}

	public static IReadOnlyList<BillingChangeOption> PlansPageOptions(BillingOverview overview, string interval, bool allowsDowngrade)
	{
		return (from o in overview.ChangeOptions
			where o.Interval == interval
			where allowsDowngrade || TierRank(o.Plan) > TierRank(overview.Plan.Tier)
			select o).ToList();
	}

	public static string PlansPageTitle(BillingOverview overview, bool allowsDowngrade)
	{
		if (allowsDowngrade)
		{
			return Strings.Billing.ChangePlan;
		}
		List<string> list = (from o in overview.ChangeOptions
			select o.Plan into p
			where TierRank(p) > TierRank(overview.Plan.Tier)
			select p).Distinct().ToList();
		if (list.Count != 1)
		{
			return Strings.Billing.UpgradeYourPlan;
		}
		return Strings.Billing.UpgradeToPlansAbove(ShortPlanName(list[0]));
	}

	public static IReadOnlyList<PaywallPlanOption> PopupPlans(IReadOnlyList<PaywallPlanOption> plans, BillingOverview? overview, string? currentTier, bool allowsDowngrade)
	{
		return (from plan in plans
			where (object)overview == null || overview.ChangeOptions.Any((BillingChangeOption option) => option.Plan == plan.Key)
			where allowsDowngrade || TierRank(plan.Key) > TierRank(currentTier)
			select plan).ToList();
	}

	public static string PopupTitle(bool allowsDowngrade, IReadOnlyList<PaywallPlanOption> plans)
	{
		if (allowsDowngrade)
		{
			return Strings.Billing.ChangeYourPlan;
		}
		if (plans.Count != 1)
		{
			return Strings.Billing.UpgradeYourPlan;
		}
		return Strings.Billing.UpgradeToKey(ShortPlanName(plans[0].Key));
	}

	public static string PopupLine(bool allowsDowngrade)
	{
		if (!allowsDowngrade)
		{
			return Strings.Billing.YourPlansUsageStarts;
		}
		return Strings.Billing.YourNewPlanStartsRightAway;
	}

	public static string PopupFootnote(bool allowsDowngrade, bool freeCountsPerDay)
	{
		if (!allowsDowngrade)
		{
			return PaywallDesign.UsageFootnote(freeCountsPerDay);
		}
		return Strings.Billing.UsageLimitsApplyMovingToFree;
	}

	public static string? FeaturedPlanKey(IReadOnlyList<PaywallPlanOption> plans, string? currentTier)
	{
		return plans.FirstOrDefault((PaywallPlanOption plan) => TierRank(plan.Key) > TierRank(currentTier))?.Key;
	}

	public static PaywallCase PopupListCase(string? currentTier)
	{
		if (!(currentTier == "mini"))
		{
			if (currentTier == "pro")
			{
				return PaywallCase.ProOutOfUsage;
			}
			return PaywallCase.OtherUpgrade;
		}
		return PaywallCase.MiniOutOfUsage;
	}

	public static string YearlyChipTitle(string? yearlySavingsLabel)
	{
		string text;
		if (yearlySavingsLabel != null && yearlySavingsLabel.Length > 0)
		{
			text = yearlySavingsLabel;
		}
		else
		{
			text = Strings.Billing.Save20;
		}
		string text2 = text;
		ReadOnlySpan<char> readOnlySpan = new ReadOnlySpan<char>(char.ToLowerInvariant(text2[0]));
		string text3 = text2;
		return Strings.Billing.YearlySaving(string.Concat(readOnlySpan, text3.Substring(1, text3.Length - 1)));
	}

	private static string ShortPlanName(string plan)
	{
		if (!(plan == "mini"))
		{
			if (plan == "max")
			{
				return "Max";
			}
			return "Pro";
		}
		return "Mini";
	}
}
