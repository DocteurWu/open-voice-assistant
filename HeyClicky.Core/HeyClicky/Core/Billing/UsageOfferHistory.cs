using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json.Nodes;
using System.Threading;
using HeyClicky.Core.Configuration;

namespace HeyClicky.Core.Billing;

public sealed class UsageOfferHistory
{
	private static readonly Lazy<UsageOfferHistory> shared = new Lazy<UsageOfferHistory>(() => new UsageOfferHistory(Path.Combine(AppBundleConfiguration.AppDataDirectory, "usage-offers.json")));

	private readonly string? path;

	private readonly Lock gate = new Lock();

	private JsonObject? data;

	public static UsageOfferHistory Shared => shared.Value;

	private JsonObject Data
	{
		get
		{
			if (data != null)
			{
				return data;
			}
			try
			{
				if (path != null && File.Exists(path))
				{
					data = JsonNode.Parse(File.ReadAllText(path)) as JsonObject;
				}
			}
			catch (Exception ex)
			{
				Log.Warn("usage-offers", "usage-offers.json unreadable: " + ex.Message);
			}
			return data ?? (data = new JsonObject());
		}
	}

	public UsageOfferHistory(string? path)
	{
		this.path = path;
	}

	private JsonObject Account(string userId)
	{
		JsonObject jsonObject = Data[userId] as JsonObject;
		if (jsonObject == null)
		{
			jsonObject = (JsonObject)(Data[userId] = new JsonObject());
		}
		return jsonObject;
	}

