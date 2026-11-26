using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using HeyClicky.Platform.Input;
using HeyClicky.Platform.Win32;
using Vortice.DXGI;
using Vortice.Direct3D11;

namespace HeyClicky.Platform.Capture;

internal sealed class ScreenScrollFollower : IScreenScrollFollower, IDisposable, ILowLevelInputSink
{
	private readonly record struct ScrollInput(long Ticks, int X, int Y, bool FromKey, bool IsSmooth, bool BeginsGesture = false, bool IsDrag = false, bool IsTouchpad = false);

	private readonly record struct WaitingInput(ScrollInput Input, nint Window, ScrollRegion Bounds);

	private struct NativeRect
	{
		public int Left;

		public int Top;

		public int Right;

		public int Bottom;
	}

	private struct NativePoint
	{
		public int X;

		public int Y;
	}

	private const double LongestAfterInputSeconds = 5.0;

	private const double SmallestScrolledWindowPoints = 80.0;

	private const double LongestIdleSeconds = 600.0;

	private const int IdleLookMilliseconds = 250;

	private const uint FrameWaitMilliseconds = 8u;

	private const int FramesKeptBetweenScrolls = 1;

	internal const double TouchpadMovesAfterWidths = 0.005;

	private const double UnplacedFingersCountSeconds = 5.0;

	private const int FirstReopenWaitMilliseconds = 250;

	private const int LongestReopenWaitMilliseconds = 8000;

	private const string CaptureWasReleased = "the screen capture was released";

	private readonly ScreenCaptureService service;

	private readonly DisplayInfo display;

	private readonly DesktopDuplicationSource source;

	private readonly CaptureGpu gpu;

	private readonly Action? onStopped;

	private readonly Thread thread;

	private readonly int ownProcessId = Environment.ProcessId;

	private readonly AutoResetEvent wake = new AutoResetEvent(initialState: false);

	private readonly Action wakeForTouchpad;

	private readonly Action onDesktopSwitched;

	private const int Running = 0;

	private const int StoppedByOwner = 1;

	private const int StoppedByCapture = 2;

	private int stopRequest;

	private volatile string? captureStopReason;

	private int started;

	private int tornDown;

	private volatile bool isFollowing;

	private volatile bool desktopSwitched;

	private readonly object inputGate = new object();

	private ScrollInput latestInput;

	private int sidewaysInputCount;

	private int uprightInputCount;

	private bool isButtonDown;

	private long buttonDownTicks;

	private long buttonUpTicks;

	private long pressPlaceTicks;

	private int pressPlaceX;

	private int pressPlaceY;

	private volatile bool isButtonDownNow;

	private volatile bool pressIsOnDisplayNow;

	private const double DragBeginsAfterPoints = 3.0;

	private const double PressReferenceKeptSeconds = 5.0;

	private readonly ScreenScrollAreas pages;

	private long handledInputTicks;

	private long consideredInputTicks;

	private ScrollInput inputNow;

	private WaitingInput? waiting;

	private int frameWidth;

	private int frameHeight;

	private ModeRotation rotation;

	private readonly Stack<ScrollFrame> freeFrames = new Stack<ScrollFrame>();

	private int sidewaysInputsTaken;

	private int uprightInputsTaken;

	private bool touchpadFingersWereDown;

	private long touchpadLandingsSeen;

	private double touchpadPanX;

	private double touchpadPanY;

	private long presentCountLookedAt = -1L;

	private bool needsReopen;

	private long reopenAfterTicks;

	private int reopenWaitMilliseconds = 250;

	private long pressTicks;

	private int pressX;

	private int pressY;

	private int dragPointerX;

	private int dragPointerY;

	private bool pressIsOnDisplay;

	private bool pressIsDrag;

	private bool pressEndWasNoted;

	private int dragOriginX;

	private int dragOriginY;

	private ScrollFrame? pressReference;

	private nint pressReferenceWindow;

	private ScrollRegion pressReferenceBounds;

	private long pressReferenceTicks;

	private (nint Window, ScrollRegion Bounds)? pressReferenceWanted;

	private bool keepsPreviousFrame;

	private const uint GaRoot = 2u;

	private const uint GwHwndNext = 2u;

	private const int GwlExStyle = -20;

	private const int DwmwaExtendedFrameBounds = 9;

	private const int DwmwaCloaked = 14;

	private const long WsExTransparent = 32L;

	public bool IsFollowing => isFollowing;

	internal CaptureGpu Gpu => gpu;

	private bool IsStopRequested => Volatile.Read(in stopRequest) != 0;

	private static bool ScreenshotHasTheScreen
	{
		get
		{
			if (CaptureExclusion.OwnWindowsShowInFrames)
			{
				return CaptureExclusion.IsTakingOwnScreenshot;
			}
			return false;
		}
	}

	public IReadOnlyDictionary<string, PointD> PositionsAt(long ticks)
	{
		return pages.PositionsAt(ticks);
	}

	public IReadOnlyList<string> ForgetPagesLostBefore(long ticks)
	{
		IReadOnlyList<string> readOnlyList = pages.ForgetPagesLostBefore(ticks);
		if (readOnlyList.Count > 0)
		{
			Wake();
		}
		return readOnlyList;
	}

