using System;

namespace HeyClicky.Core.Proactive;

public static class SuggestionsTableTiming
{
	public static double Curve(double x1, double y1, double x2, double y2, double t)
	{
		if (t <= 0.0)
		{
			return 0.0;
		}
		if (t >= 1.0)
		{
			return 1.0;
		}
		double num = t;
		for (int i = 0; i < 8; i++)
		{
			double num2 = Bezier(x1, x2, num) - t;
			double num3 = BezierSlope(x1, x2, num);
			if (Math.Abs(num2) < 1E-06)
			{
				return Bezier(y1, y2, num);
			}
			if (Math.Abs(num3) < 1E-06)
			{
				break;
			}
			num -= num2 / num3;
		}
		double num4 = 0.0;
		double num5 = 1.0;
		num = t;
		for (int j = 0; j < 30; j++)
		{
			double num6 = Bezier(x1, x2, num);
			if (Math.Abs(num6 - t) < 1E-07)
			{
				break;
			}
			if (num6 < t)
			{
				num4 = num;
			}
			else
			{
				num5 = num;
			}
			num = (num4 + num5) / 2.0;
		}
		return Bezier(y1, y2, num);
	}

	private static double Bezier(double p1, double p2, double s)
	{
		return 3.0 * (1.0 - s) * (1.0 - s) * s * p1 + 3.0 * (1.0 - s) * s * s * p2 + s * s * s;
	}

	private static double BezierSlope(double p1, double p2, double s)
	{
		return 3.0 * (1.0 - s) * (1.0 - s) * p1 + 6.0 * (1.0 - s) * s * (p2 - p1) + 3.0 * s * s * (1.0 - p2);
	}

	public static double EaseIn(double t)
	{
		return Curve(0.42, 0.0, 1.0, 1.0, t);
	}

	public static double EaseOut(double t)
	{
		return Curve(0.0, 0.0, 0.58, 1.0, t);
	}

	public static double EaseInOut(double t)
	{
		return Curve(0.42, 0.0, 0.58, 1.0, t);
	}

	public static double Crumple(double t)
	{
		return Curve(0.42, 0.0, 0.22, 1.0, t);
	}
}
