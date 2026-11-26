using System;
using System.Collections.Generic;

namespace HeyClicky;

public sealed class ScreenScrollMotion
{
	public readonly record struct Step(double Seconds, PointD Position);

	public sealed record Plan(PointD Aim, IReadOnlyList<Step> Steps);

	private struct Axis
	{
		public double LineOrigin;

		public double LineSpeed;

		public double Position;

		public double Speed;
	}

	public const double Pull = 5.6;

	public const double Damping = 0.7;

	public const double MeasureInterval = 1.0 / 60.0;

	public const double HoldSeconds = 0.06;

	public const double LongestLead = 0.11;

	public const double FarthestAim = 160.0;

	public const double LeastLeadShare = 0.7;

	public const double FastSpeed = 800.0;

	public const double LongestTrailLead = 0.09;

	public const int FitFrames = 5;

	public const double FitSeconds = 0.1;

	public const double LongestGapSeconds = 0.06;

	public static readonly IReadOnlyList<double> StepSeconds = new _003C_003Ez__ReadOnlyArray<double>(new double[23]
	{
		0.0,
		1.0 / 240.0,
		1.0 / 120.0,
		0.0125,
		1.0 / 60.0,
		0.025,
		1.0 / 30.0,
		0.045,
		0.06,
		0.08,
		0.11,
		0.15,
		0.2,
		0.26,
		0.34,
		0.44,
		0.56,
		0.7,
		0.9,
		1.15,
		1.45,
		1.8,
		2.2
	});

	private Axis x;

	private Axis y;

	private double lineTime;

	private double lineEnd;

	private double planTime;

	private readonly List<(double Time, double X, double Y)> measurements = new List<(double, double, double)>();

	public ScreenScrollMotion(PointD position, double time)
	{
		Place(position, time);
	}

	public PointD PositionAt(double time)
	{
		return new PointD(State(x, time).Position, State(y, time).Position);
	}

	public PointD VelocityAt(double time)
	{
		return new PointD(State(x, time).Speed, State(y, time).Speed);
	}

	public void Place(PointD position, double time)
	{
		measurements.Clear();
		x = new Axis
		{
			LineOrigin = position.X,
			Position = position.X
		};
		y = new Axis
		{
			LineOrigin = position.Y,
			Position = position.Y
		};
		lineTime = time;
		lineEnd = time;
		planTime = time;
	}

	public Plan Follow(PointD measured, double frameTime, PointD pageVelocity, double now)
	{
		(double, double) tuple = State(x, now);
		(double, double) tuple2 = State(y, now);
		x.Position = tuple.Item1;
		x.Speed = tuple.Item2;
		y.Position = tuple2.Item1;
		y.Speed = tuple2.Item2;
		planTime = now;
		if (pageVelocity.X == 0.0 && pageVelocity.Y == 0.0)
		{
			measurements.Clear();
			measurements.Add((frameTime, measured.X, measured.Y));
			x.LineOrigin = measured.X;
			x.LineSpeed = 0.0;
			y.LineOrigin = measured.Y;
			y.LineSpeed = 0.0;
			lineTime = now;
			lineEnd = now;
			return PlanFrom(measured, now);
		}
		if (measurements.Count > 0)
		{
			List<(double Time, double X, double Y)> list = measurements;
			if (!(frameTime - list[list.Count - 1].Time > 0.06))
			{
				List<(double Time, double X, double Y)> list2 = measurements;
				if (!(frameTime <= list2[list2.Count - 1].Time))
				{
					goto IL_017d;
				}
			}
			measurements.Clear();
		}
		goto IL_017d;
		IL_017d:
		measurements.Add((frameTime, measured.X, measured.Y));
		if (measurements.Count > 5)
		{
			measurements.RemoveRange(0, measurements.Count - 5);
		}
		double num = SteadySpeed(isX: true, pageVelocity.X);
		double num2 = SteadySpeed(isX: false, pageVelocity.Y);
		double num3 = Math.Sqrt(num * num + num2 * num2);
		double num4 = Math.Max(0.7, Math.Min(1.0, 1.0 - (num3 - 800.0) / 1600.0 * 0.30000000000000004));
		double num5 = Math.Max(0.0, now - frameTime);
		double num6 = (1.0 - num4) * Math.Min(0.09, num5 + 1.0 / 60.0);
		x.LineOrigin = measured.X - num * num6;
		x.LineSpeed = num;
		y.LineOrigin = measured.Y - num2 * num6;
		y.LineSpeed = num2;
		lineTime = frameTime;
		lineEnd = Math.Min(frameTime + 0.11, now + 0.06);
		double num7 = Math.Min(lineEnd, now + 1.0 / 60.0);
		double num8 = x.LineOrigin + num * (num7 - lineTime) - measured.X;
		double num9 = y.LineOrigin + num2 * (num7 - lineTime) - measured.Y;
		double num10 = Math.Sqrt(num8 * num8 + num9 * num9);
		if (num10 > 160.0)
		{
			num8 *= 160.0 / num10;
			num9 *= 160.0 / num10;
		}
		return PlanFrom(new PointD(measured.X + num8, measured.Y + num9), now);
	}

