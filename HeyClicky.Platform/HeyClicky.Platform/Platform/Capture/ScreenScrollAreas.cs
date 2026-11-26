using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace HeyClicky.Platform.Capture;

internal sealed class ScreenScrollAreas
{
	private sealed class WatchedWindow
	{
		public readonly nint Handle;

		public ScrollRegion Bounds;

		public readonly ScreenScrollTracker Tracker;

		public long LastUsedTicks;

		public WatchedWindow(nint handle, ScrollRegion bounds, double pixelsPerPoint)
		{
			Handle = handle;
			Bounds = bounds;
			Tracker = new ScreenScrollTracker(pixelsPerPoint);
		}
	}

	private sealed class Area
	{
		public readonly string Id = Guid.NewGuid().ToString("N");

		public readonly nint Window;

		public int X;

		public int Y;

		public bool IsKnown = true;

		public ScrollRegion Region;

		public readonly List<(int X, int Y, ScrollEdge[] Edges, ScrollEdge[] Sideways)> Anchors = new List<(int, int, ScrollEdge[], ScrollEdge[])>();

		public int NextAnchorToTry;

		public Area? Container;

		public bool IsLostWithContainer;

		public long LastUsedTicks;

		public Area(nint window, ScrollRegion region)
		{
			Window = window;
			Region = region;
		}
	}

	private sealed class Scroll
	{
		public required WatchedWindow Window;

		public long BeganTicks;

		public Area? Area;

		public int StartX;

		public int StartY;

		public bool StartIsKnown = true;

		public bool IsSmoothInput;

		public bool IsDragged;

		public long WindowCheckedTicks;

		public int WindowChecks;

		public int HandOriginX;

		public int HandOriginY;

		public readonly List<(long Ticks, int X, int Y)> HandPath = new List<(long, int, int)>();

		public int LostFrames;

		public int FramesSinceLook;

		public bool LoggedLost;

		public readonly List<(long Ticks, int X, int Y)> Path = new List<(long, int, int)>();

		public long LastMovedTicks;

		public int LastMovedX;

		public int LastMovedY;

		public double? LastSpeedX;

		public double? LastSpeedY;

		public bool SentMoving;

		public readonly FrameTiming Timing = new FrameTiming();
	}

	private sealed class FrameTiming
	{
		private int frameCount;

		private int gapCount;

		private double gapSum;

		private double gapSquares;

		private double lateSum;

		private double lateSquares;

		public string Summary
		{
			get
			{
				if (frameCount <= 1 || gapCount == 0)
				{
					return "";
				}
				(long, long) tuple = Milliseconds(gapSum, gapSquares, gapCount);
				(long, long) tuple2 = Milliseconds(lateSum, lateSquares, frameCount);
				return $", {frameCount} frames {tuple.Item1} ms apart (give or take {tuple.Item2}), each measured {tuple2.Item1} ms after it was shown (give or take {tuple2.Item2})";
				static (long Mean, long Spread) Milliseconds(double sum, double squares, int count)
				{
					double num = sum / (double)count;
					return (Mean: (long)Math.Round(num * 1000.0, MidpointRounding.AwayFromZero), Spread: (long)Math.Round(Math.Sqrt(Math.Max(0.0, squares / (double)count - num * num)) * 1000.0, MidpointRounding.AwayFromZero));
				}
			}
		}

		public void Note(long shownTicks, long? lastShownTicks, long measuredTicks)
		{
			frameCount++;
			double num = Seconds(shownTicks, measuredTicks);
			lateSum += num;
			lateSquares += num * num;
			if (lastShownTicks.HasValue)
			{
				long valueOrDefault = lastShownTicks.GetValueOrDefault();
				if (!(Seconds(valueOrDefault, shownTicks) >= 0.1))
				{
					double num2 = Seconds(valueOrDefault, shownTicks);
					gapCount++;
					gapSum += num2;
					gapSquares += num2 * num2;
				}
			}
		}
	}

	private sealed class AreaRecord
	{
		public readonly List<(long Ticks, int X, int Y)> History = new List<(long, int, int)>();

		public long LostSinceTicks;
	}

	private sealed class RestLook
	{
		public required Area Area;

		public ScrollFrame? Frame;

		public int LooksLeft;
	}

	private const double QuietAfterInputSeconds = 0.6;

	private const double QuietPageSeconds = 0.25;

	private const double LongestAfterInputSeconds = 5.0;

	private const double LongestCoastSeconds = 20.0;

	private const int LostAfterFrames = 4;

	private const int MostWindows = 4;

	private const int MostAreas = 8;

	private const int MostAnchorsPerArea = 48;

	private const int LookForLostPageEveryFrames = 10;

	private const int AnchorsPerLook = 6;

	private const double IdleLookSpacingSeconds = 0.5;

	private const double LongestIdleLookSpacingSeconds = 4.0;

	private const double StoppedAfterSeconds = 0.045;

	private const double HistorySeconds = 120.0;

	private const int FewestStillEdgesAround = 40;

	private const double StillEdgeShareAround = 0.2;

	private const double RestBeforeNewGestureSeconds = 0.2;

	private static readonly double[] HandLagSeconds = new double[5] { 0.0, 0.017, 0.033, 0.05, 0.083 };

	private const double DraggedWindowCheckSeconds = 0.1;

	private const double DraggedWindowCheckedEachFrameSeconds = 0.5;

	private readonly double pixelsPerPoint;

	private readonly Action<ScreenScrollUpdate> onUpdate;

	private volatile bool isSilent;

	private readonly List<WatchedWindow> windows = new List<WatchedWindow>();

	private readonly List<Area> areas = new List<Area>();

	private Scroll? scroll;

	private RestLook? restLook;

	private ScrollFrame? lastFrame;

	private long scrollInputTicks;

	private long lastPageMoveTicks;

	private int sidewaysInputs;

	private int uprightInputs;

	private long lastIdleLookTicks;

	private double idleLookSpacingSeconds = 0.5;

