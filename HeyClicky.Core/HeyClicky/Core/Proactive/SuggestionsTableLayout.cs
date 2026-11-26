using System;
using System.Collections.Generic;
using System.Linq;

namespace HeyClicky.Core.Proactive;

public sealed class SuggestionsTableLayout
{
	public const double SlipTuck = 22.0;

	public const double MinimumCardHeight = 150.0;

	public const double TitleSize = 15.5;

	public const double DrawingScale = 1.0;

	public const double AnswersHeight = 30.0;

	public const double AdjustingExtraHeight = 66.0;

	public const double SubtitleGap = 8.0;

	public const double SocialLineHeight = 36.0;

	public const double TitleBarHeight = 32.0;

	public const double DrawnBodyGap = 6.0;

	public const double GetsSpacing = 8.0;

	public const double GetsLineHeight = 28.0;

	public const double SubtitleTopPadding = 9.0;

	public const double SubtitleBottomPadding = 12.0;

	public const double SubtitleLineSpacing = 2.5;

	private readonly ISuggestionsTableTextMeasure measure;

	public (double X, double Y, double Width, double Height) Region { get; }

	public int Count { get; }

	public int Columns { get; }

	public int Rows { get; }

	public double CardWidth { get; }

	public double CardHeight { get; }

	public double RenderScale { get; }

	public double SlipWidth => CardWidth * 0.94;

	public static double DrawingWidth(double scale)
	{
		return 92.0 * scale;
	}

	public SuggestionsTableLayout((double X, double Y, double Width, double Height) region, int count, IReadOnlyList<ProactiveSuggestionCard> cards, ISuggestionsTableTextMeasure measure)
	{
		Region = region;
		Count = count;
		this.measure = measure;
		double num = Math.Min(325.0, Math.Max(265.0, region.Width * 0.19));
		int num2 = ColumnsFor(num);
		int num3 = (int)Math.Ceiling((double)count / (double)Math.Max(num2, 1));
		double num4 = Math.Max(NeededHeight(cards, num, measure), 150.0);
		while ((double)num3 * (num4 + 44.0) > region.Height && num + 20.0 <= 400.0 && ColumnsFor(num + 20.0) == num2)
		{
			num += 20.0;
			num4 = Math.Max(NeededHeight(cards, num, measure), 150.0);
		}
		num2 = Math.Max(num2, 1);
		num3 = (int)Math.Ceiling((double)count / (double)num2);
		Columns = num2;
		Rows = num3;
		CardWidth = num;
		CardHeight = num4;
		RenderScale = Math.Min(1.0, Math.Max(0.75, region.Height / ((double)num3 * (num4 + 44.0))));
		int ColumnsFor(double width)
		{
			return Math.Min(Math.Min(count, Math.Max(1, (int)(region.Width / (width + 64.0)))), (count <= 3) ? 3 : 4);
		}
	}

	public static double NeededHeight(IReadOnlyList<ProactiveSuggestionCard> cards, double width, ISuggestionsTableTextMeasure measure)
	{
		if (cards.Count == 0)
		{
			return 248.0;
		}
		return cards.Max((ProactiveSuggestionCard card) => 98.0 + BodyHeight(card, width, measure) + (((object)card.Social == null) ? 0.0 : 36.0));
	}

	public static double BodyHeight(ProactiveSuggestionCard card, double cardWidth, ISuggestionsTableTextMeasure measure)
	{
		double width = cardWidth - 32.0 - DrawingWidth(1.0) - 6.0;
		return Math.Max(measure.TitleHeight(card.Title, width) + ((SuggestionCardWords.GetsLine(card) == null) ? 0.0 : 36.0), 76.0);
	}

	public static double SubtitleBlockHeight(string text, double width, ISuggestionsTableTextMeasure measure)
	{
		return 10.0 + measure.SubtitleTextHeight(text, width) + 12.0;
	}

	public double SubtitleHeight(ProactiveSuggestionCard card)
	{
		return 8.0 + SubtitleBlockHeight(card.Description, CardWidth - 32.0, measure);
	}

	public (double X, double Y) Center(int slot, SuggestionsTableJitter jitter)
	{
		int num = slot / Columns;
		int num2 = ((num == Rows - 1) ? (Count - num * Columns) : Columns);
		int num3 = slot % Columns;
		double num4 = Math.Min(Region.Width / (double)Columns, CardWidth + 110.0);
		double num5 = Region.X + (Region.Width - num4 * (double)Columns) / 2.0;
		double num6 = Math.Min(Region.Height / (double)Rows, CardHeight + 60.0);
		double num7 = num6 * (double)Rows;
		double num8 = (double)(Columns - num2) * num4 / 2.0;
		return (X: num5 + num8 + num4 * ((double)num3 + 0.5) + jitter.Dx, Y: Region.Y + (Region.Height - num7) / 2.0 + num6 * ((double)num + 0.5) + jitter.Dy);
	}
}
