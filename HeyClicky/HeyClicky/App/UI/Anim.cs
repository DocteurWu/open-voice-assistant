using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using HeyClicky.App.Design;
using Microsoft.UI.Composition;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;

namespace HeyClicky.App.UI;

public static class Anim
{
	private const double ReducedFadeSeconds = 0.12;

	private static Compositor C => CompositionTarget.GetCompositorForCurrentThread();

	public static bool Instant { get; set; }

	public static bool ReduceMotion => MotionPreference.Reduced;

	private static bool Jump
	{
		get
		{
			if (!Instant)
			{
				return ReduceMotion;
			}
			return true;
		}
	}

	public static void ScaleSpring(UIElement e, float to, SwiftSpring spring, Vector3? center = null)
	{
		if (Jump)
		{
			if (center.HasValue)
			{
				Vector3 valueOrDefault = center.GetValueOrDefault();
				e.CenterPoint = valueOrDefault;
			}
			Stop(e, "Scale");
			e.Scale = new Vector3(to, to, 1f);
			return;
		}
		if (center.HasValue)
		{
			Vector3 valueOrDefault2 = center.GetValueOrDefault();
			e.CenterPoint = valueOrDefault2;
		}
		Vector3 vector = new Vector3(to, to, 1f);
		if (GrowsPastDrawnScale(e, vector, out var drawnScale))
		{
			GrowFrom(e, SpringCurve.Scale(C, spring, drawnScale, vector), vector);
		}
		else
		{
			e.StartAnimation(Target(spring.Vector3(C, vector), "Scale"));
		}
	}

	private static bool GrowsPastDrawnScale(UIElement element, Vector3 endScale, out Vector3 drawnScale)
	{
		drawnScale = element.Scale;
		if (!(endScale.X > drawnScale.X + 0.0001f))
		{
			return endScale.Y > drawnScale.Y + 0.0001f;
		}
		return true;
	}

	internal static void GrowFrom(UIElement element, Vector3KeyFrameAnimation grow, Vector3 end)
	{
		grow.Target = "Scale";
		element.Scale = end;
		element.StartAnimation(grow);
	}

	public static void OpacitySpring(UIElement e, float to, SwiftSpring spring)
	{
		if (Instant)
		{
			Stop(e, "Opacity");
			e.Opacity = to;
		}
		else if (ReduceMotion)
		{
			Opacity(e, to, 0.12);
		}
		else
		{
			e.StartAnimation(Target(spring.Scalar(C, to), "Opacity"));
		}
	}

	public static void TranslationSpring(UIElement e, Vector3 to, SwiftSpring spring)
	{
		if (Jump)
		{
			Stop(e, "Translation");
			e.Translation = to;
		}
		else
		{
			e.StartAnimation(Target(spring.Vector3(C, to), "Translation"));
		}
	}

	public static void Scale(UIElement e, float to, double seconds, CompositionEasingFunction? easing = null, Vector3? center = null)
	{
		if (Jump)
		{
			if (center.HasValue)
			{
				Vector3 valueOrDefault = center.GetValueOrDefault();
				e.CenterPoint = valueOrDefault;
			}
			Stop(e, "Scale");
			e.Scale = new Vector3(to, to, 1f);
			return;
		}
		if (center.HasValue)
		{
			Vector3 valueOrDefault2 = center.GetValueOrDefault();
			e.CenterPoint = valueOrDefault2;
		}
		Vector3 vector = new Vector3(to, to, 1f);
		Vector3KeyFrameAnimation vector3KeyFrameAnimation = C.CreateVector3KeyFrameAnimation();
		vector3KeyFrameAnimation.InsertKeyFrame(1f, vector, easing ?? Easing.EaseOut(C));
		vector3KeyFrameAnimation.Duration = TimeSpan.FromSeconds(seconds);
		if (GrowsPastDrawnScale(e, vector, out var drawnScale))
		{
			vector3KeyFrameAnimation.InsertKeyFrame(0f, drawnScale);
			GrowFrom(e, vector3KeyFrameAnimation, vector);
		}
		else
		{
			vector3KeyFrameAnimation.Target = "Scale";
			e.StartAnimation(vector3KeyFrameAnimation);
		}
	}