	private int nextIdleLookArea;

	private int idleLooksOwed;

	private readonly object recordGate = new object();

	private readonly Dictionary<string, AreaRecord> records = new Dictionary<string, AreaRecord>();

	private readonly List<string> forgetRequests = new List<string>();

	private readonly Func<long>? clock;

	private readonly Func<nint, ScrollRegion?>? windowBoundsNow;

	public bool IsSilent
	{
		get
		{
			return isSilent;
		}
		set
		{
			isSilent = value;
		}
	}

	public bool IsScrolling => scroll != null;

	public nint ScrollingWindow => scroll?.Window.Handle ?? 0;

	public ScrollRegion ScrollingBounds => scroll?.Window.Bounds ?? ScrollRegion.Empty;

	public long ScrollInputTicks => scrollInputTicks;

	public bool IsLookingOnAtRest => restLook != null;

	public bool IsDragged => scroll?.IsDragged ?? false;

	public bool IgnoresDrag { get; private set; }

	public bool PrefersHorizontal => sidewaysInputs > uprightInputs;

	public bool ScrollPrefersHorizontal => scroll?.Window.Tracker.PrefersHorizontal ?? false;

	public bool ScrollMovesBothWays => scroll?.Window.Tracker.MovesBothWays ?? false;

	public ScreenScrollAreas(double pixelsPerPoint, Action<ScreenScrollUpdate> onUpdate, Func<long>? clock = null, Func<nint, ScrollRegion?>? windowBoundsNow = null)
	{
		this.pixelsPerPoint = pixelsPerPoint;
		this.onUpdate = onUpdate;
		this.clock = clock;
		this.windowBoundsNow = windowBoundsNow;
	}

	private long Now()
	{
		return clock?.Invoke() ?? Stopwatch.GetTimestamp();
	}

	public void NewPress()
	{
		IgnoresDrag = false;
	}

	public void NoteDragPointer(long ticks, int x, int y)
	{
		Scroll scroll = this.scroll;
		if (scroll != null && scroll.IsDragged)
		{
			scrollInputTicks = Math.Max(scrollInputTicks, ticks);
			scroll.HandPath.Add((ticks, x - scroll.HandOriginX, y - scroll.HandOriginY));
			if (scroll.HandPath.Count > 400)
			{
				scroll.HandPath.RemoveRange(0, 200);
			}
		}
	}

	private static (int X, int Y)[] HandPlaces(Scroll following, long ticks)
	{
		if (following.HandPath.Count == 0)
		{
			return Array.Empty<(int, int)>();
		}
		List<(int, int)> list = new List<(int, int)>(HandLagSeconds.Length);
		double[] handLagSeconds = HandLagSeconds;
		foreach (double num in handLagSeconds)
		{
			long num2 = ticks - (long)(num * (double)Stopwatch.Frequency);
			for (int num3 = following.HandPath.Count - 1; num3 >= 0; num3--)
			{
				(long, int, int) tuple = following.HandPath[num3];
				if (tuple.Item1 <= num2)
				{
					if (!list.Contains((tuple.Item2, tuple.Item3)))
					{
						list.Add((tuple.Item2, tuple.Item3));
					}
					break;
				}
			}
		}
		return list.ToArray();
	}

	private static double Seconds(long fromTicks, long toTicks)
	{
		return (double)(toTicks - fromTicks) / (double)Stopwatch.Frequency;
	}

	public IReadOnlyDictionary<string, PointD> PositionsAt(long ticks)
	{
		Dictionary<string, PointD> dictionary = new Dictionary<string, PointD>();
		lock (recordGate)
		{
			foreach (var (key, areaRecord2) in records)
			{
				if (areaRecord2.History.Count == 0)
				{
					continue;
				}
				(long, int, int) tuple = areaRecord2.History[0];
				for (int num = areaRecord2.History.Count - 1; num >= 0; num--)
				{
					if (areaRecord2.History[num].Ticks <= ticks)
					{
						tuple = areaRecord2.History[num];
						break;
					}
				}
				dictionary[key] = new PointD(tuple.Item2, tuple.Item3);
			}
			return dictionary;
		}
	}

	public IReadOnlyList<string> ForgetPagesLostBefore(long ticks)
	{
		List<string> list = new List<string>();
		lock (recordGate)
		{
			foreach (var (item, areaRecord2) in records)
			{
				if (areaRecord2.LostSinceTicks != 0L && areaRecord2.LostSinceTicks <= ticks)
				{
					list.Add(item);
				}
			}
			if (list.Count == 0)
			{
				return list;
			}
			forgetRequests.AddRange(list);
			return list;
		}
	}

	public void NoteScrollInput(long ticks, bool isSmooth, bool goesBothWays = false)
	{
		Scroll scroll = this.scroll;
		if (scroll != null)
		{
			scrollInputTicks = Math.Max(scrollInputTicks, ticks);
			if (isSmooth)
			{
				scroll.IsSmoothInput = true;
			}
			if (goesBothWays && !scroll.IsDragged)
			{
				scroll.Window.Tracker.MovesBothWays = true;
			}
		}
	}

	public void NoteInputDirections(int sideways, int upright)
	{
		if (sideways > 0 || upright > 0)
		{
			sidewaysInputs += Math.Max(0, sideways);
			uprightInputs += Math.Max(0, upright);
			Scroll scroll = this.scroll;
			if (scroll != null)
			{
				scroll.Window.Tracker.PrefersHorizontal = PrefersHorizontal;
			}
		}
	}

	private void ForgetInput()
	{
		sidewaysInputs = 0;
		uprightInputs = 0;
	}

	public bool IsNewGesture(long ticks, bool isSmooth, bool beginsGesture)
	{
		Scroll scroll = this.scroll;
		if (scroll == null || scroll.Area == null)
		{
			return false;
		}
		if (isSmooth)
		{
			return beginsGesture;
		}
		long fromTicks;
		if (scroll.Path.Count <= 0)
		{
			fromTicks = scroll.BeganTicks;
		}
		else
		{
			List<(long Ticks, int X, int Y)> path = scroll.Path;
			fromTicks = path[path.Count - 1].Ticks;
		}
		return Seconds(fromTicks, ticks) >= 0.2;
	}

