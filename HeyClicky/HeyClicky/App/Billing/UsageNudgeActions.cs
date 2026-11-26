using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using HeyClicky.App.Services;
using HeyClicky.Contracts;
using HeyClicky.Core.Billing;
using HeyClicky.Core.Notch;
using HeyClicky.Core.Telemetry;
using HeyClicky.Core.Worker;
using Windows.ApplicationModel.DataTransfer;

namespace HeyClicky.App.Billing;

public static class UsageNudgeActions
{
	public const string ChipCardSurface = "chip_card";

	public const string HeadsUpSurface = "heads_up";

	public const string ChatLineSurface = "chat_line";

	private const string FallbackSupportEmail = "hi@heyclicky.com";

	private static readonly HashSet<string> shown = new HashSet<string>();

	public const string WindowChipCardSurface = "window_chip_card";

	public const string WindowChatLineSurface = "window_chat_line";

	private static readonly TimeSpan ShareLinkLoadTimeout = TimeSpan.FromSeconds(10L);

	public static void NoteShown(PlanUsageNudge nudge, string surface)
	{
		if (shown.Add($"{surface}|{nudge.Level}|{nudge.WindowKey}"))
		{
			ClickyAnalytics.TrackUsageNudge("shown", nudge.Level, surface);
		}
	}

	public static void NoteDismissed(PlanUsageNudge nudge, string surface)
	{
		ClickyAnalytics.TrackUsageNudge("dismissed", nudge.Level, surface);
	}

	public static void RunCallToAction(BillingUi? billing, PlanUsageNudge nudge, string surface)
	{
		ClickyAnalytics.TrackUsageNudge("clicked", nudge.Level, surface);
		if (billing != null)
		{
			if (nudge.OpensEmail)
			{
				string text = billing.State.Credits?.ContactEmail;
				billing.EmailForMoreUsage((text != null && text.Length > 0) ? text : "hi@heyclicky.com", PaywallSourceFor(surface).WireName());
			}
			else
			{
				billing.ShowPaywall(PaywallSourceFor(surface));
			}
		}
	}

	public static NotchLiveEvent.UsageNudgeHeadsUp? ShareCard(BillingUi billing, string? level)
	{
		BillingStateService state = billing.State;
		PlanUsageNudge planUsageNudge = state.Credits?.Nudge;
		if ((object)planUsageNudge != null)
		{
			PlanUsageNudgeShare share = planUsageNudge.Share;
			if ((object)share != null)
			{
				string authenticatedUserId = state.AuthenticatedUserId;
				if (authenticatedUserId != null)
				{
					if (state.CurrentTier != "free" || state.IsTeamManagedPlan || state.IsReferralProMonth)
					{
						return null;
					}
					UsageOfferHistory shared = UsageOfferHistory.Shared;
					DateTimeOffset now = DateTimeOffset.Now;
					if ((state.Credits.InviteOffer ?? InviteOfferRule.Default).Decide(state.SignupDate, shared.InviteHistory(authenticatedUserId), now) != InviteOfferRule.Decision.Due)
					{
						return null;
					}
					var (text, body, secondaryLabel) = UsageNudgeCards.Share(share, level);
					if (text.Length == 0)
					{
						return null;
					}
					shared.MarkInviteOfferShown(authenticatedUserId, now);
					string shareUrl = InviteOfferCardModel.From(state.ReferralSnapshot)?.ShareUrl;
					return new NotchLiveEvent.UsageNudgeHeadsUp(text, body, Strings.Billing.CopyInviteLink, "share", "copy_link", secondaryLabel, planUsageNudge.Level, planUsageNudge.WindowKey, null, shareUrl);
				}
			}
		}
		return null;
	}

	private static async Task FillShareLinkWhenLoadedAsync(AppServices services, BillingStateService state)
	{
		await Task.WhenAny(state.RefreshReferralAsync(), Task.Delay(ShareLinkLoadTimeout));
		string text = InviteOfferCardModel.From(state.ReferralSnapshot)?.ShareUrl;
		if (text != null && services.Presenter is NotchPresenter notchPresenter)
		{
			NotchLiveEvent.UsageNudgeHeadsUp usageNudgeHeadsUp = notchPresenter.CurrentLiveEvent<NotchLiveEvent.UsageNudgeHeadsUp>();
			if ((object)usageNudgeHeadsUp != null && usageNudgeHeadsUp.Kind == "share" && usageNudgeHeadsUp.ShareUrl == null)
			{
				services.Presenter.ShowLiveEvent(usageNudgeHeadsUp with
				{
					ShareUrl = text
				});
			}
		}
	}

