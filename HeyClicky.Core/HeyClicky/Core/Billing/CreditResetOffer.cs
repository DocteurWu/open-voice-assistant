using System;
using System.Collections.Generic;
using HeyClicky.Contracts;
using HeyClicky.Core.Worker;

namespace HeyClicky.Core.Billing;

public sealed record CreditResetOffer(string PriceDisplay, double UsedPercent, DateTimeOffset? RenewsOn, string Source, int FreeResetsAvailable = 0)
{
	public bool IsFree => FreeResetsAvailable > 0;

	public static string Title => Strings.Billing.ResetThisMonthsUsage;

	public string RenewsText
	{
		get
		{
			DateTimeOffset? renewsOn = RenewsOn;
			if (renewsOn.HasValue)
			{
				DateTimeOffset valueOrDefault = renewsOn.GetValueOrDefault();
				return CreditsUsageText.ShortDate(valueOrDefault);
			}
			return Strings.Billing.NextMonth;
		}
	}

	public IReadOnlyList<(string Title, string Detail)> Rows => new global::_003C_003Ez__ReadOnlyArray<(string, string)>(new(string, string)[3]
	{
		(Strings.Billing.BackTo0Right, Strings.Billing.YouGetProsFull),
		(Strings.Billing.OnlyForThisMonth, Strings.Billing.YourUsageStartsOver(RenewsText)),
		IsFree ? (Strings.Billing.FreeFromYourInvite, Strings.Billing.AFriendStartedUsingHeyclickyThrough(FreeResetsAvailable)) : (Strings.Billing.AOneTimePayment(PriceDisplay), Strings.Billing.NotANewPlan)
	});

	public string TodayValue
	{
		get
		{
			if (!IsFree)
			{
				return Strings.Billing.PriceOnce(PriceDisplay);
			}
			return Strings.Billing.FreeFromYourInvite;
		}
	}

	public string ButtonTitle
	{
		get
		{
			if (!IsFree)
			{
				return Strings.Common.ResetFor(PriceDisplay);
			}
			return Strings.Billing.ResetForFree;
		}
	}

	public static CreditResetOffer? From(PlanCredits? credits, bool isTeamManagedPlan, string source)
	{
		if (!isTeamManagedPlan && (object)credits != null && credits.IsCredits && (credits.ResetAvailable ?? false))
		{
			string resetPriceDisplay = credits.ResetPriceDisplay;
			if (resetPriceDisplay != null && resetPriceDisplay.Length > 0)
			{
				return new CreditResetOffer(resetPriceDisplay, credits.ClampedPercent, CreditsUsageText.ParseDate(credits.ResetsAt), source, credits.FreeResets);
			}
		}
		return null;
	}
}