	public ScreenScrollFollower(ScreenCaptureService service, DisplayInfo display, DesktopDuplicationSource source, CaptureGpu gpu, Action<ScreenScrollUpdate> onUpdate, Action? onStopped)
	{
		this.service = service;
		this.display = display;
		this.source = source;
		this.gpu = gpu;
		this.onStopped = onStopped;
		pages = new ScreenScrollAreas(Math.Max(0.5, display.Scale), onUpdate, null, BoundsNow);
		wakeForTouchpad = Wake;
		onDesktopSwitched = delegate
		{
			desktopSwitched = true;
			Wake();
		};
		thread = new Thread(Run)
		{
			IsBackground = true,
			Name = "Clicky scroll follow"
		};
	}

	internal void Start()
	{
		if (Interlocked.Exchange(ref started, 1) == 1)
		{
			return;
		}
		try
		{
			service.HoldWarm();
			LowLevelInputHub.Shared.AddSink(this);
			LowLevelInputHub.Shared.Acquire();
			PrecisionTouchpad.SecondFingerLanded += wakeForTouchpad;
			PrecisionTouchpad.FingersMoved += wakeForTouchpad;
			DesktopSwitchWatch.Switched += onDesktopSwitched;
			isFollowing = true;
			thread.Start();
		}
		catch
		{
			isFollowing = false;
			TearDown();
			throw;
		}
	}

	public void Dispose()
	{
		if (Interlocked.CompareExchange(ref stopRequest, 1, 0) == 0)
		{
			isFollowing = false;
			pages.IsSilent = true;
			Wake();
		}
	}

	internal void StopBecause(string why)
	{
		captureStopReason = why;
		if (Interlocked.CompareExchange(ref stopRequest, 2, 0) == 0)
		{
			isFollowing = false;
			pages.IsSilent = true;
			Wake();
		}
	}

	internal bool WaitUntilEnded(int milliseconds)
	{
		if (Volatile.Read(in started) == 0 || Thread.CurrentThread == thread)
		{
			return true;
		}
		try
		{
			return thread.Join(milliseconds);
		}
		catch (ThreadStateException)
		{
			return true;
		}
	}

	private void Wake()
	{
		try
		{
			wake.Set();
		}
		catch (ObjectDisposedException)
		{
		}
	}

	private void TearDown()
	{
		if (Interlocked.Exchange(ref tornDown, 1) != 1)
		{
			LowLevelInputHub.Shared.RemoveSink(this);
			LowLevelInputHub.Shared.Release();
			PrecisionTouchpad.SecondFingerLanded -= wakeForTouchpad;
			PrecisionTouchpad.FingersMoved -= wakeForTouchpad;
			DesktopSwitchWatch.Switched -= onDesktopSwitched;
			service.ReleaseWarm();
			service.FollowerEnded(this);
			wake.Dispose();
		}
	}

	private static double Seconds(long fromTicks, long toTicks)
	{
		return (double)(toTicks - fromTicks) / (double)Stopwatch.Frequency;
	}

	private bool IsOnDisplay(int x, int y)
	{
		if ((double)x >= display.BoundsPx.X && (double)x < display.BoundsPx.Right && (double)y >= display.BoundsPx.Y)
		{
			return (double)y < display.BoundsPx.Bottom;
		}
		return false;
	}

	void ILowLevelInputSink.OnMouseButton(LowLevelMouseButtonKind kind, int x, int y, uint timeMs)
	{
		if (kind <= LowLevelMouseButtonKind.Middle)
		{
			lock (inputGate)
			{
				pressPlaceTicks = buttonDownTicks;
				pressPlaceX = x;
				pressPlaceY = y;
			}
			pressIsOnDisplayNow = IsOnDisplay(x, y);
		}
	}

	void ILowLevelInputSink.OnWheel(bool isSideways, short delta, int x, int y)
	{
		if (IsOnDisplay(x, y))
		{
			NoteInput(x, y, fromKey: false, delta % 120 != 0, beginsGesture: false, isDrag: false, isTouchpad: false, isSideways, 0L);
			Wake();
		}
	}

	void ILowLevelInputSink.OnRawMouse(ushort buttonFlags, bool isPhysical, nuint extraInfo)
	{
		if ((buttonFlags & 0x15) != 0)
		{
			lock (inputGate)
			{
				isButtonDown = true;
				buttonDownTicks = Stopwatch.GetTimestamp();
			}
			isButtonDownNow = true;
			pressIsOnDisplayNow = false;
			Wake();
		}
		else if ((buttonFlags & 0x2A) != 0)
		{
			lock (inputGate)
			{
				isButtonDown = false;
				buttonUpTicks = Stopwatch.GetTimestamp();
			}
			isButtonDownNow = false;
			Wake();
		}
		else if (buttonFlags == 0 && isButtonDownNow && pressIsOnDisplayNow)
		{
			Wake();
		}
	}

	void ILowLevelInputSink.OnKey(in LowLevelKeyEvent keyEvent)
	{
		if (keyEvent.IsDown)
		{
			uint virtualKey = keyEvent.VirtualKey;
			if (virtualKey - 32 <= 8)
			{
				NoteInput(0, 0, fromKey: true, smooth: false, beginsGesture: false, isDrag: false, isTouchpad: false, false, 0L);
				Wake();
			}
		}
	}

