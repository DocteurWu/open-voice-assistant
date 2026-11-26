using System;
using System.Globalization;
using HeyClicky.Contracts;

namespace HeyClicky.Core.Billing;

public static class BillingDates
{
	private static readonly CultureInfo English = CultureInfo.GetCultureInfo("en-US");

	public static DateTimeOffset? Parse(string? iso)
	{
		if (!DateTimeOffset.TryParse(iso, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var result))
		{
			return null;
		}
		return result;
	}

	public static string Long(string? iso)
	{
		DateTimeOffset? dateTimeOffset = Parse(iso);
		if (!dateTimeOffset.HasValue)
		{
			return "";
		}
		return dateTimeOffset.GetValueOrDefault().ToLocalTime().ToString("MMMM d, yyyy", English);
	}

	public static string Short(string? iso)
	{
		DateTimeOffset? dateTimeOffset = Parse(iso);
		if (!dateTimeOffset.HasValue)
		{
			return "";
		}
		return dateTimeOffset.GetValueOrDefault().ToLocalTime().ToString("MMM d, yyyy", English);
	}

	public static string PlanLine(BillingOverview overview, DateTimeOffset? now = null)
	{
		BillingPlanInfo plan = overview.Plan;
		if (!overview.HasPersonalPlan)
		{
			if (plan.Source == "team")
			{
				string teamName = plan.TeamName;
				return Strings.Billing.ComesWithYourTeam((teamName != null) ? Strings.Billing.TheTeam(teamName) : Strings.Billing.YourTeam);
			}
			return Strings.Billing.UpgradeFromHeyclickyWhenever;
		}
		if (plan.Cancelling)
		{
			return Strings.Billing.StaysOnUntilThen(Long(plan.EndsAt));
		}
		if (plan.IsPaused)
		{
			string text = Long(plan.PausedUntil);
			DateTimeOffset? dateTimeOffset = Parse(plan.PausedFrom);
			if (dateTimeOffset.HasValue)
			{
				DateTimeOffset valueOrDefault = dateTimeOffset.GetValueOrDefault();
				if (valueOrDefault > (now ?? DateTimeOffset.UtcNow))
				{
					return Strings.Billing.PausesUntilYoureOn(Long(plan.PausedFrom), text);
				}
			}
			if (text.Length != 0)
			{
				return Strings.Billing.PausedUntilYoureOn(text);
			}
			return Strings.Billing.PausedYoureOnFree;
		}
		if (plan.NeedsPayment)
		{
			return Strings.Billing.YourLastPaymentDidnt;
		}
		if (!(plan.Interval == "year"))
		{
			return Strings.Billing.BilledEveryMonth;
		}
		return Strings.Billing.BilledOnceAYear;
	}

	public static string? PlanFooter(BillingOverview overview)
	{
		BillingPlanInfo plan = overview.Plan;
		if (!overview.HasPersonalPlan)
		{
			return null;
		}
		if (plan.Cancelling)
		{
			return Strings.Billing.Ends(Long(plan.EndsAt));
		}
		if (plan.IsPaused)
		{
			string text = Long(plan.PausedUntil);
			if (text != null && text.Length > 0)
			{
				return Strings.Billing.StartsAgain(text);
			}
		}
		string nextBillDisplay = plan.NextBillDisplay;
		if (nextBillDisplay != null && plan.RenewsAt != null)
		{
			return Strings.Billing.NextBillOn(nextBillDisplay, Long(plan.RenewsAt));
		}
		return null;
	}

	public static string CancellationLine(BillingPlanInfo plan)
	{
		string text = Long(plan.RenewsAt);
		if (text == null || text.Length <= 0)
		{
			return Strings.Billing.YouKeepUntilThe(plan.Name);
		}
		return Strings.Billing.YouKeepUntil(plan.Name, text);
	}

	public static (string Amount, string? Suffix) SplitMonthlyPrice(string priceDisplay)
	{
		if (!priceDisplay.EndsWith("/mo", StringComparison.Ordinal))
		{
			return (Amount: priceDisplay, Suffix: null);
		}
		return (Amount: priceDisplay.Substring(0, priceDisplay.Length - 3), Suffix: "/mo");
	}

	public static string ResumeTitle(BillingPlanInfo plan, bool busy)
	{
		if (!plan.Cancelling)
		{
			if (!busy)
			{
				return Strings.Billing.ResumeNow;
			}
			return Strings.Billing.Resuming;
		}
		if (!busy)
		{
			return Strings.Billing.KeepMyPlanAfter;
		}
		return Strings.Common.KeepingIt;
	}
}
