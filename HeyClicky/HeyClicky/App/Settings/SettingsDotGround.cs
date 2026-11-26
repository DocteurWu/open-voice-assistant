using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using HeyClicky.App.Design;
using HeyClicky.App.Home;
using HeyClicky.App.UI;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Automation.Peers;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using Windows.Foundation;
using Windows.UI;

namespace HeyClicky.App.Settings;

public sealed class SettingsDotGround : Grid
{
	public static readonly DependencyProperty IsCardProperty = DependencyProperty.RegisterAttached("IsCard", typeof(bool), typeof(SettingsDotGround), new PropertyMetadata(false));

	private readonly FrameworkElement? content;

	private readonly Path dots;

	private readonly HashSet<FrameworkElement> watchedCards = new HashSet<FrameworkElement>(ReferenceEqualityComparer.Instance);

	private string? drawn;

	private bool queued;

	public IReadOnlyList<Rect> ExcludedCards { get; private set; } = Array.Empty<Rect>();

	public static void SetIsCard(DependencyObject element, bool value)
	{
		element.SetValue(IsCardProperty, value);
	}

	public static bool GetIsCard(DependencyObject element)
	{
		return (bool)element.GetValue(IsCardProperty);
	}

	public SettingsDotGround(FrameworkElement? content, Color? color = null)
	{
		this.content = content;
		base.IsHitTestVisible = false;
		Color c = color ?? (MessagesPalette.Current.IsDark ? DS.White(0.07) : DS.Black(0.06));
		dots = new Path
		{
			Stroke = Ui.Brush(c),
			StrokeThickness = 2.2,
			StrokeDashArray = new DoubleCollection { 0.0, 7.2727272727272725 },
			StrokeDashCap = PenLineCap.Round,
			StrokeStartLineCap = PenLineCap.Round,
			StrokeEndLineCap = PenLineCap.Round,
			IsHitTestVisible = false
		};
		base.Children.Add(new Canvas
		{
			IsHitTestVisible = false,
			Children = { (UIElement)dots }
		});
		AutomationProperties.SetAccessibilityView(this, AccessibilityView.Raw);
		base.SizeChanged += delegate
		{
			Queue();
		};
		if ((object)content != null)
		{
			content.SizeChanged += delegate
			{
				Queue();
			};
		}
		base.Loaded += delegate
		{
			Queue();
		};
	}

	private void Queue()
	{
		if (!queued)
		{
			queued = true;
			base.DispatcherQueue.TryEnqueue(DispatcherQueuePriority.Low, delegate
			{
				queued = false;
				Redraw();
			});
		}
	}

	private void Redraw()
	{
		double actualWidth = base.ActualWidth;
		double actualHeight = base.ActualHeight;
		if (!(actualWidth <= 0.0) && !(actualHeight <= 0.0) && (object)base.XamlRoot != null)
		{
			List<Rect> list = new List<Rect>();
			if ((object)content != null)
			{
				Collect(content, list);
			}
			string text = FormattableString.Invariant(FormattableStringFactory.Create("{0:F1}x{1:F1}|{2}", actualWidth, actualHeight, string.Join(";", list.Select((Rect r) => $"{r.X:F1},{r.Y:F1},{r.Width:F1},{r.Height:F1}"))));
			if (!(text == drawn))
			{
				drawn = text;
				ExcludedCards = list;
				dots.Data = Lattice(actualWidth, actualHeight, list);
				base.Clip = new RectangleGeometry
				{
					Rect = new Rect(0.0, 0.0, actualWidth, actualHeight)
				};
			}
		}
	}

	private static GeometryGroup Lattice(double width, double height, IReadOnlyList<Rect> cards)
	{
		GeometryGroup geometryGroup = new GeometryGroup();
		int num = (int)Math.Ceiling((width - 8.0) / 16.0);
		double y;
		for (y = 8.0; y < height; y += 16.0)
		{
			List<Rect> source = cards.Where((Rect r) => y + 1.1 > r.Top - 1.1 && y - 1.1 < r.Bottom + 1.1).ToList();
			int num2 = -1;
			for (int num3 = 0; num3 <= num; num3++)
			{
				double x = 8.0 + (double)num3 * 16.0;
				if (num3 < num && x < width && !source.Any((Rect r) => x + 1.1 > r.Left - 1.1 && x - 1.1 < r.Right + 1.1))
				{
					if (num2 < 0)
					{
						num2 = num3;
					}
				}
				else if (num2 >= 0)
				{
					double x2 = 8.0 + (double)num2 * 16.0;
					double num4 = 8.0 + (double)(num3 - 1) * 16.0;
					geometryGroup.Children.Add(new LineGeometry
					{
						StartPoint = new Point(x2, y),
						EndPoint = new Point(num4 + 0.5, y)
					});
					num2 = -1;
				}
			}
		}
		return geometryGroup;
	}

	private void Collect(DependencyObject node, List<Rect> cards)
	{
		int childrenCount = VisualTreeHelper.GetChildrenCount(node);
		for (int i = 0; i < childrenCount; i++)
		{
			DependencyObject child = VisualTreeHelper.GetChild(node, i);
			if (child is UIElement { Visibility: Visibility.Collapsed })
			{
				continue;
			}
			if (child is FrameworkElement frameworkElement && GetIsCard(frameworkElement))
			{
				if (watchedCards.Add(frameworkElement))
				{
					frameworkElement.SizeChanged += delegate
					{
						Queue();
					};
				}
				if (!(frameworkElement.ActualWidth <= 0.0) && !(frameworkElement.ActualHeight <= 0.0))
				{
					try
					{
						cards.Add(frameworkElement.TransformToVisual(this).TransformBounds(new Rect(0.0, 0.0, frameworkElement.ActualWidth, frameworkElement.ActualHeight)));
					}
					catch (ArgumentException)
					{
					}
				}
			}
			else
			{
				Collect(child, cards);
			}
		}
	}
}
