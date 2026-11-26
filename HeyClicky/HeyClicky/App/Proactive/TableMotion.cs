using System;
using HeyClicky.App.Design;

namespace HeyClicky.App.Proactive;

internal readonly record struct TableMotion(SwiftSpring? Spring, double Seconds, TableCurve Curve, double Delay = 0.0)
{
	public bool IsNone
	{
		get
		{
			if (!Spring.HasValue)
			{
				return Seconds <= 0.0;
			}
			return false;
		}
	}

	public double Duration
	{
		get
		{
			double delay = Delay;
			double num;
			if (!IsNone)
			{
				SwiftSpring? spring = Spring;
				if (spring.HasValue)
				{
					SwiftSpring valueOrDefault = spring.GetValueOrDefault();
					num = SpringCurve.SettleSeconds(valueOrDefault, 1.0, 0.0, 0.001);
				}
				else
				{
					num = Seconds;
				}
			}
			else
			{
				num = 0.0;
			}
			return delay + num;
		}
	}

	public static readonly TableMotion None;

	public static TableMotion SpringOf(double response, double damping)
	{
		return new TableMotion(new SwiftSpring(response, damping), 0.0, TableCurve.Linear);
	}

	public static TableMotion EaseIn(double seconds)
	{
		return new TableMotion(null, seconds, TableCurve.EaseIn);
	}

	public static TableMotion EaseOut(double seconds)
	{
		return new TableMotion(null, seconds, TableCurve.EaseOut);
	}

	public static TableMotion EaseInOut(double seconds)
	{
		return new TableMotion(null, seconds, TableCurve.EaseInOut);
	}

	public TableMotion After(double delay)
	{
		return this with
		{
			Delay = delay
		};
	}

	public double Progress(double t)
	{
		if (IsNone)
		{
			return 1.0;
		}
		t -= Delay;
		if (t <= 0.0)
		{
			return 0.0;
		}
		SwiftSpring? spring = Spring;
		if (spring.HasValue)
		{
			SwiftSpring valueOrDefault = spring.GetValueOrDefault();
			return 1.0 - SpringCurve.Basis(valueOrDefault, t).A;
		}
		return Curve.Ease(Math.Min(1.0, t / Seconds));
	}
}
