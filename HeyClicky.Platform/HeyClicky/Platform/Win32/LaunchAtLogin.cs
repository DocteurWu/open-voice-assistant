using System;
using Microsoft.Win32;

namespace HeyClicky.Platform.Win32;

public static class LaunchAtLogin
{
	private const string RunKey = "Software\\Microsoft\\Windows\\CurrentVersion\\Run";

	public const string StartupArgument = "--launched-at-login";

	public static bool IsEnabled(string valueName = "HeyClicky")
	{
		using RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Run");
		return registryKey?.GetValue(valueName) is string;
	}

	public static void SetEnabled(bool enabled, string valueName = "HeyClicky", string? executablePath = null)
	{
		using RegistryKey registryKey = Registry.CurrentUser.CreateSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Run");
		if (enabled)
		{
			if (executablePath == null)
			{
				executablePath = Environment.ProcessPath ?? throw new InvalidOperationException("no process path");
			}
			registryKey.SetValue(valueName, "\"" + executablePath + "\" --launched-at-login");
		}
		else
		{
			registryKey.DeleteValue(valueName, throwOnMissingValue: false);
		}
	}

	// HeyClicky: earlier builds took over the original app's "HeyClicky" entry. Give that name back,
	// keeping the choice to start at login. An entry that points at another program is left alone.
	public static void ReleaseOriginalEntry()
	{
		using RegistryKey registryKey = Registry.CurrentUser.CreateSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Run");
		if (registryKey.GetValue("HeyClicky") is string text && text.Contains("HeyClicky.exe", StringComparison.OrdinalIgnoreCase))
		{
			registryKey.DeleteValue("HeyClicky", throwOnMissingValue: false);
			SetEnabled(enabled: true);
		}
	}

	public static string? GetCommand(string valueName = "HeyClicky")
	{
		using RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Run");
		return registryKey?.GetValue(valueName) as string;
	}
}
