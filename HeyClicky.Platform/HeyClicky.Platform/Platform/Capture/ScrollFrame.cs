using System;

namespace HeyClicky.Platform.Capture;

internal sealed class ScrollFrame
{
	public int Width;

	public int Height;

	public byte[] Pixels = Array.Empty<byte>();

	private int holds;

	private readonly Action<ScrollFrame>? onFree;

	public ScrollFrame(Action<ScrollFrame>? onFree = null)
	{
		this.onFree = onFree;
	}

	public void Hold()
	{
		holds++;
	}

	public void Release()
	{
		if (--holds <= 0)
		{
			holds = 0;
			onFree?.Invoke(this);
		}
	}

	public static void Set(ref ScrollFrame? slot, ScrollFrame? value)
	{
		if (slot != value)
		{
			value?.Hold();
			slot?.Release();
			slot = value;
		}
	}
}