	private void NoteInput(int x, int y, bool fromKey, bool smooth, bool beginsGesture = false, bool isDrag = false, bool isTouchpad = false, bool? sideways = null, long ticks = 0L)
	{
		lock (inputGate)
		{
			if (sideways == true)
			{
				sidewaysInputCount++;
			}
			else if (sideways == false)
			{
				uprightInputCount++;
			}
			if (ticks == 0L)
			{
				ticks = Stopwatch.GetTimestamp();
			}
			if (ticks >= latestInput.Ticks)
			{
				latestInput = new ScrollInput(ticks, x, y, fromKey, smooth, beginsGesture, isDrag, isTouchpad);
			}
		}
	}

	private ScrollInput LatestInput()
	{
		lock (inputGate)
		{
			return latestInput;
		}
	}

	private bool HasNewInput()
	{
		lock (inputGate)
		{
			return (latestInput.Ticks > handledInputTicks && latestInput.Ticks > consideredInputTicks) || buttonDownTicks != pressTicks;
		}
	}

	private (int Sideways, int Upright) TakeInputDirections()
	{
		int num;
		int num2;
		lock (inputGate)
		{
			num = sidewaysInputCount;
			num2 = uprightInputCount;
		}
		(int, int) result = (num - sidewaysInputsTaken, num2 - uprightInputsTaken);
		sidewaysInputsTaken = num;
		uprightInputsTaken = num2;
		return result;
	}

	private static long Ticks(double stopwatchSeconds)
	{
		return (long)(stopwatchSeconds * (double)Stopwatch.Frequency);
	}

	private void NoteTouchpad(long now)
	{
		TouchpadSnapshot snapshot = PrecisionTouchpad.Snapshot;
		bool flag = snapshot.Present && snapshot.Fingers == 2;
		bool flag2 = snapshot.Landings != touchpadLandingsSeen;
		touchpadLandingsSeen = snapshot.Landings;
		bool flag3 = flag && (flag2 || !touchpadFingersWereDown);
		touchpadFingersWereDown = flag;
		double value = snapshot.PanX - touchpadPanX;
		double value2 = snapshot.PanY - touchpadPanY;
		if (!flag || flag3)
		{
			touchpadPanX = snapshot.PanX;
			touchpadPanY = snapshot.PanY;
			if (!flag)
			{
				return;
			}
			value = (value2 = 0.0);
		}
		bool flag4 = (snapshot.KnowsPositions ? (Math.Abs(value) + Math.Abs(value2) >= 0.005) : (snapshot.LandedAt > 0.0 && Seconds(Ticks(snapshot.LandedAt), now) < 5.0));
		if (!flag3 && !flag4)
		{
			return;
		}
		PointD p = DisplayEnumerator.CursorPositionPx();
		if (!display.BoundsPx.Contains(p))
		{
			return;
		}
		bool? sideways = null;
		long num = (flag3 ? Ticks(snapshot.LandedAt) : now);
		if (flag4 && snapshot.KnowsPositions)
		{
			sideways = Math.Abs(value) > Math.Abs(value2);
			touchpadPanX = snapshot.PanX;
			touchpadPanY = snapshot.PanY;
			if (!flag3)
			{
				num = Ticks(snapshot.MovedAt);
			}
		}
		NoteInput((int)p.X, (int)p.Y, fromKey: false, smooth: true, flag3, isDrag: false, isTouchpad: true, sideways, (num > 0) ? num : now);
	}

	internal static bool HasBecomeDrag(int distanceX, int distanceY, double pixelsPerPoint)
	{
		return Math.Sqrt((double)distanceX * (double)distanceX + (double)distanceY * (double)distanceY) >= 3.0 * Math.Max(0.5, pixelsPerPoint);
	}

