using HeyClicky.Contracts;
using Microsoft.UI.Text;

namespace HeyClicky.App.Notch.Surfaces;

public static class VoiceOfferLayout
{
	public const double Width = 560.0;

	public const double HorizontalPadding = 26.0;

	public const double TopGap = 8.0;

	public const double BottomGap = 18.0;

	public const double TitleFontSize = 15.0;

	public const double BodyFontSize = 12.0;

	public const double TitleToBody = 4.0;

	public const double SectionSpacing = 14.0;

	public const double TileHeight = 76.0;

	public const double TileSpacing = 8.0;

	public const double ButtonHeight = 38.0;

	public const double ButtonWidth = 156.0;

	public static double ContentWidth => 508.0;

	public static double PanelHeight()
	{
		return 38.0 + NotchGeometry.MeasureWrapped(Strings.Notch.HearMeInYourLanguage, 15.0, FontWeights.SemiBold, ContentWidth) + 4.0 + NotchGeometry.MeasureWrapped(Strings.Notch.TheseVoicesSpeakYourLanguage, 12.0, FontWeights.Normal, ContentWidth) + 14.0 + 76.0 + 14.0 + 38.0 + 18.0;
	}
}
