using System;
using System.Numerics;
using HeyClicky.App.Design;
using HeyClicky.App.Settings;
using HeyClicky.App.UI;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Automation.Peers;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Shapes;
using Windows.UI;

namespace HeyClicky.App.Billing;

public static class BillingPageParts
{
	public const string ArrowDownPath = "M12,4 L12,20 M5.5,13.5 L12,20 L18.5,13.5";

	public const string ChevronDownPath = "M5,9 L12,16 L19,9";

	public const string CheckmarkPath = "M4.5,12.5 L9.5,17.5 L19.5,6.5";

	public const string ExclamationStrokePath = "M12,4 L12,14.5";

	public const string ExclamationDotPath = "M12,17.6 A1.9,1.9 0 1 1 11.99,17.6 Z";

	private static readonly SwiftSpring BannerSpring = new SwiftSpring(0.38, 0.62);

	public static FrameworkElement Banner(string text, bool isError, Color ink, bool animates)
	{
		Color color = (isError ? SK.Destructive : SK.Positive);
		Grid disc = new Grid
		{
			Width = 26.0,
			Height = 26.0,
			VerticalAlignment = VerticalAlignment.Center
		};
		disc.Children.Add(new Ellipse
		{
			Fill = Ui.Brush(color.WithAlpha(0.18))
		});
		disc.Children.Add(isError ? Icons.Vector(11.0, color, "M12,17.6 A1.9,1.9 0 1 1 11.99,17.6 Z", "M12,4 L12,14.5", 3.6) : Icons.Vector(11.0, color, null, "M4.5,12.5 L9.5,17.5 L19.5,6.5", 3.6));
		TextBlock textBlock = Ui.Text(text, 12.5, FontWeights.Medium, ink.WithAlpha(0.85), TextAlignment.Left, 0, wrap: true);
		textBlock.VerticalAlignment = VerticalAlignment.Center;
		Grid grid = new Grid
		{
			ColumnSpacing = 10.0
		};
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, GridUnitType.Star)
		});
		grid.Children.Add(disc);
		Grid.SetColumn(textBlock, 1);
		grid.Children.Add(textBlock);
		Border card = new Border
		{
			Child = grid,
			Padding = new Thickness(12.0, 10.0, 12.0, 10.0),
			CornerRadius = new CornerRadius(12.0),
			Background = Ui.Brush(color.WithAlpha(0.08)),
			BorderBrush = Ui.Brush(color.WithAlpha(0.22)),
			BorderThickness = new Thickness(1.0)
		};
		AutomationProperties.SetName(card, text);
		if (!animates || Anim.Instant)
		{
			return card;
		}
		card.Opacity = 0.0;
		card.Translation = new Vector3(0f, -4f, 0f);
		disc.Opacity = 0.0;
		card.Loaded += delegate
		{
			Anim.OpacitySpring(card, 1f, BannerSpring);
			Anim.TranslationSpring(card, Vector3.Zero, BannerSpring);
			disc.Opacity = 1.0;
			Anim.ScaleUpFrom(disc, 0.4f, BannerSpring, new Vector3(13f, 13f, 0f));
		};
		return card;
	}

	public static BrandMark BlinkingMark(double markWidth, Color stroke, double strokeWeight = 1.15)
	{
		BrandMark mark = new BrandMark(markWidth, stroke, strokeWeight);
		AutomationProperties.SetAccessibilityView(mark, AccessibilityView.Raw);
		DispatcherQueueTimer timer = null;
		mark.Loaded += delegate
		{
			if ((object)timer == null && !Anim.Instant)
			{
				timer = mark.DispatcherQueue.CreateTimer().Rooted();
				timer.Interval = TimeSpan.FromSeconds(0.5);
				timer.IsRepeating = true;
				timer.Tick += delegate(DispatcherQueueTimer t, object obj)
				{
					t.Interval = TimeSpan.FromSeconds(3.5);
					mark.BlinkOnce();
				};
				timer.Start();
			}
		};
		mark.Unloaded += delegate
		{
			if ((object)timer != null)
			{
				TimerRoots.Release(timer);
				timer = null;
			}
		};
		return mark;
	}
}