	public static void PerformPrimary(AppServices services, NotchLiveEvent.UsageNudgeHeadsUp card)
	{
		ClickyAnalytics.TrackUsageNudge("clicked", card.Level, CardSurface(card));
		BillingUi billing = services.Billing;
		if (card.CtaAction == "copy_link")
		{
			string text = card.ShareUrl ?? ((billing == null) ? null : InviteOfferCardModel.From(billing.State.ReferralSnapshot)?.ShareUrl);
			if (text == null)
			{
				if (billing != null)
				{
					FillShareLinkWhenLoadedAsync(services, billing.State);
				}
				return;
			}
			DataPackage dataPackage = new DataPackage();
			dataPackage.SetText(text);
			Clipboard.SetContent(dataPackage);
			billing?.NoteInviteLinkCopied();
			ClickyAnalytics.TrackReferralShareCopied("link", "notch_invite_card");
			ClickyAnalytics.TrackInviteOffer("copied", "notch");
			services.Presenter.ShowLiveEvent(card with
			{
				ShareUrl = text,
				CtaLabel = Strings.Common.Copied,
				IsLinkCopied = true
			});
			return;
		}
		services.Presenter.DismissLiveEvent(typeof(NotchLiveEvent.UsageNudgeHeadsUp));
		switch (card.CtaAction)
		{
		case "reset":
			billing?.ShowCreditResetCard("usage_takeover");
			return;
		case "email":
			if (billing != null)
			{
				string text2 = billing.State.Credits?.ContactEmail;
				billing.EmailForMoreUsage((text2 != null && text2.Length > 0) ? text2 : "hi@heyclicky.com", PaywallSource.UsageNudgeHeadsUp.WireName());
			}
			return;
		}
		PlanUsageNudge planUsageNudge = billing?.State.Credits?.Nudge;
		bool flag = (object)planUsageNudge != null;
		if (flag)
		{
			string kind = card.Kind;
			bool flag2 = ((kind == "heads_up" || kind == "pop_out") ? true : false);
			flag = flag2;
		}
		if (flag && planUsageNudge.OpensEmail)
		{
			string text3 = billing.State.Credits?.ContactEmail;
			billing.EmailForMoreUsage((text3 != null && text3.Length > 0) ? text3 : "hi@heyclicky.com", PaywallSource.UsageNudgeHeadsUp.WireName());
		}
		else
		{
			billing?.ShowPaywall(PaywallSource.UsageNudgeHeadsUp);
		}
	}

	public static void Dismiss(AppServices services, NotchLiveEvent.UsageNudgeHeadsUp card)
	{
		ClickyAnalytics.TrackUsageNudge("dismissed", card.Level, CardSurface(card));
		if (card.Fallback == "share")
		{
			BillingUi billing = services.Billing;
			if (billing != null)
			{
				NotchLiveEvent.UsageNudgeHeadsUp usageNudgeHeadsUp = ShareCard(billing, card.Level);
				if ((object)usageNudgeHeadsUp != null)
				{
					services.Presenter.ShowLiveEvent(usageNudgeHeadsUp);
					if (usageNudgeHeadsUp.ShareUrl == null)
					{
						FillShareLinkWhenLoadedAsync(services, billing.State);
					}
					ClickyAnalytics.TrackUsageNudge("shown", usageNudgeHeadsUp.Level, "share");
					string authenticatedUserId = billing.State.AuthenticatedUserId;
					if (authenticatedUserId != null)
					{
						Dictionary<string, object> dictionary = UsageOfferHistory.Shared.InviteAnalyticsProperties(authenticatedUserId, billing.State.SignupDate, DateTimeOffset.Now);
						dictionary["usage_level"] = usageNudgeHeadsUp.Level ?? "unknown";
						ClickyAnalytics.TrackInviteOffer("shown", "notch", dictionary);
					}
					return;
				}
			}
		}
		if (card.Kind == "share")
		{
			ClickyAnalytics.TrackInviteOffer(card.IsLinkCopied ? "closed_after_copy" : "dismissed", "notch");
		}
		services.Presenter.DismissLiveEvent(typeof(NotchLiveEvent.UsageNudgeHeadsUp));
	}

	public static string CardSurface(NotchLiveEvent.UsageNudgeHeadsUp card)
	{
		return card.Kind;
	}

	private static PaywallSource PaywallSourceFor(string surface)
	{
		switch (surface)
		{
		case "heads_up":
			return PaywallSource.UsageNudgeHeadsUp;
		case "chat_line":
		case "window_chat_line":
			return PaywallSource.UsageNudgeChatLine;
		case "window_chip_card":
			return PaywallSource.WindowUsageCardUpgradeButton;
		default:
			return PaywallSource.NotchUsageCardUpgradeButton;
		}
	}
}
