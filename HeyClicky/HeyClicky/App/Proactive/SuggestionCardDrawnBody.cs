using System;
using HeyClicky.App.UI;
using HeyClicky.Core.Proactive;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.Foundation;

namespace HeyClicky.App.Proactive;

public sealed class SuggestionCardDrawnBody : Grid
{
	private sealed class ShrinkingTitle : Grid
	{
		private readonly TextBlock text;

		private readonly double size;

		public ShrinkingTitle(string title, double size)
		{
			this.size = size;
			text = Ui.Text(title, size, FontWeights.SemiBold, SuggestionCardHand.Ink, TextAlignment.Left, 0, wrap: true);
			text.TextTrimming = TextTrimming.CharacterEllipsis;
			base.Children.Add(text);
		}

		protected override Size MeasureOverride(Size availableSize)
		{
			if (!double.IsInfinity(availableSize.Height) && availableSize.Width > 0.0)
			{
				double num;
				for (num = size; num > size * 0.72; num -= 0.25)
				{
					text.FontSize = num;
					text.Measure(new Size(availableSize.Width, double.PositiveInfinity));
					if (text.DesiredSize.Height <= availableSize.Height)
					{
						break;
					}
				}
				text.FontSize = Math.Max(num, size * 0.72);
			}
			return base.MeasureOverride(availableSize);
		}
	}

	public const double Gap = 6.0;

	public const double GetsSpacing = 8.0;

	public SuggestionCardDrawnBody(ProactiveSuggestionCard card, double titleSize = 15.5, double drawingScale = 1.1, double getsSize = 16.0, bool titleShrinksToFit = false)
	{
		base.ColumnSpacing = 6.0;
		base.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, GridUnitType.Star)
		});
		base.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		Grid grid = new Grid
		{
			RowDefinitions = 
			{
				new RowDefinition
				{
					Height = (titleShrinksToFit ? new GridLength(1.0, GridUnitType.Star) : GridLength.Auto)
				},
				new RowDefinition
				{
					Height = (titleShrinksToFit ? GridLength.Auto : new GridLength(1.0, GridUnitType.Star))
				},
				new RowDefinition
				{
					Height = GridLength.Auto
				}
			}
		};
		FrameworkElement frameworkElement = (titleShrinksToFit ? ((FrameworkElement)new ShrinkingTitle(card.Title, titleSize)) : ((FrameworkElement)Ui.Text(card.Title, titleSize, FontWeights.SemiBold, SuggestionCardHand.Ink, TextAlignment.Left, 0, wrap: true)));
		frameworkElement.VerticalAlignment = VerticalAlignment.Top;
		grid.Children.Add(frameworkElement);
		Border border = new Border
		{
			MinHeight = 8.0
		};
		Grid.SetRow(border, 1);
		grid.Children.Add(border);
		string text = SuggestionCardWords.GetsLine(card);
		if (text != null)
		{
			SuggestionCardGetsLine suggestionCardGetsLine = new SuggestionCardGetsLine(text, getsSize);
			Grid.SetRow(suggestionCardGetsLine, 2);
			grid.Children.Add(suggestionCardGetsLine);
		}
		base.Children.Add(grid);
		SuggestionCardDrawingView suggestionCardDrawingView = new SuggestionCardDrawingView(SuggestionCardSketch.ForCard(card), drawingScale)
		{
			Margin = new Thickness(0.0, 2.0, 0.0, 0.0),
			VerticalAlignment = VerticalAlignment.Top
		};
		Grid.SetColumn(suggestionCardDrawingView, 1);
		base.Children.Add(suggestionCardDrawingView);
	}
}
