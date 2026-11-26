using System;
using System.Globalization;
using System.IO;
using System.Linq;
using Microsoft.UI.Xaml.Media;
using Windows.UI;

namespace HeyClicky.App.Proactive;

public static class SuggestionCardHand
{
	private static FontFamily? family;

	public static readonly Color Pen = Hex("#2D5BE3");

	public static readonly Color Ink = Hex("#1D1E22");

	public static FontFamily Font
	{
		get
		{
			if ((object)family != null)
			{
				return family;
			}
			string[] obj = new string[2]
			{
				Path.Combine(AppContext.BaseDirectory, "Assets", "Fonts", "ClickyDraw-PatrickHand.ttf"),
				null
			};
			global::_003C_003Ey__InlineArray5<string> buffer = default(global::_003C_003Ey__InlineArray5<string>);
			global::_003CPrivateImplementationDetails_003E.InlineArrayElementRef<global::_003C_003Ey__InlineArray5<string>, string>(ref buffer, 0) = AppContext.BaseDirectory;
			global::_003CPrivateImplementationDetails_003E.InlineArrayElementRef<global::_003C_003Ey__InlineArray5<string>, string>(ref buffer, 1) = "HeyClicky.Drawing";
			global::_003CPrivateImplementationDetails_003E.InlineArrayElementRef<global::_003C_003Ey__InlineArray5<string>, string>(ref buffer, 2) = "Assets";
			global::_003CPrivateImplementationDetails_003E.InlineArrayElementRef<global::_003C_003Ey__InlineArray5<string>, string>(ref buffer, 3) = "Fonts";
			global::_003CPrivateImplementationDetails_003E.InlineArrayElementRef<global::_003C_003Ey__InlineArray5<string>, string>(ref buffer, 4) = "ClickyDraw-PatrickHand.ttf";
			obj[1] = Path.Combine(global::_003CPrivateImplementationDetails_003E.InlineArrayAsReadOnlySpan<global::_003C_003Ey__InlineArray5<string>, string>(in buffer, 5));
			string text = obj.FirstOrDefault(File.Exists);
			family = ((text == null) ? new FontFamily("Segoe Print") : new FontFamily(text + "#Patrick Hand"));
			return family;
		}
	}

	public static Color Hex(string hex)
	{
		uint result;
		uint num = (uint.TryParse(hex.TrimStart('#'), NumberStyles.HexNumber, null, out result) ? result : 14149119u);
		return Color.FromArgb(byte.MaxValue, (byte)(num >> 16), (byte)(num >> 8), (byte)num);
	}

	public static Color WithAlpha(this Color c, double alpha)
	{
		return Color.FromArgb((byte)Math.Round(Math.Clamp(alpha, 0.0, 1.0) * 255.0), c.R, c.G, c.B);
	}
}
