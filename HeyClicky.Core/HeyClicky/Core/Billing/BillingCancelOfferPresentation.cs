using System;
using System.Globalization;
using HeyClicky.Contracts;

namespace HeyClicky.Core.Billing;

public sealed record BillingCancelOfferPresentation(string Title, string Body, (string Title, string Price, string Line)? Box, string? TextHint, string AcceptLabel, string CancelLabel)
{
	public static BillingCancelOfferPresentation For(BillingCancelReasonOffer offer, string reason, BillingOverview overview, BillingCancelOptions options, int pauseMonths, (string Price, string Billing)? upgradeDisplay = null)
	{
		string name = overview.Plan.Name;
		bool flag = reason == "switching_tools";
		string whichToolAreYou = Strings.Billing.WhichToolAreYou;
		switch (offer.Kind)
		{
		case "discount":
		{
			int num = offer.PercentOff ?? 50;
			int num2 = offer.Months ?? 3;
			string regularPriceDisplay = offer.RegularPriceDisplay;
			string text2 = ((regularPriceDisplay != null) ? AmountOnly(regularPriceDisplay) : null);
			string text3 = BillingDates.Short(overview.Plan.RenewsAt);
			string title = (flag ? Strings.Billing.GiveUsMoreMonths(num2) : Strings.Billing.StayForHalfPrice);
			string body = Strings.Billing.OffYourNextMonths(num, num2, text2 ?? Strings.Billing.YourUsualPrice);
			string item = "HeyClicky " + name;
			string priceDisplay = offer.PriceDisplay;
			return new BillingCancelOfferPresentation(title, body, (item, (priceDisplay != null) ? Strings.Billing.ForMonths(priceDisplay, num2) : Strings.Billing.OffForMonths(num, num2), (text3.Length == 0) ? Strings.Billing.SamePlanSameCredits : Strings.Billing.SamePlanSameCreditsStartsWith(text3)), flag ? whichToolAreYou : null, Strings.Billing.TakeOff(num), Strings.Billing.CancelPlan);
		}
		case "pause":
		{
			bool flag3 = (offer.MonthsOptions?.Count ?? 1) > 1;
			string text4 = PauseEnd(options.EndsAt ?? overview.Plan.RenewsAt, pauseMonths);
			return new BillingCancelOfferPresentation(flag3 ? Strings.Billing.PauseInsteadForUp : Strings.Billing.PauseForAMonth, Strings.Billing.NoChargeWhileItsPausedYour, (flag3 ? Strings.Billing.PauseUntilYouNeed : Strings.Billing.PauseFor1Month, "$0", (text4 != null) ? Strings.Billing.YourPlanStartsAgain(text4) : Strings.Billing.YourPlanStartsAgainOnIts), null, flag3 ? Strings.Billing.PauseForMonths(pauseMonths) : Strings.Billing.PauseMyPlan, Strings.Billing.CancelPlan);
		}
		case "move_to_pro":
			return new BillingCancelOfferPresentation(flag ? Strings.Billing.BeforeYouSwitchTry : Strings.Billing.MoveToProInstead, flag ? Strings.Billing.KeepYourAgentsAnd : Strings.Billing.KeepEverythingYouveSet, ("HeyClicky Pro", offer.PriceDisplay ?? "", Strings.Billing.TakesEffectRightAway), flag ? whichToolAreYou : null, Strings.Billing.MoveToPro, Strings.Billing.CancelPlan);
		case "move_to_mini":
			return new BillingCancelOfferPresentation(Strings.Billing.MoveToMiniInstead, Strings.Billing.KeepHeyclickyForLess, ("HeyClicky Mini", offer.PriceDisplay ?? "", Strings.Billing.TakesEffectRightAwayMoveBack), null, Strings.Billing.MoveToMini, Strings.Billing.CancelPlan);
		case "upgrade":
		{
			string text = ((offer.Plan == "max") ? "Max" : "Pro");
			(string, string?, string) valueTuple;
			if (upgradeDisplay.HasValue)
			{
				(string, string) valueOrDefault = upgradeDisplay.GetValueOrDefault();
				valueTuple = ("HeyClicky " + text, valueOrDefault.Item1, Strings.Billing.BillingStartsTodayCancel(valueOrDefault.Item2));
			}
			else
			{
				valueTuple = ("HeyClicky " + text, offer.PriceDisplay ?? "", Strings.Billing.StartsTodayCancelAnytime);
			}
			(string, string, string) value = valueTuple;
			return new BillingCancelOfferPresentation(offer.Title, Strings.Billing.RunningOutIsWhat(text), value, null, Strings.Billing.UpgradeTo(text), Strings.Billing.CancelPlan);
		}
		case "reset":
			return new BillingCancelOfferPresentation(offer.Title, offer.Body, (Strings.Billing.ThisMonthsUsage, offer.PriceDisplay ?? "", Strings.Billing.BackTo0RightAwayNot(name)), null, offer.CtaLabel, Strings.Billing.CancelPlan);
		case "email":
			return new BillingCancelOfferPresentation(Strings.Billing.LetsGetYouMore, Strings.Billing.MaxIsOurBiggest, (Strings.Billing.EmailTheTeam, Strings.Billing.ReplyInADay, Strings.Billing.OpensAnEmailTo), null, Strings.Common.EmailUs, Strings.Billing.CancelPlan);
		default:
		{
			bool flag2 = reason == "doesnt_work";
			return new BillingCancelOfferPresentation(flag2 ? Strings.Billing.WhatsGettingInThe : Strings.Billing.TellUsALittle, flag2 ? Strings.Billing.WedRatherFixIt : Strings.Billing.AnythingYouWriteGoes, null, flag2 ? Strings.Billing.EGItKept : Strings.Billing.WhatMadeYouDecide, Strings.Billing.SendAndKeepMy, Strings.Billing.SendAndCancel);
		}
		}
	}

	public static string AmountOnly(string priceDisplay)
	{
		if (!priceDisplay.EndsWith("/mo", StringComparison.Ordinal))
		{
			return priceDisplay;
		}
		return priceDisplay.Substring(0, priceDisplay.Length - 3);
	}

	public static string PerMonthWords(string priceDisplay)
	{
		if (!priceDisplay.EndsWith("/mo", StringComparison.Ordinal))
		{
			return priceDisplay;
		}
		return Strings.Billing.AMonth(priceDisplay.Substring(0, priceDisplay.Length - 3));
	}

	public static string? PauseEnd(string? periodEnd, int months)
	{
		return BillingDates.Parse(periodEnd)?.ToLocalTime().AddMonths(months).ToString("MMM d", CultureInfo.InvariantCulture);
	}
}
