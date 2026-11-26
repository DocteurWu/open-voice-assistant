using System;
using System.Collections.Generic;
using HeyClicky.App.Design;
using HeyClicky.App.UI;
using HeyClicky.Contracts;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;

namespace HeyClicky.App.Billing;

public sealed class PaywallIntervalSwitch : Grid
{
	private readonly PaywallPalette pal;

	private readonly Action<string> choose;

	private readonly Dictionary<string, (GelSurface Gel, TextBlock Label, TextBlock? Badge, Border? BadgeFill)> segments = new Dictionary<string, (GelSurface, TextBlock, TextBlock, Border)>();

	public string Selected { get; private set; }

	public PaywallIntervalSwitch(PaywallPalette palette, string selected, string? savingsLabel, Action<string> choose)
	{
		pal = palette;
		this.choose = choose;
		Selected = selected;
		StackPanel stackPanel = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Spacing = 4.0
		};
		stackPanel.Children.Add(Segment("year", Strings.Billing.Yearly, savingsLabel));
		stackPanel.Children.Add(Segment("month", Strings.Billing.Monthly, null));
		base.Children.Add(new Border
		{
			Child = stackPanel,
			Padding = new Thickness(3.0),
			CornerRadius = new CornerRadius(100.0),
			Background = Ui.Brush(pal.BenefitSurface),
			BorderBrush = Ui.Brush(pal.BenefitBorder),
			BorderThickness = new Thickness(0.5)
		}.Capsule());
		base.HorizontalAlignment = HorizontalAlignment.Right;
		base.VerticalAlignment = VerticalAlignment.Center;
		Paint(animated: false);
	}

	private FrameworkElement Segment(string interval, string label, string? badge)
	{
		GelSurface gelSurface = new GelSurface(GelAppearance.PrimaryBlue, 100.0);
		StackPanel stackPanel = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Spacing = 5.0,
			Padding = new Thickness(12.0, 6.0, 12.0, 6.0),
			VerticalAlignment = VerticalAlignment.Center
		};
		TextBlock textBlock = Ui.Text(label, 11.5, FontWeights.SemiBold, pal.Primary);
		stackPanel.Children.Add(textBlock.Center());
		TextBlock textBlock2 = null;
		Border border = null;
		if (badge != null)
		{
			Grid grid = new Grid
			{
				VerticalAlignment = VerticalAlignment.Center
			};
			border = new Border
			{
				CornerRadius = new CornerRadius(100.0)
			}.Capsule();
			grid.Children.Add(border);
			textBlock2 = Ui.Text(badge, 9.5, FontWeights.ExtraBold, pal.Accent);
			grid.Children.Add(textBlock2.Pad(6.0, 2.5, 6.0, 2.5));
			stackPanel.Children.Add(grid);
		}
		Pressable pressable = new Pressable();
		pressable.Children.Add(gelSurface);
		pressable.Children.Add(stackPanel);
		pressable.Click += delegate
		{
			Pick(interval);
		};
		AutomationProperties.SetName(pressable, label);
		segments[interval] = (gelSurface, textBlock, textBlock2, border);
		return pressable;
	}

	private void Pick(string interval)
	{
		if (!(Selected == interval))
		{
			Selected = interval;
			Sounds.Play((interval == "year") ? "skill-up" : "skill-down", 0.18);
			Paint(animated: true);
			choose(interval);
		}
	}

	private void Paint(bool animated)
	{
		SwiftSpring spring = new SwiftSpring(0.3, 0.8);
		foreach (KeyValuePair<string, (GelSurface, TextBlock, TextBlock, Border)> segment in segments)
		{
			segment.Deconstruct(out var key, out var value);
			string text = key;
			(GelSurface, TextBlock, TextBlock, Border) tuple = value;
			bool flag = text == Selected;
			if (animated && !Anim.ReduceMotion)
			{
				Anim.OpacitySpring(tuple.Item1, flag ? 1 : 0, spring);
			}
			else
			{
				Anim.Stop(tuple.Item1, "Opacity");
				tuple.Item1.Opacity = (flag ? 1 : 0);
			}
			tuple.Item2.Foreground = Ui.Brush(flag ? pal.ActionInk : pal.Primary.WithAlpha(0.6));
			TextBlock item = tuple.Item3;
			if ((object)item != null)
			{
				item.Foreground = Ui.Brush(flag ? pal.ActionInk : pal.Accent);
			}
			Border item2 = tuple.Item4;
			if ((object)item2 != null)
			{
				item2.Background = Ui.Brush(flag ? pal.ActionInk.WithAlpha(0.12) : pal.Accent.WithAlpha(0.12));
			}
		}
	}
}
