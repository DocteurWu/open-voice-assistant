using System;
using System.Collections.Generic;
using System.Numerics;
using HeyClicky.App.Design;
using HeyClicky.App.UI;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Shapes;
using Windows.UI;

namespace HeyClicky.App.Settings;

public static class BillingAndReferralParts
{
	public const double RowMinimumHeight = 56.0;

	public const double RowVerticalPadding = 13.0;

	public static Grid Row(double columnSpacing = 12.0)
	{
		return new Grid
		{
			ColumnSpacing = columnSpacing,
			Padding = new Thickness(14.0, 13.0, 14.0, 13.0),
			MinHeight = 56.0
		};
	}

	public static Pressable Pill(string label, Action onClick, IReadOnlyList<string>? sizedToFit = null, bool prominent = false, bool enabled = true)
	{
		Pressable p = new Pressable
		{
			CornerRadius = new CornerRadius(100.0),
			Enabled = enabled,
			VerticalAlignment = VerticalAlignment.Center
		};
		Color ink = SK.Ink;
		Color color = (prominent ? SK.WindowBackground : SK.TextPrimary);
		p.Background = Ui.Brush(Fill(hovered: false));
		Grid grid = new Grid
		{
			Margin = new Thickness(12.0, 5.5, 12.0, 5.5)
		};
		foreach (string item in sizedToFit ?? Array.Empty<string>())
		{
			TextBlock textBlock = Ui.Text(item, 11.0, FontWeights.SemiBold, color, TextAlignment.Center);
			textBlock.Opacity = 0.0;
			grid.Children.Add(textBlock);
		}
		grid.Children.Add(Ui.Text(label, 11.0, FontWeights.SemiBold, color, TextAlignment.Center));
		p.Children.Add(grid);
		if (!enabled)
		{
			p.Opacity = 0.5;
		}
		p.HoverChanged += delegate(bool hovered)
		{
			if (p.Enabled)
			{
				p.Background = Ui.Brush(Fill(hovered));
			}
		};
		p.Click += delegate
		{
			if (p.Enabled)
			{
				onClick();
			}
		};
		AutomationProperties.SetName(p, label);
		return p;
		Color Fill(bool hovered)
		{
			if (!prominent)
			{
				return ink.WithAlpha(hovered ? 0.18 : 0.08);
			}
			return ink;
		}
	}

	public static Border PageCard(FrameworkElement? child, double cornerRadius = 16.0)
	{
		Border border = SK.DottedCardBorder(cornerRadius);
		border.Child = child;
		return border;
	}

	public static FrameworkElement SkeletonBar(double? width, double height = 9.0)
	{
		return new Border
		{
			Width = (width ?? double.NaN),
			Height = height,
			CornerRadius = new CornerRadius(height / 2.0),
			Background = Ui.Brush(SK.Ink.WithAlpha(0.09)),
			HorizontalAlignment = ((!width.HasValue) ? HorizontalAlignment.Stretch : HorizontalAlignment.Left),
			VerticalAlignment = VerticalAlignment.Center
		};
	}

	public static FrameworkElement SkeletonCapsule(double? width, double height, double alpha = 0.08)
	{
		return new Border
		{
			Width = (width ?? double.NaN),
			Height = height,
			CornerRadius = new CornerRadius(height / 2.0),
			Background = Ui.Brush(SK.Ink.WithAlpha(alpha)),
			HorizontalAlignment = ((!width.HasValue) ? HorizontalAlignment.Stretch : HorizontalAlignment.Left),
			VerticalAlignment = VerticalAlignment.Center
		};
	}

	public static FrameworkElement SkeletonRow(bool showsAvatar = false, double titleWidth = 120.0, double? subtitleWidth = 80.0, double? trailingWidth = null)
	{
		Grid grid = Row();
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, GridUnitType.Star)
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		if (showsAvatar)
		{
			grid.Children.Add(new Ellipse
			{
				Width = 30.0,
				Height = 30.0,
				Fill = Ui.Brush(SK.Ink.WithAlpha(0.09)),
				VerticalAlignment = VerticalAlignment.Center
			});
		}
		else
		{
			grid.ColumnSpacing = 0.0;
		}
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 7.0,
			VerticalAlignment = VerticalAlignment.Center,
			Children = { (UIElement)SkeletonBar(titleWidth, 10.0) }
		};
		if (subtitleWidth.HasValue)
		{
			double valueOrDefault = subtitleWidth.GetValueOrDefault();
			stackPanel.Children.Add(SkeletonBar(valueOrDefault, 7.0));
		}
		Grid.SetColumn(stackPanel, 1);
		grid.Children.Add(stackPanel);
		if (trailingWidth.HasValue)
		{
			double valueOrDefault2 = trailingWidth.GetValueOrDefault();
			FrameworkElement frameworkElement = SkeletonCapsule(valueOrDefault2, 24.0);
			frameworkElement.Margin = new Thickness(12.0, 0.0, 0.0, 0.0);
			Grid.SetColumn(frameworkElement, 2);
			grid.Children.Add(frameworkElement);
		}
		return grid;
	}

	public static FrameworkElement SkeletonGroup(double? headingWidth, params FrameworkElement?[] rows)
	{
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 8.0,
			IsHitTestVisible = false
		};
		if (headingWidth.HasValue)
		{
			double valueOrDefault = headingWidth.GetValueOrDefault();
			Grid grid = new Grid
			{
				Height = 15.0,
				Padding = new Thickness(4.0, 0.0, 4.0, 0.0)
			};
			grid.Children.Add(SkeletonBar(valueOrDefault));
			stackPanel.Children.Add(grid);
		}
		StackPanel stackPanel2 = new StackPanel();
		foreach (FrameworkElement frameworkElement in rows)
		{
			if ((object)frameworkElement != null)
			{
				stackPanel2.Children.Add(frameworkElement);
			}
		}
		stackPanel.Children.Add(Shimmering(PageCard(stackPanel2), 16.0));
		return stackPanel;
	}

	public static FrameworkElement Shimmering(FrameworkElement block, double cornerRadius, double highlightAlpha = 0.05)
	{
		Grid grid = new Grid();
		grid.Children.Add(block);
		Border band = new Border
		{
			HorizontalAlignment = HorizontalAlignment.Left,
			IsHitTestVisible = false,
			Background = Ui.Horizontal((0.0, SK.Ink.WithAlpha(0.0)), (0.5, SK.Ink.WithAlpha(highlightAlpha)), (1.0, SK.Ink.WithAlpha(0.0)))
		};
		grid.Children.Add(band);
		grid.SizeChanged += delegate(object _, SizeChangedEventArgs e)
		{
			double width = e.NewSize.Width;
			if (!(width <= 0.0))
			{
				band.Width = width * 0.7;
				band.Translation = new Vector3((float)(0.0 - width), 0f, 0f);
				if (!Anim.Instant && !Anim.ReduceMotion)
				{
					Anim.LoopVector3(band, "Translation", 1.4, (double t) => new Vector3((float)(width * (-1.0 + 2.3 * (t / 1.4))), 0f, 0f));
				}
			}
		};
		Ui.ClipRounded(grid, cornerRadius);
		return grid;
	}
}
