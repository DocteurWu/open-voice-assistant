using Microsoft.UI.Xaml;

namespace HeyClicky.App.Billing;

public interface IStepCard
{
	FrameworkElement Header { get; }

	UIElement Body { get; }
}
