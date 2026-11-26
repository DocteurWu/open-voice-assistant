using System;

namespace HeyClicky;

public static class TimingCurve
{
	public static double EaseInEaseOut(double t)
	{
		return Bezier(0.42, 0.0, 0.58, 1.0, t);
	}

	public static double Bezier(double x1, double y1, double x2, double y2, double x)
	{
		if (x <= 0.0)
		{
			return 0.0;
		}
		if (x >= 1.0)
		{
			return 1.0;
		}
		double cx = 3.0 * x1;
		double bx = 3.0 * (x2 - x1) - cx;
		double ax = 1.0 - cx - bx;
		double cy = 3.0 * y1;
		double by = 3.0 * (y2 - y1) - cy;
		double ay = 1.0 - cy - by;
		double num = x;
		for (int i = 0; i < 8; i++)
		{
			double num2 = X(num) - x;
			if (Math.Abs(num2) < 1E-07)
			{
				return Y(num);
			}
			double num3 = dX(num);
			if (Math.Abs(num3) < 1E-06)
			{
				break;
			}
			num -= num2 / num3;
		}
		double num4 = 0.0;
		double num5 = 1.0;
		num = x;
		for (int j = 0; j < 40; j++)
		{
			if (!(num4 < num5))
			{
				break;
			}
			double num6 = X(num);
			if (Math.Abs(num6 - x) < 1E-07)
			{
				break;
			}
			if (x > num6)
			{
				num4 = num;
			}
			else
			{
				num5 = num;
			}
			num = (num4 + num5) / 2.0;
		}
		return Y(num);
		double X(double u)
		{
			return ((ax * u + bx) * u + cx) * u;
		}
		double Y(double u)
		{
			return ((ay * u + by) * u + cy) * u;
		}
		double dX(double u)
		{
			return (3.0 * ax * u + 2.0 * bx) * u + cx;
		}
	}
}
