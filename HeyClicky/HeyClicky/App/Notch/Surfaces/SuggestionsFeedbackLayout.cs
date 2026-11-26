using System;
using System.Collections.Generic;
using HeyClicky.Core.Proactive;
using Windows.Foundation;

namespace HeyClicky.App.Notch.Surfaces;

public static class SuggestionsFeedbackLayout
{
	public const double Width = 470.0;

	public const double HorizontalPadding = 28.0;

	public const double TopGap = 8.0;

	public const double BottomPadding = 18.0;

	private static readonly Dictionary<string, double> measuredHeights = new Dictionary<string, double>();

	public static double ContentWidth => 414.0;

	public static double PanelWidth(double collapsedWidth)
	{
		return Math.Max(470.0, collapsedWidth + 160.0);
	}

	public static double PanelHeight(string step, SuggestionsFeedbackRating? rating)
	{
		return 38.0 + MeasuredCardHeight(step, rating) + 18.0;
	}

	private static double MeasuredCardHeight(string step, SuggestionsFeedbackRating? rating)
	{
		SuggestionsFeedbackStep valueOrDefault = SuggestionsFeedbackWire.ParseStep(step).GetValueOrDefault();
		string key = $"{valueOrDefault}-{rating}";
		if (measuredHeights.TryGetValue(key, out var value))
		{
			return value;
		}
		SuggestionsFeedbackCard suggestionsFeedbackCard = SuggestionsFeedbackCard.Step(valueOrDefault, rating, "ctrl + alt", null);
		suggestionsFeedbackCard.Width = ContentWidth;
		suggestionsFeedbackCard.Measure(new Size(ContentWidth, double.PositiveInfinity));
		double num = Math.Ceiling(suggestionsFeedbackCard.DesiredSize.Height);
		measuredHeights[key] = num;
		return num;
	}
}
