using System;
using System.Numerics;
using HeyClicky.App.Design;
using HeyClicky.App.UI;
using Microsoft.UI.Composition;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;

namespace HeyClicky.App.Proactive;

internal sealed class FacadeMotion(UIElement element)
{
	private float? rotation;

	private float? opacity;

	private Vector3? translation;

	private Vector3? scale;

	private static Compositor C => CompositionTarget.GetCompositorForCurrentThread();

	public void Rotation(float to, TableMotion motion)
	{
		if (rotation != to)
		{
			rotation = to;
			if (Jump(motion))
			{
				Anim.Stop(element, "Rotation");
				element.Rotation = to;
			}
			else
			{
				element.StartAnimation(Scalar(to, motion, "Rotation"));
			}
		}
	}

	public void Opacity(float to, TableMotion motion)
	{
		if (opacity != to)
		{
			opacity = to;
			if (Anim.Instant || motion.IsNone)
			{
				Anim.Stop(element, "Opacity");
				element.Opacity = to;
			}
			else if (Anim.ReduceMotion)
			{
				Anim.Opacity(element, to, 0.12);
			}
			else
			{
				element.StartAnimation(Scalar(to, motion, "Opacity"));
			}
		}
	}

	public void Translation(Vector3 to, TableMotion motion)
	{
		if (!(translation == to))
		{
			translation = to;
			if (Jump(motion))
			{
				Anim.Stop(element, "Translation");
				element.Translation = to;
			}
			else
			{
				element.StartAnimation(Vector(to, motion, "Translation"));
			}
		}
	}

	public void Scale(float to, TableMotion motion)
	{
		Scale(new Vector3(to, to, 1f), motion);
	}

	public void Scale(Vector3 to, TableMotion motion)
	{
		if (scale == to)
		{
			return;
		}
		scale = to;
		if (Jump(motion))
		{
			Anim.Stop(element, "Scale");
			element.Scale = to;
			return;
		}
		Vector3 vector = element.Scale;
		if (to.X > vector.X + 0.0001f || to.Y > vector.Y + 0.0001f)
		{
			Anim.GrowFrom(element, GrowKeyframes(vector, to, motion), to);
		}
		else
		{
			element.StartAnimation(Vector(to, motion, "Scale"));
		}
	}

	private static Vector3KeyFrameAnimation GrowKeyframes(Vector3 from, Vector3 to, TableMotion motion)
	{
		SwiftSpring? spring = motion.Spring;
		Vector3KeyFrameAnimation vector3KeyFrameAnimation;
		if (spring.HasValue)
		{
			SwiftSpring valueOrDefault = spring.GetValueOrDefault();
			vector3KeyFrameAnimation = SpringCurve.Scale(C, valueOrDefault, from, to);
		}
		else
		{
			vector3KeyFrameAnimation = C.CreateVector3KeyFrameAnimation();
			vector3KeyFrameAnimation.InsertKeyFrame(0f, from);
			vector3KeyFrameAnimation.InsertKeyFrame(1f, to, motion.Curve.Easing(C));
			vector3KeyFrameAnimation.Duration = TimeSpan.FromSeconds(Math.Max(0.001, motion.Seconds));
		}
		if (motion.Delay > 0.0)
		{
			vector3KeyFrameAnimation.DelayTime = TimeSpan.FromSeconds(motion.Delay);
			vector3KeyFrameAnimation.DelayBehavior = AnimationDelayBehavior.SetInitialValueBeforeDelay;
		}
		return vector3KeyFrameAnimation;
	}

