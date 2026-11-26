using System;
using System.Numerics;
using HeyClicky.App.UI;
using Microsoft.UI.Composition;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Hosting;
using Windows.UI;

namespace HeyClicky.App.Onboarding;

internal static class OnboardingPanelGround
{
	public static FrameworkElement WithBottomFade(FrameworkElement list, double listHeight, double fadeHeight = 44.0)
	{
		Grid grid = new Grid
		{
			Children = { (UIElement)list }
		};
		Grid grid2 = new Grid
		{
			IsHitTestVisible = false
		};
		grid2.StaysLeftToRight();
		Grid obj = new Grid
		{
			Height = listHeight,
			Children = 
			{
				(UIElement)grid,
				(UIElement)grid2
			}
		};
		Compositor compositor = Ui.Compositor;
		CompositionVisualSurface surface = compositor.CreateVisualSurface();
		surface.SourceVisual = ElementCompositionPreview.GetElementVisual(list);
		ElementCompositionPreview.GetElementVisual(grid).Clip = compositor.CreateInsetClip(0f, 0f, 100000f, 100000f);
		CompositionLinearGradientBrush compositionLinearGradientBrush = compositor.CreateLinearGradientBrush();
		compositionLinearGradientBrush.StartPoint = new Vector2(0.5f, 0f);
		compositionLinearGradientBrush.EndPoint = new Vector2(0.5f, 1f);
		float offset = (float)Math.Clamp((listHeight - fadeHeight) / listHeight, 0.0, 1.0);
		compositionLinearGradientBrush.ColorStops.Add(compositor.CreateColorGradientStop(0f, Color.FromArgb(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue)));
		compositionLinearGradientBrush.ColorStops.Add(compositor.CreateColorGradientStop(offset, Color.FromArgb(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue)));
		compositionLinearGradientBrush.ColorStops.Add(compositor.CreateColorGradientStop(1f, Color.FromArgb(0, byte.MaxValue, byte.MaxValue, byte.MaxValue)));
		CompositionMaskBrush compositionMaskBrush = compositor.CreateMaskBrush();
		compositionMaskBrush.Source = compositor.CreateSurfaceBrush(surface);
		compositionMaskBrush.Mask = compositionLinearGradientBrush;
		SpriteVisual sprite = compositor.CreateSpriteVisual();
		sprite.Brush = compositionMaskBrush;
		ElementCompositionPreview.SetElementChildVisual(grid2, sprite);
		obj.SizeChanged += delegate(object _, SizeChangedEventArgs e)
		{
			Vector2 vector = new Vector2((float)e.NewSize.Width, (float)e.NewSize.Height);
			sprite.Size = vector;
			surface.SourceSize = vector;
		};
		return obj;
	}
}
