using Vortice.DXGI;

namespace HeyClicky.Platform.Capture;

internal static class ScanOut
{
	public static (int Width, int Height) Size(ModeRotation rotation, int width, int height)
	{
		if ((rotation != ModeRotation.Rotate90 && rotation != ModeRotation.Rotate270) || 1 == 0)
		{
			return (Width: width, Height: height);
		}
		return (Width: height, Height: width);
	}

	public static (int X, int Y) Pixel(ModeRotation rotation, int width, int height, int x, int y)
	{
		return rotation switch
		{
			ModeRotation.Rotate90 => (X: y, Y: width - 1 - x), 
			ModeRotation.Rotate180 => (X: width - 1 - x, Y: height - 1 - y), 
			ModeRotation.Rotate270 => (X: height - 1 - y, Y: x), 
			_ => (X: x, Y: y), 
		};
	}

	public static ScrollRegion Box(ModeRotation rotation, int width, int height, ScrollRegion box)
	{
		return rotation switch
		{
			ModeRotation.Rotate90 => new ScrollRegion(box.Y0, width - box.X1, box.Y1, width - box.X0), 
			ModeRotation.Rotate180 => new ScrollRegion(width - box.X1, height - box.Y1, width - box.X0, height - box.Y0), 
			ModeRotation.Rotate270 => new ScrollRegion(height - box.Y1, box.X0, height - box.Y0, box.X1), 
			_ => box, 
		};
	}

	public static long Step(ModeRotation rotation, long rowPitch)
	{
		return rotation switch
		{
			ModeRotation.Rotate90 => -rowPitch, 
			ModeRotation.Rotate180 => -4L, 
			ModeRotation.Rotate270 => rowPitch, 
			_ => 4L, 
		};
	}
}