	public void PageStoppedIfQuiet(long now)
	{
		Scroll scroll = this.scroll;
		if (scroll != null && scroll.SentMoving && Seconds(lastPageMoveTicks, now) > 0.045)
		{
			PageStopped();
		}
	}

	public void Reset()
	{
		scroll?.Window.Tracker.Finish();
		scroll = null;
		ForgetInput();
		DropRestLook();
		ScrollFrame.Set(ref lastFrame, null);
		areas.Clear();
		windows.Clear();
		lock (recordGate)
		{
			records.Clear();
			forgetRequests.Clear();
		}
	}

	public void BeginScroll(ScrollFrame reference, nint window, ScrollRegion bounds, bool isSmoothInput, long inputTicks, long now, (int OriginX, int OriginY, bool BeginsPress)? drag = null, (int X, int Y)? handNow = null, bool? movesBothWays = null)
	{
		DropRestLook();
		WatchedWindow watchedWindow = WatchedWindowFor(window, bounds, now);
		watchedWindow.Tracker.PrefersHorizontal = PrefersHorizontal;
		watchedWindow.Tracker.IsDragged = drag.HasValue;
		if (drag.HasValue && drag.GetValueOrDefault().BeginsPress)
		{
			watchedWindow.Tracker.BeginDrag();
		}
		watchedWindow.Tracker.MovesBothWays = drag.HasValue || (movesBothWays ?? isSmoothInput);
		watchedWindow.Tracker.Begin(reference, watchedWindow.Bounds);
		scroll = new Scroll
		{
			Window = watchedWindow,
			BeganTicks = now,
			IsSmoothInput = (isSmoothInput || drag.HasValue),
			IsDragged = drag.HasValue,
			HandOriginX = (drag?.OriginX ?? 0),
			HandOriginY = (drag?.OriginY ?? 0)
		};
		if (drag.HasValue && handNow.HasValue)
		{
			(int, int) valueOrDefault = handNow.GetValueOrDefault();
			scroll.HandPath.Add((inputTicks, valueOrDefault.Item1 - scroll.HandOriginX, valueOrDefault.Item2 - scroll.HandOriginY));
		}
		scrollInputTicks = inputTicks;
		ScrollFrame.Set(ref lastFrame, reference);
		lastPageMoveTicks = now;
	}

	private WatchedWindow WatchedWindowFor(nint handle, ScrollRegion bounds, long now)
	{
		foreach (WatchedWindow window in windows)
		{
			if (window.Handle != handle)
			{
				continue;
			}
			if (Math.Abs(window.Bounds.X0 - bounds.X0) > 2 || Math.Abs(window.Bounds.Y0 - bounds.Y0) > 2 || Math.Abs(window.Bounds.X1 - bounds.X1) > 2 || Math.Abs(window.Bounds.Y1 - bounds.Y1) > 2)
			{
				ForgetAreas((Area area) => area.Window == handle);
				window.Bounds = bounds;
			}
			window.LastUsedTicks = now;
			return window;
		}
		WatchedWindow watchedWindow = new WatchedWindow(handle, bounds, pixelsPerPoint)
		{
			LastUsedTicks = now
		};
		windows.Add(watchedWindow);
		if (windows.Count > 4)
		{
			WatchedWindow watchedWindow2 = null;
			foreach (WatchedWindow window2 in windows)
			{
				if (window2 != watchedWindow && (watchedWindow2 == null || window2.LastUsedTicks < watchedWindow2.LastUsedTicks))
				{
					watchedWindow2 = window2;
				}
			}
			if (watchedWindow2 != null)
			{
				windows.Remove(watchedWindow2);
				nint gone = watchedWindow2.Handle;
				ForgetAreas((Area area) => area.Window == gone);
			}
		}
		return watchedWindow;
	}

	private (Area Area, bool IsNew) AreaFor(ScrollRegion region, WatchedWindow window, long now)
	{
		long num = (long)region.Width * (long)region.Height;
		Area area = null;
		long num2 = -1L;
		foreach (Area area5 in areas)
		{
			if (area5.Window != window.Handle)
			{
				continue;
			}
			ScrollRegion scrollRegion = area5.Region.Intersection(region);
			long num3 = (long)scrollRegion.Width * (long)scrollRegion.Height;
			long num4 = (long)area5.Region.Width * (long)area5.Region.Height;
			if (num3 * 2 < Math.Min(num4, num))
			{
				continue;
			}
			if (num * 2 >= num4)
			{
				if (num4 * 4 < num)
				{
					continue;
				}
			}
			else
			{
				(int, int) tuple = window.Tracker.ReferenceEdgeCounts(area5.Region, region);
				if (tuple.Item2 >= 40 && (double)tuple.Item2 >= (double)tuple.Item1 * 0.2)
				{
					continue;
				}
			}
			if (num3 > num2)
			{
				area = area5;
				num2 = num3;
			}
		}
		if (area != null)
		{
			area.LastUsedTicks = now;
			return (Area: area, IsNew: false);
		}
		Area area2 = new Area(window.Handle, region)
		{
			LastUsedTicks = now
		};
		foreach (Area area6 in areas)
		{
			if (area6.Window == window.Handle)
			{
				if (area6.Container == null && IsInside(area6.Region, region) && !IsSelfOrAround(area6, area2))
				{
					area6.Container = area2;
				}
				if (area2.Container == null && IsInside(region, area6.Region) && !IsSelfOrAround(area2, area6))
				{
					area2.Container = area6;
				}
			}
		}
		areas.Add(area2);
		if (areas.Count > 8)
		{
			Area area3 = scroll?.Area;
			Area area4 = null;
			foreach (Area area7 in areas)
			{
				if (area7 != area2 && area7 != area3 && (area4 == null || area7.LastUsedTicks < area4.LastUsedTicks))
				{
					area4 = area7;
				}
			}
			if (area4 != null)
			{
				Area letGo = area4;
				ForgetAreas((Area area5) => area5 == letGo);
			}
		}
		return (Area: area2, IsNew: true);
	}

