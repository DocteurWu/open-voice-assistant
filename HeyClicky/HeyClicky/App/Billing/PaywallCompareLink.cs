using System;
using System.Numerics;
using HeyClicky.App.UI;
using HeyClicky.Contracts;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;

namespace HeyClicky.App.Billing;

public sealed class PaywallCompareLink : Pressable
{
	private readonly TextBlock chevron;

	public PaywallCompareLink(PaywallPalette pal, bool isOpen, Action toggle)
	{
		base.VerticalAlignment = VerticalAlignment.Center;
		base.Background = Ui.Transparent;
		chevron = Icons.Glyph("\ue70d", 9.5, pal.PaywallLink);
		chevron.FontWeight = FontWeights.Bold;
		chevron.VerticalAlignment = VerticalAlignment.Center;
		chevron.Rotation = (isOpen ? 180 : 0);
		chevron.SizeChanged += delegate(object _, SizeChangedEventArgs e)
		{
			chevron.CenterPoint = new Vector3((float)(e.NewSize.Width / 2.0), (float)(e.NewSize.Height / 2.0), 0f);
		};
		TextBlock textBlock = Ui.Text(Strings.Billing.ComparePlans, 13.0, FontWeights.SemiBold, pal.PaywallLink);
		textBlock.VerticalAlignment = VerticalAlignment.Center;
		StackPanel stackPanel = Ui.H(5.0, textBlock, chevron);
		stackPanel.VerticalAlignment = VerticalAlignment.Center;
		stackPanel.Padding = new Thickness(0.0, 4.0, 0.0, 4.0);
		base.Children.Add(stackPanel);
		base.Click += toggle;
		Describe(isOpen);
	}

	public void SetOpen(bool isOpen)
	{
		Describe(isOpen);
		Anim.Rotate(chevron, isOpen ? 180 : 0, Anim.ReduceMotion ? 0.12 : 0.28, Anim.ReduceMotion ? null : PaywallPaperParts.ExpandCurve());
	}

	private void Describe(bool isOpen)
	{
		AutomationProperties.SetName(this, isOpen ? Strings.Billing.ComparePlansShown : Strings.Billing.ComparePlansHidden);
	}
}
