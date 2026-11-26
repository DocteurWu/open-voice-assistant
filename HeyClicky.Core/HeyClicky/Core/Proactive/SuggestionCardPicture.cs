using System.Collections.Generic;

namespace HeyClicky.Core.Proactive;

public sealed record SuggestionCardPicture(IReadOnlyList<SuggestionCardPicture.Stroke> Strokes, IReadOnlyList<SuggestionCardPicture.Wash> Washes, IReadOnlyList<SuggestionCardPicture.Words> Writing)
{
	public sealed record Stroke(IReadOnlyList<(double X, double Y)> Points, double Width, string Color, double Opacity);

	public sealed record Wash(IReadOnlyList<(double X, double Y)> Points, string Color);

	public sealed record Words(double X, double Y, string Text, double Size, string Color, double Degrees, bool Centered);
}
