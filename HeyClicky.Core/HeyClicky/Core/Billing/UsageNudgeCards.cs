using System;
using System.Globalization;
using System.Linq;
using HeyClicky.Contracts;
using HeyClicky.Core.Worker;

namespace HeyClicky.Core.Billing;

public static class UsageNudgeCards
{
	public const string NoWindowKey = "no-window";

	public static (string Title, string Body, string SecondaryLabel) Share(PlanUsageNudgeShare share, string? level)
	{
		string text = ((level == "almost_out") ? (share.TitleAfterAlmostOut ?? "") : ((!(level == "out")) ? (share.TitleAfterLow ?? "") : (share.TitleAfterOut ?? "")));
		string item = text;
		text = ((level == "almost_out") ? (share.Body ?? "") : ((!(level == "out")) ? Join(share.BodyAfterLow ?? share.Body, share.FriendLine) : Join(share.Body, share.FriendLine)));
		string item2 = text;
		return (Title: item, Body: item2, SecondaryLabel: (level == "almost_out") ? Strings.Common.NotNow : Strings.Billing.MaybeLater);
	}

	public static (string Title, string Body)? FriendJoined(PlanReferralReward reward)
	{
		string friendName = reward.FriendName;
		string friend = ((friendName != null && friendName.Length > 0) ? friendName : Strings.Common.AFriend);
		string kind = reward.Kind;
		if (!(kind == "pro_month"))
		{
			if (kind == "free_reset")
			{
				return (Strings.Billing.JoinedYouveGotA(friend), Strings.Billing.UseItFromSettings);
			}
			return null;
		}
		string text = CreditsUsageText.ParseDate(reward.ProUntil)?.ToLocalTime().ToString("MMM d", CultureInfo.InvariantCulture);
		return (Strings.Billing.FriendJoinedYouveGot(friend), (text != null) ? Strings.Billing.ProUntilThanksFor(text) : Strings.Billing.ThanksForSharingHeyclicky);
	}

	public static bool IsFreshReward(PlanReferralReward reward, DateTimeOffset now)
	{
		DateTimeOffset? dateTimeOffset = CreditsUsageText.ParseDate(reward.GrantedAt);
		if (dateTimeOffset.HasValue)
		{
			DateTimeOffset valueOrDefault = dateTimeOffset.GetValueOrDefault();
			return now - valueOrDefault < TimeSpan.FromDays(2);
		}
		return false;
	}

	public static string ResetButtonTitle(int freeResets, string? priceDisplay)
	{
		if (freeResets <= 1)
		{
			if (freeResets != 1)
			{
				return CreditsUsageText.ResetButtonTitle(priceDisplay);
			}
			return Strings.Billing.ResetForFree;
		}
		return Strings.Settings.ResetForFreeLeft(freeResets);
	}

	public static bool IsNoLongerTrue(string cardKind, string? cardLevel, string? cardWindowKey, PlanUsageNudge? nudge)
	{
		string text = cardWindowKey ?? "no-window";
		string text2 = (((object)nudge == null) ? null : (nudge.WindowKey ?? "no-window"));
		if (!(cardKind == "friend_joined"))
		{
			if (cardKind == "share")
			{
				return (object)nudge != null && text2 != text;
			}
			return text2 != text || nudge?.Level != cardLevel;
		}
		return false;
	}

	private static string Join(string? first, string? second)
	{
		return string.Join(" ", new string[2] { first, second }.Where((string s) => !string.IsNullOrWhiteSpace(s)));
	}
}
