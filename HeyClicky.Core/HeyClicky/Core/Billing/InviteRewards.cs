using System;
using System.Globalization;
using System.Text.Json.Nodes;
using HeyClicky.Contracts;

namespace HeyClicky.Core.Billing;

public static class InviteRewards
{
	public static string EarningsStoppedLine => Strings.Referral.WeveStoppedCashRewards;

	public static InviteRewardKind? FromWire(string? status, string? kind, string? blockedReason)
	{
		switch (status)
		{
		case "granted":
			if (!(kind == "pro_month"))
			{
				if (!(kind == "free_reset"))
				{
					break;
				}
				return InviteRewardKind.FreeReset;
			}
			return InviteRewardKind.ProMonth;
		case "blocked":
			if (!(blockedReason == "same_device"))
			{
				if (!(blockedReason == "limit"))
				{
					break;
				}
				return InviteRewardKind.PastLimit;
			}
			return InviteRewardKind.SameComputer;
		case "pending":
			return InviteRewardKind.Waiting;
		}
		return null;
	}

	public static InviteRewardKind? FromFriend(JsonObject friend)
	{
		return FromWire(Str(friend["reward_status"]), Str(friend["reward_kind"]), Str(friend["reward_blocked_reason"]));
	}

	public static (string Label, bool IsEarned) Pill(InviteRewardKind reward)
	{
		return reward switch
		{
			InviteRewardKind.ProMonth => (Label: Strings.Referral.EarnedYouAMonth, IsEarned: true), 
			InviteRewardKind.FreeReset => (Label: Strings.Referral.EarnedYouAFree, IsEarned: true), 
			InviteRewardKind.Waiting => (Label: Strings.Referral.WaitingForFirstMessage, IsEarned: false), 
			InviteRewardKind.SameComputer => (Label: Strings.Referral.SameComputerNoReward, IsEarned: false), 
			_ => (Label: Strings.Referral.PastTheRewardLimit, IsEarned: false), 
		};
	}

	public static string Line(InviteRewardKind reward)
	{
		return reward switch
		{
			InviteRewardKind.ProMonth => Strings.Referral.EarnedYouAMonth, 
			InviteRewardKind.FreeReset => Strings.Referral.EarnedYouAFree, 
			InviteRewardKind.Waiting => Strings.Referral.WaitingForTheirFirst, 
			InviteRewardKind.SameComputer => Strings.Referral.SameComputerAsYours, 
			_ => Strings.Referral.YoudReachedTheReward, 
		};
	}

	public static bool EarnsCommission(JsonObject? terms)
	{
		bool value = default(bool);
		return !(terms?["commissions_enabled"] is JsonValue jsonValue) || !jsonValue.TryGetValue<bool>(out value) || value;
	}

	public static int LegacyFriendsStillEarning(JsonObject? referral)
	{
		if (!(referral?["legacy_commissions"] is JsonObject jsonObject) || !(jsonObject["friends_still_earning"] is JsonValue jsonValue) || !jsonValue.TryGetValue<int>(out var value) || value <= 0)
		{
			return 0;
		}
		return value;
	}

	public static string LegacyCommissionsLine(int friendsStillEarning, int commissionMonths)
	{
		return Strings.Referral.YoullKeepEarningOn(friendsStillEarning, commissionMonths);
	}

	public static InviterReward ForPlan(bool isPaying, bool isReferralProMonth, string tier, bool isTeamSeat, bool onNewPlan)
	{
		if (!(!isPaying || isReferralProMonth))
		{
			if (!(tier == "pro" && !isTeamSeat && onNewPlan))
			{
				return InviterReward.None;
			}
			return InviterReward.FreeReset;
		}
		return InviterReward.ProMonth;
	}

	public static string PitchTitle(bool earnsCommission, InviterReward reward, double friendDiscountPercent = 25.0)
	{
		if (earnsCommission)
		{
			return Strings.Common.InviteYourFriendsAnd;
		}
		return reward switch
		{
			InviterReward.FreeReset => Strings.Referral.InviteFriendsGetFree, 
			InviterReward.None => Strings.Referral.GiveYourFriendsOff(ReferralFormatting.Percent(friendDiscountPercent)), 
			_ => Strings.Referral.InviteFriendsGetPro, 
		};
	}

	public static string? RewardPhrase(InviterReward reward)
	{
		return reward switch
		{
			InviterReward.ProMonth => Strings.Referral.AMonthOfPro, 
			InviterReward.FreeReset => Strings.Referral.AFreeUsageReset, 
			_ => null, 
		};
	}

	public static string PitchLineWithoutCommission(InviterReward reward, double friendDiscountPercent, int discountMonths = 1, bool discountAppliesToYearly = false)
	{
		string text = RewardPhrase(reward);
		if (text == null)
		{
			return Strings.Billing.ShareYourLinkYour(ReferralFormatting.Percent(friendDiscountPercent), FirstMonths(discountMonths), DiscountedPlans(discountAppliesToYearly));
		}
		return Strings.Billing.InviteAFriendWhen(text, ReferralFormatting.Percent(friendDiscountPercent));
	}

