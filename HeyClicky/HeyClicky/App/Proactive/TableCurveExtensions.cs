using System;
using System.Numerics;
using HeyClicky.App.Design;
using HeyClicky.Core.Proactive;
using Microsoft.UI.Composition;

namespace HeyClicky.App.Proactive;

internal static class TableCurveExtensions
{
	public static double Ease(this TableCurve curve, double t)
	{
		return curve switch
		{
			TableCurve.EaseIn => SuggestionsTableTiming.EaseIn(t), 
			TableCurve.EaseOut => SuggestionsTableTiming.EaseOut(t), 
			TableCurve.EaseInOut => SuggestionsTableTiming.EaseInOut(t), 
			TableCurve.Crumple => SuggestionsTableTiming.Crumple(t), 
			_ => Math.Clamp(t, 0.0, 1.0), 
		};
	}

	public static CompositionEasingFunction Easing(this TableCurve curve, Compositor c)
	{
		return curve switch
		{
			TableCurve.EaseIn => HeyClicky.App.Design.Easing.EaseIn(c), 
			TableCurve.EaseOut => HeyClicky.App.Design.Easing.EaseOut(c), 
			TableCurve.EaseInOut => HeyClicky.App.Design.Easing.EaseInOut(c), 
			TableCurve.Crumple => c.CreateCubicBezierEasingFunction(new Vector2(0.42f, 0f), new Vector2(0.22f, 1f)), 
			_ => c.CreateLinearEasingFunction(), 
		};
	}
}
