using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using HeyClicky.Contracts;
using HeyClicky.Core.Settings;
using HeyClicky.Core.Telemetry;
using Microsoft.Windows.Globalization;
using Windows.System.UserProfile;

namespace HeyClicky.App.Services;

public static class AppLanguageStartup
{
	private static string LocalizationDirectory => Path.Combine(AppContext.BaseDirectory, "Assets", "Localization");

	public static void Apply()
	{
		ClickyAnalytics.SystemLanguageTags = SystemLanguageTags;
		ClickyAnalytics.DeviceRegion = DeviceRegion;
		try
		{
			AppLanguageCatalog.Load(Path.Combine(LocalizationDirectory, "languages.json"));
			string text = AppLanguageSettings.ReadStoredCode(AppPaths.Combine("settings.json"));
			string code = AppLanguageSettings.ResolveCode(text, SystemLanguageTags());
			Loc.Load(code, AppLanguageCatalog.Language(code)?.Rtl ?? false, Path.Combine(LocalizationDirectory, "translations"));
			Log.Info("Localization", $"app language {Loc.CurrentCode} (stored: {text ?? "none"})");
		}
		catch (Exception ex)
		{
			Log.Warn("Localization", "staying in English: " + ex.Message);
			Loc.Use("en", isRightToLeft: false, null);
		}
		ApplyCulture();
	}

	public static void SwitchTo(string code)
	{
		Loc.Load(code, AppLanguageCatalog.Language(code)?.Rtl ?? false, Path.Combine(LocalizationDirectory, "translations"));
		Log.Info("Localization", "app language switched to " + Loc.CurrentCode);
		ApplyCulture();
		Loc.NotifyLanguageChanged();
	}

	private static void ApplyCulture()
	{
		try
		{
			CultureInfo.CurrentUICulture = (CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.GetCultureInfo(Loc.CurrentCode));
		}
		catch (Exception ex)
		{
			Log.Warn("Localization", "UI culture: " + ex.Message);
		}
		try
		{
			ApplicationLanguages.PrimaryLanguageOverride = Loc.CurrentCode;
		}
		catch (Exception ex2)
		{
			Log.Warn("Localization", "language override: " + ex2.Message);
		}
	}

	public static IReadOnlyList<string> SystemLanguageTags()
	{
		try
		{
			return GlobalizationPreferences.Languages.ToList();
		}
		catch
		{
			return new global::_003C_003Ez__ReadOnlySingleElementList<string>(CultureInfo.CurrentUICulture.Name);
		}
	}

	public static string? DeviceRegion()
	{
		try
		{
			return GlobalizationPreferences.HomeGeographicRegion;
		}
		catch
		{
			return RegionInfo.CurrentRegion.TwoLetterISORegionName;
		}
	}
}
