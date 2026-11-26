using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using HeyClicky.Contracts;
using HeyClicky.Core.Worker;

namespace HeyClicky.Core.Billing;

public sealed record BillingPlanCard(string Title, string? Description, string? TeamLabel, string? ErrorText, string? CancellationLabel, IReadOnlyList<BillingUsageMeter> Meters, IReadOnlyList<BillingPlanAction> Actions, string? CreditsNotice = null, string? ReferralProLabel = null)
{
	public static string KeepPlanTitle => Strings.Billing.KeepMyPlanAfter;

	public static string KeepPlanBusyTitle => Strings.Common.KeepingIt;

	private const bool ShowsRealUsage = false;

	public const string TeamDashboardUrl = "https://team.heyclicky.com";

	public static BillingPlanCard From(BillingStateService billing)
	{
		PlanSnapshot plan = billing.Plan;
		bool isFetching = billing.IsFetching;
		bool requiresPaymentResolution = billing.RequiresPaymentResolution;
		string currentTier = billing.CurrentTier;
		string text = ((currentTier == "max") ? "HeyClicky Max" : ((!(currentTier == "mini")) ? "HeyClicky Pro" : "HeyClicky Mini"));
		string planDisplayName = text;
		string title = (((object)plan != null) ? (requiresPaymentResolution ? Strings.Settings.TheresAProblemWith(planDisplayName) : (billing.IsUnlimited ? Strings.Common.YoureOn(planDisplayName) : Strings.Settings.YoureOnTheFree)) : (isFetching ? Strings.Settings.CheckingYourPlan : Strings.Settings.CouldntLoadYourPlan));
		PlanCredits planCredits = plan?.Credits;
		bool flag = planCredits?.ShowsPercent ?? false;
		string description = null;
		if ((object)plan != null)
		{
			if (requiresPaymentResolution)
			{
				description = Strings.Settings.UpdateYourPaymentMethod;
			}
			else if (flag && planCredits.IsCredits)
			{
				description = (planCredits.IsSpent ? Strings.Settings.YouveUsedAllOf : Strings.Settings.VoiceAndAgentsShare);
			}
			else if (flag && planCredits.IsDaily)
			{
				description = (planCredits.IsSpent ? Strings.Settings.YouveUsedTodaysFree : Strings.Settings.ASmallDailyAllowance);
			}
			else if (flag)
			{
				description = (planCredits.IsSpent ? Strings.Settings.YouveUsedThisMonths : Strings.Settings.ASmallMonthlyAllowance);
			}
			else
			{
				string text2 = ((plan.Plan == "unlimited") ? Strings.Settings.ChatWithHeyclickyAs(plan.Usage.Agents.Cap) : Strings.Settings.TalkToHeyclickyTimes(plan.Usage.Messages.Cap, plan.Usage.Agents.Cap));
				string usageResetsLabel = billing.UsageResetsLabel;
				description = ((usageResetsLabel != null) ? (text2 + " " + usageResetsLabel) : text2);
			}
		}
		object obj;
		if (!billing.IsTeamManagedPlan)
		{
			obj = null;
		}
		else
		{
			string teamPlanTeamName = billing.TeamPlanTeamName;
			obj = ((teamPlanTeamName != null && teamPlanTeamName.Length > 0) ? Strings.Settings.IncludedWithYourTeamPlan(teamPlanTeamName) : Strings.Settings.IncludedWithYourTeam);
		}
		string teamLabel = (string)obj;
		string errorText = null;
		BillingFetchError lastFetchError = billing.LastFetchError;
		if ((object)lastFetchError != null)
		{
			if (lastFetchError.Kind == BillingFetchErrorKind.SignedOut)
			{
				errorText = BillingStateService.SignedOutMessage;
			}
			else if ((object)plan == null && !isFetching)
			{
				errorText = Strings.Settings.HeyclickyCouldntReachThe;
			}
		}
		List<BillingUsageMeter> list = new List<BillingUsageMeter>();
		if ((object)plan != null && !requiresPaymentResolution && flag)
		{
			list.Add(new BillingUsageMeter(CreditsUsageText.MeterTitle(planCredits), CreditsUsageText.MeterValue(planCredits), planCredits.ClampedPercent / 100.0, planCredits.IsSpent, UsageLevels.From(planCredits.ClampedPercent / 100.0)));
		}
		else if ((object)plan != null && !requiresPaymentResolution)
		{
			PlanUsageBucket planUsageBucket = billing.DisplayedMessagesUsage ?? plan.Usage.Messages;
			list.Add((plan.Plan == "unlimited") ? new BillingUsageMeter(Strings.Common.TalkToHeyclicky, Unlimited(planUsageBucket), 1.0) : new BillingUsageMeter(Strings.Common.TalkToHeyclicky, Usage(planUsageBucket), Progress(planUsageBucket), IsSpent: false, UsageLevels.From(UsageLevels.UsedFraction(planUsageBucket))));
			list.Add(new BillingUsageMeter(Strings.Common.AgentMessages2, Usage(plan.Usage.Agents), Progress(plan.Usage.Agents), IsSpent: false, UsageLevels.From(UsageLevels.UsedFraction(plan.Usage.Agents))));
		}
		string creditsNotice = (((object)plan != null && !requiresPaymentResolution && billing.IsUnlimited && !billing.IsTeamManagedPlan) ? CreditsUsageText.LegacyNotice(planCredits) : null);
		int num;
		if (!billing.IsReferralProMonth)
		{
			PlanSubscription planSubscription = plan?.Subscription;
			if ((object)planSubscription != null)
			{
				num = ((planSubscription.CancelAtPeriodEnd || planSubscription.CancelAt != null) ? 1 : 0);
				goto IL_0383;
			}
		}
		num = 0;
		goto IL_0383;
		IL_0383:
		bool flag2 = (byte)num != 0;
		List<BillingPlanAction> list2 = new List<BillingPlanAction>();
		if ((object)plan == null)
		{
			if (!isFetching)
			{
				list2.Add(new BillingPlanAction(BillingPlanActionKind.TryAgain, Strings.Common.TryAgain, BillingActionStyle.SecondaryWhite));
			}
		}
		else if (requiresPaymentResolution)
		{
			list2.Add(new BillingPlanAction(BillingPlanActionKind.FixPayment, Strings.Common.FixPayment, BillingActionStyle.Primary));
		}
		else if (billing.IsUnlimited)
		{
			if (billing.IsTeamManagedPlan)
			{
				list2.Add(new BillingPlanAction(BillingPlanActionKind.ViewTeam, Strings.Settings.ViewYourTeam, BillingActionStyle.SecondaryWhite));
			}
			else
			{
				if (flag2)
				{
					list2.Add(new BillingPlanAction(BillingPlanActionKind.KeepPlan, KeepPlanTitle, BillingActionStyle.Primary));
				}
				else if ((object)billing.ManualUpgradePayload != null)
				{
					list2.Add(new BillingPlanAction(BillingPlanActionKind.Upgrade, UpgradeTitle(billing), BillingActionStyle.Primary));
				}
				if ((object)planCredits != null && planCredits.IsCredits && (planCredits.ResetAvailable ?? false))
				{
					currentTier = planCredits.ResetPriceDisplay;
					if (currentTier != null && currentTier.Length > 0)
					{
						list2.Add(new BillingPlanAction(BillingPlanActionKind.ResetCredits, UsageNudgeCards.ResetButtonTitle(planCredits.FreeResets, planCredits.ResetPriceDisplay), BillingActionStyle.SecondaryWhite));
					}
				}
				if ((object)planCredits != null && planCredits.IsCredits && planCredits.IsSpent)
				{
					currentTier = planCredits.ContactEmail;
					if (currentTier != null && currentTier.Length > 0 && billing.CurrentTier == "max")
					{
						list2.Add(new BillingPlanAction(BillingPlanActionKind.EmailForMoreUsage, Strings.Billing.NeedMoreEmailUs, BillingActionStyle.SecondaryWhite));
					}
				}
				if ((object)planCredits != null && planCredits.CanSwitchNow == true)
				{
					list2.Add(new BillingPlanAction(BillingPlanActionKind.SwitchToCredits, Strings.Common.SwitchNow, BillingActionStyle.SecondaryWhite));
				}
				if (!flag2)
				{
					string annualBillingSavingsCtaTitle = billing.AnnualBillingSavingsCtaTitle;
					if (annualBillingSavingsCtaTitle != null)
					{
						list2.Add(new BillingPlanAction(BillingPlanActionKind.SwitchToYearly, annualBillingSavingsCtaTitle, BillingActionStyle.SecondaryWhite));
					}
				}
				if (!billing.IsReferralProMonth)
				{
					list2.Add(new BillingPlanAction(BillingPlanActionKind.ManageSubscription, Strings.Common.ManageSubscription, BillingActionStyle.QuietLink));
				}
			}
		}
		else
		{
			list2.Add(new BillingPlanAction(BillingPlanActionKind.Upgrade, Strings.Common.UpgradeHeyclicky, BillingActionStyle.Primary));
		}
		object obj2;
		if (!billing.IsReferralProMonth)
		{
			obj2 = null;
		}
		else
		{
			DateTimeOffset? referralProUntil = billing.ReferralProUntil;
			if (referralProUntil.HasValue)
			{
				DateTimeOffset valueOrDefault = referralProUntil.GetValueOrDefault();
				obj2 = Strings.Settings.FreeFromYourInvitesUntil(CreditsUsageText.LongDate(valueOrDefault));
			}
			else
			{
				obj2 = Strings.Settings.FreeFromYourInvites;
			}
		}
		return new BillingPlanCard(ReferralProLabel: (string?)obj2, Title: title, Description: description, TeamLabel: teamLabel, ErrorText: errorText, CancellationLabel: requiresPaymentResolution ? null : billing.SubscriptionCancellationLabel, Meters: list, Actions: list2, CreditsNotice: creditsNotice);
		static int Clamped(PlanUsageBucket b)
		{
			if (b.Cap > 0)
			{
				return Math.Min(Math.Max(b.Used, 0), b.Cap);
			}
			return Math.Max(b.Used, 0);
		}
		static double Progress(PlanUsageBucket b)
		{
			if (b.Cap > 0)
			{
				return Math.Clamp((double)b.Used / (double)b.Cap, 0.0, 1.0);
			}
			return 0.0;
		}
		static string Unlimited(PlanUsageBucket b)
		{
			return Strings.Common.Unlimited;
		}
		static string Usage(PlanUsageBucket b)
		{
			return $"{Clamped(b)} / {b.Cap}";
		}
	}

	private static string UpgradeTitle(BillingStateService billing)
	{
		string currentTier = billing.CurrentTier;
		if (!(currentTier == "pro"))
		{
			if (currentTier == "mini")
			{
				return Strings.Billing.UpgradeToPro;
			}
			return Strings.Common.UpgradeHeyclicky;
		}
		return billing.IsReferralProMonth ? Strings.Common.KeepPro : Strings.Billing.UpgradeToMax;
	}

	public static string ActionErrorText(bool signedOut)
	{
		if (!signedOut)
		{
			return Strings.Settings.OopsSomethingsWrongEmail("hi@heyclicky.com");
		}
		return BillingStateService.SignedOutMessage;
	}

	[CompilerGenerated]
	private BillingPlanCard(BillingPlanCard original)
	{
		Title = original.Title;
		Description = original.Description;
		TeamLabel = original.TeamLabel;
		ErrorText = original.ErrorText;
		CancellationLabel = original.CancellationLabel;
		Meters = original.Meters;
		Actions = original.Actions;
		CreditsNotice = original.CreditsNotice;
		ReferralProLabel = original.ReferralProLabel;
	}
}
