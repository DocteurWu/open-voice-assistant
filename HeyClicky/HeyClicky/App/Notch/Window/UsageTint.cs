using HeyClicky.App.Design;
using HeyClicky.Core.Billing;
using Windows.UI;

namespace HeyClicky.App.Notch.Window;

internal static class UsageTint
{
	public static readonly Color Low = DS.Rgb(1.0, 0.76, 0.24);

	public static readonly Color AlmostOut = DS.Rgb(0.96, 0.3, 0.28);

	public static Color For(UsageLevel level, Color otherwise)
	{
		return level switch
		{
			UsageLevel.AlmostOut => AlmostOut, 
			UsageLevel.Low => Low, 
			_ => otherwise, 
		};
	}
}
