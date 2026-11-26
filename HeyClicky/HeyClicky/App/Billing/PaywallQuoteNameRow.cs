using System;
using Microsoft.UI.Xaml.Controls;
using Windows.Foundation;

namespace HeyClicky.App.Billing;

public sealed class PaywallQuoteNameRow : Panel
{
	private const double Gap = 6.0;

	private readonly TextBlock quote;

	private readonly TextBlock name;

	public PaywallQuoteNameRow(TextBlock quote, TextBlock name)
	{
		this.quote = quote;
		this.name = name;
		base.Children.Add(quote);
		base.Children.Add(name);
	}

	protected override Size MeasureOverride(Size available)
	{
		name.Measure(new Size(double.PositiveInfinity, available.Height));
		double width = name.DesiredSize.Width;
		double width2 = (double.IsInfinity(available.Width) ? double.PositiveInfinity : Math.Max(0.0, available.Width - width - 6.0));
		quote.Measure(new Size(width2, available.Height));
		return new Size(quote.DesiredSize.Width + 6.0 + width, Math.Max(quote.DesiredSize.Height, name.DesiredSize.Height));
	}

	protected override Size ArrangeOverride(Size final)
	{
		double width = name.DesiredSize.Width;
		double num = Math.Min(quote.DesiredSize.Width, Math.Max(0.0, final.Width - width - 6.0));
		quote.Arrange(new Rect(0.0, (final.Height - quote.DesiredSize.Height) / 2.0, num, quote.DesiredSize.Height));
		name.Arrange(new Rect(num + 6.0, (final.Height - name.DesiredSize.Height) / 2.0, width, name.DesiredSize.Height));
		return final;
	}
}