	private static bool IsInside(ScrollRegion inner, ScrollRegion outer)
	{
		ScrollRegion scrollRegion = inner.Intersection(outer);
		long num = (long)inner.Width * (long)inner.Height;
		if (num > 0 && (long)scrollRegion.Width * (long)scrollRegion.Height * 5 >= num * 4)
		{
			return num * 2 <= (long)outer.Width * (long)outer.Height;
		}
		return false;
	}

	private static bool IsSelfOrAround(Area candidate, Area area)
	{
		Area area2 = area;
		int num = 0;
		while (area2 != null && num <= 8)
		{
			if (area2 == candidate)
			{
				return true;
			}
			area2 = area2.Container;
			num++;
		}
		return false;
	}

	private void ForgetAreas(Predicate<Area> isForgotten)
	{
		List<Area> list = areas.FindAll(isForgotten);
		if (list.Count == 0)
		{
			return;
		}
		areas.RemoveAll(isForgotten);
		foreach (Area area2 in areas)
		{
			if (area2.Container != null && list.Contains(area2.Container))
			{
				area2.Container = null;
				area2.IsLostWithContainer = false;
			}
		}
		Scroll scroll = this.scroll;
		if (scroll != null)
		{
			Area area = scroll.Area;
			if (area != null && list.Contains(area))
			{
				scroll.Area = null;
				scroll.StartX = (scroll.StartY = 0);
				scroll.StartIsKnown = true;
				scroll.SentMoving = false;
			}
		}
		RestLook restLook = this.restLook;
		if (restLook != null && list.Contains(restLook.Area))
		{
			DropRestLook();
		}
		lock (recordGate)
		{
			foreach (Area item in list)
			{
				records.Remove(item.Id);
			}
		}
		if (IsSilent)
		{
			return;
		}
		long frameTicks = Now();
		foreach (Area item2 in list)
		{
			ScreenScrollUpdate obj = new ScreenScrollUpdate(item2.Id, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, frameTicks, new RectD(0.0, 0.0, 0.0, 0.0), IsLost: false, IsGone: true);
			try
			{
				onUpdate(obj);
			}
			catch (Exception ex)
			{
				Log.Warn("ScrollFollow", "scroll handler failed: " + ex.Message);
			}
		}
	}

	public void ForgetRequestedAreas()
	{
		string[] ids;
		lock (recordGate)
		{
			if (forgetRequests.Count == 0)
			{
				return;
			}
			ids = forgetRequests.ToArray();
			forgetRequests.Clear();
		}
		ForgetAreas((Area area) => Array.IndexOf(ids, area.Id) >= 0);
	}

	private Area SettledArea(ScrollRegion region, Scroll following)
	{
		Area area = following.Area;
		if (area != null)
		{
			return area;
		}
		(Area Area, bool IsNew) tuple = AreaFor(region.IsEmpty ? following.Window.Bounds : region, following.Window, Now());
		Area item = tuple.Area;
		bool item2 = tuple.IsNew;
		following.Area = item;
		if (item2)
		{
			AreaRecord areaRecord = new AreaRecord();
			areaRecord.History.Add((following.BeganTicks, 0, 0));
			if (following.Path.Count > 0)
			{
				areaRecord.History.AddRange(following.Path);
				List<(long Ticks, int X, int Y)> path = following.Path;
				(long, int, int) tuple2 = path[path.Count - 1];
				item.X = tuple2.Item2;
				item.Y = tuple2.Item3;
			}
			lock (recordGate)
			{
				records[item.Id] = areaRecord;
			}
			following.StartX = (following.StartY = 0);
			following.StartIsKnown = true;
		}
		else
		{
			(int, int) valueTuple;
			if (following.Path.Count <= 0)
			{
				valueTuple = (0, 0);
			}
			else
			{
				List<(long Ticks, int X, int Y)> path2 = following.Path;
				int item3 = path2[path2.Count - 1].X;
				List<(long Ticks, int X, int Y)> path3 = following.Path;
				valueTuple = (item3, path3[path3.Count - 1].Y);
			}
			(int, int) tuple3 = valueTuple;
			following.StartX = item.X - tuple3.Item1;
			following.StartY = item.Y - tuple3.Item2;
			following.StartIsKnown = item.IsKnown;
		}
		following.LastMovedX = item.X;
		following.LastMovedY = item.Y;
		return item;
	}

