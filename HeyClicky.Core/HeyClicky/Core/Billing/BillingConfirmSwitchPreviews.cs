using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.Json.Nodes;

namespace HeyClicky.Core.Billing;

public static class BillingConfirmSwitchPreviews
{
	public static IReadOnlyList<BillingConfirmSwitchPreview> All { get; } = Enum.GetValues<BillingConfirmSwitchPreview>();

	public static string Title(BillingConfirmSwitchPreview preview)
	{
		return preview switch
		{
			BillingConfirmSwitchPreview.ProMonthlyToMaxMonthly => "Pro monthly → Max monthly", 
			BillingConfirmSwitchPreview.ProMonthlyToProYearly => "Pro monthly → Pro yearly", 
			BillingConfirmSwitchPreview.ProMonthlyToMaxYearly => "Pro monthly → Max yearly", 
			BillingConfirmSwitchPreview.MiniToProYearly => "Mini → Pro yearly", 
			BillingConfirmSwitchPreview.MiniToMaxYearly => "Mini → Max yearly", 
			BillingConfirmSwitchPreview.ProYearlyToMaxYearly => "Pro yearly → Max yearly", 
			_ => "Max monthly → Pro monthly (a credit)", 
		};
	}

	public static string FromTier(BillingConfirmSwitchPreview preview)
	{
		switch (preview)
		{
		case BillingConfirmSwitchPreview.MiniToProYearly:
		case BillingConfirmSwitchPreview.MiniToMaxYearly:
			return "mini";
		case BillingConfirmSwitchPreview.MaxMonthlyToProMonthly:
			return "max";
		default:
			return "pro";
		}
	}

	public static bool FromYearly(BillingConfirmSwitchPreview preview)
	{
		return preview == BillingConfirmSwitchPreview.ProYearlyToMaxYearly;
	}

	private static (string Plan, string Interval, long DueCents, string? Credit, string Price, bool NewYear) Change(BillingConfirmSwitchPreview preview)
	{
		(string, string, int, string, string, bool) tuple = preview switch
		{
			BillingConfirmSwitchPreview.ProMonthlyToMaxMonthly => ("max", "month", 7951, null, "$100/mo", false), 
			BillingConfirmSwitchPreview.ProMonthlyToProYearly => ("pro", "year", 18267, null, "$192/yr", true), 
			BillingConfirmSwitchPreview.ProMonthlyToMaxYearly => ("max", "year", 95067, null, "$960/yr", true), 
			BillingConfirmSwitchPreview.MiniToProYearly => ("pro", "year", 18827, null, "$192/yr", true), 
			BillingConfirmSwitchPreview.MiniToMaxYearly => ("max", "year", 95627, null, "$960/yr", true), 
			BillingConfirmSwitchPreview.ProYearlyToMaxYearly => ("max", "year", 42082, null, "$960/yr", false), 
			_ => ("pro", "month", 0, "$37.33", "$20/mo", false), 
		};
		return (Plan: tuple.Item1, Interval: tuple.Item2, DueCents: tuple.Item3, Credit: tuple.Item4, Price: tuple.Item5, NewYear: tuple.Item6);
	}

	private static string Iso(DateTimeOffset date)
	{
		return date.ToUniversalTime().ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture);
	}

	public static (BillingOverview Overview, string RenewsAt) Overview(string tier, bool yearly, DateTimeOffset now)
	{
		string text = Iso(now.AddDays(yearly ? 200 : 14));
		(string, string) tuple = ((tier == "mini") ? ("Mini", "$8/mo") : ((tier == "max") ? (yearly ? ("Max", "$960/yr") : ("Max", "$100/mo")) : ((!yearly) ? ("Pro", "$20/mo") : ("Pro", "$192/yr"))));
		(string, string) tuple2 = tuple;
		string item = tuple2.Item1;
		string item2 = tuple2.Item2;
		bool flag = ((tier == "mini" || tier == "max") ? true : false);
		string tierName = (flag ? tier : "pro");
		string text2 = (yearly ? "year" : "month");
		JsonObject obj = new JsonObject
		{
			["email"] = "preview@heyclicky.com",
			["plan"] = new JsonObject
			{
				["tier"] = tierName,
				["name"] = item,
				["interval"] = text2,
				["status"] = "active",
				["price_display"] = item2,
				["cancelling"] = false,
				["renews_at"] = text,
				["needs_payment"] = false
			}
		};
		global::_003C_003Ey__InlineArray4<JsonNode> buffer = default(global::_003C_003Ey__InlineArray4<JsonNode>);
		global::_003CPrivateImplementationDetails_003E.InlineArrayElementRef<global::_003C_003Ey__InlineArray4<JsonNode>, JsonNode>(ref buffer, 0) = Option("pro", "month", "Pro", "$20/mo");
		global::_003CPrivateImplementationDetails_003E.InlineArrayElementRef<global::_003C_003Ey__InlineArray4<JsonNode>, JsonNode>(ref buffer, 1) = Option("pro", "year", "Pro", "$192/yr");
		global::_003CPrivateImplementationDetails_003E.InlineArrayElementRef<global::_003C_003Ey__InlineArray4<JsonNode>, JsonNode>(ref buffer, 2) = Option("max", "month", "Max", "$100/mo");
		global::_003CPrivateImplementationDetails_003E.InlineArrayElementRef<global::_003C_003Ey__InlineArray4<JsonNode>, JsonNode>(ref buffer, 3) = Option("max", "year", "Max", "$960/yr");
		obj["change_options"] = new JsonArray(global::_003CPrivateImplementationDetails_003E.InlineArrayAsReadOnlySpan<global::_003C_003Ey__InlineArray4<JsonNode>, JsonNode>(in buffer, 4));
		obj["invoices"] = new JsonArray();
		return (Overview: BillingOverview.From(obj), RenewsAt: text);
		JsonObject Option(string plan, string optionInterval, string optionName, string optionPrice)
		{
			return new JsonObject
			{
				["plan"] = plan,
				["interval"] = optionInterval,
				["name"] = optionName,
				["price_display"] = optionPrice,
				["current"] = tierName == plan && yearly == (optionInterval == "year")
			};
		}
	}

	public static BillingChangePreview Preview(BillingConfirmSwitchPreview preview, string renewsAt, DateTimeOffset now)
	{
		(string, string, long, string, string, bool) tuple = Change(preview);
		string nextBillAt = (tuple.Item6 ? Iso(now.AddYears(1)) : renewsAt);
		string text = FromTier(preview);
		bool flag = BillingChangeWords.TierRank(tuple.Item1) > BillingChangeWords.TierRank(text) || (tuple.Item1 == text && tuple.Item2 == "year");
		string dueTodayDisplay = ((double)tuple.Item3 / 100.0).ToString("$0.00", CultureInfo.InvariantCulture);
		return new BillingChangePreview(tuple.Item1, tuple.Item2, (tuple.Item1 == "max") ? "Max" : "Pro", flag ? "upgrade" : "downgrade", dueTodayDisplay, tuple.Item3, tuple.Item4, tuple.Item5, nextBillAt, 0L);
	}
}