	private void NoteDrag(long now)
	{
		bool flag;
		long num;
		long ticks;
		long num2;
		int num3;
		int num4;
		lock (inputGate)
		{
			flag = isButtonDown;
			num = buttonDownTicks;
			ticks = buttonUpTicks;
			num2 = pressPlaceTicks;
			num3 = pressPlaceX;
			num4 = pressPlaceY;
		}
		if (num != pressTicks)
		{
			pressTicks = num;
			bool num5 = num2 == num;
			if (num5)
			{
				int num6 = num3;
				int num7 = num4;
				pressX = num6;
				pressY = num7;
			}
			else
			{
				PointD pointD = DisplayEnumerator.CursorPositionPx();
				int num7 = (int)pointD.X;
				int num6 = (int)pointD.Y;
				pressX = num7;
				pressY = num6;
			}
			dragPointerX = pressX;
			dragPointerY = pressY;
			pressIsOnDisplay = IsOnDisplay(pressX, pressY);
			if (!num5)
			{
				pressIsOnDisplayNow = pressIsOnDisplay;
			}
			pressIsDrag = false;
			pressEndWasNoted = false;
			pages.NewPress();
			ScrollFrame.Set(ref pressReference, null);
			pressReferenceWanted = ((flag && pressIsOnDisplay) ? ScrolledWindow(new ScrollInput(now, pressX, pressY, FromKey: false, IsSmooth: true)) : (((nint, ScrollRegion)?)null));
		}
		if (pressReference != null && Seconds(pressReferenceTicks, now) > 5.0)
		{
			ScrollFrame.Set(ref pressReference, null);
		}
		if (!flag)
		{
			pressReferenceWanted = null;
			if (!pressIsDrag)
			{
				ScrollFrame.Set(ref pressReference, null);
			}
			else
			{
				if (pressEndWasNoted)
				{
					return;
				}
				pressEndWasNoted = true;
				if (pages.IsDragged)
				{
					pages.NoteScrollInput(ticks, isSmooth: true);
				}
				else if (!pages.IgnoresDrag && !pages.IsScrolling)
				{
					WaitingInput? waitingInput = waiting;
					if (!waitingInput.HasValue)
					{
						dragOriginX = dragPointerX;
						dragOriginY = dragPointerY;
						NoteInput(pressX, pressY, fromKey: false, smooth: true, beginsGesture: false, isDrag: true, isTouchpad: false, null, 0L);
					}
				}
			}
		}
		else
		{
			if (!pressIsOnDisplay)
			{
				return;
			}
			PointD pointD2 = DisplayEnumerator.CursorPositionPx();
			int num8 = (int)pointD2.X;
			int num9 = (int)pointD2.Y;
			bool flag2 = false;
			if (!pressIsDrag)
			{
				if (!HasBecomeDrag(num8 - pressX, num9 - pressY, display.Scale))
				{
					return;
				}
				pressIsDrag = true;
				flag2 = true;
			}
			if (!pages.IgnoresDrag && (flag2 || num8 != dragPointerX || num9 != dragPointerY))
			{
				bool value = Math.Abs(num8 - dragPointerX) > Math.Abs(num9 - dragPointerY);
				if (!pages.IsDragged || flag2)
				{
					dragOriginX = (flag2 ? pressX : dragPointerX);
					dragOriginY = (flag2 ? pressY : dragPointerY);
				}
				else
				{
					pages.NoteDragPointer(now, num8 - (int)display.BoundsPx.X, num9 - (int)display.BoundsPx.Y);
				}
				dragPointerX = num8;
				dragPointerY = num9;
				NoteInput(pressX, pressY, fromKey: false, smooth: true, flag2, isDrag: true, isTouchpad: false, value, 0L);
			}
		}
	}

	private void Run()
	{
		using (DpiAwarenessScope.PerMonitorV2())
		{
			string text = null;
			bool failed = false;
			try
			{
				text = Follow(out failed);
			}
			catch (Exception ex)
			{
				text = ex.Message;
				failed = true;
			}
			try
			{
				waiting = null;
				ScrollFrame.Set(ref pressReference, null);
				pages.Reset();
				freeFrames.Clear();
				lock (gpu.Gate)
				{
					if (!gpu.IsDisposed && !source.IsDisposed)
					{
						if (keepsPreviousFrame)
						{
							source.KeepPreviousFrame(keeps: false);
						}
						if (!service.HasOtherFollowerOn(gpu, this))
						{
							gpu.ReleaseFollowerStaging();
						}
					}
					keepsPreviousFrame = false;
				}
			}
			catch (Exception ex2)
			{
				Log.Warn("ScrollFollow", "letting go of the frames failed: " + ex2.Message);
			}
			isFollowing = false;
			TearDown();
			int num = Volatile.Read(in stopRequest);
			object obj;
			switch (num)
			{
			case 1:
				return;
			default:
				obj = text ?? "its thread ended";
				break;
			case 2:
				obj = captureStopReason ?? "the screen capture was released";
				break;
			}
			string text2 = (string)obj;
			if (failed && num == 0)
			{
				Log.Warn("ScrollFollow", "stopped following scrolls on " + display.DeviceName + ": " + text2);
			}
			else
			{
				Log.Info("ScrollFollow", "no longer following scrolls on " + display.DeviceName + ": " + text2);
			}
			try
			{
				onStopped?.Invoke();
			}
			catch (Exception ex3)
			{
				Log.Warn("ScrollFollow", "the stopped handler failed: " + ex3.Message);
			}
		}
	}