	public void Track(ScrollFrame frame, long frameTicks)
	{
		Scroll scroll = this.scroll;
		if (scroll == null)
		{
			return;
		}
		WatchedWindow window = scroll.Window;
		frame.Hold();
		try
		{
			ScrollFrame.Set(ref lastFrame, frame);
			window.Tracker.Hints = HandPlaces(scroll, frameTicks);
			switch (window.Tracker.Track(frame))
			{
			case ScrollOutcome.Moved:
			{
				if (scroll.IsDragged && (Seconds(scroll.WindowCheckedTicks, frameTicks) >= 0.1 || Seconds((scroll.Path.Count > 0) ? scroll.Path[0].Ticks : frameTicks, frameTicks) < 0.5))
				{
					scroll.WindowCheckedTicks = frameTicks;
					if (HasMoved(window))
					{
						AbandonScrollOfMovedWindow(window);
						return;
					}
					scroll.WindowChecks++;
					if (scroll.WindowChecks < 2)
					{
						lastPageMoveTicks = Now();
						return;
					}
				}
				lastPageMoveTicks = Now();
				scroll.LostFrames = 0;
				ScrollRegion region = window.Tracker.Region;
				(int, int) totalOffset = window.Tracker.TotalOffset;
				Area area = SettledArea(region, scroll);
				FrameTiming timing = scroll.Timing;
				long? lastShownTicks;
				if (scroll.Path.Count <= 0)
				{
					lastShownTicks = null;
				}
				else
				{
					List<(long Ticks, int X, int Y)> path = scroll.Path;
					lastShownTicks = path[path.Count - 1].Ticks;
				}
				timing.Note(frameTicks, lastShownTicks, lastPageMoveTicks);
				scroll.Path.Add((frameTicks, totalOffset.Item1, totalOffset.Item2));
				if (scroll.Path.Count > 1200)
				{
					scroll.Path.RemoveRange(0, 600);
				}
				ScrollRegion scrollRegion = area.Region.Union(region);
				if (scrollRegion != area.Region)
				{
					area.Region = scrollRegion;
					foreach (Area area4 in areas)
					{
						if (area4 != area && area4.Window == area.Window && area4.Container == null && IsInside(area4.Region, scrollRegion))
						{
							if (IsSelfOrAround(area4, area))
							{
								area.Container = null;
							}
							area4.Container = area;
						}
					}
				}
				TakeAnchors(scroll);
				if (scroll.StartIsKnown)
				{
					int num = scroll.StartX + totalOffset.Item1 - area.X;
					int num2 = scroll.StartY + totalOffset.Item2 - area.Y;
					area.X += num;
					area.Y += num2;
					if (!area.IsKnown)
					{
						MarkFound(area);
					}
					(double X, double Y) tuple = Speed(scroll, area, frameTicks);
					double item = tuple.X;
					double item2 = tuple.Y;
					scroll.SentMoving = item != 0.0 || item2 != 0.0;
					Send(area, (scroll.StartX, scroll.StartY), item, item2, frameTicks);
					CarryAreasInside(area, num, num2, (X: area.X - scroll.StartX, Y: area.Y - scroll.StartY), item, item2, frameTicks);
				}
				else
				{
					LookForLostPage(frame, scroll, 10, frameTicks);
				}
				return;
			}
			case ScrollOutcome.Lost:
				scroll.LostFrames++;
				scroll.LastMovedTicks = 0L;
				if (!scroll.LoggedLost)
				{
					scroll.LoggedLost = true;
					Log.Info("ScrollFollow", $"a frame did not line up with the page before it (window {window.Bounds})");
				}
				if (scroll.LostFrames >= 4)
				{
					Area area2 = SettledArea(window.Tracker.Region, scroll);
					TakeAnchors(scroll);
					if (area2.IsKnown)
					{
						MarkLost(area2, frameTicks);
						scroll.SentMoving = false;
						Send(area2, (scroll.StartX, scroll.StartY), 0.0, 0.0, frameTicks);
						LoseAreasInside(area2, frameTicks);
					}
				}
				return;
			}
			if (window.Tracker.LostFrameCount != 0)
			{
				return;
			}
			scroll.LostFrames = 0;
			Area area3 = scroll.Area;
			if (area3 == null)
			{
				return;
			}
			if (scroll.SentMoving && area3.IsKnown)
			{
				scroll.SentMoving = false;
				scroll.LastMovedTicks = 0L;
				scroll.LastSpeedX = (scroll.LastSpeedY = null);
				Send(area3, (scroll.StartX, scroll.StartY), 0.0, 0.0, frameTicks);
				CarryAreasInside(area3, 0, 0, (X: 0, Y: 0), 0.0, 0.0, frameTicks);
			}
			if (!area3.IsKnown)
			{
				if (scroll.StartIsKnown && !window.Tracker.LastFrameChangedInPlace)
				{
					MarkFound(area3);
					Send(area3, (scroll.StartX, scroll.StartY), 0.0, 0.0, frameTicks);
					CarryAreasInside(area3, 0, 0, (X: 0, Y: 0), 0.0, 0.0, frameTicks);
				}
				else
				{
					LookForLostPage(frame, scroll, 10, frameTicks);
				}
			}
		}
		finally
		{
			frame.Release();
		}
	}

	private static (double X, double Y) Speed(Scroll following, Area area, long frameTicks)
	{
		double num = area.X - following.LastMovedX;
		double num2 = area.Y - following.LastMovedY;
		long lastMovedTicks = following.LastMovedTicks;
		following.LastMovedTicks = frameTicks;
		following.LastMovedX = area.X;
		following.LastMovedY = area.Y;
		double num3 = ((lastMovedTicks > 0) ? Seconds(lastMovedTicks, frameTicks) : 0.0);
		if (lastMovedTicks <= 0 || num3 <= 0.002 || num3 >= 0.06)
		{
			following.LastSpeedX = (following.LastSpeedY = null);
			if (!following.IsSmoothInput)
			{
				return (X: 0.0, Y: 0.0);
			}
			double num4 = num * 60.0;
			double num5 = num2 * 60.0;
			following.LastSpeedX = num4;
			following.LastSpeedY = num5;
			return (X: 0.5 * num4, Y: 0.5 * num5);
		}
		double num6 = num / num3;
		double num7 = num2 / num3;
		bool smooth = following.IsSmoothInput;
		(double, double) result = (Steady(num6, following.LastSpeedX), Steady(num7, following.LastSpeedY));
		following.LastSpeedX = num6;
		following.LastSpeedY = num7;
		return result;
		double Steady(double raw, double? last)
		{
			if (last.HasValue)
			{
				double valueOrDefault = last.GetValueOrDefault();
				if (valueOrDefault != 0.0)
				{
					if (raw == 0.0 || raw > 0.0 != valueOrDefault > 0.0)
					{
						return 0.0;
					}
					double num8 = Math.Abs(raw);
					double num9 = Math.Abs(valueOrDefault);
					double num10 = ((num8 < num9) ? Math.Max(0.0, num8 - 0.5 * (num9 - num8)) : (0.5 * (num8 + num9)));
					if (!(raw > 0.0))
					{
						return 0.0 - num10;
					}
					return num10;
				}
			}
			if (!smooth)
			{
				return 0.0;
			}
			return raw;
		}
	}

