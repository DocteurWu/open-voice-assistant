using System;

namespace HeyClicky.Platform.Capture;

internal readonly record struct ScrollRegion(int X0, int Y0, int X1, int Y1)
{
	public int Width => Math.Max(0, X1 - X0);

	public int Height => Math.Max(0, Y1 - Y0);

	public bool IsEmpty
	{
		get
		{
			if (Width > 0)
			{
				return Height <= 0;
			}
			return true;
		}
	}

	public static readonly ScrollRegion Empty = new ScrollRegion(0, 0, 0, 0);

	public ScrollRegion Union(ScrollRegion other)
	{
		if (IsEmpty)
		{
			return other;
		}
		if (other.IsEmpty)
		{
			return this;
		}
		return new ScrollRegion(Math.Min(X0, other.X0), Math.Min(Y0, other.Y0), Math.Max(X1, other.X1), Math.Max(Y1, other.Y1));
	}

	public ScrollRegion Intersection(ScrollRegion other)
	{
		ScrollRegion result = new ScrollRegion(Math.Max(X0, other.X0), Math.Max(Y0, other.Y0), Math.Min(X1, other.X1), Math.Min(Y1, other.Y1));
		if (!result.IsEmpty)
		{
			return result;
		}
		return Empty;
	}

	public bool Contains(int x, int y)
	{
		if (x >= X0 && x < X1 && y >= Y0)
		{
			return y < Y1;
		}
		return false;
	}
}
