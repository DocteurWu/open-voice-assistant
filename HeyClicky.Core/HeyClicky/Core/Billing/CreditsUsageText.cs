using System;
using System.Globalization;
using HeyClicky.Contracts;
using HeyClicky.Core.Worker;

namespace HeyClicky.Core.Billing;

public static class CreditsUsageText
{
	public static string Percent(double usedPercent)
	{
		double num = Math.Clamp(double.IsNaN(usedPercent) ? 0.0 : usedPercent, 0.0, 100.0);
		if (num >= 100.0)
		{
			return "100%";
		}
		double num2 = Math.Floor(num * 10.0);
		return ((num2 % 10.0 == 0.0) ? (num2 / 10.0).ToString("0", CultureInfo.InvariantCulture) : (num2 / 10.0).ToString("0.0", CultureInfo.InvariantCulture)) + "%";
	}

	public static string Used(double usedPercent)
	{
		return Strings.Billing.Used(Percent(usedPercent));
	}

	public static string ShortDate(DateTimeOffset date)
	{
		return date.ToLocalTime().ToString("MMM d", CultureInfo.InvariantCulture);
	}

	public static string LongDate(DateTimeOffset date)
	{
		return date.ToLocalTime().ToString("MMMM d", CultureInfo.InvariantCulture);
	}

	public static string BarLabel(double usedPercent, DateTimeOffset? resetsAt)
	{
		if (resetsAt.HasValue)
		{
			DateTimeOffset valueOrDefault = resetsAt.GetValueOrDefault();
			return Strings.Billing.Resets(Used(usedPercent), ShortDate(valueOrDefault));
		}
		return Used(usedPercent);
	}

	public static string BarLabel(PlanCredits credits)
	{
		return BarLabel(credits.ClampedPercent, ParseDate(credits.ResetsAt));
	}

	public static string MeterTitle(PlanCredits credits)
	{
		string text = (credits.IsDaily ? Strings.Common.Today : Strings.Common.ThisMonth2);
		object obj;
		if (!credits.IsDaily)
		{
			DateTimeOffset? dateTimeOffset = ParseDate(credits.ResetsAt);
			if (dateTimeOffset.HasValue)
			{
				DateTimeOffset valueOrDefault = dateTimeOffset.GetValueOrDefault();
				obj = Strings.Billing.ResetsResetsAt(ShortDate(valueOrDefault));
			}
			else
			{
				obj = null;
			}
		}
		else
		{
			obj = Strings.Billing.ResetsAtMidnight;
		}
		string text2 = (string)obj;
		if (text2 != null)
		{
			return text + " · " + text2;
		}
		return text;
	}

	public static string MeterValue(PlanCredits credits)
	{
		if (!credits.IsDaily)
		{
			return Used(credits.ClampedPercent);
		}
		return Strings.Billing.Today(Used(credits.ClampedPercent));
	}

	public static string? LegacyNotice(PlanCredits? credits)
	{
		if ((object)credits != null && credits.IsLegacy)
		{
			DateTimeOffset? dateTimeOffset = ParseDate(credits.ScheduledStart);
			if (dateTimeOffset.HasValue)
			{
				DateTimeOffset valueOrDefault = dateTimeOffset.GetValueOrDefault();
				return Strings.Billing.YourPlanIsChangingStartingVoice(LongDate(valueOrDefault));
			}
		}
		return null;
	}

	public static DateTimeOffset? LegacyNoticeStart(PlanSnapshot? plan)
	{
		bool flag = (((object)plan != null && plan.Plan == "unlimited" && !(plan.IsFailOpenFallback ?? false)) ? true : false);
		if (flag && plan.TierSource != "team")
		{
			PlanCredits credits = plan.Credits;
			if ((object)credits != null && credits.IsLegacy)
			{
				return ParseDate(credits.ScheduledStart);
			}
		}
		return null;
	}

	public static string ResetButtonTitle(string? priceDisplay)
	{
		if (priceDisplay == null || priceDisplay.Length <= 0)
		{
			return Strings.Billing.ResetYourUsage;
		}
		return Strings.Common.ResetFor(priceDisplay);
	}

	public static string MoreUsageEmailUrl(string email)
	{
		return "https://mail.google.com/mail/?view=cm&fs=1&to=" + Uri.EscapeDataString(email) + "&su=" + Uri.EscapeDataString("More HeyClicky usage");
	}

	public static string? ChipText(PlanCredits? credits, DateTimeOffset now)
	{
		PlanUsageNudge planUsageNudge = credits?.Nudge;
		string text = planUsageNudge?.ChipText;
		if (text == null || text.Length <= 0)
		{
			return null;
		}
		if (!(planUsageNudge.Level != "out") && (object)credits != null && credits.IsDaily)
		{
			DateTimeOffset? dateTimeOffset = ParseDate(credits.ResetsAt);
			if (dateTimeOffset.HasValue)
			{
				DateTimeOffset valueOrDefault = dateTimeOffset.GetValueOrDefault();
				int num = (int)(valueOrDefault - now).TotalSeconds;
				if (num <= 0)
				{
					return text;
				}
				int num2 = num / 3600;
				int num3 = Math.Max(1, num % 3600 / 60);
				if (num2 <= 0)
				{
					return Strings.Billing.BackInM(num3);
				}
				return Strings.Billing.BackInHM(num2, num3);
			}
		}
		return text;
	}

	public static bool ChipCountsDown(PlanCredits? credits)
	{
		PlanUsageNudge planUsageNudge = credits?.Nudge;
		if ((object)planUsageNudge != null && planUsageNudge.Level == "out")
		{
			string chipText = planUsageNudge.ChipText;
			if (chipText != null && chipText.Length > 0)
			{
				return credits.IsDaily;
			}
		}
		return false;
	}

	public static string UsageName(PlanCredits? credits)
	{
		if ((object)credits == null || !credits.IsDaily)
		{
			return Strings.Billing.MonthlyUsage;
		}
		return Strings.Billing.UsageToday;
	}

	public static DateTimeOffset? ParseDate(string? raw)
	{
		if (raw == null || raw.Length <= 0 || !DateTimeOffset.TryParse(raw, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var result))
		{
			return null;
		}
		return result;
	}
}
