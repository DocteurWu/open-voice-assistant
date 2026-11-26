using System;
using System.Numerics;
using HeyClicky.App.Design;
using HeyClicky.App.UI;
using HeyClicky.Core.Proactive;
using Microsoft.UI.Composition;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace HeyClicky.App.Notch.Surfaces;

public static class MorningDeckHeader
{
	public const double ContentHeight = 58.0;

	public const double MinimumContentWidth = 380.0;

	public static (double W, double H) PanelSize(double collapsedWidth)
	{
		return (W: Math.Max(380.0, collapsedWidth + 220.0), H: 88.0);
	}

	public static FrameworkElement Build(int cardCount)
	{
		TextBlock textBlock = Ui.Text(MorningDeck.Weekday(DateTime.Now), 10.0, FontWeights.ExtraBold, DS.Colors.TextSecondary, TextAlignment.Center, 1);
		textBlock.CharacterSpacing = 140;
		FrameworkElement item = Ui.Shrink(Ui.Text(MorningDeck.HeaderLine(cardCount), 16.0, FontWeights.SemiBold, DS.Colors.TextPrimary, TextAlignment.Center, 1), HorizontalAlignment.Center);
		StackPanel item2 = new StackPanel
		{
			Spacing = 3.0,
			VerticalAlignment = VerticalAlignment.Center,
			Children = 
			{
				(UIElement)textBlock,
				(UIElement)item
			}
		};
		Grid words = new Grid
		{
			Height = 38.0,
			HorizontalAlignment = HorizontalAlignment.Center,
			VerticalAlignment = VerticalAlignment.Top,
			Margin = new Thickness(0.0, 38.0, 0.0, 0.0),
			Children = { (UIElement)item2 }
		};
		words.Loaded += delegate
		{
			MorningDeckPanel.Shared.TuckChanged += Tuck;
			if (MorningDeckPanel.Shared.IsTucked)
			{
				Tuck();
			}
		};
		words.Unloaded += delegate
		{
			MorningDeckPanel.Shared.TuckChanged -= Tuck;
		};
		return new Grid
		{
			Children = { (UIElement)words }
		};
		void Tuck()
		{
			bool isTucked = MorningDeckPanel.Shared.IsTucked;
			words.CenterPoint = new Vector3((float)(words.ActualWidth / 2.0), 0f, 0f);
			if (Anim.Instant)
			{
				words.Opacity = ((!isTucked) ? 1 : 0);
				words.Scale = new Vector3(isTucked ? 0.6f : 1f, isTucked ? 0.6f : 1f, 1f);
			}
			else
			{
				Compositor compositor = Ui.Compositor;
				CubicBezierEasingFunction easingFunction = compositor.CreateCubicBezierEasingFunction(new Vector2(0.42f, 0f), new Vector2(1f, 1f));
				Vector3KeyFrameAnimation vector3KeyFrameAnimation = compositor.CreateVector3KeyFrameAnimation();
				vector3KeyFrameAnimation.InsertKeyFrame(1f, new Vector3(isTucked ? 0.6f : 1f, isTucked ? 0.6f : 1f, 1f), easingFunction);
				vector3KeyFrameAnimation.Duration = TimeSpan.FromSeconds(0.14);
				vector3KeyFrameAnimation.DelayTime = TimeSpan.FromSeconds(0.03);
				if (!isTucked && words.Scale.X < 1f)
				{
					vector3KeyFrameAnimation.InsertKeyFrame(0f, words.Scale);
					vector3KeyFrameAnimation.DelayBehavior = AnimationDelayBehavior.SetInitialValueBeforeDelay;
					Anim.GrowFrom(words, vector3KeyFrameAnimation, Vector3.One);
				}
				else
				{
					vector3KeyFrameAnimation.Target = "Scale";
					words.StartAnimation(vector3KeyFrameAnimation);
				}
				ScalarKeyFrameAnimation scalarKeyFrameAnimation = compositor.CreateScalarKeyFrameAnimation();
				scalarKeyFrameAnimation.InsertKeyFrame(1f, isTucked ? 0f : 1f, easingFunction);
				scalarKeyFrameAnimation.Duration = TimeSpan.FromSeconds(0.14);
				scalarKeyFrameAnimation.DelayTime = TimeSpan.FromSeconds(0.03);
				scalarKeyFrameAnimation.Target = "Opacity";
				words.StartAnimation(scalarKeyFrameAnimation);
			}
		}
	}
}
