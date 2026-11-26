namespace HeyClicky.Core.Proactive;

public interface ISuggestionsTableTextMeasure
{
	double TitleHeight(string text, double width);

	double SubtitleTextHeight(string text, double width);
}
