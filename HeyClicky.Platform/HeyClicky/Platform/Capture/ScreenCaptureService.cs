using System;
using System.Buffers;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using HeyClicky.Platform.Win32;
using Vortice.DXGI;
using Vortice.Direct3D11;
using Windows.Win32;
using Windows.Win32.Graphics.Gdi;

namespace HeyClicky.Platform.Capture;

public sealed class ScreenCaptureService : IScreenCaptureService, IDisposable
{
	private sealed class PendingEncode
	{
		public required DisplayInfo Display;

		public required byte[] Pixels;

		public required int Width;

		public required int Height;

		public required long CapturedTicks;
	}

	private sealed record DisplaysRead(List<PendingEncode> Pending, string Backend, Stopwatch Total, double GpuMs, PointD Cursor);

	private readonly object topologyGate = new object();

	private IDXGIFactory1? dxgiFactory;

	private readonly List<CaptureGpu> gpus = new List<CaptureGpu>();

	private readonly Dictionary<string, DesktopDuplicationSource> duplicationByDeviceName = new Dictionary<string, DesktopDuplicationSource>(StringComparer.OrdinalIgnoreCase);

	private readonly Timer coolDownTimer;

	private long lastCaptureTimestamp;

	private long duplicationRetryAfterTimestamp;

	private readonly SemaphoreSlim captureGate = new SemaphoreSlim(1, 1);

	private static readonly TimeSpan OwnCaptureSettleDelay = TimeSpan.FromMilliseconds(50L, 0L);

	private readonly Dictionary<DesktopDuplicationSource, CaptureGpu> sourceGpu = new Dictionary<DesktopDuplicationSource, CaptureGpu>();

	private string[]? topologyBuiltFor;

	private int continuousUsers;

	private readonly object followersGate = new object();

	private readonly List<ScreenScrollFollower> followers = new List<ScreenScrollFollower>();

	private const int FollowerEndWaitMilliseconds = 2000;

	private bool isDisposed;

	public ScreenCaptureBackend Backend { get; set; }

	public TimeSpan KeepWarmFor { get; set; } = TimeSpan.FromSeconds(30L);

	public ScreenCaptureTimings? LastTimings { get; private set; }

	public ScreenCaptureService()
	{
		coolDownTimer = new Timer(delegate
		{
			CoolDownIfIdle();
		}, null, -1, -1);
	}

	public IReadOnlyList<DisplayInfo> GetDisplays()
	{
		return DisplayEnumerator.GetDisplays();
	}

	public DisplayInfo GetDisplayUnderCursor()
	{
		return DisplayEnumerator.DisplayContaining(DisplayEnumerator.CursorPositionPx());
	}

	public void Prewarm()
	{
		Task.Run(async delegate
		{
			_ = 1;
			try
			{
				Stopwatch stopwatch = Stopwatch.StartNew();
				await captureGate.WaitAsync().ConfigureAwait(continueOnCapturedContext: false);
				try
				{
					EnsureTopology(DisplayEnumerator.GetDisplays());
				}
				finally
				{
					captureGate.Release();
				}
				await WithOwnCaptureExclusionsAsync(delegate
				{
					lock (topologyGate)
					{
						foreach (DesktopDuplicationSource value in duplicationByDeviceName.Values)
						{
							lock (GpuFor(value).Gate)
							{
								value.AcquireCurrentFrame(500u);
							}
						}
					}
					return Task.FromResult(result: true);
				}).ConfigureAwait(continueOnCapturedContext: false);
				Interlocked.Exchange(ref lastCaptureTimestamp, Stopwatch.GetTimestamp());
				coolDownTimer.Change(KeepWarmFor, Timeout.InfiniteTimeSpan);
				Log.Info("Capture", $"prewarmed {duplicationByDeviceName.Count} duplication(s) in {stopwatch.ElapsedMilliseconds} ms");
			}
			catch (Exception ex)
			{
				Log.Warn("Capture", "prewarm failed: " + ex.Message);
			}
		});
	}