	public void PageStopped()
	{
		Scroll scroll = this.scroll;
		if (scroll != null && scroll.SentMoving)
		{
			scroll.SentMoving = false;
			scroll.LastMovedTicks = 0L;
			scroll.LastSpeedX = (scroll.LastSpeedY = null);
			Area area = scroll.Area;
			if (area != null && area.IsKnown)
			{
				long num = Now();
				Send(area, (scroll.StartX, scroll.StartY), 0.0, 0.0, num);
				CarryAreasInside(area, 0, 0, (X: 0, Y: 0), 0.0, 0.0, num);
			}
		}
	}

	private void CarryAreasInside(Area area, int stepX, int stepY, (int X, int Y) sinceScrollBegan, double speedX, double speedY, long ticks, int depth = 0)
	{
		if (depth >= 8)
		{
			return;
		}
		Area[] array = areas.ToArray();
		foreach (Area area2 in array)
		{
			if (area2.Container == area)
			{
				if (stepX != 0 || stepY != 0)
				{
					area2.X += stepX;
					area2.Y += stepY;
					area2.Region = new ScrollRegion(area2.Region.X0 + stepX, area2.Region.Y0 + stepY, area2.Region.X1 + stepX, area2.Region.Y1 + stepY);
					area2.Anchors.Clear();
				}
				if (area2.IsLostWithContainer && area.IsKnown)
				{
					area2.IsLostWithContainer = false;
					MarkFound(area2);
				}
				Send(area2, (area2.X - sinceScrollBegan.X, area2.Y - sinceScrollBegan.Y), speedX, speedY, ticks);
				CarryAreasInside(area2, stepX, stepY, sinceScrollBegan, speedX, speedY, ticks, depth + 1);
			}
		}
	}

	private void LoseAreasInside(Area area, long ticks, int depth = 0)
	{
		if (depth >= 8)
		{
			return;
		}
		Area[] array = areas.ToArray();
		foreach (Area area2 in array)
		{
			if (area2.Container == area && area2.IsKnown)
			{
				MarkLost(area2, ticks);
				area2.IsLostWithContainer = true;
				Send(area2, null, 0.0, 0.0, ticks);
				LoseAreasInside(area2, ticks, depth + 1);
			}
		}
	}

	private void MarkLost(Area area, long ticks)
	{
		area.IsKnown = false;
		idleLookSpacingSeconds = 0.5;
		lock (recordGate)
		{
			if (records.TryGetValue(area.Id, out AreaRecord value))
			{
				value.LostSinceTicks = Math.Max(1L, ticks);
			}
		}
	}

	private void MarkFound(Area area)
	{
		area.IsKnown = true;
		lock (recordGate)
		{
			if (records.TryGetValue(area.Id, out AreaRecord value))
			{
				value.LostSinceTicks = 0L;
			}
		}
	}

	private void TakeAnchors(Scroll following)
	{
		Area area = following.Area;
		if (area == null)
		{
			return;
		}
		List<(int, int, ScrollEdge[], ScrollEdge[])> list = following.Window.Tracker.TakeNewAnchors();
		if (!following.StartIsKnown)
		{
			return;
		}
		foreach (var item in list)
		{
			area.Anchors.Add((following.StartX + item.Item1, following.StartY + item.Item2, item.Item3, item.Item4));
		}
		if (area.Anchors.Count > 48)
		{
			area.Anchors.RemoveRange(1, area.Anchors.Count - 48);
		}
	}

	private (int X, int Y)? FindLostPage(Area area, ScrollFrame frame, Func<bool>? stopsEarly = null)
	{
		if (area.IsKnown || area.IsLostWithContainer || area.Anchors.Count == 0 || area.Region.IsEmpty)
		{
			return null;
		}
		WatchedWindow watchedWindow = windows.Find((WatchedWindow known) => known.Handle == area.Window);
		if (watchedWindow == null)
		{
			return null;
		}
		int count = area.Anchors.Count;
		(int, int)? tuple = null;
		int num = 6;
		for (int num2 = 0; num2 < Math.Min(6, count); num2++)
		{
			if (num2 > 0 && stopsEarly != null && stopsEarly())
			{
				num = num2;
				break;
			}
			(int, int, ScrollEdge[], ScrollEdge[]) tuple2 = area.Anchors[count - 1 - (area.NextAnchorToTry + num2) % count];
			int? num3 = watchedWindow.Tracker.Locate(tuple2.Item3, frame, area.Region);
			if (num3.HasValue)
			{
				int valueOrDefault = num3.GetValueOrDefault();
				tuple = (tuple2.Item1, tuple2.Item2 + valueOrDefault);
				break;
			}
			(int, int)? tuple3 = watchedWindow.Tracker.LocateBothWays(tuple2.Item3, tuple2.Item4, frame, area.Region);
			if (tuple3.HasValue)
			{
				(int, int) valueOrDefault2 = tuple3.GetValueOrDefault();
				tuple = (tuple2.Item1 + valueOrDefault2.Item1, tuple2.Item2 + valueOrDefault2.Item2);
				break;
			}
		}
		if (tuple.HasValue)
		{
			(int, int) valueOrDefault3 = tuple.GetValueOrDefault();
			(int, int) value = (valueOrDefault3.Item1 - area.X, valueOrDefault3.Item2 - area.Y);
			area.X = valueOrDefault3.Item1;
			area.Y = valueOrDefault3.Item2;
			MarkFound(area);
			Log.Info("ScrollFollow", $"found the page again, {Points(area.X)}, {Points(area.Y)} pt from where it began");
			return value;
		}
		area.NextAnchorToTry = (area.NextAnchorToTry + num) % Math.Max(1, count);
		return null;
	}

	private long Points(int pixels)
	{
		return (long)((double)pixels / pixelsPerPoint);
	}

