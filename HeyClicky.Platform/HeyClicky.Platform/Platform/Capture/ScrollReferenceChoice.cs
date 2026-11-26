using System.Diagnostics;

namespace HeyClicky.Platform.Capture;

internal static class ScrollReferenceChoice
{
	private const double PreviousStaysUsefulSeconds = 1.0;

	public static (bool UsesPrevious, bool IsExact) Pick(long ticks, long latestPresentTicks, int latestAccumulatedFrames, bool hasPrevious, long previousPresentTicks)
	{
		if (latestPresentTicks <= ticks)
		{
			return (UsesPrevious: false, IsExact: true);
		}
		if (!hasPrevious)
		{
			return (UsesPrevious: false, IsExact: false);
		}
		if (latestAccumulatedFrames <= 1 && previousPresentTicks <= ticks)
		{
			return (UsesPrevious: true, IsExact: true);
		}
		if (!((double)(ticks - previousPresentTicks) <= (double)Stopwatch.Frequency * 1.0))
		{
			return (UsesPrevious: false, IsExact: false);
		}
		return (UsesPrevious: true, IsExact: false);
	}
}
