using System.Runtime.Intrinsics;

namespace HeyClicky.Platform.Capture;

internal static class BgraPixels
{
	public unsafe static void Luma(byte* bgra, byte* luma, int count)
	{
		int i = 0;
		if (Vector128.IsHardwareAccelerated)
		{
			for (; i <= count - 16; i += 16)
			{
				byte* num = bgra + (long)i * 4L;
				Vector128<uint> lower = Weighed(Vector128.Load((uint*)num));
				Vector128<uint> upper = Weighed(Vector128.Load((uint*)num + 4));
				Vector128<uint> lower2 = Weighed(Vector128.Load((uint*)num + 8));
				Vector128<uint> upper2 = Weighed(Vector128.Load((uint*)num + 12));
				Vector128.Narrow(Vector128.Narrow(lower, upper), Vector128.Narrow(lower2, upper2)).Store(luma + i);
			}
		}
		for (; i < count; i++)
		{
			byte* ptr = bgra + (long)i * 4L;
			luma[i] = (byte)(29 * *ptr + 150 * ptr[1] + 77 * ptr[2] >> 8);
		}
	}

	public unsafe static void LumaStepping(byte* first, long step, byte* luma, int count)
	{
		byte* ptr = first;
		int num = 0;
		while (num < count)
		{
			luma[num] = (byte)(29 * *ptr + 150 * ptr[1] + 77 * ptr[2] >> 8);
			num++;
			ptr += step;
		}
	}

	private static Vector128<uint> Weighed(Vector128<uint> pixels)
	{
		Vector128<uint> vector = Vector128.Create(255u);
		Vector128<uint> vector2 = pixels & vector;
		Vector128<uint> vector3 = Vector128.ShiftRightLogical(pixels, 8) & vector;
		return Vector128.ShiftRightLogical((Vector128.ShiftRightLogical(pixels, 16) & vector) * 77u + vector3 * 150u + vector2 * 29u, 8);
	}
}
