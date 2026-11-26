using System;
using System.Collections.Generic;
using HeyClicky.App.UI;
using HeyClicky.Core.Proactive;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using Windows.Foundation;
using Windows.UI;

namespace HeyClicky.App.Proactive;

public sealed class SuggestionCardDrawingView : Canvas
{
	public SuggestionCardDrawingView(SuggestionCardSketch sketch, double scale = 1.0)
	{
		base.Width = 92.0 * scale;
		base.Height = 74.0 * scale;
		base.IsHitTestVisible = false;
		Canvas canvas = new Canvas
		{
			Width = 112.0,
			Height = 90.0,
			RenderTransform = new ScaleTransform
			{
				ScaleX = scale,
				ScaleY = scale
			}
		};
		Canvas.SetLeft(canvas, -10.0 * scale);
		Canvas.SetTop(canvas, -8.0 * scale);
		base.Children.Add(canvas);
		Paint(SuggestionCardDrawing.Build(sketch), canvas, 10.0, 8.0);
	}

	static SuggestionCardDrawingView()
	{
		if (SuggestionCardDrawing.TextWidthMeasurer == null)
		{
			SuggestionCardDrawing.TextWidthMeasurer = delegate(string text, double size)
			{
				TextBlock textBlock = new TextBlock();
				textBlock.Text = text;
				textBlock.FontFamily = SuggestionCardHand.Font;
				textBlock.FontSize = size;
				textBlock.IsTextScaleFactorEnabled = false;
				textBlock.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
				return textBlock.DesiredSize.Width;
			};
		}
	}

	private static void Paint(SuggestionCardPicture picture, Canvas canvas, double dx, double dy)
	{
		(double, double, double)[] array = new(double, double, double)[3]
		{
			(0.0, 0.0, 0.42),
			(1.3, -0.9, 0.3),
			(-1.0, 1.2, 0.26)
		};
		foreach (SuggestionCardPicture.Wash wash in picture.Washes)
		{
			Color c = SuggestionCardHand.Hex(wash.Color);
			canvas.Children.Add(new Path
			{
				Data = Smooth(wash.Points, dx, dy, close: true),
				Stroke = Ui.Brush(c.WithAlpha(0.22)),
				StrokeThickness = 3.2,
				StrokeLineJoin = PenLineJoin.Round
			});
			(double, double, double)[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				(double, double, double) tuple = array2[i];
				canvas.Children.Add(new Path
				{
					Data = Smooth(wash.Points, dx + tuple.Item1, dy + tuple.Item2, close: true),
					Fill = Ui.Brush(c.WithAlpha(tuple.Item3))
				});
			}
			Color c2 = Color.FromArgb(byte.MaxValue, (byte)((double)(int)c.R * 0.78), (byte)((double)(int)c.G * 0.78), (byte)((double)(int)c.B * 0.78));
			canvas.Children.Add(new Path
			{
				Data = Smooth(wash.Points, dx, dy, close: true),
				Stroke = Ui.Brush(c2.WithAlpha(0.45)),
				StrokeThickness = 1.3,
				StrokeLineJoin = PenLineJoin.Round
			});
		}
		foreach (SuggestionCardPicture.Stroke stroke in picture.Strokes)
		{
			canvas.Children.Add(new Path
			{
				Data = Smooth(stroke.Points, dx, dy, close: false),
				Stroke = Ui.Brush(SuggestionCardHand.Hex(stroke.Color).WithAlpha(stroke.Opacity)),
				StrokeThickness = stroke.Width,
				StrokeStartLineCap = PenLineCap.Round,
				StrokeEndLineCap = PenLineCap.Round,
				StrokeLineJoin = PenLineJoin.Round
			});
		}
		foreach (SuggestionCardPicture.Words item in picture.Writing)
		{
			foreach (var (num, num2) in HaloOffsets(item.Size))
			{
				canvas.Children.Add(PlaceWords(item, dx + num, dy + num2, "#F5F5F5"));
			}
			canvas.Children.Add(PlaceWords(item, dx, dy, item.Color));
		}
	}

	private static IEnumerable<(double X, double Y)> HaloOffsets(double size)
	{
		double reach = 0.17 * size;
		int count = ((reach > 2.5) ? 16 : 8);
		for (int i = 0; i < count; i++)
		{
			double angle = (double)(i * 2) * Math.PI / (double)count;
			yield return (X: Math.Cos(angle) * reach, Y: Math.Sin(angle) * reach);
			if (reach > 2.0)
			{
				yield return (X: Math.Cos(angle) * reach * 0.55, Y: Math.Sin(angle) * reach * 0.55);
			}
		}
	}

	private static TextBlock PlaceWords(SuggestionCardPicture.Words words, double dx, double dy, string color)
	{
		TextBlock textBlock = new TextBlock
		{
			Text = words.Text,
			FontFamily = SuggestionCardHand.Font,
			FontSize = words.Size,
			IsTextScaleFactorEnabled = false,
			Foreground = Ui.Brush(SuggestionCardHand.Hex(color)),
			TextLineBounds = TextLineBounds.TrimToBaseline
		};
		textBlock.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
		double width = textBlock.DesiredSize.Width;
		double height = textBlock.DesiredSize.Height;
		double length = words.X + dx - (words.Centered ? (width / 2.0) : 0.0);
		Canvas.SetLeft(textBlock, length);
		Canvas.SetTop(textBlock, words.Y + dy - height);
		if (words.Degrees != 0.0)
		{
			textBlock.RenderTransform = new RotateTransform
			{
				Angle = words.Degrees,
				CenterX = (words.Centered ? (width / 2.0) : 0.0),
				CenterY = height
			};
		}
		return textBlock;
	}

	private static PathGeometry Smooth(IReadOnlyList<(double X, double Y)> points, double dx, double dy, bool close)
	{
		PathFigure pathFigure = new PathFigure
		{
			IsClosed = close,
			IsFilled = close
		};
		if (points.Count == 0)
		{
			return new PathGeometry();
		}
		pathFigure.StartPoint = P(0);
		if (points.Count < 3)
		{
			for (int i = 1; i < points.Count; i++)
			{
				pathFigure.Segments.Add(new LineSegment
				{
					Point = P(i)
				});
			}
		}
		else
		{
			for (int j = 1; j < points.Count - 1; j++)
			{
				Point point = P(j);
				Point point2 = P(j + 1);
				pathFigure.Segments.Add(new QuadraticBezierSegment
				{
					Point1 = point,
					Point2 = new Point((point.X + point2.X) / 2.0, (point.Y + point2.Y) / 2.0)
				});
			}
			pathFigure.Segments.Add(new LineSegment
			{
				Point = P(points.Count - 1)
			});
		}
		return new PathGeometry
		{
			Figures = { pathFigure }
		};
		Point P(int index)
		{
			return new Point(points[index].X + dx, points[index].Y + dy);
		}
	}
}
