using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using HeyClicky.Platform.Input;

namespace HeyClicky.Platform.Win32;

public sealed class ScreenDrawingStaleWatch : IDisposable, ILowLevelInputSink, IThreadPoolWorkItem
{
	private struct NativeRect
	{
		public int Left;

		public int Top;

		public int Right;

		public int Bottom;

		public readonly RectD ToRectD()
		{
			return new RectD(Left, Top, Right - Left, Bottom - Top);
		}
	}

	private struct NativePoint
	{
		public int X;

		public int Y;
	}

	private delegate bool EnumWindowsCallback(nint window, nint parameter);

	private const double FrontWindowMoveTolerancePoints = 4.0;

	private const int PollIntervalMilliseconds = 250;

	private const int WindowPollEveryNthTick = 2;

	private const double SmallestWatchedWidthPoints = 160.0;

	private const double SmallestWatchedHeightPoints = 120.0;

	private const double CoveringWindowAreaShare = 0.5;

	private readonly RectD displayBoundsPx;

	private readonly double displayScale;

	private readonly Action<string> onChanged;

	private readonly bool keepsWatchingAfterScroll;

	private long lastScrollReportTicks;

	private readonly Timer pollTimer;

	private readonly int ownProcessId = Environment.ProcessId;

	private int baselineProcessId;

	private nint watchedWindow;

	private RectD watchedWindowBounds;

	private int pollTicks;

	private int hasFired;

	private int disposed;

	private readonly StaleWatchPointerQueue pointerEvents = new StaleWatchPointerQueue();

	private readonly Action onSecondFingerLanded;

	private readonly Action onFingersMoved;

	private long touchLandingSeen = -1L;

	private double touchPanX;

	private double touchPanY;

	private const double DragBeginsAfterPoints = 3.0;

	private const int DragSettleMilliseconds = 300;

	private readonly Func<long, bool>? dragMovedThePage;

	private int pressState;

	private int pressX;

	private int pressY;

	private long pressTicks;

	private Timer? dragSettleTimer;

	private long pressVerdictTicks;

	private int pressVerdict;

	private const int GwlExStyle = -20;

	private const long WsExToolWindow = 128L;

	private const uint GaRoot = 2u;

	private const int DwmwaCloaked = 14;

