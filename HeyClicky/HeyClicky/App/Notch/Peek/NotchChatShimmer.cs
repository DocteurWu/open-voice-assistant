using System;
using System.Linq;
using System.Numerics;
using HeyClicky.App.Design;
using HeyClicky.App.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Automation.Peers;
using Microsoft.UI.Xaml.Controls;
using Windows.UI;

namespace HeyClicky.App.Notch.Peek;

public sealed class NotchChatShimmer : Grid
{
	private static readonly (bool Mine, double[] Widths)[] Skeleton = new(bool, double[])[6]
	{
		(true, new double[1] { 0.52 }),
		(false, new double[3] { 0.88, 0.7, 0.4 }),
		(true, new double[1] { 0.32 }),
		(false, new double[2] { 0.76, 0.58 }),
		(true, new double[1] { 0.46 }),
		(false, new double[3] { 0.9, 0.82, 0.46 })
	};

	private const double BubbleHeight = 32.0;

	private const double LineHeight = 10.0;

	private const double LineGap = 8.0;

	private const double GroupGap = 14.0;

	private const double SideInset = 6.0;

	private const double HighlightWidth = 220.0;

	private const double PassSeconds = 1.4;

	public NotchChatShimmer(double width, double height, bool withComposer)
	{
		base.Width = width;
		base.Height = height;
		base.HorizontalAlignment = HorizontalAlignment.Center;
		base.VerticalAlignment = VerticalAlignment.Top;
		base.IsHitTestVisible = false;
		AutomationProperties.SetAccessibilityView(this, AccessibilityView.Raw);
		Canvas canvas = new Canvas
		{
			Width = width,
			Height = height
		};
		double num = Math.Max(0.0, width - 12.0);
		double num2 = height - 64.0 - 10.0;
		double num3 = 40.0;
		double travel = width + 330.0;
		foreach (var item3 in Skeleton.Reverse())
		{
			bool item = item3.Mine;
			double[] item2 = item3.Widths;
			double num4 = (item ? 32.0 : ((double)item2.Length * 10.0 + (double)(item2.Length - 1) * 8.0));
			if (num2 - num4 < num3)
			{
				break;
			}
			num2 -= num4;
			if (item)
			{
				double num5 = Math.Round(num * item2[0]);
				canvas.Children.Add(Pill(6.0 + num - num5, num2, num5, 32.0, DS.White(0.1), DS.White(0.18), travel));
			}
			else
			{
				for (int i = 0; i < item2.Length; i++)
				{
					canvas.Children.Add(Pill(6.0, num2 + (double)i * 18.0, Math.Round(num * item2[i]), 10.0, DS.White(0.08), DS.White(0.16), travel));
				}
			}
			num2 -= 14.0;
		}
		base.Children.Add(canvas);
		if (withComposer)
		{
			base.Children.Add(new Border
			{
				Height = 42.0,
				CornerRadius = new CornerRadius(21.0),
				Background = Ui.Brush(DS.White(0.07)),
				VerticalAlignment = VerticalAlignment.Bottom,
				Margin = new Thickness(0.0, 0.0, 0.0, 12.0)
			});
		}
	}

	private static FrameworkElement Pill(double x, double y, double width, double height, Color fill, Color highlight, double travel)
	{
		Grid grid = new Grid
		{
			Width = width,
			Height = height,
			Background = Ui.Brush(fill)
		};
		Canvas.SetLeft(grid, x);
		Canvas.SetTop(grid, y);
		Ui.ClipRounded(grid, height / 2.0);
		if (Anim.ReduceMotion || Anim.Instant)
		{
			return grid;
		}
		Border band = new Border
		{
			Width = 220.0,
			Height = height,
			HorizontalAlignment = HorizontalAlignment.Left,
			IsHitTestVisible = false,
			Background = Ui.Horizontal((0.0, highlight.WithAlpha(0.0)), (0.5, highlight), (1.0, highlight.WithAlpha(0.0))),
			Translation = new Vector3((float)(-220.0 - x), 0f, 0f)
		};
		grid.Children.Add(band);
		band.Loaded += delegate
		{
			Anim.LoopVector3(band, "Translation", 1.4, (double t) => new Vector3((float)(-220.0 + travel * (t / 1.4) - x), 0f, 0f));
		};
		return grid;
	}
}
