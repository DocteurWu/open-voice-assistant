using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using HeyClicky.Contracts;
using HeyClicky.Core.Auth;
using HeyClicky.Core.Voice;

namespace HeyClicky.Core.Settings;

public static class AppLanguageSettings
{
	public const string EarlierDefaultVoiceId = "cedar";

	public static string ResolveCode(string? storedCode, IEnumerable<string> systemTags)
	{
		if (storedCode != null && (object)AppLanguageCatalog.Language(storedCode) != null)
		{
			return storedCode;
		}
		foreach (string systemTag in systemTags)
		{
			string text = AppLanguageCatalog.CodeForSystemTag(systemTag);
			if (text != null)
			{
				return text;
			}
		}
		return "en";
	}

	public static string? ReadStoredCode(string settingsFilePath)
	{
		try
		{
			if (!File.Exists(settingsFilePath))
			{
				return null;
			}
			using JsonDocument jsonDocument = JsonDocument.Parse(AtomicFile.ReadJson(settingsFilePath));
			JsonElement value;
			return (jsonDocument.RootElement.ValueKind == JsonValueKind.Object && jsonDocument.RootElement.TryGetProperty("app_language_code", out value) && value.ValueKind == JsonValueKind.String) ? value.GetString() : null;
		}
		catch (Exception ex)
		{
			Log.Warn("Localization", "stored language unreadable: " + ex.Message);
			return null;
		}
	}

	public static void ApplyOnboardingPick(AppSettings settings, string code)
	{
		settings.AppLanguageCode = code;
		settings.VoiceLanguageFollowsApp = true;
		settings.VoiceLanguageCode = AppLanguageCatalog.Language(code)?.Voice;
		settings.VoiceIdentifier = AppLanguageCatalog.DefaultVoiceId(code);
	}

	public static void ApplyOnboardingVoicePick(AppSettings settings, string? code, bool keepsPickedVoice, string? systemLanguageTag = null)
	{
		settings.VoiceLanguageFollowsApp = false;
		if (keepsPickedVoice)
		{
			SetVoiceLanguages(settings, code);
			return;
		}
		settings.VoiceLanguageCode = code;
		settings.VoiceIdentifier = OnboardingDefaultVoiceId(code, systemLanguageTag);
	}

	public static string OnboardingDefaultVoiceId(string? code, string? systemLanguageTag = null)
	{
		if (!(code ?? systemLanguageTag ?? "en").StartsWith("en", StringComparison.OrdinalIgnoreCase))
		{
			return "gemini:Leda";
		}
		return "marin";
	}

	public static void ApplySettingsChange(AppSettings settings, string code)
	{
		settings.AppLanguageCode = code;
		if (settings.VoiceLanguageFollowsApp)
		{
			SetVoiceLanguages(settings, AppLanguageCatalog.Language(code)?.Voice);
		}
	}

	public static VoiceLanguageMode ModeOf(AppSettings settings)
	{
		if (!settings.VoiceLanguageFollowsApp)
		{
			if (!string.IsNullOrEmpty(settings.VoiceLanguageCode))
			{
				return VoiceLanguageMode.Chosen;
			}
			return VoiceLanguageMode.Automatic;
		}
		return VoiceLanguageMode.SameAsApp;
	}

	public static void SetVoiceLanguageMode(AppSettings settings, VoiceLanguageMode mode, string appLanguageCode)
	{
		settings.VoiceLanguageFollowsApp = mode == VoiceLanguageMode.SameAsApp;
		switch (mode)
		{
		case VoiceLanguageMode.SameAsApp:
			SetVoiceLanguages(settings, AppLanguageCatalog.Language(appLanguageCode)?.Voice);
			break;
		case VoiceLanguageMode.Automatic:
			SetVoiceLanguages(settings, null);
			break;
		}
	}

	public static void SetVoiceLanguages(AppSettings settings, string? stored)
	{
		settings.VoiceLanguageCode = stored;
		string text = DefaultVoiceAfterLanguageChange(settings.VoiceIdentifier, settings.VoicePickedByUser, VoiceCatalog.PickedLanguages(stored));
		if (text != null)
		{
			settings.VoiceIdentifier = text;
		}
	}

	public static string? DefaultVoiceAfterLanguageChange(string currentVoiceId, bool voicePickedByUser, IEnumerable<string> voiceLanguageCodes)
	{
		if (voicePickedByUser)
		{
			return null;
		}
		if (voiceLanguageCodes.Any((string code) => !code.StartsWith("en", StringComparison.OrdinalIgnoreCase)))
		{
			if ((!(currentVoiceId == "marin") && !(currentVoiceId == "cedar")) || 1 == 0)
			{
				return null;
			}
			return "gemini:Leda";
		}
		if ((!(currentVoiceId == "gemini:Leda") && !(currentVoiceId == "gemini:Puck")) || 1 == 0)
		{
			return null;
		}
		return "marin";
	}

	internal static void SettleVoiceLanguage(AppSettings settings, ReadOnlyMemory<byte> settingsJson)
	{
		using JsonDocument jsonDocument = JsonDocument.Parse(settingsJson);
		if (!jsonDocument.RootElement.TryGetProperty("voice_language_follows_app", out var _))
		{
			settings.VoiceLanguageFollowsApp = !settings.Onboarding.HasCompletedOnboarding && string.IsNullOrEmpty(settings.VoiceLanguageCode);
		}
		if (settings.VoiceLanguageFollowsApp)
		{
			settings.VoiceLanguageCode = AppLanguageCatalog.Language(Loc.CurrentCode)?.Voice;
			if (settings.Onboarding.HasCompletedOnboarding)
			{
				settings.VoiceLanguageFollowsApp = false;
			}
		}
	}

	internal static void KeepEarlierDefaultVoice(AppSettings settings, ReadOnlyMemory<byte> settingsJson)
	{
		if (!settings.Onboarding.HasCompletedOnboarding)
		{
			return;
		}
		using JsonDocument jsonDocument = JsonDocument.Parse(settingsJson);
		if (!jsonDocument.RootElement.TryGetProperty("voice_identifier", out var _))
		{
			settings.VoiceIdentifier = "cedar";
		}
	}
}
