using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace HeyClicky.App.Billing;

public sealed class BillingPopupCard : StackPanel, IScrollableCard, IStepCard
{
	public FrameworkElement Header { get; }

	public ScrollableCardBody ScrollBody { get; }

	UIElement IStepCard.Body => ScrollBody;

	public BillingPopupCard(FrameworkElement header, FrameworkElement body)
	{
		base.Spacing = 16.0;
		Header = header;
		ScrollBody = new ScrollableCardBody(body);
		base.Children.Add(header);
		base.Children.Add(ScrollBody);
	}
}
