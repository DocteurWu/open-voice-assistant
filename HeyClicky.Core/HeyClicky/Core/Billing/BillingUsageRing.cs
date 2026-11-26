using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using HeyClicky.Contracts;
using HeyClicky.Core.Worker;

namespace HeyClicky.Core.Billing;

public sealed record BillingUsageRing(double Progress, bool IsSpent, BillingUsageSection Agents, BillingUsageSection? Voice, string? ResetsLine, string AccessibilityValue)
{
	public UsageLevel Level => Agents.Level;

	public const double MinimumDrawnProgress = 0.03;

	public static BillingUsageRing? From(PlanSnapshot? plan, string? resetsPhrase)
	{
		PlanCredits planCredits = plan?.Credits;
		if ((object)planCredits != null && planCredits.ShowsPercent)
		{
			return FromCredits(planCredits, resetsPhrase);
		}
		if ((object)plan == null || plan.Usage.Agents.Cap <= 0)
		{
			return null;
		}
		PlanUsageBucket agents = plan.Usage.Agents;
		PlanUsageBucket messages = plan.Usage.Messages;
		bool flag = plan.Plan == "unlimited";
		BillingUsageSection billingUsageSection = Section(Strings.Common.AgentMessages, agents, isUnlimited: false);
		BillingUsageSection voice = Section(Strings.Common.VoiceMessages, messages, flag);
		string accessibilityValue = Strings.Notch.OfAgentMessages(Displayed(agents), agents.Cap) + (flag ? Strings.Notch.UnlimitedVoiceMessages : Strings.Notch.OfVoiceMessages(Displayed(messages), messages.Cap));
		double progress = billingUsageSection.Progress;
		bool isSpent = billingUsageSection.IsSpent;
		object resetsLine;
		if (resetsPhrase != null && resetsPhrase.Length > 0)
		{
			resetsLine = Strings.Common.Resets(resetsPhrase);
		}
		else
		{
			resetsLine = null;
		}
		return new BillingUsageRing(progress, isSpent, billingUsageSection, voice, (string?)resetsLine, accessibilityValue);
	}

	private static BillingUsageRing FromCredits(PlanCredits credits, string? resetsPhrase)
	{
		double clampedPercent = credits.ClampedPercent;
		BillingUsageSection billingUsageSection = new BillingUsageSection(CreditsHeading(credits), CreditsUsageText.Percent(clampedPercent), "used", clampedPercent / 100.0, credits.IsSpent, UsageLevels.From(clampedPercent / 100.0));
		object obj;
		if (resetsPhrase != null && resetsPhrase.Length > 0)
		{
			obj = Strings.Billing.ResetsPhrase(resetsPhrase);
		}
		else
		{
			obj = null;
		}
		string resetsLine = (string)obj;
		string accessibilityValue = (credits.IsDaily ? Strings.Billing.TodayResetsAtMidnight(CreditsUsageText.Used(clampedPercent)) : Strings.Billing.ThisMonth(CreditsUsageText.Used(clampedPercent)));
		return new BillingUsageRing(billingUsageSection.Progress, billingUsageSection.IsSpent, billingUsageSection, null, resetsLine, accessibilityValue);
	}

	internal static string CreditsHeading(PlanCredits credits)
	{
		if (!credits.IsDaily)
		{
			if (!credits.IsFree)
			{
				return Strings.Common.ThisMonth;
			}
			return Strings.Billing.FreeCreditsThisMonth;
		}
		if (!credits.IsFree)
		{
			return "TODAY";
		}
		return Strings.Billing.YourFreeCreditsToday;
	}

	private static int Displayed(PlanUsageBucket b)
	{
		if (b.Cap <= 0)
		{
			return Math.Max(b.Used, 0);
		}
		return Math.Min(Math.Max(b.Used, 0), b.Cap);
	}

	private static BillingUsageSection Section(string title, PlanUsageBucket b, bool isUnlimited)
	{
		int num = Displayed(b);
		double progress = (isUnlimited ? 1.0 : ((b.Cap > 0) ? ((double)num / (double)b.Cap) : 0.0));
		bool isSpent = !isUnlimited && b.Cap > 0 && b.Used >= b.Cap;
		return new BillingUsageSection(title, isUnlimited ? Strings.Common.Unlimited : num.ToString(CultureInfo.InvariantCulture), isUnlimited ? null : Strings.Common.CapThisMonth(b.Cap), progress, isSpent, (!isUnlimited) ? UsageLevels.From(UsageLevels.UsedFraction(b)) : UsageLevel.Plenty);
	}

	[CompilerGenerated]
	private BillingUsageRing(BillingUsageRing original)
	{
		Progress = original.Progress;
		IsSpent = original.IsSpent;
		Agents = original.Agents;
		Voice = original.Voice;
		ResetsLine = original.ResetsLine;
		AccessibilityValue = original.AccessibilityValue;
	}
}