	private string? Follow(out bool failed)
	{
		failed = false;
		for (int i = 0; i < 1000; i += 10)
		{
			if (!ScreenshotHasTheScreen)
			{
				break;
			}
			if (IsStopRequested)
			{
				break;
			}
			wake.WaitOne(10);
		}
		if (IsStopRequested)
		{
			return null;
		}
		lock (gpu.Gate)
		{
			if (gpu.IsDisposed || source.IsDisposed)
			{
				return "the screen capture was released";
			}
			source.KeepPreviousFrame(keeps: true);
			keepsPreviousFrame = true;
			source.AcquireCurrentFrame(250u, forOwnScreenshot: false);
			rotation = source.Rotation;
			(int, int) tuple = ScanOut.Size(rotation, source.Width, source.Height);
			frameWidth = tuple.Item1;
			frameHeight = tuple.Item2;
			needsReopen = (object)source.LastFrame == null;
		}
		if (frameWidth <= 0 || frameHeight <= 0 || Math.Abs((double)frameWidth - display.BoundsPx.Width) > 1.0 || Math.Abs((double)frameHeight - display.BoundsPx.Height) > 1.0)
		{
			return $"the display is {display.BoundsPx.Width}x{display.BoundsPx.Height} but its frames are {frameWidth}x{frameHeight}";
		}
		Log.Info("ScrollFollow", $"following scrolls on {display.DeviceName} ({frameWidth}x{frameHeight}, scale {display.Scale:0.##})");
		long timestamp = Stopwatch.GetTimestamp();
		ScrollFollowFailures scrollFollowFailures = new ScrollFollowFailures();
		bool flag = false;
		while (!IsStopRequested)
		{
			long timestamp2 = Stopwatch.GetTimestamp();
			NoteTouchpad(timestamp2);
			NoteDrag(timestamp2);
			inputNow = LatestInput();
			(int Sideways, int Upright) tuple2 = TakeInputDirections();
			int item = tuple2.Sideways;
			int item2 = tuple2.Upright;
			string failure = null;
			bool flag2 = false;
			bool flag3 = false;
			try
			{
				pages.ForgetRequestedAreas();
				if (pages.IsScrolling && inputNow.Ticks > consideredInputTicks)
				{
					consideredInputTicks = inputNow.Ticks;
					nint num = WindowTakingInput(inputNow);
					if (num == pages.ScrollingWindow)
					{
						bool num2;
						if (!inputNow.IsDrag)
						{
							num2 = pages.IsNewGesture(inputNow.Ticks, inputNow.IsTouchpad, inputNow.BeginsGesture);
						}
						else
						{
							if (inputNow.BeginsGesture)
							{
								goto IL_03b9;
							}
							num2 = !pages.IsDragged;
						}
						if (num2)
						{
							goto IL_03b9;
						}
						pages.NoteScrollInput(inputNow.Ticks, inputNow.IsSmooth, inputNow.IsTouchpad);
					}
					else if (num != 0 && !IsOwnWindow(num))
					{
						pages.EndScroll(timestamp2);
						ScrollEnded();
					}
				}
				goto IL_041f;
				IL_041f:
				pages.NoteInputDirections(item, item2);
				bool flag4 = false;
				(nint, ScrollRegion)? tuple3;
				if (!pages.IsScrolling)
				{
					if (Seconds(Math.Max(inputNow.Ticks, timestamp), timestamp2) > 600.0)
					{
						return "nothing has scrolled for ten minutes";
					}
					if (inputNow.Ticks > handledInputTicks)
					{
						handledInputTicks = inputNow.Ticks;
						consideredInputTicks = inputNow.Ticks;
						tuple3 = ScrolledWindow(inputNow);
						WaitingInput? obj;
						if (tuple3.HasValue)
						{
							(nint, ScrollRegion) valueOrDefault = tuple3.GetValueOrDefault();
							obj = new WaitingInput(inputNow, valueOrDefault.Item1, valueOrDefault.Item2);
						}
						else
						{
							obj = null;
						}
						waiting = obj;
						WaitingInput? waitingInput = waiting;
						flag4 = waitingInput.HasValue;
					}
					else
					{
						WaitingInput? waitingInput = waiting;
						if (waitingInput.HasValue && Seconds(waitingInput.GetValueOrDefault().Input.Ticks, timestamp2) > 5.0)
						{
							waiting = null;
						}
					}
				}
				ScrollFrame scrollFrame = null;
				ScrollFrame scrollFrame2 = null;
				ScrollFrame scrollFrame3 = null;
				WaitingInput waitingInput2 = default(WaitingInput);
				long frameTicks = timestamp2;
				int num3;
				if (!pages.IsScrolling)
				{
					WaitingInput? waitingInput = waiting;
					num3 = (waitingInput.HasValue ? 1 : 0);
				}
				else
				{
					num3 = 1;
				}
				bool flag5 = (byte)num3 != 0;
				tuple3 = pressReferenceWanted;
				bool flag6 = tuple3.HasValue;
				bool flag7 = !flag5 && !flag6 && (desktopSwitched || (needsReopen && timestamp2 >= reopenAfterTicks));
				bool flag8 = !flag5 && !flag6 && !pages.IsLookingOnAtRest && pages.WantsIdleLook(timestamp2);
				bool num4 = flag5 || flag6 || flag7 || flag8;
				flag3 = num4 && ScreenshotHasTheScreen;
				if (num4 && !flag3)
				{
					desktopSwitched = false;
					lock (gpu.Gate)
					{
						if (gpu.IsDisposed || source.IsDisposed)
						{
							return "the screen capture was released";
						}
						uint timeoutMs = ((flag5 && !flag4 && !flag6) ? 8u : 0u);
						ID3D11Texture2D lastFrame;
						WaitingInput valueOrDefault3;
						if (source.AcquireNewFrame(timeoutMs, out ID3D11Texture2D frame, out long presentTicks, out failure) != NewFrameOutcome.Failed)
						{
							flag2 = true;
							if (source.Rotation != rotation)
							{
								return "the display was turned";
							}
							(int, int) tuple = ScanOut.Size(rotation, source.Width, source.Height);
							int num5 = frameWidth;
							int num6 = frameHeight;
							if (tuple.Item1 != num5 || tuple.Item2 != num6)
							{
								return "the display changed size";
							}
							lastFrame = source.LastFrame;
							NoteReopened((object)lastFrame != null);
							if (flag6)
							{
								tuple3 = pressReferenceWanted;
								if (tuple3.HasValue)
								{
									(nint, ScrollRegion) valueOrDefault2 = tuple3.GetValueOrDefault();
									if ((object)lastFrame != null)
									{
										pressReferenceWanted = null;
										ScrollFrame.Set(ref pressReference, Read(ScreenAsItWasAt(pressTicks, "the press"), valueOrDefault2.Item2));
										pressReferenceWindow = valueOrDefault2.Item1;
										pressReferenceBounds = valueOrDefault2.Item2;
										pressReferenceTicks = timestamp2;
									}
								}
							}
							if (pages.IsScrolling)
							{
								if ((object)frame != null)
								{
									scrollFrame = Read(frame, pages.ScrollingBounds);
									frameTicks = ShownTicks(presentTicks);
								}
							}
							else
							{
								WaitingInput? waitingInput = waiting;
								if (!waitingInput.HasValue)
								{
									goto IL_08ec;
								}
								valueOrDefault3 = waitingInput.GetValueOrDefault();
								if ((object)lastFrame == null)
								{
									goto IL_08ec;
								}
								waiting = null;
								waitingInput2 = valueOrDefault3;
								if (!valueOrDefault3.Input.IsDrag || !valueOrDefault3.Input.BeginsGesture)
								{
									goto IL_0890;
								}
								ScrollFrame scrollFrame4 = pressReference;
								if (scrollFrame4 == null || pressReferenceWindow != valueOrDefault3.Window || !(pressReferenceBounds == valueOrDefault3.Bounds))
								{
									goto IL_0890;
								}
								scrollFrame2 = scrollFrame4;
								scrollFrame = Read(lastFrame, valueOrDefault3.Bounds);
								frameTicks = ShownTicks(source.LastFramePresentTicks);
							}
						}
						else if (!flag5)
						{
							failure = null;
							pressReferenceWanted = null;
							NoteReopenFailed(timestamp2);
						}
						goto end_IL_0644;
						IL_08ec:
						if (flag8)
						{
							bool screenChanged = source.PresentCount != presentCountLookedAt;
							presentCountLookedAt = source.PresentCount;
							if ((object)lastFrame != null)
							{
								ScrollRegion? scrollRegion = pages.IdleLookRegion(screenChanged);
								if (scrollRegion.HasValue)
								{
									ScrollRegion valueOrDefault4 = scrollRegion.GetValueOrDefault();
									scrollFrame3 = Read(lastFrame, valueOrDefault4);
								}
							}
						}
						goto end_IL_0644;
						IL_0890:
						ID3D11Texture2D iD3D11Texture2D = ScreenAsItWasAt(valueOrDefault3.Input.Ticks, "the input");
						scrollFrame2 = Read(iD3D11Texture2D, valueOrDefault3.Bounds);
						if ((object)iD3D11Texture2D != lastFrame)
						{
							scrollFrame = Read(lastFrame, valueOrDefault3.Bounds);
							frameTicks = ShownTicks(source.LastFramePresentTicks);
						}
						end_IL_0644:;
					}
				}
				if (failure == null)
				{
					if (scrollFrame2 != null)
					{
						ScrollInput input = waitingInput2.Input;
						int num7 = (int)display.BoundsPx.X;
						int num8 = (int)display.BoundsPx.Y;
						pages.BeginScroll(scrollFrame2, waitingInput2.Window, waitingInput2.Bounds, input.IsSmooth, input.Ticks, timestamp2, input.IsDrag ? new(int, int, bool)?((dragOriginX - num7, dragOriginY - num8, input.BeginsGesture)) : (((int, int, bool)?)null), input.IsDrag ? new(int, int)?((dragPointerX - num7, dragPointerY - num8)) : (((int, int)?)null), input.IsTouchpad);
						if (scrollFrame2 == pressReference)
						{
							ScrollFrame.Set(ref pressReference, null);
						}
					}
					if (scrollFrame != null)
					{
						pages.Track(scrollFrame, frameTicks);
						if (!pages.IsScrolling)
						{
							ScrollEnded();
						}
					}
					else
					{
						pages.PageStoppedIfQuiet(Stopwatch.GetTimestamp());
					}
					if (scrollFrame3 != null)
					{
						pages.LookForLostPagesWhileIdle(scrollFrame3, () => IsStopRequested || HasNewInput());
					}
					else if (!pages.IsScrolling)
					{
						WaitingInput? waitingInput = waiting;
						if (!waitingInput.HasValue)
						{
							pages.LookOnAtRest();
						}
					}
					if (pages.EndScrollIfOver(Stopwatch.GetTimestamp()))
					{
						ScrollEnded();
					}
				}
				goto end_IL_02fc;
				IL_03b9:
				pages.EndScroll(timestamp2, beforeNewGesture: true);
				ScrollEnded();
				goto IL_041f;
				end_IL_02fc:;
			}
			catch (Exception ex)
			{
				failure = ex.Message;
			}
			if (failure != null)
			{
				pages.PageStopped();
				needsReopen = true;
				int? num9 = scrollFollowFailures.Failed();
				if (scrollFollowFailures.InARow == 1)
				{
					Log.Warn("ScrollFollow", $"the screen of {display.DeviceName} could not be read: {failure}. Trying again.");
				}
				if (num9.HasValue)
				{
					int valueOrDefault5 = num9.GetValueOrDefault();
					WaitUnlessStopped(valueOrDefault5);
					continue;
				}
				failed = true;
				return $"the screen could not be read {scrollFollowFailures.InARow} times in a row ({failure})";
			}
			if (flag2 && scrollFollowFailures.Succeeded())
			{
				Log.Info("ScrollFollow", "the screen of " + display.DeviceName + " can be read again");
			}
			int num10;
			if (!pages.IsScrolling)
			{
				WaitingInput? waitingInput = waiting;
				if (!waitingInput.HasValue)
				{
					(nint, ScrollRegion)? tuple3 = pressReferenceWanted;
					num10 = (tuple3.HasValue ? 1 : 0);
					goto IL_0c6e;
				}
			}
			num10 = 1;
			goto IL_0c6e;
			IL_0c6e:
			bool flag9 = (byte)num10 != 0;
			if (flag9 != flag)
			{
				Thread.CurrentThread.Priority = (flag9 ? ThreadPriority.AboveNormal : ThreadPriority.Normal);
				flag = flag9;
			}
			if (!flag9 && pages.IsLookingOnAtRest)
			{
				Thread.Yield();
			}
			else if (!flag9)
			{
				wake.WaitOne(250);
			}
			else if (flag3)
			{
				wake.WaitOne(8);
			}
			else
			{
				Thread.Yield();
			}
		}
		return null;
	}