	public static string PageLineWithoutCommission(InviterReward reward, double friendDiscountPercent, int discountMonths = 1, bool discountAppliesToYearly = false)
	{
		string discountTextForFriend = Strings.Common.CustomerDiscountPercentOff(ReferralFormatting.Percent(friendDiscountPercent));
		string text = RewardPhrase(reward);
		if (text == null)
		{
			return Strings.Referral.ShareYourLinkYour(discountTextForFriend) + Strings.Referral.Of(FirstMonths(discountMonths)) + DiscountedPlans(discountAppliesToYearly) + ".";
		}
		return Strings.Referral.WhenAFriendStartsUsing(text) + Strings.Referral.TheyGet(discountTextForFriend);
	}

	public static string CommissionExample(int? firstPlanMonthlyPriceUsdCents, double commissionPercent, int commissionMonths)
	{
		string monthsText = Strings.Referral.ForUpTo(Strings.Common.MonthsPlural(commissionMonths));
		if (firstPlanMonthlyPriceUsdCents.HasValue)
		{
			int valueOrDefault = firstPlanMonthlyPriceUsdCents.GetValueOrDefault();
			if (valueOrDefault > 0)
			{
				int perReferralUsdCents = ReferralEarningsEstimator.Estimate(1, 1, valueOrDefault, commissionPercent, commissionMonths).PerReferralUsdCents;
				return Strings.Referral.AMonthPlanEarns(ReferralFormatting.CompactDollars(valueOrDefault), ReferralFormatting.CompactDollars(perReferralUsdCents), monthsText);
			}
		}
		return Strings.Referral.OfTheirSubscription(monthsText);
	}

	public static string PayoutEmailUrl(string email, string referralCode)
	{
		return "https://mail.google.com/mail/?view=cm&fs=1&to=" + Uri.EscapeDataString(email) + "&su=" + Uri.EscapeDataString("Referral payout (" + referralCode + ")") + "&body=" + Uri.EscapeDataString("Hi! I'd like a payout for my referral code " + referralCode + ". The best way to pay me is: ");
	}

	public static string FirstMonths(int count)
	{
		return Strings.Common.FirstMonths(count);
	}

	public static string DiscountedPlans(bool appliesToYearly)
	{
		if (!appliesToYearly)
		{
			return Strings.Referral.ProOrMaxOn;
		}
		return Strings.Referral.ProOrMax;
	}

	public static string FriendDiscountDetail(int discountMonths, bool appliesToYearly)
	{
		return Strings.Common.TheirOf(FirstMonths(discountMonths), DiscountedPlans(appliesToYearly));
	}

	public static string? YouGetDetail(int? limit, int earnedCount)
	{
		if (limit.HasValue)
		{
			int valueOrDefault = limit.GetValueOrDefault();
			int num = Math.Min(earnedCount, valueOrDefault);
			if (num <= 0)
			{
				return Strings.Referral.OnceTheyStartUsing(valueOrDefault);
			}
			return Strings.Referral.OnceTheyStartUsingHeyclickyOf(num, valueOrDefault);
		}
		return null;
	}

	public static string InviteWindowFootnote(int? limit, int earnedCount)
	{
		if (limit.HasValue)
		{
			int valueOrDefault = limit.GetValueOrDefault();
			int num = Math.Min(earnedCount, valueOrDefault);
			string progress = ((num > 0) ? Strings.Billing.YouveEarnedOf(num, valueOrDefault) : "");
			return Strings.Billing.UpToFriendsIt(valueOrDefault, progress);
		}
		return Strings.Billing.ItCountsOnceYour;
	}

	public static bool ShowsEarningsSoFar(bool earnsCommission, int earnedUsdCents, int paidOutUsdCents)
	{
		if (!earnsCommission)
		{
			if (earnedUsdCents <= 0)
			{
				return paidOutUsdCents > 0;
			}
			return true;
		}
		return false;
	}

	public static int LeftToCashOut(int availableUsdCents, int onHoldUsdCents)
	{
		return Math.Max(0, availableUsdCents + onHoldUsdCents);
	}

	public static string? JoinedLine(string? joinedAtIso)
	{
		if (!DateTimeOffset.TryParse(joinedAtIso, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var result))
		{
			return null;
		}
		return Strings.Billing.Joined + result.ToLocalTime().ToString("MMM d, yyyy", CultureInfo.InvariantCulture);
	}

	private static string? Str(JsonNode? n)
	{
		if (!(n is JsonValue jsonValue) || !jsonValue.TryGetValue<string>(out string value) || value.Length <= 0)
		{
			return null;
		}
		return value;
	}
}
