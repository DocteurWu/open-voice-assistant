using HeyClicky.Core.Billing;
using HeyClicky.Core.Notch;

namespace HeyClicky.Core.Settings;

public static class SettingsPageLook
{
	public const double HeaderToFirstSection = 26.0;

	public const double SectionGap = 24.0;

	public const double RowMinimumHeight = 56.0;

	public const double RowVerticalPadding = 13.0;

	public const double HeaderChipSize = 40.0;

	public const double SidebarChipSize = 26.0;

	public const double CardCornerRadius = 16.0;

	public const double CardFillOpacity = 0.045;

	public const double CardBorderOpacity = 0.08;

	public const double DotSpacing = 16.0;

	public const double DotRadius = 1.1;

	public const double DarkDotOpacity = 0.07;

	public const double LightDotOpacity = 0.06;

	public const double SidebarPhotoSize = 21.0;

	public const double SidebarPhotoCornerRadius = 3.5;

	public const double SidebarPhotoEdgeWidth = 1.2;

	public static (string Path, PaywallPaperStock Stock) Chip(NotchSettingsSection page)
	{
		return page switch
		{
			NotchSettingsSection.Account => (Path: PaywallDesign.Normalized("M12 4a4 4 0 1 1 0 8a4 4 0 1 1 0-8zM4.5 20.5c1-3.6 4-5.5 7.5-5.5s6.5 1.9 7.5 5.5"), Stock: PaywallPaperStock.Sky), 
			NotchSettingsSection.Billing => PaywallDesign.Glyph(PaywallPaperGlyph.Card), 
			NotchSettingsSection.General => (Path: PaywallDesign.Normalized("M12 8.5a3.5 3.5 0 1 1 0 7a3.5 3.5 0 1 1 0-7zM12 3v3M12 18v3M3 12h3M18 12h3M5.6 5.6l2.1 2.1M16.3 16.3l2.1 2.1M5.6 18.4l2.1-2.1M16.3 7.7l2.1-2.1"), Stock: PaywallPaperStock.Kraft), 
			NotchSettingsSection.Language => (Path: PaywallDesign.Normalized("M12 3a9 9 0 1 1 0 18a9 9 0 1 1 0-18zM3 12h18M12 3c3.2 3.2 3.2 14.8 0 18M12 3c-3.2 3.2-3.2 14.8 0 18"), Stock: PaywallPaperStock.Mint), 
			NotchSettingsSection.Referral => PaywallDesign.Glyph(PaywallPaperGlyph.Gift), 
			NotchSettingsSection.Voice => (Path: PaywallDesign.Normalized("M4 10v4M8 7v10M12 4v16M16 7v10M20 10v4"), Stock: PaywallPaperStock.Periwinkle), 
			NotchSettingsSection.Microphone => PaywallDesign.Glyph(PaywallPaperGlyph.Mic), 
			NotchSettingsSection.Dictation => PaywallDesign.Glyph(PaywallPaperGlyph.Pencil), 
			NotchSettingsSection.Shortcuts => (Path: PaywallDesign.Normalized("M3 6h18v12H3zM7 10h.01M11 10h.01M15 10h.01M8 14h8"), Stock: PaywallPaperStock.Butter), 
			NotchSettingsSection.Cursor => PaywallDesign.Glyph(PaywallPaperGlyph.Cursor), 
			NotchSettingsSection.Agents => PaywallDesign.Glyph(PaywallPaperGlyph.Layers), 
			NotchSettingsSection.Routines => PaywallDesign.Glyph(PaywallPaperGlyph.Reset), 
			NotchSettingsSection.Integrations => PaywallDesign.Glyph(PaywallPaperGlyph.Plug), 
			_ => (Path: PaywallDesign.Normalized("M15 3a5 5 0 0 0-4.6 6.9l-6.9 6.9a1.8 1.8 0 0 0 2.5 2.5l6.9-6.9A5 5 0 0 0 20.8 8l-3 3-2.8-.8-.8-2.8 3-3A5 5 0 0 0 15 3z"), Stock: PaywallPaperStock.Kraft), 
		};
	}

	public static double ChipTilt(NotchSettingsSection page)
	{
		return PaywallDesign.TiltFor((int)page);
	}

	public static double GlyphLineWidth(double chipSize)
	{
		if (!(chipSize > 30.0))
		{
			return 3.4;
		}
		return 2.6;
	}

	public static bool UsesDefaultShortcuts(HotkeyBindings bindings)
	{
		return bindings == HotkeyBindings.Defaults;
	}
}
