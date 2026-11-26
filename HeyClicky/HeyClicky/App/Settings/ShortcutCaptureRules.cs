using HeyClicky.Contracts;

namespace HeyClicky.App.Settings;

public static class ShortcutCaptureRules
{
	public const string ModifiersOnly = "Shortcuts use only Ctrl, Alt, Shift and Win. Hold two of them together, then let go.";

	public static string? HoldCaptureProblem(HotkeyModifiers held, bool pressedOtherKey)
	{
		if (pressedOtherKey)
		{
			return "Shortcuts use only Ctrl, Alt, Shift and Win. Hold two of them together, then let go.";
		}
		if (held == HotkeyModifiers.None || !IsSingleKey(held))
		{
			return null;
		}
		return Strings.Settings.OnlyCameThroughHold(new HotkeyBinding(held).KeyNames[0]);
	}

	public static string ConflictLine(HotkeyBinding captured, string otherTitle, HotkeyBinding other)
	{
		return Strings.Settings.IsAlreadyUsedBy(string.Join(" + ", captured.KeyNames), otherTitle, other.DisplayText, otherTitle);
	}

	private static bool IsSingleKey(HotkeyModifiers modifiers)
	{
		return (modifiers & (modifiers - 1)) == 0;
	}
}
