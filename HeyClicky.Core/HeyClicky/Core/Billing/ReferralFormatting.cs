using System;
using System.Globalization;
using HeyClicky.Contracts;

namespace HeyClicky.Core.Billing;

public static class ReferralFormatting
{
	private static readonly CultureInfo En = CultureInfo.GetCultureInfo("en-US");

	public static string Dollars(int usdCents)
	{
		return ((double)usdCents / 100.0).ToString("C2", En);
	}

	public static string WholeDollars(int usdCents)
	{
		return Math.Round((double)usdCents / 100.0, MidpointRounding.AwayFromZero).ToString("C0", En);
	}

	public static string CompactDollars(int usdCents)
	{
		if (usdCents % 100 != 0)
		{
			return Dollars(usdCents);
		}
		return WholeDollars(usdCents);
	}

	public static string Percent(double value)
	{
		if (value != Math.Round(value))
		{
			return value.ToString("0.0", En) + "%";
		}
		return $"{(int)value}%";
	}

	public static string Months(int count)
	{
		return Strings.Common.MonthsPlural(count);
	}

	public static string Referrals(int count, string planName)
	{
		return Strings.Common.Referrals(count, planName);
	}

	public static string People(int count)
	{
		return Strings.Common.People(count);
	}

	public static string ShortMonthLabel(string month)
	{
		if (month.Length >= 2)
		{
			int length = month.Length;
			int num = length - 2;
			if (int.TryParse(month.Substring(num, length - num), out var result) && result >= 1 && result <= 12)
			{
				return En.DateTimeFormat.AbbreviatedMonthNames[result - 1];
			}
		}
		return month;
	}

	public static string FirstYearExplanation(ReferralEarningsMixEstimate mix, int monthsRetained, int commissionMonths)
	{
		string firstYearText = WholeDollars(mix.FirstYearUsdCents);
		if (Math.Min(monthsRetained, commissionMonths) <= 1)
		{
			return Strings.Referral.ThatsAboutInYour(firstYearText);
		}
		return Strings.Referral.ThatsAboutFirstYear(firstYearText);
	}

	public static string? NegativeBalanceExplanation(int availableUsdCents, int reversedPaymentCount, int reversedUsdCents)
	{
		if (availableUsdCents >= 0)
		{
			return null;
		}
		string whatHappens = Strings.Referral.YouDontOweAnything(Dollars(-availableUsdCents));
		if (reversedPaymentCount <= 0)
		{
			return Strings.Referral.YouGotPaidA(whatHappens);
		}
		return Strings.Referral.RefundedOrPulledBack(Strings.Referral.OfYourFriendsPayments(reversedPaymentCount), Dollars(reversedUsdCents), whatHappens);
	}
}
