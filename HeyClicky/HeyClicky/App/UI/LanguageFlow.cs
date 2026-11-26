using HeyClicky.Contracts;
using Microsoft.UI.Xaml;
using Windows.Foundation;

namespace HeyClicky.App.UI;

public static class LanguageFlow
{
	public static T FollowsAppLanguage<T>(this T element) where T : FrameworkElement
	{
		element.FlowDirection = (Loc.IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight);
		return element;
	}

	public static T StaysLeftToRight<T>(this T element) where T : FrameworkElement
	{
		element.FlowDirection = FlowDirection.LeftToRight;
		return element;
	}

	public static Rect BoundsIn(this FrameworkElement element, UIElement? ancestor)
	{
		return element.TransformToVisual(ancestor).TransformBounds(new Rect(0.0, 0.0, element.ActualWidth, element.ActualHeight));
	}
}
