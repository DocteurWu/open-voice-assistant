using System;
using System.Linq;
using HeyClicky.App.Design;
using HeyClicky.App.Notch.Window;
using Microsoft.UI.Text;
using Windows.UI;

namespace HeyClicky.App.Notch.Surfaces;

public static class UsageNudgeLayout
{
	public const double Width = 440.0;

	public const double TitleFontSize = 15.0;

	public const double BodyFontSize = 12.0;

	public const double TitleToBody = 4.0;

	public const double BodyToButton = 14.0;

	public const double ButtonHeight = 34.0;

	public const double BottomGap = 14.0;

	public const double ArtSize = 44.0;

	public const double ArtToTitle = 10.0;

	public const double LinkFieldTopGap = 12.0;

	public const double LinkFieldHeight = 38.0;

	public const double LinkFontSize = 13.0;

	public const double RingDiameter = 60.0;

	public const double RingLineWidth = 6.0;

	public const double RingLabelFontSize = 14.0;

	public const double RingToWords = 14.0;

	public const double LeftAndResetFontSize = 10.5;

	public const double LeftAndResetTopPadding = 2.0;

	public const double PopOutRowSpacing = 14.0;

	public const double PopOutButtonHeight = 32.0;

	public const double PopOutButtonFontSize = 12.5;

	public const double QuietButtonFontSize = 12.5;

	public const double QuietTitleFontSize = 13.5;

	public const double QuietBodyFontSize = 11.5;

	public const double QuietSpacing = 10.0;

	public const double QuietButtonHeight = 28.0;

	private const double UnwrappedWidth = 10000.0;

	private const string QuietTone = "quiet";

	public static bool IsQuietHeadsUp(NotchLiveEvent.UsageNudgeHeadsUp e)
	{
		if (e.Kind == "pop_out")
		{
			return e.Tone == "quiet";
		}
		return false;
	}

	public static double DesignWidth(NotchLiveEvent.UsageNudgeHeadsUp e)
	{
		return e.Kind switch
		{
			"pop_out" => IsQuietHeadsUp(e) ? 340 : 520, 
			"share" => 480.0, 
			"friend_joined" => 460.0, 
			_ => 440.0, 
		};
	}

	public static double HorizontalPadding(NotchLiveEvent.UsageNudgeHeadsUp e)
	{
		int num;
		switch (e.Kind)
		{
		case "friend_joined":
			num = 22;
			break;
		case "pop_out":
		case "share":
			num = 28;
			break;
		default:
			num = 36;
			break;
		}
		return num;
	}

	public static double ContentWidth(NotchLiveEvent.UsageNudgeHeadsUp e)
	{
		return DesignWidth(e) - HorizontalPadding(e) * 2.0;
	}

	public static double TopGap(NotchLiveEvent.UsageNudgeHeadsUp e)
	{
		return (e.Kind == "pop_out") ? 2 : 4;
	}

	public static Color ToneTint(string? tone)
	{
		if (!(tone == "danger"))
		{
			if (tone == "warning")
			{
				return UsageTint.Low;
			}
			return DS.White(0.9);
		}
		return UsageTint.AlmostOut;
	}

	public static string WholePercentText(double usedPercent)
	{
		return $"{(int)Math.Floor(Math.Clamp(usedPercent, 0.0, 100.0))}%";
	}

	public static bool HasButtonRow(NotchLiveEvent.UsageNudgeHeadsUp e)
	{
		string ctaLabel = e.CtaLabel;
		if (ctaLabel == null || ctaLabel.Length <= 0)
		{
			ctaLabel = e.SecondaryLabel;
			if (ctaLabel != null)
			{
				return ctaLabel.Length > 0;
			}
			return false;
		}
		return true;
	}

	public static double PanelHeight(NotchLiveEvent.UsageNudgeHeadsUp e)
	{
		return 30.0 + TopGap(e) + ContentHeight(e) + 14.0;
	}

	private static double ContentHeight(NotchLiveEvent.UsageNudgeHeadsUp e)
	{
		double num = ContentWidth(e);
		if (IsQuietHeadsUp(e))
		{
			double num2 = NotchGeometry.MeasureWrapped(e.Title, 13.5, FontWeights.SemiBold, num);
			if (e.Body.Length > 0)
			{
				num2 += 10.0 + NotchGeometry.MeasureWrapped(e.Body, 11.5, FontWeights.Medium, num);
			}
			if (HasButtonRow(e))
			{
				num2 += 38.0;
			}
			return num2;
		}
		if (e.Kind == "pop_out")
		{
			double width = num - 60.0 - 14.0;
			double num3 = NotchGeometry.MeasureWrapped(e.Title, 15.0, FontWeights.SemiBold, width);
			if (e.Body.Length > 0)
			{
				num3 += 4.0 + NotchGeometry.MeasureWrapped(e.Body, 12.0, FontWeights.Medium, width);
			}
			string text = string.Join(" · ", new string[2] { e.LeftText, e.ResetText }.Where((string text2) => text2 != null && text2.Length > 0));
			if (text.Length > 0)
			{
				num3 += 6.0 + NotchGeometry.MeasureWrapped(text, 10.5, FontWeights.SemiBold, 10000.0);
			}
			double num4 = Math.Max(60.0, num3);
			if (HasButtonRow(e))
			{
				num4 += 46.0;
			}
			return num4;
		}
		string kind = e.Kind;
		bool flag = ((kind == "share" || kind == "friend_joined") ? true : false);
		double num5 = (flag ? 54.0 : 0.0) + NotchGeometry.MeasureWrapped(e.Title, 15.0, FontWeights.SemiBold, num) + 4.0 + NotchGeometry.MeasureWrapped(e.Body, 12.0, FontWeights.Medium, num);
		if (e.Kind == "share")
		{
			num5 += 50.0;
		}
		kind = e.CtaLabel;
		if (kind != null && kind.Length > 0)
		{
			num5 += 48.0;
		}
		return num5;
	}
}