	public static void Opacity(UIElement e, float to, double seconds, CompositionEasingFunction? easing = null, double delay = 0.0)
	{
		if (Instant)
		{
			Stop(e, "Opacity");
			e.Opacity = to;
			return;
		}
		if (ReduceMotion)
		{
			seconds = Math.Min(seconds, 0.12);
		}
		ScalarKeyFrameAnimation scalarKeyFrameAnimation = C.CreateScalarKeyFrameAnimation();
		scalarKeyFrameAnimation.InsertKeyFrame(1f, to, easing ?? Easing.EaseOut(C));
		scalarKeyFrameAnimation.Duration = TimeSpan.FromSeconds(Math.Max(seconds, 0.001));
		if (delay > 0.0)
		{
			scalarKeyFrameAnimation.DelayTime = TimeSpan.FromSeconds(delay);
			scalarKeyFrameAnimation.DelayBehavior = AnimationDelayBehavior.SetInitialValueBeforeDelay;
		}
		scalarKeyFrameAnimation.Target = "Opacity";
		e.StartAnimation(scalarKeyFrameAnimation);
	}

	public static void ReducedMotionFade(UIElement e, float to, double seconds)
	{
		if (Instant)
		{
			Stop(e, "Opacity");
			e.Opacity = to;
			return;
		}
		ScalarKeyFrameAnimation scalarKeyFrameAnimation = C.CreateScalarKeyFrameAnimation();
		scalarKeyFrameAnimation.InsertKeyFrame(1f, to, Easing.EaseOut(C));
		scalarKeyFrameAnimation.Duration = TimeSpan.FromSeconds(Math.Max(seconds, 0.001));
		scalarKeyFrameAnimation.Target = "Opacity";
		e.StartAnimation(scalarKeyFrameAnimation);
	}

	public static void Translate(UIElement e, Vector3 to, double seconds, CompositionEasingFunction? easing = null)
	{
		if (Jump)
		{
			Stop(e, "Translation");
			e.Translation = to;
			return;
		}
		Vector3KeyFrameAnimation vector3KeyFrameAnimation = C.CreateVector3KeyFrameAnimation();
		vector3KeyFrameAnimation.InsertKeyFrame(1f, to, easing ?? Easing.EaseOut(C));
		vector3KeyFrameAnimation.Duration = TimeSpan.FromSeconds(seconds);
		vector3KeyFrameAnimation.Target = "Translation";
		e.StartAnimation(vector3KeyFrameAnimation);
	}

	public static void Rotate(UIElement e, float degrees, double seconds, CompositionEasingFunction? easing = null)
	{
		if (Jump)
		{
			Stop(e, "Rotation");
			e.Rotation = degrees;
			return;
		}
		ScalarKeyFrameAnimation scalarKeyFrameAnimation = C.CreateScalarKeyFrameAnimation();
		scalarKeyFrameAnimation.InsertKeyFrame(1f, degrees, easing ?? Easing.EaseOut(C));
		scalarKeyFrameAnimation.Duration = TimeSpan.FromSeconds(seconds);
		scalarKeyFrameAnimation.Target = "Rotation";
		e.StartAnimation(scalarKeyFrameAnimation);
	}

	public static void LoopScalar(UIElement e, string target, double period, Func<double, float> f, int samples = 48, double phaseOffset = 0.0)
	{
		if (ReduceMotion && !Instant)
		{
			float num = f(phaseOffset);
			Stop(e, target);
			if (target == "Opacity")
			{
				e.Opacity = num;
			}
			else if (target == "Rotation")
			{
				e.Rotation = num;
			}
			return;
		}
		ScalarKeyFrameAnimation scalarKeyFrameAnimation = C.CreateScalarKeyFrameAnimation();
		LinearEasingFunction easingFunction = C.CreateLinearEasingFunction();
		for (int i = 0; i <= samples; i++)
		{
			double num2 = (double)i / (double)samples;
			scalarKeyFrameAnimation.InsertKeyFrame((float)num2, f(num2 * period + phaseOffset), easingFunction);
		}
		scalarKeyFrameAnimation.Duration = TimeSpan.FromSeconds(period);
		scalarKeyFrameAnimation.IterationBehavior = AnimationIterationBehavior.Forever;
		scalarKeyFrameAnimation.Target = target;
		e.StartAnimation(scalarKeyFrameAnimation);
	}