	private void WaitUnlessStopped(int milliseconds)
	{
		long num = Stopwatch.GetTimestamp() + milliseconds * Stopwatch.Frequency / 1000;
		while (!IsStopRequested)
		{
			long num2 = (num - Stopwatch.GetTimestamp()) * 1000 / Stopwatch.Frequency;
			if (num2 <= 0)
			{
				break;
			}
			wake.WaitOne((int)Math.Min(num2, 2147483647L));
		}
	}

	private void NoteReopened(bool hasImage)
	{
		if (!hasImage)
		{
			needsReopen = true;
			return;
		}
		if (needsReopen && reopenWaitMilliseconds > 250)
		{
			Log.Info("ScrollFollow", "the screen of " + display.DeviceName + " can be read again, with nothing scrolling");
		}
		needsReopen = false;
		reopenWaitMilliseconds = 250;
	}

	private void NoteReopenFailed(long now)
	{
		if (!needsReopen || reopenWaitMilliseconds == 250)
		{
			Log.Info("ScrollFollow", "the screen of " + display.DeviceName + " cannot be read for now (another desktop in front?): it is tried again while nothing scrolls");
		}
		needsReopen = true;
		reopenAfterTicks = now + reopenWaitMilliseconds * Stopwatch.Frequency / 1000;
		reopenWaitMilliseconds = Math.Min(8000, reopenWaitMilliseconds * 2);
	}

