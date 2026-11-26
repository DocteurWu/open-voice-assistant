using System;
using HeyClicky.App.UI;
using HeyClicky.Contracts;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using Windows.Foundation;

namespace HeyClicky.App.Proactive;

public sealed class SuggestionCardGetsLine : Grid
{
	private readonly TextBlock words;

	private readonly double size;

	private double naturalWidth = -1.0;

	public SuggestionCardGetsLine(string text, double size = 16.0)
	{
		this.size = size;
		base.ColumnSpacing = 2.0;
		base.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		base.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		base.HorizontalAlignment = HorizontalAlignment.Left;
		words = new TextBlock
		{
			Text = text,
			FontFamily = SuggestionCardHand.Font,
			FontSize = size,
			Foreground = Ui.Brush(SuggestionCardHand.Pen),
			TextTrimming = TextTrimming.CharacterEllipsis,
			MaxLines = 1,
			TextWrapping = TextWrapping.NoWrap,
			VerticalAlignment = VerticalAlignment.Bottom,
			IsTextScaleFactorEnabled = false
		};
		Path path = new Path
		{
			Data = ArrowGeometry(30.0, 23.0),
			Stroke = Ui.Brush(SuggestionCardHand.Pen),
			StrokeThickness = 1.7,
			StrokeStartLineCap = PenLineCap.Round,
			StrokeEndLineCap = PenLineCap.Round,
			StrokeLineJoin = PenLineJoin.Round,
			Width = 30.0,
			Height = 23.0,
			VerticalAlignment = VerticalAlignment.Bottom,
			Margin = new Thickness(0.0, 0.0, 0.0, size * 0.3)
		};
		base.Children.Add(words);
		Grid.SetColumn(path, 1);
		base.Children.Add(path);
		AutomationProperties.SetName(this, Strings.Suggestions.YoullGetText(text));
	}

	protected override Size MeasureOverride(Size availableSize)
	{
		if (naturalWidth < 0.0)
		{
			words.FontSize = size;
			words.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
			naturalWidth = words.DesiredSize.Width;
		}
		double num = availableSize.Width - 30.0 - base.ColumnSpacing;
		double num2 = ((double.IsInfinity(num) || naturalWidth <= num) ? 1.0 : Math.Max(0.7, num / Math.Max(1.0, naturalWidth)));
		words.FontSize = size * num2;
		words.MaxWidth = (double.IsInfinity(num) ? double.PositiveInfinity : Math.Max(0.0, num));
		return base.MeasureOverride(availableSize);
	}

	private static PathGeometry ArrowGeometry(double width, double height)
	{
		double sx = width / 34.0;
		double sy = height / 26.0;
		PathFigure pathFigure = new PathFigure
		{
			StartPoint = Q(2.0, 20.0),
			IsClosed = false,
			IsFilled = false
		};
		pathFigure.Segments.Add(new BezierSegment
		{
			Point1 = Q(12.0, 22.0),
			Point2 = Q(24.0, 16.0),
			Point3 = Q(30.0, 5.0)
		});
		PathFigure pathFigure2 = new PathFigure
		{
			StartPoint = Q(24.0, 7.0),
			IsClosed = false,
			IsFilled = false
		};
		pathFigure2.Segments.Add(new LineSegment
		{
			Point = Q(30.5, 4.0)
		});
		pathFigure2.Segments.Add(new LineSegment
		{
			Point = Q(32.0, 11.0)
		});
		return new PathGeometry
		{
			Figures = { pathFigure, pathFigure2 }
		};
		Point Q(double x, double y)
		{
			return new Point(x * sx, y * sy);
		}
	}
}