	private void LookForLostPage(ScrollFrame frame, Scroll following, int every, long frameTicks)
	{
		following.FramesSinceLook++;
		if (following.FramesSinceLook < every)
		{
			return;
		}
		Area area = following.Area;
		if (area != null)
		{
			following.FramesSinceLook = 0;
			(int, int)? tuple = FindLostPage(area, frame);
			if (tuple.HasValue)
			{
				(int, int) valueOrDefault = tuple.GetValueOrDefault();
				(int, int) totalOffset = following.Window.Tracker.TotalOffset;
				following.StartX = area.X - totalOffset.Item1;
				following.StartY = area.Y - totalOffset.Item2;
				following.StartIsKnown = true;
				following.LostFrames = 0;
				Send(area, (following.StartX, following.StartY), 0.0, 0.0, frameTicks);
				CarryAreasInside(area, valueOrDefault.Item1, valueOrDefault.Item2, (X: 0, Y: 0), 0.0, 0.0, frameTicks);
			}
		}
	}

	private static bool CanBeLookedFor(Area area)
	{
		if (!area.IsKnown && !area.IsLostWithContainer && area.Anchors.Count > 0)
		{
			return !area.Region.IsEmpty;
		}
		return false;
	}

	public bool HasLostPageToLookFor()
	{
		return areas.Exists(CanBeLookedFor);
	}

	public bool WantsIdleLook(long now)
	{
		if (Seconds(lastIdleLookTicks, now) >= idleLookSpacingSeconds)
		{
			return HasLostPageToLookFor();
		}
		return false;
	}

	public ScrollRegion? IdleLookRegion(bool screenChanged)
	{
		List<Area> list = areas.FindAll(CanBeLookedFor);
		if (list.Count == 0)
		{
			idleLooksOwed = 0;
			return null;
		}
		if (screenChanged)
		{
			idleLooksOwed = list.Count;
		}
		if (idleLooksOwed <= 0)
		{
			return null;
		}
		return list[nextIdleLookArea % list.Count].Region;
	}

	public bool LookForLostPagesWhileIdle(ScrollFrame frame, Func<bool>? stopsEarly = null)
	{
		List<Area> list = areas.FindAll(CanBeLookedFor);
		if (list.Count == 0)
		{
			return false;
		}
		lastIdleLookTicks = Now();
		idleLooksOwed = Math.Max(0, idleLooksOwed - 1);
		Area area = list[nextIdleLookArea % list.Count];
		nextIdleLookArea = (nextIdleLookArea + 1) % list.Count;
		frame.Hold();
		try
		{
			(int, int)? tuple = FindLostPage(area, frame, stopsEarly);
			if (tuple.HasValue)
			{
				(int, int) valueOrDefault = tuple.GetValueOrDefault();
				idleLookSpacingSeconds = 0.5;
				long num = Now();
				Send(area, null, 0.0, 0.0, num);
				CarryAreasInside(area, valueOrDefault.Item1, valueOrDefault.Item2, (X: 0, Y: 0), 0.0, 0.0, num);
				return true;
			}
			idleLookSpacingSeconds = Math.Min(4.0, idleLookSpacingSeconds * 1.5);
			return false;
		}
		finally
		{
			frame.Release();
		}
	}

	public void LookOnAtRest()
	{
		RestLook restLook = this.restLook;
		if (restLook == null)
		{
			return;
		}
		ScrollFrame frame = restLook.Frame;
		if (frame == null || restLook.Area.IsKnown || !areas.Contains(restLook.Area))
		{
			DropRestLook();
			return;
		}
		long num = Now();
		(int, int)? tuple = FindLostPage(restLook.Area, frame);
		if (tuple.HasValue)
		{
			(int, int) valueOrDefault = tuple.GetValueOrDefault();
			Send(restLook.Area, null, 0.0, 0.0, num);
			CarryAreasInside(restLook.Area, valueOrDefault.Item1, valueOrDefault.Item2, (X: 0, Y: 0), 0.0, 0.0, num);
			DropRestLook();
		}
		else if (--restLook.LooksLeft <= 0)
		{
			DropRestLook();
		}
	}

	private void DropRestLook()
	{
		RestLook restLook = this.restLook;
		if (restLook != null)
		{
			ScrollFrame.Set(ref restLook.Frame, null);
			this.restLook = null;
		}
	}

	public bool EndScrollIfOver(long now)
	{
		Scroll scroll = this.scroll;
		if (scroll == null)
		{
			return false;
		}
		double num = Seconds(scrollInputTicks, now);
		double num2 = Seconds(lastPageMoveTicks, now);
		double num3 = (scroll.IsSmoothInput ? Math.Min(num, num2) : num);
		int num4;
		if ((!(num > 0.6) || !(num2 > 0.25)) && !(num3 > 5.0))
		{
			num4 = ((num > 20.0) ? 1 : 0);
			if (num4 == 0)
			{
				goto IL_0077;
			}
		}
		else
		{
			num4 = 1;
		}
		EndScroll(now);
		goto IL_0077;
		IL_0077:
		return (byte)num4 != 0;
	}