	private static long ShownTicks(long presentTicks)
	{
		long timestamp = Stopwatch.GetTimestamp();
		if (presentTicks <= 0 || presentTicks > timestamp || !(Seconds(presentTicks, timestamp) < 0.5))
		{
			return timestamp - Stopwatch.Frequency / 50;
		}
		return presentTicks;
	}

	private ID3D11Texture2D ScreenAsItWasAt(long ticks, string what)
	{
		ID3D11Texture2D lastFrame = source.LastFrame;
		ID3D11Texture2D previousFrame = source.PreviousFrame;
		(bool, bool) tuple = ScrollReferenceChoice.Pick(ticks, source.LastFramePresentTicks, source.LastFrameAccumulatedFrames, (object)previousFrame != null, source.PreviousFramePresentTicks);
		if (!tuple.Item2)
		{
			Log.Info("ScrollFollow", tuple.Item1 ? $"the screen right before {what} was not kept ({source.LastFrameAccumulatedFrames} images were shown since the one kept before it): it is measured from that one" : ("the screen before " + what + " was not kept (the desktop showed a new image after it, and none from before is kept): it is measured from the screen as it is now, and its first step may be missed"));
		}
		if (!tuple.Item1 || (object)previousFrame == null)
		{
			return lastFrame;
		}
		return previousFrame;
	}

	private void ScrollEnded()
	{
		while (freeFrames.Count > 1)
		{
			freeFrames.Pop();
		}
		handledInputTicks = Math.Max(handledInputTicks, pages.ScrollInputTicks);
	}