	private Plan PlanFrom(PointD aim, double now)
	{
		Step[] array = new Step[StepSeconds.Count];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = new Step(StepSeconds[i], PositionAt(now + StepSeconds[i]));
		}
		return new Plan(aim, array);
	}

	private (double Position, double Speed) State(Axis axis, double time)
	{
		double num = axis.Position;
		double num2 = axis.Speed;
		double num3 = planTime;
		for (int i = ((!(planTime < lineEnd) || !(lineEnd < time)) ? 1 : 0); i < 2; i++)
		{
			double num4 = ((i == 0) ? lineEnd : time);
			if (!(num4 <= num3))
			{
				double num5 = ((num3 < lineEnd) ? axis.LineSpeed : 0.0);
				double num6 = axis.LineOrigin + axis.LineSpeed * (Math.Min(num3, lineEnd) - lineTime);
				double num7 = num - num6;
				double num8 = num2 - num5;
				double num9 = num4 - num3;
				double num10 = 3.9199999999999995;
				double num11 = 5.6 * Math.Sqrt(0.51);
				double num12 = num7;
				double num13 = (num8 + num10 * num7) / num11;
				double num14 = Math.Exp((0.0 - num10) * num9);
				double num15 = num11 * num9;
				num = num6 + num5 * num9 + num14 * (num12 * Math.Cos(num15) + num13 * Math.Sin(num15));
				num2 = num5 + num14 * ((num13 * num11 - num10 * num12) * Math.Cos(num15) - (num10 * num13 + num12 * num11) * Math.Sin(num15));
				num3 = num4;
			}
		}
		return (Position: num, Speed: num2);
	}

	private double SteadySpeed(bool isX, double followerSpeed)
	{
		if (followerSpeed == 0.0 || measurements.Count == 0)
		{
			return followerSpeed;
		}
		List<(double Time, double X, double Y)> list = measurements;
		double item = list[list.Count - 1].Time;
		int i;
		for (i = Math.Max(0, measurements.Count - 5); i < measurements.Count && item - measurements[i].Time > 0.1; i++)
		{
		}
		int num = measurements.Count - i;
		if (num < 3)
		{
			return followerSpeed;
		}
		double num2 = 0.0;
		double num3 = 0.0;
		for (int j = i; j < measurements.Count; j++)
		{
			num2 += measurements[j].Time / (double)num;
			num3 += (isX ? measurements[j].X : measurements[j].Y) / (double)num;
		}
		double num4 = 0.0;
		double num5 = 0.0;
		for (int k = i; k < measurements.Count; k++)
		{
			double num6 = (isX ? measurements[k].X : measurements[k].Y);
			num4 += (measurements[k].Time - num2) * (measurements[k].Time - num2);
			num5 += (measurements[k].Time - num2) * (num6 - num3);
		}
		if (num4 <= 0.0)
		{
			return followerSpeed;
		}
		double num7 = num5 / num4;
		if (num7 == 0.0 || num7 > 0.0 != followerSpeed > 0.0)
		{
			return followerSpeed;
		}
		return num7;
	}
}
