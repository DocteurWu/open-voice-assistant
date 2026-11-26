using HeyClicky.Contracts;

namespace HeyClicky.Core.Billing;

public static class BillingCancelFlow
{
	public static string ReasonStepButtonTitle(BillingCancelReasonWithOffer? chosen, bool cancelling)
	{
		if (!cancelling)
		{
			if ((object)chosen == null || (object)chosen.Offer != null)
			{
				return Strings.Common.Continue;
			}
			return Strings.Billing.CancelPlan;
		}
		return Strings.Billing.Cancelling;
	}

	public static bool IsOptionalNote(string reason)
	{
		return reason == "other";
	}

	public static bool IsUnsentOptionalNote(BillingCancelReasonOffer offer, string reason, string note)
	{
		if (offer.Kind == "note" && IsOptionalNote(reason))
		{
			return note.Trim().Length == 0;
		}
		return false;
	}

	public static string CancelledMessage(string? endsAt, string planName)
	{
		string text = BillingDates.Long(endsAt);
		return Strings.Billing.AfterThatYoureOn((text.Length == 0) ? Strings.Billing.YouKeepUntilThe(planName) : Strings.Billing.YouKeepUntil(planName, text));
	}

	public static (string Title, string Body) DiscountKept(int? percentOff, int? months, string? priceDisplay, string? regularPriceDisplay)
	{
		int num = months ?? 3;
		return (Title: Strings.Billing.HalfPriceItIs, Body: (priceDisplay != null && regularPriceDisplay != null) ? Strings.Billing.ForYourNextMonths(BillingCancelOfferPresentation.PerMonthWords(priceDisplay), num, BillingCancelOfferPresentation.PerMonthWords(regularPriceDisplay)) : Strings.Billing.YouGetOffYour(percentOff ?? 50, num));
	}

	public static (string Title, string Body) PauseKept(string? pausedUntil)
	{
		string text = BillingDates.Long(pausedUntil);
		return (Title: Strings.Billing.Paused, Body: (text.Length == 0) ? Strings.Billing.NoChargeWhileIts : Strings.Billing.NoChargeUntilYour(text));
	}
}
