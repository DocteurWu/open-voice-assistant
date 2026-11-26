using HeyClicky.App.Design;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Automation.Peers;
using Microsoft.UI.Xaml.Controls;
using Windows.UI;

namespace HeyClicky.App.UI;

public static class ClickyDottedSurface
{
	public const double DotSpacing = 16.0;

	public const double DotRadius = 1.1;

	public const double CornerRadius = 18.0;

	public const double BorderLineWidth = 0.5;

	public static Color Ground(bool dark)
	{
		if (!dark)
		{
			return DS.Hex(16448511u);
		}
		return DS.Hex(2040621u);
	}

	public static Color Dots(bool dark)
	{
		if (!dark)
		{
			return DS.Black(0.06);
		}
		return DS.White(0.07);
	}

	public static Color Border(bool dark)
	{
		if (!dark)
		{
			return DS.Black(0.12);
		}
		return DS.White(0.1);
	}

	public static FrameworkElement PanelBackground(double cornerRadius = 14.0)
	{
		return Ground(dark: true, cornerRadius);
	}

	public static FrameworkElement Ground(bool dark, double cornerRadius = 18.0, double borderLineWidth = 0.5)
	{
		Grid obj = new Grid
		{
			CornerRadius = new CornerRadius(cornerRadius),
			Background = Ui.Brush(Ground(dark)),
			IsHitTestVisible = false,
			Children = 
			{
				(UIElement)new ClickyDotGrid(Dots(dark), cornerRadius),
				(UIElement)new Border
				{
					CornerRadius = new CornerRadius(cornerRadius),
					BorderBrush = Ui.Brush(Border(dark)),
					BorderThickness = new Thickness(borderLineWidth),
					IsHitTestVisible = false
				}
			}
		};
		AutomationProperties.SetAccessibilityView(obj, AccessibilityView.Raw);
		return obj;
	}
}
