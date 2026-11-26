using System;
using System.Linq;
using HeyClicky.Contracts;
using HeyClicky.Core.Worker;

namespace HeyClicky.Core.Billing;

public sealed record BillingUpgradeOfferPrices(string MonthlyPriceDisplay, string? YearlyPerMonthDisplay, string? YearlyBilledSummary, string? SavingsLabel, bool OffersBothIntervals, string OfferInterval)
{
	public static BillingUpgradeOfferPrices? From(BillingCancelReasonOffer offer, BillingOverview overview, PlanPricing? pricing)
	{
		string planKey = default(string);
		int num;
		if (!(offer.Kind != "upgrade"))
		{
			planKey = offer.Plan;
			num = ((planKey == null) ? 1 : 0);
		}
		else
		{
			num = 1;
		}
		bool flag = (byte)num != 0;
		if (!flag)
		{
			bool flag2;
			switch (planKey)
			{
			case "mini":
			case "pro":
			case "max":
				flag2 = true;
				break;
			default:
				flag2 = false;
				break;
			}
			flag = !flag2;
		}
		if (flag)
		{
			return null;
		}
		PlanPrice planPrice = pricing?.PricesFor(planKey);
		if ((object)planPrice != null)
		{
			string priceDisplay = planPrice.PriceDisplay;
			if (priceDisplay != null && priceDisplay.Length > 0)
			{
				bool flag3 = planPrice.YearlyPriceDisplay != null && Sells("year") && Sells("month");
				if (!flag3 && offer.Interval == "year" && planPrice.YearlyPriceDisplay == null)
				{
					return null;
				}
				return new BillingUpgradeOfferPrices(priceDisplay, planPrice.YearlyPriceDisplay, planPrice.YearlyBilledSummary, pricing.YearlySavingsLabel, flag3, (offer.Interval == "year") ? "year" : "month");
			}
		}
		return null;
		bool Sells(string interval)
		{
			return overview.ChangeOptions.Any((BillingChangeOption o) => o.Plan == planKey && o.Interval == interval);
		}
	}

	public string IntervalFor(string selectedInterval)
	{
		if (!OffersBothIntervals)
		{
			return OfferInterval;
		}
		return selectedInterval;
	}

	public (string Price, string Billing) DisplayFor(string selectedInterval)
	{
		if (IntervalFor(selectedInterval) == "year")
		{
			string yearlyPerMonthDisplay = YearlyPerMonthDisplay;
			if (yearlyPerMonthDisplay != null)
			{
				string yearlyBilledSummary = YearlyBilledSummary;
				string text;
				if (yearlyBilledSummary == null || yearlyBilledSummary.Length <= 0)
				{
					text = Strings.Billing.BilledYearly;
				}
				else
				{
					ReadOnlySpan<char> readOnlySpan = new ReadOnlySpan<char>(char.ToUpperInvariant(yearlyBilledSummary[0]));
					string text2 = yearlyBilledSummary;
					text = string.Concat(readOnlySpan, text2.Substring(1, text2.Length - 1));
				}
				string summary = text;
				return (Price: yearlyPerMonthDisplay, Billing: Strings.Billing.SummaryMonthlyPriceDisplay(summary, Amount(MonthlyPriceDisplay)));
			}
		}
		return (Price: MonthlyPriceDisplay, Billing: Strings.Billing.BilledMonthly2);
	}

	private static string Amount(string priceDisplay)
	{
		int num = priceDisplay.IndexOf('/');
		if (num < 0)
		{
			return priceDisplay;
		}
		return priceDisplay.Substring(0, num).Trim();
	}
}
