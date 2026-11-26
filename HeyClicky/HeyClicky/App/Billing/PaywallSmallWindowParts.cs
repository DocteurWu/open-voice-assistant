using System;
using System.Collections.Generic;
using HeyClicky.App.UI;
using HeyClicky.Contracts;
using HeyClicky.Core.Billing;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Documents;
using Windows.UI;

namespace HeyClicky.App.Billing;

public static class PaywallSmallWindowParts
{
	public sealed record Fact(string Label, string Value, bool IsBold = false, Color? ValueColor = null);

	public const double WindowWidth = 440.0;

	public const double PopupWindowWidth = 456.0;

	public static FrameworkElement ChipRow(PaywallPalette pal, PaywallPaperGlyph glyph, double tilt, Action? onClose)
	{
		Grid grid = new Grid();
		FrameworkElement frameworkElement = PaywallPaperParts.PaperChip(glyph, 40.0, tilt, 2.6);
		frameworkElement.HorizontalAlignment = HorizontalAlignment.Left;
		frameworkElement.VerticalAlignment = VerticalAlignment.Top;
		grid.Children.Add(frameworkElement);
		if (onClose != null)
		{
			GelIconButton gelIconButton = PaywallV3Parts.CloseButton(pal, onClose);
			gelIconButton.HorizontalAlignment = HorizontalAlignment.Right;
			gelIconButton.VerticalAlignment = VerticalAlignment.Top;
			gelIconButton.Tip(Strings.Common.Close);
			grid.Children.Add(gelIconButton);
		}
		return grid;
	}

	public static FrameworkElement Titles(PaywallPalette pal, string title, string? line)
	{
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 6.0
		};
		stackPanel.Children.Add(Ui.Text(title, 20.0, FontWeights.Bold, pal.Primary, TextAlignment.Left, 0, wrap: true));
		if (line != null && line.Length > 0)
		{
			stackPanel.Children.Add(Ui.Text(line, 13.0, FontWeights.Normal, pal.Secondary, TextAlignment.Left, 0, wrap: true).LineSpacing(2.0));
		}
		return stackPanel;
	}

	public static FrameworkElement Header(PaywallPalette pal, PaywallPaperGlyph glyph, double tilt, string title, string? line, Action? onClose)
	{
		return new StackPanel
		{
			Spacing = 18.0,
			Children = 
			{
				(UIElement)ChipRow(pal, glyph, tilt, onClose),
				(UIElement)Titles(pal, title, line)
			}
		};
	}

	public static FrameworkElement FactsBox(PaywallPalette pal, IReadOnlyList<Fact> facts)
	{
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 10.0
		};
		foreach (Fact fact in facts)
		{
			Grid grid = new Grid
			{
				ColumnSpacing = 32.0
			};
			grid.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = new GridLength(1.0, GridUnitType.Star)
			});
			grid.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = GridLength.Auto
			});
			TextBlock textBlock = Ui.Text(fact.Label, 13.0, FontWeights.Normal, pal.Secondary, TextAlignment.Left, 0, wrap: true);
			textBlock.VerticalAlignment = VerticalAlignment.Top;
			grid.Children.Add(textBlock);
			TextBlock textBlock2 = Ui.Text(fact.Value, 13.0, fact.IsBold ? FontWeights.Bold : FontWeights.Normal, fact.ValueColor ?? pal.Primary, TextAlignment.Left, 0, wrap: true);
			textBlock2.TextAlignment = TextAlignment.Right;
			textBlock2.HorizontalAlignment = HorizontalAlignment.Right;
			textBlock2.VerticalAlignment = VerticalAlignment.Top;
			textBlock2.MaxWidth = 260.0;
			Typography.SetNumeralAlignment(textBlock2, FontNumeralAlignment.Tabular);
			Grid.SetColumn(textBlock2, 1);
			grid.Children.Add(textBlock2);
			stackPanel.Children.Add(grid);
		}
		return Plate(pal, stackPanel, new Thickness(15.0, 13.0, 15.0, 13.0));
	}

	public static Border Plate(PaywallPalette pal, FrameworkElement content, Thickness padding)
	{
		return new Border
		{
			Child = content,
			Padding = padding,
			CornerRadius = new CornerRadius(14.0),
			Background = Ui.Brush(pal.PaywallCardSurface),
			BorderBrush = Ui.Brush(pal.PaywallCardBorder),
			BorderThickness = new Thickness(1.0)
		};
	}

	public static GelButton Button(string title, GelAppearance appearance)
	{
		return new GelButton(title, appearance, GelButton.Sizing.Normal, 100.0, null, 14.5, 46.0)
		{
			HorizontalAlignment = HorizontalAlignment.Stretch
		};
	}

	public static FrameworkElement ButtonRow(params FrameworkElement[] buttons)
	{
		Grid grid = new Grid
		{
			ColumnSpacing = 10.0
		};
		for (int i = 0; i < buttons.Length; i++)
		{
			grid.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = new GridLength(1.0, GridUnitType.Star)
			});
			Grid.SetColumn(buttons[i], i);
			grid.Children.Add(buttons[i]);
		}
		return grid;
	}

	public static FrameworkElement QuietLink(PaywallPalette pal, string title, Action action)
	{
		TextBlock item = Ui.Text(title, 12.5, FontWeights.SemiBold, pal.Secondary);
		Pressable pressable = new Pressable();
		pressable.HorizontalAlignment = HorizontalAlignment.Center;
		pressable.Background = Ui.Transparent;
		pressable.Children.Add(item);
		pressable.Click += action;
		AutomationProperties.SetName(pressable, title);
		return pressable;
	}

	public static FrameworkElement ErrorRow(PaywallPalette pal, string text)
	{
		TextBlock textBlock = Icons.Glyph("\ue7ba", 10.0, pal.ErrorText);
		textBlock.VerticalAlignment = VerticalAlignment.Top;
		textBlock.Margin = new Thickness(0.0, 2.0, 0.0, 0.0);
		TextBlock textBlock2 = Ui.Text(text, 11.0, FontWeights.Normal, pal.ErrorText, TextAlignment.Left, 0, wrap: true);
		Grid obj = new Grid
		{
			ColumnSpacing = 6.0,
			ColumnDefinitions = 
			{
				new ColumnDefinition
				{
					Width = GridLength.Auto
				},
				new ColumnDefinition
				{
					Width = new GridLength(1.0, GridUnitType.Star)
				}
			},
			Children = { (UIElement)textBlock }
		};
		Grid.SetColumn(textBlock2, 1);
		obj.Children.Add(textBlock2);
		return obj;
	}
}