	public static void LoopVector3(UIElement e, string target, double period, Func<double, Vector3> f, int samples = 48, double phaseOffset = 0.0)
	{
		if (ReduceMotion && !Instant)
		{
			Vector3 vector = f(phaseOffset);
			Stop(e, target);
			if (target == "Translation")
			{
				e.Translation = vector;
			}
			else if (target == "Scale")
			{
				e.Scale = vector;
			}
			return;
		}
		Vector3KeyFrameAnimation vector3KeyFrameAnimation = C.CreateVector3KeyFrameAnimation();
		LinearEasingFunction easingFunction = C.CreateLinearEasingFunction();
		for (int i = 0; i <= samples; i++)
		{
			double num = (double)i / (double)samples;
			vector3KeyFrameAnimation.InsertKeyFrame((float)num, f(num * period + phaseOffset), easingFunction);
		}
		vector3KeyFrameAnimation.Duration = TimeSpan.FromSeconds(period);
		vector3KeyFrameAnimation.IterationBehavior = AnimationIterationBehavior.Forever;
		vector3KeyFrameAnimation.Target = target;
		e.StartAnimation(vector3KeyFrameAnimation);
	}

	public static void KeyframesScalar(UIElement e, string target, IReadOnlyList<(float value, double seconds)> frames, Func<float, float>? map = null)
	{
		if (Jump && frames.Count > 0)
		{
			float item = frames[frames.Count - 1].value;
			float num = map?.Invoke(item) ?? item;
			Stop(e, target);
			if (target == "Opacity")
			{
				e.Opacity = num;
			}
			else if (target == "Rotation")
			{
				e.Rotation = num;
			}
			return;
		}
		double num2 = frames.Sum(((float value, double seconds) f) => f.seconds);
		if (num2 <= 0.0)
		{
			return;
		}
		ScalarKeyFrameAnimation scalarKeyFrameAnimation = C.CreateScalarKeyFrameAnimation();
		CubicBezierEasingFunction easingFunction = Easing.EaseInOut(C);
		double num3 = 0.0;
		foreach (var frame in frames)
		{
			float item2 = frame.value;
			double item3 = frame.seconds;
			num3 += item3;
			scalarKeyFrameAnimation.InsertKeyFrame((float)(num3 / num2), map?.Invoke(item2) ?? item2, easingFunction);
		}
		scalarKeyFrameAnimation.Duration = TimeSpan.FromSeconds(num2);
		scalarKeyFrameAnimation.Target = target;
		e.StartAnimation(scalarKeyFrameAnimation);
	}

	public static void Stop(UIElement e, string target)
	{
		ScalarKeyFrameAnimation scalarKeyFrameAnimation = C.CreateScalarKeyFrameAnimation();
		scalarKeyFrameAnimation.Target = target;
		try
		{
			e.StopAnimation(scalarKeyFrameAnimation);
		}
		catch
		{
		}
	}

	private static T Target<T>(T a, string target) where T : CompositionAnimation
	{
		a.Target = target;
		return a;
	}

	public static void ScaleUpFrom(UIElement e, float from, SwiftSpring spring, Vector3? center = null)
	{
		if (center.HasValue)
		{
			Vector3 valueOrDefault = center.GetValueOrDefault();
			e.CenterPoint = valueOrDefault;
		}
		if (Jump)
		{
			Stop(e, "Scale");
			e.Scale = Vector3.One;
		}
		else
		{
			GrowFrom(e, SpringCurve.Scale(C, spring, from, 1f), Vector3.One);
		}
	}

