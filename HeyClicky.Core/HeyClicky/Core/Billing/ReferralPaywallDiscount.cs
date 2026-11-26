using System;
using System.Globalization;
using System.Text.Json.Nodes;
using HeyClicky.Contracts;

namespace HeyClicky.Core.Billing;

public sealed record ReferralPaywallDiscount(double Percent, int Months, bool AppliesToYearlyPlans, string? ReferrerFirstName, string? ReferrerAvatarUrl)
{
	public string PercentText
	{
		get
		{
			if (Percent != Math.Round(Percent))
			{
				return Percent.ToString("0.0", CultureInfo.InvariantCulture) + "%";
			}
			return $"{(int)Percent}%";
		}
	}

	public string InviteSentence => InviteSentenceFor(showsYearlyPrices: false);

	public static ReferralPaywallDiscount? FromSnapshot(JsonObject? snapshot)
	{
		if (!(snapshot?["referred_by"] is JsonObject jsonObject))
		{
			return null;
		}
		if (!Bool(jsonObject["is_discount_available"]))
		{
			return null;
		}
		double valueOrDefault = Number(jsonObject["discount_percent"]).GetValueOrDefault();
		if (valueOrDefault <= 0.0)
		{
			return null;
		}
		int months = Math.Max(1, (int)(Number(jsonObject["discount_months"]) ?? 1.0));
		bool appliesToYearlyPlans = snapshot["terms"] is JsonObject jsonObject2 && Bool(jsonObject2["customer_discount_applies_to_yearly_plans"]);
		string text = (jsonObject["referrer_first_name"] as JsonValue)?.ToString().Trim();
		string text2 = (jsonObject["referrer_avatar_url"] as JsonValue)?.ToString();
		Uri result;
		return new ReferralPaywallDiscount(valueOrDefault, months, appliesToYearlyPlans, string.IsNullOrEmpty(text) ? null : text, Uri.TryCreate(text2, UriKind.Absolute, out result) ? text2 : null);
	}

	public static ReferralPaywallDiscount Preview(JsonObject? snapshot, bool? appliesToYearlyPlans = null)
	{
		JsonObject jsonObject = snapshot?["terms"] as JsonObject;
		double? num = Number(jsonObject?["customer_discount_percent"]);
		double percent;
		if (num.HasValue)
		{
			double valueOrDefault = num.GetValueOrDefault();
			if (valueOrDefault > 0.0)
			{
				percent = valueOrDefault;
				goto IL_0058;
			}
		}
		percent = 25.0;
		goto IL_0058;
		IL_0058:
		int months = Math.Max(1, (int)(Number(jsonObject?["customer_discount_months"]) ?? 1.0));
		bool value;
		bool appliesToYearlyPlans2 = appliesToYearlyPlans ?? (!(jsonObject?["customer_discount_applies_to_yearly_plans"] is JsonValue jsonValue) || !jsonValue.TryGetValue<bool>(out value) || value);
		return new ReferralPaywallDiscount(percent, months, appliesToYearlyPlans2, "Farza", null);
	}

	public string InviteSentenceFor(bool showsYearlyPrices)
	{
		if (showsYearlyPrices && AppliesToYearlyPlans)
		{
			string referrerFirstName = ReferrerFirstName;
			return (referrerFirstName != null) ? Strings.Referral.YoureGettingOffYourFirstYear(PercentText, referrerFirstName) : Strings.Referral.YoureGettingOffYourFirstYearFriend(PercentText);
		}
		string referrerFirstName2 = ReferrerFirstName;
		int months = Months;
		string result;
		if (referrerFirstName2 == null)
		{
			result = ((months != 1) ? Strings.Referral.YoureGettingPercentTextOffYour(PercentText, Months) : Strings.Referral.YoureGettingPercentText(PercentText));
		}
		else if (months == 1)
		{
			result = Strings.Referral.YoureGettingOffYour(PercentText, referrerFirstName2);
		}
		else
		{
			string name = referrerFirstName2;
			result = Strings.Referral.YoureGettingOffYourFirstMonths(PercentText, Months, name);
		}
		return result;
	}

	public string? DiscountedAmountText(string amountText)
	{
		int num = -1;
		int num2 = -1;
		for (int i = 0; i < amountText.Length; i++)
		{
			if (char.IsDigit(amountText[i]))
			{
				if (num < 0)
				{
					num = i;
				}
				num2 = i;
			}
		}
		if (num < 0)
		{
			return null;
		}
		int num3 = num;
		string text = amountText.Substring(num3, num2 + 1 - num3);
		if (!double.TryParse(text.Replace(",", ""), NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
		{
			return null;
		}
		double num4 = Math.Round(result * (100.0 - Percent) / 100.0 * 100.0) / 100.0;
		bool flag = num4 == Math.Round(num4);
		string text2 = (text.Contains(',') ? "#,0" : "0") + (flag ? "" : ".00");
		string text3 = amountText.Substring(0, num);
		string text4 = num4.ToString(text2, CultureInfo.InvariantCulture);
		num3 = num2 + 1;
		return text3 + text4 + amountText.Substring(num3, amountText.Length - num3);
	}

	public string? YearlyDiscountedAmountText(string monthlyAmountText, string yearlyAmountText)
	{
		if (AppliesToYearlyPlans)
		{
			string text = DiscountedAmountText(monthlyAmountText);
			if (text != null)
			{
				double? num = NumericAmount(text);
				if (num.HasValue)
				{
					double valueOrDefault = num.GetValueOrDefault();
					num = NumericAmount(yearlyAmountText);
					if (num.HasValue)
					{
						double valueOrDefault2 = num.GetValueOrDefault();
						if (valueOrDefault < valueOrDefault2)
						{
							return text;
						}
					}
				}
				return null;
			}
		}
		return null;
	}

	public static double? NumericAmount(string amountText)
	{
		int num = -1;
		int num2 = -1;
		for (int i = 0; i < amountText.Length; i++)
		{
			if (char.IsDigit(amountText[i]))
			{
				if (num < 0)
				{
					num = i;
				}
				num2 = i;
			}
		}
		if (num < 0)
		{
			return null;
		}
		int num3 = num;
		if (!double.TryParse(amountText.Substring(num3, num2 + 1 - num3).Replace(",", ""), NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
		{
			return null;
		}
		return result;
	}

	private static bool Bool(JsonNode? n)
	{
		bool value = default(bool);
		return n is JsonValue jsonValue && jsonValue.TryGetValue<bool>(out value) && value;
	}

	private static double? Number(JsonNode? n)
	{
		if (!(n is JsonValue jsonValue))
		{
			return null;
		}
		if (jsonValue.TryGetValue<double>(out var value))
		{
			return value;
		}
		if (jsonValue.TryGetValue<int>(out var value2))
		{
			return value2;
		}
		if (!double.TryParse(jsonValue.ToString(), NumberStyles.Float, CultureInfo.InvariantCulture, out value))
		{
			return null;
		}
		return value;
	}
}