	private ScrollFrame Read(ID3D11Texture2D texture, ScrollRegion box)
	{
		ScrollFrame scrollFrame = ((freeFrames.Count > 0) ? freeFrames.Pop() : new ScrollFrame(delegate(ScrollFrame free)
		{
			freeFrames.Push(free);
		}));
		if (scrollFrame.Pixels.Length != frameWidth * frameHeight)
		{
			scrollFrame.Pixels = new byte[frameWidth * frameHeight];
		}
		scrollFrame.Width = frameWidth;
		scrollFrame.Height = frameHeight;
		gpu.ReadLuma(texture, frameWidth, frameHeight, box.X0, box.Y0, box.X1, box.Y1, scrollFrame.Pixels, rotation);
		return scrollFrame;
	}

	private nint WindowTakingInput(ScrollInput input)
	{
		if (input.FromKey)
		{
			return GetForegroundWindow();
		}
		nint ancestor = GetAncestor(WindowFromPoint(new NativePoint
		{
			X = input.X,
			Y = input.Y
		}), 2u);
		if (ancestor != 0)
		{
			NativeRect? nativeRect = BoundsOf(ancestor);
			if (nativeRect.HasValue)
			{
				NativeRect valueOrDefault = nativeRect.GetValueOrDefault();
				if (!IsBigEnough(valueOrDefault))
				{
					for (nint window = GetWindow(ancestor, 2u); window != 0; window = GetWindow(window, 2u))
					{
						if (IsWindowVisible(window) && !IsIconic(window) && ((ulong)GetWindowLongPtrW(window, -20) & 0x20uL) == 0L && !IsCloaked(window))
						{
							nativeRect = BoundsOf(window);
							if (nativeRect.HasValue)
							{
								NativeRect valueOrDefault2 = nativeRect.GetValueOrDefault();
								if (input.X >= valueOrDefault2.Left && input.X < valueOrDefault2.Right && input.Y >= valueOrDefault2.Top && input.Y < valueOrDefault2.Bottom && IsBigEnough(valueOrDefault2))
								{
									return window;
								}
							}
						}
					}
					return 0;
				}
			}
		}
		return ancestor;
	}

	private bool IsBigEnough(NativeRect rect)
	{
		double num = 80.0 * Math.Max(0.5, display.Scale);
		if ((double)(rect.Right - rect.Left) >= num)
		{
			return (double)(rect.Bottom - rect.Top) >= num;
		}
		return false;
	}

	private bool IsOwnWindow(nint window)
	{
		GetWindowThreadProcessId(window, out var processId);
		return processId == (uint)ownProcessId;
	}

	private (nint Window, ScrollRegion Bounds)? ScrolledWindow(ScrollInput input)
	{
		nint num = WindowTakingInput(input);
		if (num == 0 || IsOwnWindow(num))
		{
			return null;
		}
		ScrollRegion? scrollRegion = BoundsNow(num);
		if (scrollRegion.HasValue)
		{
			ScrollRegion valueOrDefault = scrollRegion.GetValueOrDefault();
			double num2 = 80.0 * Math.Max(0.5, display.Scale);
			if ((double)valueOrDefault.Width < num2 || (double)valueOrDefault.Height < num2)
			{
				return null;
			}
			return (num, valueOrDefault);
		}
		return null;
	}

	private ScrollRegion? BoundsNow(nint window)
	{
		if (IsWindow(window))
		{
			NativeRect? nativeRect = BoundsOf(window);
			if (nativeRect.HasValue)
			{
				NativeRect valueOrDefault = nativeRect.GetValueOrDefault();
				return new ScrollRegion(Math.Max(0, valueOrDefault.Left - (int)display.BoundsPx.X), Math.Max(0, valueOrDefault.Top - (int)display.BoundsPx.Y), Math.Min(frameWidth, valueOrDefault.Right - (int)display.BoundsPx.X), Math.Min(frameHeight, valueOrDefault.Bottom - (int)display.BoundsPx.Y));
			}
		}
		return null;
	}

	private static NativeRect? BoundsOf(nint window)
	{
		if (DwmGetWindowAttribute(window, 9, out NativeRect value, Marshal.SizeOf<NativeRect>()) == 0 && value.Right > value.Left && value.Bottom > value.Top)
		{
			return value;
		}
		if (!GetWindowRect(window, out var rect))
		{
			return null;
		}
		return rect;
	}

	private static bool IsCloaked(nint window)
	{
		if (DwmGetWindowAttribute(window, 14, out int value, 4) == 0)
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
	private static extern bool GetWindowRect(nint window, out NativeRect rect);

	[DllImport("user32.dll")]
	private static extern bool IsWindow(nint window);

	[DllImport("user32.dll")]
	private static extern bool IsWindowVisible(nint window);

	[DllImport("user32.dll")]
	private static extern bool IsIconic(nint window);

	[DllImport("user32.dll")]
	private static extern nint WindowFromPoint(NativePoint point);

	[DllImport("user32.dll")]
	private static extern nint GetAncestor(nint window, uint flags);

	[DllImport("user32.dll")]
	private static extern nint GetWindow(nint window, uint command);

	[DllImport("user32.dll")]
	private static extern nint GetWindowLongPtrW(nint window, int index);

	[DllImport("dwmapi.dll")]
	private static extern int DwmGetWindowAttribute(nint window, int attribute, out NativeRect value, int size);

	[DllImport("dwmapi.dll")]
	private static extern int DwmGetWindowAttribute(nint window, int attribute, out int value, int size);
}
