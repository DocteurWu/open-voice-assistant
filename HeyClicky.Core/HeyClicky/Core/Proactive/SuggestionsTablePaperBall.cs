using System;
using System.Collections.Generic;

namespace HeyClicky.Core.Proactive;

public static class SuggestionsTablePaperBall
{
	public const int PointCount = 44;

	public const double FinalScale = 0.3;

	public static double Noise(ulong seed, int index, ulong salt)
	{
		long num = (long)seed + index * -7046029254386353131L + (long)salt * -4658895280553007687L;
		long num2 = (num ^ (num >>> 30)) * -4658895280553007687L;
		long num3 = (num2 ^ (num2 >>> 27)) * -7723592293110705685L;
		return (double)((ulong)(num3 ^ (num3 >>> 31)) % 10000uL) / 10000.0;
	}

	public static ulong SeedFor(Guid id)
	{
		ulong num = 14695981039346656037uL;
		byte[] array = id.ToByteArray();
		foreach (byte b in array)
		{
			num = (num ^ b) * 1099511628211L;
		}
		return num;
	}

	public static double Ease(double value)
	{
		return value * value * (3.0 - 2.0 * value);
	}

	public static double Ramp(double value, double start, double end)
	{
		double num = Math.Clamp((value - start) / (end - start), 0.0, 1.0);
		return num * num * (3.0 - 2.0 * num);
	}

	public static double TwistDirection(ulong seed)
	{
		return (!(Noise(seed, 0, 9uL) < 0.5)) ? 1 : (-1);
	}

	public static (double SquashX, double SquashY, double Degrees, double Shrink) Transform(double progress, ulong seed)
	{
		double num = Math.Clamp(progress, 0.0, 1.0);
		double num2 = 1.0 - 0.7 * Ease(num);
		double item = num2 * (1.0 + 0.07 * Math.Sin(num * Math.PI * 2.0));
		double item2 = num2 * (1.0 - 0.06 * Math.Sin(num * Math.PI * 2.0));
		double item3 = TwistDirection(seed) * (Math.Sin(num * Math.PI) * 10.0 + num * 16.0);
		return (SquashX: item, SquashY: item2, Degrees: item3, Shrink: num2);
	}

	public static IReadOnlyList<(double X, double Y)> OutlinePoints(double width, double height, double progress, ulong seed)
	{
		double num = width / 2.0;
		double num2 = height / 2.0;
		double num3 = width / 2.0;
		double num4 = height / 2.0;
		double num5 = Math.Clamp(progress, 0.0, 1.0);
		double num6 = Math.Sin(num5 * Math.PI) * Math.Min(num3, num4) * 0.14;
		double num7 = Math.Max(0.0, 1.0 - num5 / 0.12) * 24.0;
		(double, double)[] array = new(double, double)[44];
		for (int i = 0; i < 44; i++)
		{
			double num8 = (double)i / 44.0 * 2.0 * Math.PI;
			double num9 = Math.Cos(num8);
			double num10 = Math.Sin(num8);
			double num11 = num + num3 * (double)((num9 >= 0.0) ? 1 : (-1)) * Math.Pow(Math.Abs(num9), 0.18);
			double num12 = num2 + num4 * (double)((num10 >= 0.0) ? 1 : (-1)) * Math.Pow(Math.Abs(num10), 0.18);
			double num13 = 0.84 + 0.3 * Noise(seed, i, 1uL);
			double num14 = Math.Min(num3, num4);
			double num15 = num + num9 * num14 * num13;
			double num16 = num2 + num10 * num14 * num13;
			double num17 = (Noise(seed, i, 2uL) * 1.25 - 1.0) * num6 + num7;
			array[i] = (num11 + (num15 - num11) * num5 + num9 * num17, num12 + (num16 - num12) * num5 + num10 * num17);
		}
		return array;
	}

	public static IReadOnlyList<IReadOnlyList<(double X, double Y)>> Creases(double width, double height, double progress, ulong seed)
	{
		List<IReadOnlyList<(double, double)>> list = new List<IReadOnlyList<(double, double)>>();
		double num = Math.Clamp(progress, 0.0, 1.0);
		if (num <= 0.05)
		{
			return list;
		}
		double num2 = Math.Min(width, height) / 2.0 * (1.0 - 0.15 * num);
		double num3 = width / 2.0;
		double num4 = height / 2.0;
		int num5 = 6 + (int)(num * 8.0);
		for (int i = 0; i < num5; i++)
		{
			double num6 = Noise(seed, i, 3uL) * 2.0 * Math.PI;
			double num7 = Noise(seed, i, 4uL) * 0.7 * num2;
			(double, double) item = (num3 + Math.Cos(num6) * num7, num4 + Math.Sin(num6) * num7);
			List<(double, double)> list2 = new List<(double, double)> { item };
			double num8 = Noise(seed, i, 5uL) * 2.0 * Math.PI;
			for (int j = 0; j < 3; j++)
			{
				num8 += (Noise(seed, i * 3 + j, 6uL) - 0.5) * 1.6;
				double num9 = num2 * (0.22 + 0.2 * Noise(seed, i * 3 + j, 7uL));
				item = (item.Item1 + Math.Cos(num8) * num9, item.Item2 + Math.Sin(num8) * num9);
				list2.Add(item);
			}
			list.Add(list2);
		}
		return list;
	}
}
