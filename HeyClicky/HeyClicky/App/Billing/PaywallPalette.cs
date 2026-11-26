using System;
using System.Runtime.CompilerServices;
using HeyClicky.App.Design;
using HeyClicky.App.UI;
using Microsoft.Win32;
using Windows.UI;

namespace HeyClicky.App.Billing;

public sealed record PaywallPalette(bool IsDark, Color Accent, Color ActionInk, Color CardSurface, Color CardBorder, Color BenefitSurface, Color BenefitBorder, Color Primary, Color Secondary, Color ErrorText)
{
	public Color FeaturedPlanCardSurface
	{
		get
		{
			if (!IsDark)
			{
				return DS.Hex(15134202u, 0.82);
			}
			return DS.Rgb(46.0 / 255.0, 58.0 / 255.0, 16.0 / 51.0, 0.94);
		}
	}

	public Color PlanCardSurface
	{
		get
		{
			if (!IsDark)
			{
				return DS.White(0.75);
			}
			return DS.Rgb(43.0 / 255.0, 16.0 / 85.0, 0.23529411764705882, 0.92);
		}
	}

	public Color Separator
	{
		get
		{
			if (!IsDark)
			{
				return DS.Black(0.1);
			}
			return DS.White(0.1);
		}
	}

	public Color PaywallWindowSurface => ClickyDottedSurface.Ground(IsDark);

	public Color PaywallWindowBorder => ClickyDottedSurface.Border(IsDark);

	public Color PaywallDots => ClickyDottedSurface.Dots(IsDark);

	public Color PaywallCardSurface => PlanCardSurface;

	public Color PaywallCardBorder
	{
		get
		{
			if (!IsDark)
			{
				return BenefitBorder;
			}
			return DS.White(0.09);
		}
	}

	public Color PaywallFeaturedCardSurface => FeaturedPlanCardSurface;

	public Color PaywallFeaturedCardBorder
	{
		get
		{
			if (!IsDark)
			{
				return Accent;
			}
			return DS.Hex(10668031u);
		}
	}

	public Color PaywallRowText => Primary.WithAlpha(0.9);

	public Color PaywallRule => Primary.WithAlpha(0.08);

	public Color PaywallLink
	{
		get
		{
			if (!IsDark)
			{
				return Accent;
			}
			return DS.Hex(10668031u);
		}
	}

	public static readonly PaywallPalette Dark = new PaywallPalette(IsDark: true, DS.Hex(10668031u), DS.Hex(1518925u), DS.Hex(1645087u), DS.White(0.1), DS.White(0.055), DS.White(0.09), DS.White(0.85), DS.White(0.55), DS.Rgb(0.95, 0.45, 0.45));

	public static readonly PaywallPalette Light = new PaywallPalette(IsDark: false, DS.Hex(3168395u), DS.Hex(1518925u), DS.Hex(16448511u), DS.Black(0.12), DS.Hex(16054271u), DS.Hex(2846719u, 0.14), DS.Black(0.85), DS.Black(0.5), DS.Rgb(0.95, 0.45, 0.45));

	public static PaywallPalette Current()
	{
		string environmentVariable = Environment.GetEnvironmentVariable("HEYCLICKY_PAYWALL_THEME");
		if (string.Equals(environmentVariable, "light", StringComparison.OrdinalIgnoreCase))
		{
			return Light;
		}
		if (string.Equals(environmentVariable, "dark", StringComparison.OrdinalIgnoreCase))
		{
			return Dark;
		}
		try
		{
			using RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Themes\\Personalize");
			object obj = registryKey?.GetValue("AppsUseLightTheme");
			return (obj is int && (int)obj != 0) ? Light : Dark;
		}
		catch (Exception)
		{
			return Dark;
		}
	}

	[CompilerGenerated]
	private PaywallPalette(PaywallPalette original)
	{
		IsDark = original.IsDark;
		Accent = original.Accent;
		ActionInk = original.ActionInk;
		CardSurface = original.CardSurface;
		CardBorder = original.CardBorder;
		BenefitSurface = original.BenefitSurface;
		BenefitBorder = original.BenefitBorder;
		Primary = original.Primary;
		Secondary = original.Secondary;
		ErrorText = original.ErrorText;
	}
}