	public static void IslandContentIn(FrameworkElement e)
	{
		e.Opacity = 0.0;
		if (e.ActualWidth > 0.0)
		{
			Run();
		}
		else
		{
			e.SizeChanged += OnSize;
		}
		void OnSize(object s, SizeChangedEventArgs a)
		{
			e.SizeChanged -= OnSize;
			Run();
		}
		void Run()
		{
			e.CenterPoint = new Vector3((float)(e.ActualWidth / 2.0), 0f, 0f);
			SwiftSpring islandContent = NotchSprings.IslandContent;
			TimeSpan delayTime = TimeSpan.FromSeconds(0.06);
			if (Jump)
			{
				Stop(e, "Scale");
				e.Scale = Vector3.One;
			}
			else
			{
				Vector3KeyFrameAnimation vector3KeyFrameAnimation = SpringCurve.Scale(C, islandContent, 0.6f, 1f);
				vector3KeyFrameAnimation.DelayTime = delayTime;
				vector3KeyFrameAnimation.DelayBehavior = AnimationDelayBehavior.SetInitialValueBeforeDelay;
				GrowFrom(e, vector3KeyFrameAnimation, Vector3.One);
			}
			if (Instant)
			{
				Stop(e, "Opacity");
				e.Opacity = 1.0;
			}
			else if (ReduceMotion)
			{
				Opacity(e, 1f, 0.12);
			}
			else
			{
				SpringScalarNaturalMotionAnimation springScalarNaturalMotionAnimation = islandContent.Scalar(C, 1f);
				springScalarNaturalMotionAnimation.DelayTime = delayTime;
				springScalarNaturalMotionAnimation.Target = "Opacity";
				e.StartAnimation(springScalarNaturalMotionAnimation);
			}
		}
	}

	public static void IslandContentOut(FrameworkElement e)
	{
		e.CenterPoint = new Vector3((float)(e.ActualWidth / 2.0), 0f, 0f);
		double seconds = 0.16;
		if (!ReduceMotion)
		{
			Scale(e, 0.6f, seconds, Easing.EaseIn(C));
		}
		Opacity(e, 0f, seconds, Easing.EaseIn(C));
	}

	public static double NotchTabsOut(FrameworkElement e, SwiftSpring spring)
	{
		e.CenterPoint = new Vector3((float)(e.ActualWidth / 2.0), 0f, 0f);
		if (Instant)
		{
			Stop(e, "Opacity");
			e.Opacity = 0.0;
			return 0.0;
		}
		if (ReduceMotion)
		{
			Opacity(e, 0f, 0.12);
			return 0.12;
		}
		Vector3KeyFrameAnimation vector3KeyFrameAnimation = SpringCurve.Scale(C, spring, 1f, 0.3f);
		vector3KeyFrameAnimation.Target = "Scale";
		ScalarKeyFrameAnimation scalarKeyFrameAnimation = C.CreateScalarKeyFrameAnimation();
		LinearEasingFunction easingFunction = C.CreateLinearEasingFunction();
		double totalSeconds = vector3KeyFrameAnimation.Duration.TotalSeconds;
		foreach (var item3 in SpringCurve.Samples(totalSeconds))
		{
			float item = item3.Progress;
			double item2 = item3.Seconds;
			double num = ((item >= 1f) ? 1.0 : (1.0 - SpringCurve.Basis(spring, item2).A));
			float value = (float)(1.0 - Math.Clamp((num - 0.6499999761581421) / 0.3500000238418579, 0.0, 1.0));
			scalarKeyFrameAnimation.InsertKeyFrame(item, value, easingFunction);
		}
		scalarKeyFrameAnimation.Duration = vector3KeyFrameAnimation.Duration;
		scalarKeyFrameAnimation.Target = "Opacity";
		e.StartAnimation(vector3KeyFrameAnimation);
		e.StartAnimation(scalarKeyFrameAnimation);
		return totalSeconds;
	}

	public static void ContentBack(FrameworkElement e, SwiftSpring spring)
	{
		e.CenterPoint = new Vector3((float)(e.ActualWidth / 2.0), 0f, 0f);
		ScaleSpring(e, 1f, spring);
		OpacitySpring(e, 1f, spring);
	}
}
