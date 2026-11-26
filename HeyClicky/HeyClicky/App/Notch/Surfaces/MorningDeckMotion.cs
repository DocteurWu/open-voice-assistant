using System;
using System.Numerics;
using HeyClicky.App.UI;
using Microsoft.UI.Composition;
using Microsoft.UI.Xaml;

namespace HeyClicky.App.Notch.Surfaces;

internal static class MorningDeckMotion
{
	public static void To(UIElement element, string target, float to, double seconds, CompositionEasingFunction ease)
	{
		if (Anim.Instant)
		{
			Anim.Stop(element, target);
			SetScalar(element, target, to);
			return;
		}
		ScalarKeyFrameAnimation scalarKeyFrameAnimation = Ui.Compositor.CreateScalarKeyFrameAnimation();
		scalarKeyFrameAnimation.InsertKeyFrame(1f, to, ease);
		scalarKeyFrameAnimation.Duration = TimeSpan.FromSeconds(seconds);
		scalarKeyFrameAnimation.Target = target;
		element.StartAnimation(scalarKeyFrameAnimation);
	}

	public static void To(UIElement element, string target, Vector3 to, double seconds, CompositionEasingFunction ease)
	{
		if (Anim.Instant)
		{
			Anim.Stop(element, target);
			if (target == "Translation")
			{
				element.Translation = to;
			}
			else
			{
				element.Scale = to;
			}
		}
		else
		{
			Vector3KeyFrameAnimation vector3KeyFrameAnimation = Ui.Compositor.CreateVector3KeyFrameAnimation();
			vector3KeyFrameAnimation.InsertKeyFrame(1f, to, ease);
			vector3KeyFrameAnimation.Duration = TimeSpan.FromSeconds(seconds);
			vector3KeyFrameAnimation.Target = target;
			element.StartAnimation(vector3KeyFrameAnimation);
		}
	}

	public static void ScaleTo(UIElement element, float to, double seconds, CompositionEasingFunction ease)
	{
		Vector3 vector = new Vector3(to, to, 1f);
		if (Anim.Instant)
		{
			Anim.Stop(element, "Scale");
			element.Scale = vector;
			return;
		}
		Vector3KeyFrameAnimation vector3KeyFrameAnimation = Ui.Compositor.CreateVector3KeyFrameAnimation();
		vector3KeyFrameAnimation.InsertKeyFrame(1f, vector, ease);
		vector3KeyFrameAnimation.Duration = TimeSpan.FromSeconds(seconds);
		if (vector.X > element.Scale.X + 0.0001f)
		{
			vector3KeyFrameAnimation.InsertKeyFrame(0f, element.Scale);
			Anim.GrowFrom(element, vector3KeyFrameAnimation, vector);
		}
		else
		{
			vector3KeyFrameAnimation.Target = "Scale";
			element.StartAnimation(vector3KeyFrameAnimation);
		}
	}

	private static void SetScalar(UIElement element, string target, float to)
	{
		if (target == "Rotation")
		{
			element.Rotation = to;
		}
		else
		{
			element.Opacity = to;
		}
	}
}