	public void SetNow(Vector3? translationTo = null, float? rotationTo = null, Vector3? scaleTo = null, float? opacityTo = null)
	{
		if (translationTo.HasValue)
		{
			Vector3 valueOrDefault = translationTo.GetValueOrDefault();
			translation = valueOrDefault;
			Anim.Stop(element, "Translation");
			element.Translation = valueOrDefault;
		}
		if (rotationTo.HasValue)
		{
			float valueOrDefault2 = rotationTo.GetValueOrDefault();
			rotation = valueOrDefault2;
			Anim.Stop(element, "Rotation");
			element.Rotation = valueOrDefault2;
		}
		if (scaleTo.HasValue)
		{
			Vector3 valueOrDefault3 = scaleTo.GetValueOrDefault();
			scale = valueOrDefault3;
			Anim.Stop(element, "Scale");
			element.Scale = valueOrDefault3;
		}
		if (opacityTo.HasValue)
		{
			float valueOrDefault4 = opacityTo.GetValueOrDefault();
			opacity = valueOrDefault4;
			Anim.Stop(element, "Opacity");
			element.Opacity = valueOrDefault4;
		}
	}

	public void Forget()
	{
		rotation = (opacity = null);
		translation = (scale = null);
	}

	private static bool Jump(TableMotion motion)
	{
		if (!Anim.Instant && !motion.IsNone)
		{
			return Anim.ReduceMotion;
		}
		return true;
	}

	private static CompositionAnimation Scalar(float to, TableMotion motion, string target)
	{
		SwiftSpring? spring = motion.Spring;
		CompositionAnimation compositionAnimation;
		if (spring.HasValue)
		{
			SpringScalarNaturalMotionAnimation springScalarNaturalMotionAnimation = spring.GetValueOrDefault().Scalar(C, to);
			if (motion.Delay > 0.0)
			{
				springScalarNaturalMotionAnimation.DelayTime = TimeSpan.FromSeconds(motion.Delay);
			}
			compositionAnimation = springScalarNaturalMotionAnimation;
		}
		else
		{
			ScalarKeyFrameAnimation scalarKeyFrameAnimation = C.CreateScalarKeyFrameAnimation();
			scalarKeyFrameAnimation.InsertKeyFrame(1f, to, motion.Curve.Easing(C));
			scalarKeyFrameAnimation.Duration = TimeSpan.FromSeconds(Math.Max(0.001, motion.Seconds));
			if (motion.Delay > 0.0)
			{
				scalarKeyFrameAnimation.DelayTime = TimeSpan.FromSeconds(motion.Delay);
				scalarKeyFrameAnimation.DelayBehavior = AnimationDelayBehavior.SetInitialValueBeforeDelay;
			}
			compositionAnimation = scalarKeyFrameAnimation;
		}
		compositionAnimation.Target = target;
		return compositionAnimation;
	}

	private static CompositionAnimation Vector(Vector3 to, TableMotion motion, string target)
	{
		SwiftSpring? spring = motion.Spring;
		CompositionAnimation compositionAnimation;
		if (spring.HasValue)
		{
			SpringVector3NaturalMotionAnimation springVector3NaturalMotionAnimation = spring.GetValueOrDefault().Vector3(C, to);
			if (motion.Delay > 0.0)
			{
				springVector3NaturalMotionAnimation.DelayTime = TimeSpan.FromSeconds(motion.Delay);
			}
			compositionAnimation = springVector3NaturalMotionAnimation;
		}
		else
		{
			Vector3KeyFrameAnimation vector3KeyFrameAnimation = C.CreateVector3KeyFrameAnimation();
			vector3KeyFrameAnimation.InsertKeyFrame(1f, to, motion.Curve.Easing(C));
			vector3KeyFrameAnimation.Duration = TimeSpan.FromSeconds(Math.Max(0.001, motion.Seconds));
			if (motion.Delay > 0.0)
			{
				vector3KeyFrameAnimation.DelayTime = TimeSpan.FromSeconds(motion.Delay);
				vector3KeyFrameAnimation.DelayBehavior = AnimationDelayBehavior.SetInitialValueBeforeDelay;
			}
			compositionAnimation = vector3KeyFrameAnimation;
		}
		compositionAnimation.Target = target;
		return compositionAnimation;
	}
}
