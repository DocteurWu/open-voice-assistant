using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace HeyClicky.App.Notch;

public static class NotchPreferences
{
	private static readonly string FilePath = AppPaths.Combine("notch.json");

	private static JsonObject? data;

	public const bool IsProactiveAgentSuggestionsPausedForRelease = false;

	private static JsonObject Data
	{
		get
		{
			if (data != null)
			{
				return data;
			}
			try
			{
				data = (File.Exists(FilePath) ? (JsonNode.Parse(File.ReadAllText(FilePath)) as JsonObject) : null);
			}
			catch (Exception ex)
			{
				Log.Warn("notch", "notch.json unreadable: " + ex.Message);
			}
			if (data == null)
			{
				data = new JsonObject();
			}
			if (data["hasClickedHomeReferralButton"] == null)
			{
				data["hasClickedHomeReferralButton"] = ReadLegacyHomeFlag();
			}
			return data;
		}
	}

	public static bool HasClickedHomeReferralButton
	{
		get
		{
			return Data["hasClickedHomeReferralButton"]?.GetValue<bool>() ?? false;
		}
		set
		{
			Data["hasClickedHomeReferralButton"] = value;
			Save();
		}
	}

	public static string DeveloperSearchQuery
	{
		get
		{
			return Data["developerSearchQuery"]?.GetValue<string>() ?? "";
		}
		set
		{
			if (!(value == DeveloperSearchQuery))
			{
				Data["developerSearchQuery"] = value;
				Save();
			}
		}
	}

	private static bool ReadLegacyHomeFlag()
	{
		try
		{
			string path = AppPaths.Combine("home.json");
			int result;
			if (File.Exists(path))
			{
				JsonNode? jsonNode = JsonNode.Parse(File.ReadAllText(path));
				result = ((jsonNode != null && jsonNode["HasClickedReferralButton"]?.GetValue<bool>() == true) ? 1 : 0);
			}
			else
			{
				result = 0;
			}
			return (byte)result != 0;
		}
		catch
		{
			return false;
		}
	}

	public static bool HasSeenPlanChangingNotice(string userId)
	{
		if (Data["planChangingNoticeSeenAccounts"] is JsonArray source)
		{
			return source.Any((JsonNode n) => n?.GetValue<string>() == userId);
		}
		return false;
	}

	public static void MarkPlanChangingNoticeSeen(string userId)
	{
		if (!HasSeenPlanChangingNotice(userId))
		{
			JsonArray jsonArray = Data["planChangingNoticeSeenAccounts"] as JsonArray;
			if (jsonArray == null)
			{
				jsonArray = (JsonArray)(Data["planChangingNoticeSeenAccounts"] = new JsonArray());
			}
			jsonArray.Add(userId);
			Save();
		}
	}

	public static bool HasShownVoiceOffer(string userId)
	{
		if (Data["voiceOfferShownAccounts"] is JsonArray source)
		{
			return source.Any((JsonNode n) => n?.GetValue<string>() == userId);
		}
		return false;
	}

	public static void MarkVoiceOfferShown(string userId)
	{
		if (!HasShownVoiceOffer(userId))
		{
			JsonArray jsonArray = Data["voiceOfferShownAccounts"] as JsonArray;
			if (jsonArray == null)
			{
				jsonArray = (JsonArray)(Data["voiceOfferShownAccounts"] = new JsonArray());
			}
			jsonArray.Add(userId);
			Save();
		}
	}

	public static bool HasSeenUsageNudge(string surface, string userId, string windowKey)
	{
		if (Data[UsageNudgeKey(surface)] is JsonObject jsonObject)
		{
			return jsonObject[userId]?.GetValue<string>() == windowKey;
		}
		return false;
	}

	public static void MarkUsageNudgeSeen(string surface, string userId, string windowKey)
	{
		JsonObject jsonObject = Data[UsageNudgeKey(surface)] as JsonObject;
		if (jsonObject == null)
		{
			jsonObject = (JsonObject)(Data[UsageNudgeKey(surface)] = new JsonObject());
		}
		jsonObject[userId] = windowKey;
		Save();
	}

	public static void UnmarkUsageNudgeSeen(string surface, string userId, string windowKey)
	{
		if (HasSeenUsageNudge(surface, userId, windowKey) && Data[UsageNudgeKey(surface)] is JsonObject jsonObject)
		{
			jsonObject.Remove(userId);
			Save();
		}
	}

	private static string UsageNudgeKey(string surface)
	{
		if (!(surface == "chat_line"))
		{
			if (surface == "heads_up")
			{
				return "usageNudgeHeadsUpSeen";
			}
			return "usageNudgeSeen." + surface;
		}
		return "usageNudgeChatLineSeen";
	}

	private static void Save()
	{
		try
		{
			Directory.CreateDirectory(Path.GetDirectoryName(FilePath));
			File.WriteAllText(FilePath + ".tmp", Data.ToJsonString(new JsonSerializerOptions
			{
				WriteIndented = true
			}));
			File.Move(FilePath + ".tmp", FilePath, overwrite: true);
		}
		catch (Exception ex)
		{
			Log.Warn("notch", "notch.json write failed: " + ex.Message);
		}
	}
}