	public async Task<IReadOnlyList<ScreenCaptureFrame>> CaptureAllAsync(int maxDimension = 1280, int jpegQuality = 80, CancellationToken ct = default(CancellationToken))
	{
		await captureGate.WaitAsync(ct).ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			return await EncodeAsync(await WithOwnCaptureExclusionsAsync(() => Task.Run(() => ReadAllDisplaysAsync((DisplayInfo _) => maxDimension, ct), ct)).ConfigureAwait(continueOnCapturedContext: false), jpegQuality, ct).ConfigureAwait(continueOnCapturedContext: false);
		}
		finally
		{
			captureGate.Release();
			Interlocked.Exchange(ref lastCaptureTimestamp, Stopwatch.GetTimestamp());
			coolDownTimer.Change(KeepWarmFor, Timeout.InfiniteTimeSpan);
		}
	}

	public async Task<IReadOnlyList<ScreenCaptureFrame>> CaptureAllAtDisplayPointSizeAsync(int jpegQuality = 80, CancellationToken ct = default(CancellationToken))
	{
		await captureGate.WaitAsync(ct).ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			return await EncodeAsync(await WithOwnCaptureExclusionsAsync(() => Task.Run(() => ReadAllDisplaysAsync(DisplayPointSizeMaxDimension, ct), ct)).ConfigureAwait(continueOnCapturedContext: false), jpegQuality, ct).ConfigureAwait(continueOnCapturedContext: false);
		}
		finally
		{
			captureGate.Release();
			Interlocked.Exchange(ref lastCaptureTimestamp, Stopwatch.GetTimestamp());
			coolDownTimer.Change(KeepWarmFor, Timeout.InfiniteTimeSpan);
		}
	}

	private static async Task<T> WithOwnCaptureExclusionsAsync<T>(Func<Task<T>> capture)
	{
		bool changed = CaptureExclusion.SetCursorChromeHiddenFromOwnCapture(hidden: true);
		try
		{
			return await WithDrawingHiddenFromOwnCaptureAsync(capture, changed).ConfigureAwait(continueOnCapturedContext: false);
		}
		finally
		{
			CaptureExclusion.SetCursorChromeHiddenFromOwnCapture(hidden: false);
		}
	}

	private static async Task<T> WithDrawingHiddenFromOwnCaptureAsync<T>(Func<Task<T>> capture, bool changed)
	{
		Func<bool, Task<bool>> setHidden = CaptureExclusion.SetHiddenFromOwnCapture;
		if (setHidden == null)
		{
			if (changed)
			{
				await Task.Delay(OwnCaptureSettleDelay).ConfigureAwait(continueOnCapturedContext: false);
			}
			return await capture().ConfigureAwait(continueOnCapturedContext: false);
		}
		try
		{
			bool flag = changed;
			changed = flag | await setHidden(arg: true).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (Exception ex)
		{
			Log.Warn("Capture", "hiding the drawing from our capture failed: " + ex.Message);
		}
		T result;
		try
		{
			if (changed)
			{
				await Task.Delay(OwnCaptureSettleDelay).ConfigureAwait(continueOnCapturedContext: false);
			}
			result = await capture().ConfigureAwait(continueOnCapturedContext: false);
		}
		finally
		{
			try
			{
				await setHidden(arg: false).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (Exception ex2)
			{
				Log.Warn("Capture", "showing the drawing to recordings again failed: " + ex2.Message);
			}
		}
		return result;
	}

	public static int DisplayPointSizeMaxDimension(DisplayInfo display)
	{
		double num = ((display.Scale > 0.0) ? display.Scale : 1.0);
		double num2 = Math.Max(display.BoundsPx.Width, display.BoundsPx.Height) / num;
		return Math.Min(2000, Math.Max(1280, (int)num2));
	}

	public async Task<(byte[] Jpeg, int Width, int Height)> CaptureRegionAsync(DisplayInfo display, RectD regionPx, int maximumLongEdgeInPixels = 1600, CancellationToken ct = default(CancellationToken))
	{
		int displayWidth = (int)display.BoundsPx.Width;
		int displayHeight = (int)display.BoundsPx.Height;
		int left = Math.Clamp((int)Math.Floor(regionPx.X), 0, displayWidth);
		int top = Math.Clamp((int)Math.Floor(regionPx.Y), 0, displayHeight);
		int right = Math.Clamp((int)Math.Ceiling(regionPx.Right), 0, displayWidth);
		int bottom = Math.Clamp((int)Math.Ceiling(regionPx.Bottom), 0, displayHeight);
		if (right - left < 2 || bottom - top < 2)
		{
			throw new InvalidOperationException("That region is outside the screen");
		}
		await captureGate.WaitAsync(ct).ConfigureAwait(continueOnCapturedContext: false);
		byte[] pixels = null;
		try
		{
			EnsureTopology(DisplayEnumerator.GetDisplays());
			byte[] buffer;
			pixels = (buffer = ArrayPool<byte>.Shared.Rent(displayWidth * displayHeight * 4));
			if (!(await WithOwnCaptureExclusionsAsync(async delegate
			{
				bool flag = TryCaptureWithDuplication(display, displayWidth, displayHeight, buffer);
				if (!flag)
				{
					bool flag2 = GraphicsCaptureSource.IsSupported;
					if (flag2)
					{
						flag2 = await TryCaptureWithGraphicsCaptureAsync(display, displayWidth, displayHeight, buffer, ct).ConfigureAwait(continueOnCapturedContext: false);
					}
					flag = flag2;
				}
				return flag;
			}).ConfigureAwait(continueOnCapturedContext: false)))
			{
				throw new InvalidOperationException("No display available for capture");
			}
			int num = right - left;
			int num2 = bottom - top;
			double num3 = Math.Min(1.0, (double)maximumLongEdgeInPixels / (double)Math.Max(num, num2));
			int num4 = Math.Max(2, (int)((double)num * num3));
			int num5 = Math.Max(2, (int)((double)num2 * num3));
			byte[] array = new byte[num4 * num5 * 4];
			for (int num6 = 0; num6 < num5; num6++)
			{
				int num7 = top + Math.Min(num2 - 1, (int)((double)num6 / num3));
				for (int num8 = 0; num8 < num4; num8++)
				{
					int num9 = left + Math.Min(num - 1, (int)((double)num8 / num3));
					Buffer.BlockCopy(pixels, (num7 * displayWidth + num9) * 4, array, (num6 * num4 + num8) * 4, 4);
				}
			}
			using MemoryStream scratch = new MemoryStream(524288);
			return (Jpeg: JpegEncoder.Encode(array, num4, num5, 0.85f, scratch), Width: num4, Height: num5);
		}
		finally
		{
			if (pixels != null)
			{
				ArrayPool<byte>.Shared.Return(pixels);
			}
			captureGate.Release();
			Interlocked.Exchange(ref lastCaptureTimestamp, Stopwatch.GetTimestamp());
			coolDownTimer.Change(KeepWarmFor, Timeout.InfiniteTimeSpan);
		}
	}

	private async Task<DisplaysRead> ReadAllDisplaysAsync(Func<DisplayInfo, int> maxDimensionFor, CancellationToken ct)
	{
		Stopwatch totalStopwatch = Stopwatch.StartNew();
		IReadOnlyList<DisplayInfo> displays = DisplayEnumerator.GetDisplays();
		PointD cursor = DisplayEnumerator.CursorPositionPx();
		List<DisplayInfo> list = (from displayInfo in displays
			orderby (!displayInfo.BoundsPx.Contains(cursor)) ? 1 : 0, displayInfo.Index
			select displayInfo).ToList();
		EnsureTopology(displays);
		List<PendingEncode> pending = new List<PendingEncode>(list.Count);
		string backendUsed = "";
		foreach (DisplayInfo display in list)
		{
			ct.ThrowIfCancellationRequested();
			(int, int) tuple = TargetSize(display, maxDimensionFor(display));
			int width = tuple.Item1;
			int height = tuple.Item2;
			byte[] pixels = ArrayPool<byte>.Shared.Rent(width * height * 4);
			bool flag = false;
			bool flag2 = Backend != ScreenCaptureBackend.GraphicsCapture && Stopwatch.GetTimestamp() >= duplicationRetryAfterTimestamp;
			if (flag2 && TryCaptureWithDuplication(display, width, height, pixels))
			{
				flag = true;
				backendUsed = "DesktopDuplication";
			}
			else if (Backend != ScreenCaptureBackend.DesktopDuplication && GraphicsCaptureSource.IsSupported)
			{
				if (flag2)
				{
					duplicationRetryAfterTimestamp = Stopwatch.GetTimestamp() + 2 * Stopwatch.Frequency;
				}
				flag = await TryCaptureWithGraphicsCaptureAsync(display, width, height, pixels, ct).ConfigureAwait(continueOnCapturedContext: false);
				if (flag)
				{
					backendUsed = "GraphicsCapture";
				}
			}
			if (flag)
			{
				pending.Add(new PendingEncode
				{
					Display = display,
					Pixels = pixels,
					Width = width,
					Height = height,
					CapturedTicks = Stopwatch.GetTimestamp()
				});
			}
			else
			{
				ArrayPool<byte>.Shared.Return(pixels);
				Log.Warn("Capture", "could not capture " + display.DeviceName);
			}
		}
		return new DisplaysRead(pending, backendUsed, totalStopwatch, totalStopwatch.Elapsed.TotalMilliseconds, cursor);
	}

	private async Task<IReadOnlyList<ScreenCaptureFrame>> EncodeAsync(DisplaysRead read, int jpegQuality, CancellationToken ct)
	{
		read.Deconstruct(out List<PendingEncode> Pending, out string Backend, out Stopwatch Total, out double GpuMs, out PointD Cursor);
		List<PendingEncode> pending = Pending;
		string backendUsed = Backend;
		Stopwatch totalStopwatch = Total;
		double gpuMs = GpuMs;
		PointD cursor = Cursor;
		float quality = Math.Clamp((float)jpegQuality / 100f, 0.05f, 1f);
		byte[][] array = await Task.WhenAll(pending.Select((PendingEncode item) => Task.Run(delegate
		{
			using MemoryStream scratch = new MemoryStream(524288);
			try
			{
				return JpegEncoder.Encode(item.Pixels, item.Width, item.Height, quality, scratch);
			}
			finally
			{
				ArrayPool<byte>.Shared.Return(item.Pixels);
			}
		}, ct)).ToArray()).ConfigureAwait(continueOnCapturedContext: false);
		List<ScreenCaptureFrame> list = new List<ScreenCaptureFrame>(pending.Count);
		for (int num = 0; num < pending.Count; num++)
		{
			PendingEncode pendingEncode = pending[num];
			bool flag = pendingEncode.Display.BoundsPx.Contains(cursor);
			PointD pointD = new PointD((cursor.X - pendingEncode.Display.BoundsPx.X) * (double)pendingEncode.Width / pendingEncode.Display.BoundsPx.Width, (cursor.Y - pendingEncode.Display.BoundsPx.Y) * (double)pendingEncode.Height / pendingEncode.Display.BoundsPx.Height);
			list.Add(new ScreenCaptureFrame(pendingEncode.Display, array[num], pendingEncode.Width, pendingEncode.Height, flag, flag ? pointD : default(PointD))
			{
				CapturedTicks = pendingEncode.CapturedTicks
			});
		}
		double totalMilliseconds = totalStopwatch.Elapsed.TotalMilliseconds;
		LastTimings = new ScreenCaptureTimings(totalMilliseconds, gpuMs, totalMilliseconds - gpuMs, backendUsed, list.Count);
		return list;
	}

	private static (int Width, int Height) TargetSize(DisplayInfo display, int maxDimension)
	{
		double width = display.BoundsPx.Width;
		double height = display.BoundsPx.Height;
		double num = width / Math.Max(1.0, height);
		int num2 = (int)Math.Min(maxDimension, Math.Max(width, height));
		if (!(width >= height))
		{
			return (Width: Math.Max(1, (int)((double)num2 * num)), Height: num2);
		}
		return (Width: num2, Height: Math.Max(1, (int)((double)num2 / num)));
	}

	private bool TryCaptureWithDuplication(DisplayInfo display, int width, int height, byte[] pixels)
	{
		DesktopDuplicationSource value;
		CaptureGpu captureGpu;
		lock (topologyGate)
		{
			if (!duplicationByDeviceName.TryGetValue(display.DeviceName, out value))
			{
				return false;
			}
			captureGpu = sourceGpu[value];
		}
		lock (captureGpu.Gate)
		{
			if (captureGpu.IsDisposed || value.IsDisposed)
			{
				return false;
			}
			ID3D11Texture2D iD3D11Texture2D = value.AcquireCurrentFrame(100u);
			if ((object)iD3D11Texture2D == null)
			{
				return false;
			}
			ID3D11Texture2D staging = captureGpu.ScaleToStaging(iD3D11Texture2D, width, height, value.Rotation);
			captureGpu.ReadStaging(staging, width, height, pixels);
			return true;
		}
	}

	private async Task<bool> TryCaptureWithGraphicsCaptureAsync(DisplayInfo display, int width, int height, byte[] pixels, CancellationToken ct)
	{
		try
		{
			CaptureGpu gpu;
			lock (topologyGate)
			{
				if (gpus.Count <= 0)
				{
					throw new InvalidOperationException("no GPU");
				}
				gpu = gpus[0];
			}
			nint monitorHandle = (nint)PInvoke.MonitorFromPoint(new Point((int)(display.BoundsPx.X + display.BoundsPx.Width / 2.0), (int)(display.BoundsPx.Y + display.BoundsPx.Height / 2.0)), MONITOR_FROM_FLAGS.MONITOR_DEFAULTTONEAREST);
			ID3D11Texture2D iD3D11Texture2D = await GraphicsCaptureSource.CaptureFrameAsync(gpu, monitorHandle, TimeSpan.FromMilliseconds(500L, 0L), ct).ConfigureAwait(continueOnCapturedContext: false);
			if ((object)iD3D11Texture2D == null)
			{
				return false;
			}
			lock (gpu.Gate)
			{
				if (gpu.IsDisposed)
				{
					return false;
				}
				ID3D11Texture2D staging = gpu.ScaleToStaging(iD3D11Texture2D, width, height, ModeRotation.Identity);
				gpu.ReadStaging(staging, width, height, pixels);
			}
			return true;
		}
		catch (Exception ex)
		{
			Log.Warn("Capture", "Graphics Capture of " + display.DeviceName + " failed: " + ex.Message);
			return false;
		}
	}

	private CaptureGpu GpuFor(DesktopDuplicationSource source)
	{
		lock (topologyGate)
		{
			return sourceGpu[source];
		}
	}

	private void EnsureTopology(IReadOnlyList<DisplayInfo> displays)
	{
		lock (topologyGate)
		{
			if (isDisposed)
			{
				return;
			}
			bool flag = gpus.Exists((CaptureGpu gpu) => gpu.Device.DeviceRemovedReason.Failure);
			bool adaptersChanged = gpus.Count == 0 || dxgiFactory?.IsCurrent == false;
			if (!CaptureTopologyRule.NeedsRebuild((IReadOnlyCollection<string>?)(object)topologyBuiltFor, displays.Select((DisplayInfo display) => display.DeviceName), flag, adaptersChanged))
			{
				return;
			}
			DisposeTopology(flag ? "the graphics device was removed" : "the displays changed");
			dxgiFactory = DXGI.CreateDXGIFactory1<IDXGIFactory1>();
			IDXGIAdapter1 adapterOut;
			for (uint num = 0u; dxgiFactory.EnumAdapters1(num, out adapterOut).Success; num++)
			{
				if ((adapterOut.Description1.Flags & AdapterFlags.Software) != AdapterFlags.None)
				{
					adapterOut.Dispose();
					continue;
				}
				List<(IDXGIOutput1, string)> list = new List<(IDXGIOutput1, string)>();
				IDXGIOutput outputOut;
				for (uint num2 = 0u; adapterOut.EnumOutputs(num2, out outputOut).Success; num2++)
				{
					OutputDescription description = outputOut.Description;
					IDXGIOutput1 iDXGIOutput = outputOut.QueryInterfaceOrNull<IDXGIOutput1>();
					outputOut.Dispose();
					if ((object)iDXGIOutput == null || !description.AttachedToDesktop)
					{
						iDXGIOutput?.Dispose();
					}
					else
					{
						list.Add((iDXGIOutput, description.DeviceName));
					}
				}
				if (list.Count == 0 && gpus.Count > 0)
				{
					adapterOut.Dispose();
					continue;
				}
				CaptureGpu captureGpu = new CaptureGpu(adapterOut);
				gpus.Add(captureGpu);
				foreach (var item3 in list)
				{
					IDXGIOutput1 item = item3.Item1;
					string item2 = item3.Item2;
					DesktopDuplicationSource desktopDuplicationSource = new DesktopDuplicationSource(captureGpu, item, item2);
					duplicationByDeviceName[item2] = desktopDuplicationSource;
					sourceGpu[desktopDuplicationSource] = captureGpu;
				}
			}
			topologyBuiltFor = displays.Select((DisplayInfo display) => display.DeviceName).ToArray();
			string[] array = topologyBuiltFor.Where((string name) => !duplicationByDeviceName.ContainsKey(name)).ToArray();
			Log.Info("Capture", $"capture topology: {gpus.Count} adapter(s), outputs [{string.Join(", ", duplicationByDeviceName.Keys)}]" + ((array.Length != 0) ? (", no duplication for [" + string.Join(", ", array) + "]") : ""));
		}
	}

	public IScreenScrollFollower? FollowScrolling(DisplayInfo display, Action<ScreenScrollUpdate> onUpdate, Action? onStopped = null)
	{
		if (Backend == ScreenCaptureBackend.GraphicsCapture)
		{
			return null;
		}
		try
		{
			ScreenScrollFollower screenScrollFollower;
			lock (topologyGate)
			{
				if (isDisposed || !duplicationByDeviceName.TryGetValue(display.DeviceName, out DesktopDuplicationSource value))
				{
					return null;
				}
				screenScrollFollower = new ScreenScrollFollower(this, display, value, sourceGpu[value], onUpdate, onStopped);
				lock (followersGate)
				{
					followers.Add(screenScrollFollower);
				}
			}
			screenScrollFollower.Start();
			return screenScrollFollower;
		}
		catch (Exception ex)
		{
			Log.Warn("Capture", "scroll following did not start on " + display.DeviceName + ": " + ex.Message);
			return null;
		}
	}

	internal void HoldWarm()
	{
		Interlocked.Increment(ref continuousUsers);
	}

	internal void ReleaseWarm()
	{
		if (Interlocked.Decrement(ref continuousUsers) > 0)
		{
			return;
		}
		Interlocked.Exchange(ref lastCaptureTimestamp, Stopwatch.GetTimestamp());
		try
		{
			coolDownTimer.Change(KeepWarmFor, Timeout.InfiniteTimeSpan);
		}
		catch (ObjectDisposedException)
		{
		}
	}

	internal void FollowerEnded(ScreenScrollFollower follower)
	{
		lock (followersGate)
		{
			followers.Remove(follower);
		}
	}

	internal bool HasOtherFollowerOn(CaptureGpu gpu, ScreenScrollFollower follower)
	{
		lock (followersGate)
		{
			return followers.Exists((ScreenScrollFollower other) => other != follower && other.Gpu == gpu);
		}
	}

	private void CoolDownIfIdle()
	{
		if (Volatile.Read(in continuousUsers) > 0 || Stopwatch.GetElapsedTime(Interlocked.Read(in lastCaptureTimestamp)) < KeepWarmFor - TimeSpan.FromMilliseconds(50L, 0L) || !captureGate.Wait(0))
		{
			return;
		}
		try
		{
			lock (topologyGate)
			{
				foreach (var (desktopDuplicationSource2, captureGpu2) in sourceGpu)
				{
					lock (captureGpu2.Gate)
					{
						desktopDuplicationSource2.Close();
					}
				}
				foreach (CaptureGpu gpu in gpus)
				{
					lock (gpu.Gate)
					{
						gpu.ReleaseFollowerStaging();
					}
				}
			}
			Log.Info("Capture", "released desktop duplications after idle");
		}
		finally
		{
			captureGate.Release();
		}
	}

	private void DisposeTopology(string why)
	{
		ScreenScrollFollower[] array;
		lock (followersGate)
		{
			array = followers.ToArray();
		}
		ScreenScrollFollower[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			array2[i].StopBecause(why);
		}
		array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			if (!array2[i].WaitUntilEnded(2000))
			{
				Log.Warn("Capture", "a scroll follower did not stop in time; the capture is released anyway (it checks before each use)");
			}
		}
		foreach (CaptureGpu gpu in gpus)
		{
			lock (gpu.Gate)
			{
				foreach (var (desktopDuplicationSource2, captureGpu2) in sourceGpu)
				{
					if (captureGpu2 == gpu)
					{
						desktopDuplicationSource2.Dispose();
					}
				}
				gpu.Dispose();
			}
		}
		duplicationByDeviceName.Clear();
		sourceGpu.Clear();
		gpus.Clear();
		dxgiFactory?.Dispose();
		dxgiFactory = null;
		topologyBuiltFor = null;
	}

	public void Dispose()
	{
		coolDownTimer.Dispose();
		bool flag = captureGate.Wait(1000);
		try
		{
			lock (topologyGate)
			{
				isDisposed = true;
				DisposeTopology("HeyClicky is quitting");
			}
		}
		finally
		{
			if (flag)
			{
				captureGate.Release();
			}
		}
	}
}