	private static DateTimeOffset? DateOf(JsonObject account, string key)
	{
		if (!(account[key] is JsonValue jsonValue) || !jsonValue.TryGetValue<string>(out string value) || !DateTimeOffset.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var result))
		{
			return null;
		}
		return result;
	}

	private static int IntOf(JsonObject account, string key)
	{
		if (!(account[key] is JsonValue jsonValue) || !jsonValue.TryGetValue<int>(out var value))
		{
			return 0;
		}
		return value;
	}

	private static void SetDate(JsonObject account, string key, DateTimeOffset value)
	{
		account[key] = value.ToString("o", CultureInfo.InvariantCulture);
	}

	private void Save()
	{
		if (path == null)
		{
			return;
		}
		try
		{
			Directory.CreateDirectory(Path.GetDirectoryName(path));
			File.WriteAllText(path + ".tmp", Data.ToJsonString());
			File.Move(path + ".tmp", path, overwrite: true);
		}
		catch (Exception ex)
		{
			Log.Warn("usage-offers", "save failed: " + ex.Message);
		}
	}

	public InviteOfferRule.History InviteHistory(string userId)
	{
		using (gate.EnterScope())
		{
			JsonObject account = Account(userId);
			return new InviteOfferRule.History(IntOf(account, "paywallUnpaidCloses"), DateOf(account, "lastCheckoutStartedAt"), DateOf(account, "inviteOfferLastShownAt"), IntOf(account, "inviteOfferIgnoredInARow"));
		}
	}

	public void MarkPaywallClosedWithoutSubscribing(string userId, DateTimeOffset now)
	{
		using (gate.EnterScope())
		{
			JsonObject jsonObject = Account(userId);
			DateTimeOffset? dateTimeOffset = DateOf(jsonObject, "paywallLastUnpaidCloseAt");
			if (dateTimeOffset.HasValue)
			{
				DateTimeOffset valueOrDefault = dateTimeOffset.GetValueOrDefault();
				if (now - valueOrDefault < TimeSpan.FromSeconds(5L))
				{
					return;
				}
			}
			SetDate(jsonObject, "paywallLastUnpaidCloseAt", now);
			jsonObject["paywallUnpaidCloses"] = IntOf(jsonObject, "paywallUnpaidCloses") + 1;
			Save();
		}
	}

	public void MarkInviteOfferShown(string userId, DateTimeOffset now)
	{
		using (gate.EnterScope())
		{
			JsonObject jsonObject = Account(userId);
			SetDate(jsonObject, "inviteOfferLastShownAt", now);
			jsonObject["inviteOfferIgnoredInARow"] = IntOf(jsonObject, "inviteOfferIgnoredInARow") + 1;
			Save();
		}
	}

	public void NoteInviteLinkCopied(string userId)
	{
		using (gate.EnterScope())
		{
			Account(userId)["inviteOfferIgnoredInARow"] = 0;
			Save();
		}
	}

	public void NoteCheckoutStarted(string userId, DateTimeOffset now)
	{
		using (gate.EnterScope())
		{
			SetDate(Account(userId), "lastCheckoutStartedAt", now);
			Save();
		}
	}

	public ResetOfferRule.History ResetHistory(string userId, string? monthKey)
	{
		using (gate.EnterScope())
		{
			JsonObject jsonObject = Account(userId);
			string text = monthKey ?? "unknown";
			string value;
			string text2 = ((jsonObject["resetOfferMonth"] is JsonValue jsonValue && jsonValue.TryGetValue<string>(out value)) ? value : null);
			int num = IntOf(jsonObject, "resetOfferClosesThisMonth");
			bool value2 = default(bool);
			bool closedUnpaidInEarlierMonth = (jsonObject["resetOfferClosedEarlierMonth"] is JsonValue jsonValue2 && jsonValue2.TryGetValue<bool>(out value2) && value2) || (text2 != null && text2 != text && num > 0);
			return new ResetOfferRule.History((text2 == text) ? num : 0, closedUnpaidInEarlierMonth, DateOf(jsonObject, "lastCheckoutStartedAt"), DateOf(jsonObject, "resetOfferLastShownAt"));
		}
	}

	public void MarkUpgradeClosedUnpaidAfterRunningOut(string userId, string? monthKey, DateTimeOffset now)
	{
		using (gate.EnterScope())
		{
			JsonObject jsonObject = Account(userId);
			DateTimeOffset? dateTimeOffset = DateOf(jsonObject, "resetOfferLastCloseAt");
			if (dateTimeOffset.HasValue)
			{
				DateTimeOffset valueOrDefault = dateTimeOffset.GetValueOrDefault();
				if (now - valueOrDefault < TimeSpan.FromSeconds(5L))
				{
					return;
				}
			}
			SetDate(jsonObject, "resetOfferLastCloseAt", now);
			string text = monthKey ?? "unknown";
			if (jsonObject["resetOfferMonth"] is JsonValue jsonValue && jsonValue.TryGetValue<string>(out string value) && value != text)
			{
				if (IntOf(jsonObject, "resetOfferClosesThisMonth") > 0)
				{
					jsonObject["resetOfferClosedEarlierMonth"] = true;
				}
				jsonObject["resetOfferClosesThisMonth"] = 0;
			}
			jsonObject["resetOfferMonth"] = text;
			jsonObject["resetOfferClosesThisMonth"] = IntOf(jsonObject, "resetOfferClosesThisMonth") + 1;
			Save();
		}
	}

	public void MarkResetOfferShown(string userId, DateTimeOffset now)
	{
		using (gate.EnterScope())
		{
			SetDate(Account(userId), "resetOfferLastShownAt", now);
			Save();
		}
	}

	public int NoteAppBlockedOnFree(string userId, string appKey)
	{
		using (gate.EnterScope())
		{
			JsonObject jsonObject = Account(userId);
			JsonArray jsonArray = jsonObject["appsBlockedOnFree"] as JsonArray;
			if (jsonArray == null)
			{
				jsonArray = (JsonArray)(jsonObject["appsBlockedOnFree"] = new JsonArray());
			}
			string key = appKey.Trim().ToLowerInvariant();
			if (!jsonArray.Any((JsonNode node) => node is JsonValue jsonValue && jsonValue.TryGetValue<string>(out string value) && value == key) && key.Length > 0)
			{
				jsonArray.Add(key);
				while (jsonArray.Count > 100)
				{
					jsonArray.RemoveAt(0);
				}
				Save();
			}
			return Math.Max(1, jsonArray.Count);
		}
	}

	public int AppsBlockedOnFree(string userId)
	{
		using (gate.EnterScope())
		{
			return (Account(userId)["appsBlockedOnFree"] is JsonArray jsonArray) ? jsonArray.Count : 0;
		}
	}

	public bool FriendJoinedSeen(string userId, string grantedAt)
	{
		using (gate.EnterScope())
		{
			string value;
			return Account(userId)["friendJoinedSeen"] is JsonValue jsonValue && jsonValue.TryGetValue<string>(out value) && value == grantedAt;
		}
	}

	public void MarkFriendJoinedSeen(string userId, string grantedAt)
	{
		using (gate.EnterScope())
		{
			Account(userId)["friendJoinedSeen"] = grantedAt;
			Save();
		}
	}

	public Dictionary<string, object> InviteAnalyticsProperties(string userId, DateTimeOffset? signupDate, DateTimeOffset now)
	{
		InviteOfferRule.History history = InviteHistory(userId);
		Dictionary<string, object> dictionary = new Dictionary<string, object>
		{
			["unpaid_closes"] = history.UnpaidCloses,
			["ignored_offers_in_a_row"] = history.IgnoredOffersInARow
		};
		if (signupDate.HasValue)
		{
			DateTimeOffset valueOrDefault = signupDate.GetValueOrDefault();
			dictionary["account_age_hours"] = (int)(now - valueOrDefault).TotalHours;
		}
		DateTimeOffset? lastCheckoutStartedAt = history.LastCheckoutStartedAt;
		if (lastCheckoutStartedAt.HasValue)
		{
			DateTimeOffset valueOrDefault2 = lastCheckoutStartedAt.GetValueOrDefault();
			dictionary["hours_since_checkout_started"] = (int)(now - valueOrDefault2).TotalHours;
		}
		return dictionary;
	}
}
