using System;
using System.Collections.Generic;
using System.Linq;

namespace HeyClicky.Core.Proactive;

public sealed class MorningDeckClock
{
	private IReadOnlyList<Guid> cardIds = Array.Empty<Guid>();

	private int viewerCount;

	private bool isPaused;

	public int FrontIndex { get; private set; }

	public bool IsRunning { get; private set; }

	public int Generation { get; private set; }

	public void ViewerAppeared(IReadOnlyList<Guid> newCardIds, bool isNewViewer = true)
	{
		if (isNewViewer)
		{
			viewerCount++;
		}
		if (!newCardIds.SequenceEqual(cardIds))
		{
			cardIds = newCardIds.ToList();
			FrontIndex = 0;
			Stop();
		}
		if (!IsRunning && cardIds.Count > 1 && viewerCount > 0 && !isPaused)
		{
			IsRunning = true;
			Generation++;
		}
	}

	public void ViewerDisappeared()
	{
		viewerCount = Math.Max(0, viewerCount - 1);
		if (viewerCount <= 0)
		{
			Stop();
			isPaused = false;
		}
	}

	public bool Tick(int generation)
	{
		if (!IsRunning || generation != Generation || cardIds.Count == 0)
		{
			return false;
		}
		FrontIndex = (FrontIndex + 1) % Math.Max(cardIds.Count, 1);
		return true;
	}

	public void BringToFront(int index)
	{
		if (index != FrontIndex && cardIds.Count != 0)
		{
			FrontIndex = index % cardIds.Count;
			Stop();
			ViewerAppeared(cardIds, isNewViewer: false);
		}
	}

	public void Step(int delta)
	{
		if (cardIds.Count > 1)
		{
			BringToFront(MorningDeck.Stepped(FrontIndex, delta, cardIds.Count));
		}
	}

	public void SetPaused(bool paused)
	{
		if (paused != isPaused)
		{
			isPaused = paused;
			if (paused)
			{
				Stop();
			}
			else
			{
				ViewerAppeared(cardIds, isNewViewer: false);
			}
		}
	}

	private void Stop()
	{
		if (IsRunning)
		{
			IsRunning = false;
			Generation++;
		}
	}
}