	public void EndScroll(long now, bool beforeNewGesture = false)
	{
		Scroll scroll = this.scroll;
		if (scroll == null)
		{
			return;
		}
		WatchedWindow window = scroll.Window;
		if (scroll.IsDragged && HasMoved(window))
		{
			AbandonScrollOfMovedWindow(window);
			return;
		}
		if (window.Tracker.LostFrameCount > 0 || window.Tracker.ChangedMuchInPlace)
		{
			Area area = SettledArea(window.Tracker.Region, scroll);
			TakeAnchors(scroll);
			scroll.StartIsKnown = false;
			if (area.IsKnown)
			{
				MarkLost(area, now);
				Send(area, null, 0.0, 0.0, now);
				LoseAreasInside(area, now);
			}
		}
		else
		{
			TakeAnchors(scroll);
		}
		(int, int) totalOffset = window.Tracker.TotalOffset;
		if (!beforeNewGesture)
		{
			Area area2 = scroll.Area;
			if (area2 != null && !area2.IsKnown)
			{
				ScrollFrame scrollFrame = lastFrame;
				if (scrollFrame != null)
				{
					(int, int)? tuple = FindLostPage(area2, scrollFrame);
					if (tuple.HasValue)
					{
						(int, int) valueOrDefault = tuple.GetValueOrDefault();
						Send(area2, null, 0.0, 0.0, now);
						CarryAreasInside(area2, valueOrDefault.Item1, valueOrDefault.Item2, (X: 0, Y: 0), 0.0, 0.0, now);
					}
					else
					{
						int num = (area2.Anchors.Count + 6 - 1) / 6 - 1;
						if (num > 0 && !area2.IsLostWithContainer)
						{
							DropRestLook();
							RestLook restLook = new RestLook
							{
								Area = area2,
								LooksLeft = num
							};
							ScrollFrame.Set(ref restLook.Frame, scrollFrame);
							this.restLook = restLook;
						}
					}
				}
			}
		}
		Area area3 = scroll.Area;
		bool flag = area3 != null && !area3.IsKnown;
		if (!beforeNewGesture)
		{
			ScrollRegion scrollRegion = scroll.Area?.Region ?? window.Tracker.Region;
			string value = (scrollRegion.IsEmpty ? "" : $", seen in x {Points(scrollRegion.X0)}...{Points(scrollRegion.X1)}, y {Points(scrollRegion.Y0)}...{Points(scrollRegion.Y1)} pt");
			string value2 = ((!scroll.IsDragged) ? "scroll over: the page moved" : ((window.Tracker.Dragged == ScrollDragged.Page) ? "drag over: the page moved" : ((window.Tracker.Dragged == ScrollDragged.Thing) ? "drag over: it moved a thing over the page, which stayed; the thing went" : "drag over: what it held went")));
			Log.Info("ScrollFollow", $"{value2} {Points(totalOffset.Item1)}, {Points(totalOffset.Item2)} pt{value}{scroll.Timing.Summary}{(flag ? ", then went somewhere no scroll explains (its marks hide until it is found again)" : "")}");
		}
		if (scroll.SentMoving)
		{
			Area area4 = scroll.Area;
			if (area4 != null && area4.IsKnown)
			{
				Send(area4, null, 0.0, 0.0, now);
				CarryAreasInside(area4, 0, 0, (X: 0, Y: 0), 0.0, 0.0, now);
			}
		}
		this.scroll = null;
		window.Tracker.Finish();
		ScrollFrame.Set(ref lastFrame, null);
		ForgetInput();
		idleLookSpacingSeconds = 0.5;
	}

	private bool HasMoved(WatchedWindow window)
	{
		if (windowBoundsNow == null)
		{
			return false;
		}
		ScrollRegion? scrollRegion = windowBoundsNow(window.Handle);
		if (scrollRegion.HasValue)
		{
			ScrollRegion valueOrDefault = scrollRegion.GetValueOrDefault();
			ScrollRegion bounds = window.Bounds;
			if (Math.Abs(bounds.X0 - valueOrDefault.X0) <= 2 && Math.Abs(bounds.Y0 - valueOrDefault.Y0) <= 2 && Math.Abs(bounds.X1 - valueOrDefault.X1) <= 2)
			{
				return Math.Abs(bounds.Y1 - valueOrDefault.Y1) > 2;
			}
			return true;
		}
		return true;
	}

	private void AbandonScrollOfMovedWindow(WatchedWindow window)
	{
		Log.Info("ScrollFollow", "the drag moves its window: nothing in it is followed until the button is up");
		scroll = null;
		window.Tracker.Finish();
		ScrollFrame.Set(ref lastFrame, null);
		ForgetInput();
		nint handle = window.Handle;
		ForgetAreas((Area area) => area.Window == handle);
		windows.Remove(window);
		IgnoresDrag = true;
	}

	private void Send(Area area, (int X, int Y)? start, double speedX, double speedY, long frameTicks)
	{
		lock (recordGate)
		{
			if (!records.TryGetValue(area.Id, out AreaRecord value))
			{
				value = new AreaRecord
				{
					LostSinceTicks = (area.IsKnown ? 0 : Math.Max(1L, frameTicks))
				};
				records[area.Id] = value;
			}
			List<(long, int, int)> history = value.History;
			if (history.Count == 0)
			{
				goto IL_00a9;
			}
			if (history[history.Count - 1].Item2 != area.X)
			{
				goto IL_00a9;
			}
			if (history[history.Count - 1].Item3 != area.Y)
			{
				goto IL_00a9;
			}
			goto end_IL_000a;
			IL_00a9:
			history.Add((frameTicks, area.X, area.Y));
			if (history.Count > 9000)
			{
				long oldest = frameTicks - (long)(120.0 * (double)Stopwatch.Frequency);
				int num = history.FindIndex(((long Ticks, int X, int Y) entry) => entry.Ticks >= oldest);
				if (num > 1)
				{
					history.RemoveRange(0, num - 1);
				}
				else if (num < 0)
				{
					history.RemoveRange(0, history.Count - 1);
				}
			}
			end_IL_000a:;
		}
		if (IsSilent)
		{
			return;
		}
		Area container = area.Container;
		ScrollRegion scrollRegion = ((container != null) ? area.Region.Intersection(container.Region) : area.Region);
		ScreenScrollUpdate obj = new ScreenScrollUpdate(area.Id, area.X, area.Y, start?.X ?? area.X, start?.Y ?? area.Y, speedX, speedY, frameTicks, new RectD(scrollRegion.X0, scrollRegion.Y0, scrollRegion.Width, scrollRegion.Height), !area.IsKnown);
		try
		{
			onUpdate(obj);
		}
		catch (Exception ex)
		{
			Log.Warn("ScrollFollow", "scroll handler failed: " + ex.Message);
		}
	}
}
