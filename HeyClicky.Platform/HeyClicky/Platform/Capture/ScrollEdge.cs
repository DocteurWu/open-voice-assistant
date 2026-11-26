namespace HeyClicky.Platform.Capture;

internal readonly struct ScrollEdge
{
	public readonly int X;

	public readonly int Y;

	public readonly short Need;

	public readonly byte Middle;

	public ScrollEdge(int x, int y, short need, byte middle = 0)
	{
		X = x;
		Y = y;
		Need = need;
		Middle = middle;
	}
}
