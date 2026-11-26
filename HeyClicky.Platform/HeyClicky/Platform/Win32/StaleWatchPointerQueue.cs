namespace HeyClicky.Platform.Win32;

internal sealed class StaleWatchPointerQueue
{
	private const int Capacity = 32;

	private readonly object gate = new object();

	private readonly StaleWatchPointerEvent[] events = new StaleWatchPointerEvent[32];

	private int first;

	private int count;

	private bool isTaking;

	public bool Add(StaleWatchPointerEvent pointerEvent)
	{
		lock (gate)
		{
			if (count == 32)
			{
				return false;
			}
			events[(first + count) % 32] = pointerEvent;
			count++;
			if (isTaking)
			{
				return false;
			}
			isTaking = true;
			return true;
		}
	}

	public bool TryTake(out StaleWatchPointerEvent pointerEvent)
	{
		lock (gate)
		{
			if (count == 0)
			{
				isTaking = false;
				pointerEvent = default(StaleWatchPointerEvent);
				return false;
			}
			pointerEvent = events[first];
			first = (first + 1) % 32;
			count--;
			return true;
		}
	}
}
