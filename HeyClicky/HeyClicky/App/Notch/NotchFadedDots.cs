using System;
using HeyClicky.App.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Automation.Peers;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using Windows.Foundation;
using Windows.UI;

namespace HeyClicky.App.Notch;

internal sealed class NotchFadedDots : Grid
{
	private readonly Color color;

	private readonly Func<double, (double From, double To)> fade;

	private Size drawn;

	public NotchFadedDots(Color color, Func<double, (double From, double To)> fade)
	{
		this.color = color;
		this.fade = fade;
		base.IsHitTestVisible = false;
		AutomationProperties.SetAccessibilityView(this, AccessibilityView.Raw);
		base.SizeChanged += delegate(object _, SizeChangedEventArgs e)
		{
			Draw(e.NewSize);
		};
	}

	private void Draw(Size size)
	{
		if (size == drawn)
		{
			return;
		}
		drawn = size;
		base.Children.Clear();
		double num = 6.4;
		double num2 = Math.Floor((size.Width - num) / 16.0) * 16.0;
		if (num2 < 16.0)
		{
			return;
		}
		(double, double) tuple = fade(size.Height);
		double item = tuple.Item1;
		double item2 = tuple.Item2;
		GeometryGroup geometryGroup = new GeometryGroup();
		for (double num3 = 16.0; num3 <= size.Height - num; num3 += 16.0)
		{
			double num4 = ((item2 > item) ? Math.Clamp((num3 - item) / (item2 - item), 0.0, 1.0) : ((double)((num3 >= item) ? 1 : 0)));
			if (!(num4 <= 0.0))
			{
				LineGeometry lineGeometry = new LineGeometry
				{
					StartPoint = new Point(16.0, num3),
					EndPoint = new Point(num2, num3)
				};
				if (num4 >= 1.0)
				{
					geometryGroup.Children.Add(lineGeometry);
				}
				else
				{
					base.Children.Add(Row(lineGeometry, num4));
				}
			}
		}
		if (geometryGroup.Children.Count > 0)
		{
			base.Children.Add(Row(geometryGroup, 1.0));
		}
		Path Row(Geometry data, double opacity)
		{
			return new Path
			{
				Data = data,
				Opacity = opacity,
				Stroke = Ui.Brush(color),
				StrokeThickness = 2.2,
				StrokeDashArray = new DoubleCollection { 0.0, 7.2727272727272725 },
				StrokeDashCap = PenLineCap.Round,
				StrokeStartLineCap = PenLineCap.Round,
				StrokeEndLineCap = PenLineCap.Round,
				IsHitTestVisible = false
			};
		}
	}
}
