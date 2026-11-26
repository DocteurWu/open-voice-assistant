using System;

namespace HeyClicky.Platform.Capture;

internal sealed class ScrollFollowFailures
{
	public const int GiveUpAfter = 5;

	private static readonly int[] WaitsMilliseconds = new int[4] { 100, 250, 500, 1000 };

	public int InARow { get; private set; }

	public int? Failed()
	{
		InARow++;
		if (InARow >= 5)
		{
			return null;
		}
		return WaitsMilliseconds[Math.Min(InARow, WaitsMilliseconds.Length) - 1];
	}

	public bool Succeeded()
	{
		bool result = InARow > 0;
		InARow = 0;
		return result;
	}
}