	private static readonly HashSet<string> ScreenCaptureProcessNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "ScreenClippingHost", "SnippingTool", "ScreenSketch" };

	private readonly object captureProcessGate = new object();

	private int lastCheckedCaptureProcessId;

	private bool lastCheckedCaptureProcessIsCapture;

	public ScreenDrawingStaleWatch(DisplayInfo display, Action<string> onChanged, bool keepsWatchingAfterScroll = false, Func<long, bool>? dragMovedThePage = null)
	{
		displayBoundsPx = display.BoundsPx;
		displayScale = Math.Max(0.5, display.Scale);
		this.onChanged = onChanged;
		this.keepsWatchingAfterScroll = keepsWatchingAfterScroll;
		this.dragMovedThePage = dragMovedThePage;
		int num = ProcessOf(GetForegroundWindow());
		if (num == ownProcessId)
		{
			(nint, RectD)? tuple = FrontWindowOf((int processId) => processId != ownProcessId);
			num = (tuple.HasValue ? ProcessOf(tuple.GetValueOrDefault().Item1) : 0);
		}
		if (num != 0)
		{
			AdoptBaseline(num);
		}
		onSecondFingerLanded = OnSecondFingerLanded;
		onFingersMoved = OnFingersMoved;
		PrecisionTouchpad.SecondFingerLanded += onSecondFingerLanded;
		PrecisionTouchpad.FingersMoved += onFingersMoved;
		LowLevelInputHub.Shared.AddSink(this);
		LowLevelInputHub.Shared.Acquire();
		pollTimer = new Timer(delegate
		{
			Poll();
		}, null, 250, 250);
	}

	private void AdoptBaseline(int processId)
	{
		baselineProcessId = processId;
		(nint, RectD)? tuple = FrontWindowOf(processId);
		if (tuple.HasValue)
		{
			(watchedWindow, watchedWindowBounds) = tuple.GetValueOrDefault();
		}
	}

	private void Fire(string reason)
	{
		if (ClickyDriveState.IsDrivingNow || Interlocked.Exchange(ref hasFired, 1) == 1)
		{
			return;
		}
		Dispose();
		try
		{
			onChanged(reason);
		}
		catch (Exception ex)
		{
			Log.Warn("StaleWatch", "handler failed: " + ex.Message);
		}
	}

	private void Poll()
	{
		if (Volatile.Read(in hasFired) == 1 || Volatile.Read(in disposed) == 1)
		{
			return;
		}
		try
		{
			int num = ProcessOf(GetForegroundWindow());
			if (num != 0 && num != ownProcessId && !IsScreenCaptureProcess(num))
			{
				if (baselineProcessId == 0)
				{
					AdoptBaseline(num);
				}
				else if (num != baselineProcessId)
				{
					Log.Info("StaleWatch", $"another app came to the front (pid {num})");
					Fire("app switch");
					return;
				}
			}
			if (++pollTicks % 2 == 0)
			{
				string text = WatchedWindowChangeReason();
				if (text != null)
				{
					Fire(text);
				}
			}
		}
		catch (Exception ex)
		{
			Log.Warn("StaleWatch", "poll failed: " + ex.Message);
		}
	}

	private string? WatchedWindowChangeReason()
	{
		if (watchedWindow == 0)
		{
			return null;
		}
		if (!IsWindow(watchedWindow) || !IsWindowVisible(watchedWindow) || IsCloaked(watchedWindow))
		{
			return "window closed";
		}
		if (!GetWindowRect(watchedWindow, out var rect))
		{
			return null;
		}
		RectD rectD = rect.ToRectD();
		double num = 4.0 * displayScale;
		if (Math.Abs(rectD.X - watchedWindowBounds.X) > num || Math.Abs(rectD.Y - watchedWindowBounds.Y) > num || Math.Abs(rectD.Width - watchedWindowBounds.Width) > num || Math.Abs(rectD.Height - watchedWindowBounds.Height) > num)
		{
			return "window moved";
		}
		(nint, RectD)? tuple = FrontWindowOf(baselineProcessId);
		if (tuple.HasValue)
		{
			(nint, RectD) valueOrDefault = tuple.GetValueOrDefault();
			if (valueOrDefault.Item1 != watchedWindow)
			{
				double num2 = watchedWindowBounds.Width * watchedWindowBounds.Height;
				double num3 = OverlapArea(valueOrDefault.Item2, watchedWindowBounds);
				if (valueOrDefault.Item2.Width * valueOrDefault.Item2.Height >= num2 * 0.5 && num3 >= num2 * 0.5)
				{
					return "another window in front";
				}
			}
		}
		return null;
	}

	private (nint Handle, RectD Bounds)? FrontWindowOf(int processId)
	{
		if (processId != 0)
		{
			return FrontWindowOf((int candidate) => candidate == processId);
		}
		return null;
	}

	private (nint Handle, RectD Bounds)? FrontWindowOf(Func<int, bool> isWantedProcess)
	{
		(nint, RectD)? found = null;
		double minimumWidth = 160.0 * displayScale;
		double minimumHeight = 120.0 * displayScale;
		EnumWindows(delegate(nint window, nint _)
		{
			if (!isWantedProcess(ProcessOf(window)) || !IsWindowVisible(window) || IsCloaked(window))
			{
				return true;
			}
			if ((GetWindowLongPtr(window, -20) & 0x80) != 0L)
			{
				return true;
			}
			if (!GetWindowRect(window, out var rect))
			{
				return true;
			}
			RectD rectD = rect.ToRectD();
			if (rectD.Width < minimumWidth || rectD.Height < minimumHeight)
			{
				return true;
			}
			if (OverlapArea(rectD, displayBoundsPx) < rectD.Width * rectD.Height * 0.5)
			{
				return true;
			}
			found = (window, rectD);
			return false;
		}, 0);
		return found;
	}

	private static double OverlapArea(RectD first, RectD second)
	{
		double num = Math.Min(first.Right, second.Right) - Math.Max(first.X, second.X);
		double num2 = Math.Min(first.Bottom, second.Bottom) - Math.Max(first.Y, second.Y);
		if (!(num > 0.0) || !(num2 > 0.0))
		{
			return 0.0;
		}
		return num * num2;
	}

	void ILowLevelInputSink.OnKey(in LowLevelKeyEvent keyEvent)
	{
	}

	void ILowLevelInputSink.OnMouseButton(LowLevelMouseButtonKind kind, int x, int y, uint timeMs)
	{
		if (Volatile.Read(in hasFired) == 1)
		{
			return;
		}
		if ((double)x < displayBoundsPx.X || (double)x >= displayBoundsPx.Right || (double)y < displayBoundsPx.Y || (double)y >= displayBoundsPx.Bottom)
		{
			if (kind != LowLevelMouseButtonKind.Wheel)
			{
				pressState = 0;
			}
		}
		else if (kind <= LowLevelMouseButtonKind.Middle)
		{
			pressX = x;
			pressY = y;
			pressTicks = Stopwatch.GetTimestamp();
			pressState = 1;
			Queue(StaleWatchPointerKind.Press, x, y, pressTicks);
		}
		else
		{
			Queue((kind != LowLevelMouseButtonKind.Wheel) ? StaleWatchPointerKind.Click : StaleWatchPointerKind.Scroll, x, y, 0L);
		}
	}

	private void Queue(StaleWatchPointerKind kind, int x, int y, long pressedTicks)
	{
		if (pointerEvents.Add(new StaleWatchPointerEvent(kind, x, y, pressedTicks)))
		{
			ThreadPool.UnsafeQueueUserWorkItem(this, preferLocal: false);
		}
	}

	internal static bool IsDrag(int dx, int dy, double scale)
	{
		double num = 3.0 * scale;
		return (double)dx * (double)dx + (double)dy * (double)dy >= num * num;
	}

	void ILowLevelInputSink.OnRawMouse(ushort buttonFlags, bool isPhysical, nuint extraInfo)
	{
		if (pressState == 0 || Volatile.Read(in hasFired) == 1 || extraInfo == 1212369995)
		{
			return;
		}
		if (buttonFlags == 0)
		{
			if (pressState == 1 && GetCursorPos(out var point) && IsDrag(point.X - pressX, point.Y - pressY, displayScale))
			{
				pressState = 2;
			}
		}
		else if ((buttonFlags & 0x2A) != 0 && (!isPhysical || !ClickyUserInputBlocker.HoldsPhysicalMouse))
		{
			bool flag = pressState == 2;
			pressState = 0;
			Queue((!flag || dragMovedThePage == null) ? StaleWatchPointerKind.Click : StaleWatchPointerKind.DragEnd, pressX, pressY, pressTicks);
		}
	}

	private void OnSecondFingerLanded()
	{
		TouchpadSnapshot snapshot = PrecisionTouchpad.Snapshot;
		if (!snapshot.KnowsPositions && snapshot.Fingers == 2)
		{
			QueueTouchpadScroll();
		}
	}

	private void OnFingersMoved()
	{
		TouchpadSnapshot snapshot = PrecisionTouchpad.Snapshot;
		if (!snapshot.KnowsPositions || snapshot.Fingers != 2)
		{
			touchLandingSeen = -1L;
		}
		else if (snapshot.Landings != touchLandingSeen)
		{
			touchLandingSeen = snapshot.Landings;
			touchPanX = snapshot.PanX;
			touchPanY = snapshot.PanY;
		}
		else if (!(Math.Abs(snapshot.PanX - touchPanX) + Math.Abs(snapshot.PanY - touchPanY) < 0.005))
		{
			touchPanX = snapshot.PanX;
			touchPanY = snapshot.PanY;
			QueueTouchpadScroll();
		}
	}

	private void QueueTouchpadScroll()
	{
		if (Volatile.Read(in hasFired) != 1 && GetCursorPos(out var point) && !((double)point.X < displayBoundsPx.X) && !((double)point.X >= displayBoundsPx.Right) && !((double)point.Y < displayBoundsPx.Y) && !((double)point.Y >= displayBoundsPx.Bottom))
		{
			Queue(StaleWatchPointerKind.Scroll, point.X, point.Y, 0L);
		}
	}

	void IThreadPoolWorkItem.Execute()
	{
		StaleWatchPointerEvent pointerEvent;
		while (pointerEvents.TryTake(out pointerEvent))
		{
			try
			{
				Handle(pointerEvent);
			}
			catch (Exception ex)
			{
				Log.Warn("StaleWatch", "a click or scroll was not handled: " + ex.Message);
			}
		}
	}

	private void Handle(StaleWatchPointerEvent pointerEvent)
	{
		if (Volatile.Read(in hasFired) == 1)
		{
			return;
		}
		StaleWatchPointerEvent staleWatchPointerEvent = pointerEvent;
		staleWatchPointerEvent.Deconstruct(out var Kind, out var X, out var Y, out var PressedTicks);
		StaleWatchPointerKind staleWatchPointerKind = Kind;
		int x = X;
		int y = Y;
		long pressedAt = PressedTicks;
		bool flag = staleWatchPointerKind == StaleWatchPointerKind.Scroll;
		bool flag2 = pressedAt != 0;
		if (flag2)
		{
			bool flag3 = ((staleWatchPointerKind == StaleWatchPointerKind.Click || (uint)(staleWatchPointerKind - 3) <= 1u) ? true : false);
			flag2 = flag3;
		}
		int num = ((flag2 && pressVerdictTicks == pressedAt) ? pressVerdict : 0);
		if (num == 0)
		{
			nint ancestor = GetAncestor(WindowFromPoint(new NativePoint
			{
				X = x,
				Y = y
			}), 2u);
			int num2 = ((ancestor != 0) ? ProcessOf(ancestor) : 0);
			num = (((num2 == ownProcessId && ancestor != 0) || (num2 != 0 && IsScreenCaptureProcess(num2))) ? 1 : 2);
			if (staleWatchPointerKind == StaleWatchPointerKind.Press)
			{
				pressVerdict = num;
				pressVerdictTicks = pressedAt;
			}
		}
		if (staleWatchPointerKind == StaleWatchPointerKind.Press || num == 1)
		{
			return;
		}
		if (flag && keepsWatchingAfterScroll)
		{
			if (ClickyDriveState.IsDrivingNow)
			{
				return;
			}
			long tickCount = Environment.TickCount64;
			if (tickCount - Interlocked.Read(in lastScrollReportTicks) >= 1000)
			{
				Interlocked.Exchange(ref lastScrollReportTicks, tickCount);
				try
				{
					onChanged("scroll");
				}
				catch (Exception ex)
				{
					Log.Warn("StaleWatch", "handler failed: " + ex.Message);
				}
			}
		}
		else if (staleWatchPointerKind == StaleWatchPointerKind.DragEnd)
		{
			dragSettleTimer?.Dispose();
			dragSettleTimer = new Timer(delegate
			{
				SettleDrag(pressedAt);
			}, null, 300, -1);
		}
		else
		{
			Fire(flag ? "scroll" : "click");
		}
	}

	private void SettleDrag(long pressedAt)
	{
		if (Volatile.Read(in hasFired) != 1 && Volatile.Read(in disposed) != 1)
		{
			bool flag = false;
			try
			{
				flag = dragMovedThePage?.Invoke(pressedAt) ?? false;
			}
			catch (Exception ex)
			{
				Log.Warn("StaleWatch", "drag handler failed: " + ex.Message);
			}
			if (!flag)
			{
				Fire("click");
			}
		}
	}

	public void Dispose()
	{
		if (Interlocked.Exchange(ref disposed, 1) != 1)
		{
			pollTimer?.Dispose();
			dragSettleTimer?.Dispose();
			PrecisionTouchpad.SecondFingerLanded -= onSecondFingerLanded;
			PrecisionTouchpad.FingersMoved -= onFingersMoved;
			LowLevelInputHub.Shared.RemoveSink(this);
			LowLevelInputHub.Shared.Release();
		}
	}

	private bool IsScreenCaptureProcess(int processId)
	{
		lock (captureProcessGate)
		{
			if (processId == lastCheckedCaptureProcessId)
			{
				return lastCheckedCaptureProcessIsCapture;
			}
			bool result;
			try
			{
				using Process process = Process.GetProcessById(processId);
				result = ScreenCaptureProcessNames.Contains(process.ProcessName);
			}
			catch
			{
				result = false;
			}
			lastCheckedCaptureProcessId = processId;
			lastCheckedCaptureProcessIsCapture = result;
			return result;
		}
	}

	private static int ProcessOf(nint window)
	{
		if (window == 0)
		{
			return 0;
		}
		GetWindowThreadProcessId(window, out var processId);
		return (int)processId;
	}

	private static bool IsCloaked(nint window)
	{
		if (DwmGetWindowAttribute(window, 14, out var value, 4) == 0)
		{
			return value != 0;
		}
		return false;
	}

	[DllImport("user32.dll")]
	private static extern nint GetForegroundWindow();

	[DllImport("user32.dll")]
	private static extern uint GetWindowThreadProcessId(nint window, out uint processId);

	[DllImport("user32.dll")]
	private static extern bool EnumWindows(EnumWindowsCallback callback, nint parameter);

	[DllImport("user32.dll")]
	private static extern bool IsWindow(nint window);

	[DllImport("user32.dll")]
	private static extern bool IsWindowVisible(nint window);

	[DllImport("user32.dll")]
	private static extern bool GetWindowRect(nint window, out NativeRect rect);

	[DllImport("user32.dll", EntryPoint = "GetWindowLongPtrW")]
	private static extern long GetWindowLongPtr(nint window, int index);

	[DllImport("user32.dll")]
	private static extern nint WindowFromPoint(NativePoint point);

	[DllImport("user32.dll")]
	private static extern bool GetCursorPos(out NativePoint point);

	[DllImport("user32.dll")]
	private static extern nint GetAncestor(nint window, uint flags);

	[DllImport("dwmapi.dll")]
	private static extern int DwmGetWindowAttribute(nint window, int attribute, out int value, int size);
}
