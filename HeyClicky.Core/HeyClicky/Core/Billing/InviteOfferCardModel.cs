using System;
using System.Text.Json.Nodes;
using HeyClicky.Contracts;

namespace HeyClicky.Core.Billing;

public sealed record InviteOfferCardModel(string ShareUrl, string DisplayLink, string FriendDiscountText, string FriendDiscountDetail, int? RewardLimit, int EarnedCount)
{
	public static InviteOfferCardModel? From(JsonObject? snapshot)
	{
		if (snapshot == null || !Bool(snapshot["enabled"]) || Bool(snapshot["is_code_disabled"]))
		{
			return null;
		}
		string text = Str(snapshot["share_url"]);
		if (text == null || !(snapshot["terms"] is JsonObject jsonObject))
		{
			return null;
		}
		JsonObject jsonObject2 = snapshot["invite_rewards"] as JsonObject;
		int value;
		double value2;
		int? rewardLimit = ((jsonObject2?["limit"] is JsonValue jsonValue && jsonValue.TryGetValue<int>(out value)) ? new int?(value) : ((jsonObject2?["limit"] is JsonValue jsonValue2 && jsonValue2.TryGetValue<double>(out value2)) ? new int?((int)value2) : ((int?)null)));
		int value3;
		double value4;
		int earnedCount = ((jsonObject2?["earned_count"] is JsonValue jsonValue3) ? (jsonValue3.TryGetValue<int>(out value3) ? value3 : (jsonValue3.TryGetValue<double>(out value4) ? ((int)value4) : 0)) : 0);
		double value6;
		int value7;
		double value5 = ((!(jsonObject["customer_discount_percent"] is JsonValue jsonValue4)) ? 0.0 : (jsonValue4.TryGetValue<double>(out value6) ? value6 : ((double)(jsonValue4.TryGetValue<int>(out value7) ? value7 : 0))));
		int value8;
		double value9;
		int val = ((!(jsonObject["customer_discount_months"] is JsonValue jsonValue5)) ? 1 : (jsonValue5.TryGetValue<int>(out value8) ? value8 : ((!jsonValue5.TryGetValue<double>(out value9)) ? 1 : ((int)value9))));
		bool appliesToYearly = Bool(jsonObject["customer_discount_applies_to_yearly_plans"]);
		return new InviteOfferCardModel(text, Str(snapshot["share_display_text"]) ?? DisplayLinkOf(text), Strings.Common.CustomerDiscountPercentOff(ReferralFormatting.Percent(value5)), InviteRewards.FriendDiscountDetail(Math.Max(1, val), appliesToYearly), rewardLimit, earnedCount);
	}

	public static string DisplayLinkOf(string url)
	{
		return url.Replace("https://", "").Replace("http://", "");
	}

	private static bool Bool(JsonNode? n)
	{
		bool value = default(bool);
		return n is JsonValue jsonValue && jsonValue.TryGetValue<bool>(out value) && value;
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
