using System;
using HeyClicky.Platform.Win32;
using SharpGen.Runtime;
using Vortice.DXGI;
using Vortice.Direct3D11;

namespace HeyClicky.Platform.Capture;

internal sealed class DesktopDuplicationSource : IDisposable
{
	private const uint FreshFrameWaitMilliseconds = 100u;

	public readonly string DeviceName;

	private readonly CaptureGpu gpu;

	private readonly IDXGIOutput1 output;

	private IDXGIOutputDuplication? duplication;

	private ID3D11Texture2D? lastFrameCopy;

	private ID3D11Texture2D? previousFrameCopy;

	private bool hasLastFrame;

	private bool hasPreviousFrame;

	private int previousFrameUsers;

	private bool lastFrameMayShowOwnWindows;

	public ModeRotation Rotation { get; private set; }

	public int Width { get; private set; }

	public int Height { get; private set; }

	public bool IsDisposed { get; private set; }

	public long LastFramePresentTicks { get; private set; }

	public long PreviousFramePresentTicks { get; private set; }

	public int LastFrameAccumulatedFrames { get; private set; }

	public long PresentCount { get; private set; }

	public bool IsOpen => (object)duplication != null;

	public ID3D11Texture2D? LastFrame
	{
		get
		{
			if (!hasLastFrame)
			{
				return null;
			}
			return lastFrameCopy;
		}
	}

	public ID3D11Texture2D? PreviousFrame
	{
		get
		{
			if (!hasPreviousFrame)
			{
				return null;
			}
			return previousFrameCopy;
		}
	}

	public DesktopDuplicationSource(CaptureGpu gpu, IDXGIOutput1 output, string deviceName)
	{
		this.gpu = gpu;
		this.output = output;
		DeviceName = deviceName;
	}

	public void EnsureOpen(bool logsFailure = true)
	{
		if ((object)duplication != null)
		{
			return;
		}
		using IDXGIOutput5 iDXGIOutput = output.QueryInterfaceOrNull<IDXGIOutput5>();
		if ((object)iDXGIOutput != null)
		{
			IDXGIOutputDuplication iDXGIOutputDuplication;
			int num = DuplicateOutput1(iDXGIOutput, gpu.Device, out iDXGIOutputDuplication);
			if (num >= 0)
			{
				duplication = iDXGIOutputDuplication;
			}
			else if (logsFailure)
			{
				Log.Warn("Capture", $"DuplicateOutput1 failed on {DeviceName} (0x{num:X8}); trying DuplicateOutput");
			}
		}
		if ((object)duplication == null)
		{
			duplication = output.DuplicateOutput(gpu.Device);
		}
		OutduplDescription description = duplication.Description;
		Rotation = description.Rotation;
		Width = (int)description.ModeDescription.Width;
		Height = (int)description.ModeDescription.Height;
		hasLastFrame = false;
		hasPreviousFrame = false;
		lastFrameMayShowOwnWindows = false;
	}

	public ID3D11Texture2D? AcquireCurrentFrame(uint firstFrameTimeoutMs, bool forOwnScreenshot = true)
	{
		long tickCount = Environment.TickCount64;
		long num = tickCount + firstFrameTimeoutMs;
		long num2 = tickCount + Math.Min(firstFrameTimeoutMs, 100u);
		int num3 = 0;
		while (true)
		{
			try
			{
				EnsureOpen();
				bool flag = hasLastFrame && (!forOwnScreenshot || !lastFrameMayShowOwnWindows);
				long num4 = (hasLastFrame ? num2 : num);
				uint timeoutInMilliseconds = (uint)((!flag) ? Math.Max(0L, num4 - Environment.TickCount64) : 0u);
				OutduplFrameInfo frameInfo;
				IDXGIResource desktopResource;
				Result result = duplication.AcquireNextFrame(timeoutInMilliseconds, out frameInfo, out desktopResource);
				if (result.Code == Vortice.DXGI.ResultCode.WaitTimeout.Code)
				{
					return KeptCopy(forOwnScreenshot);
				}
				if (result.Code == Vortice.DXGI.ResultCode.AccessLost.Code || result.Failure)
				{
					Log.Info("Capture", $"duplication of {DeviceName} lost (0x{result.Code:X8}); reopening");
					Close();
					if (++num3 > 1)
					{
						return null;
					}
					continue;
				}
				try
				{
					if (frameInfo.LastPresentTime == 0L)
					{
						if (flag)
						{
							return lastFrameCopy;
						}
						if (Environment.TickCount64 >= num4)
						{
							return KeptCopy(forOwnScreenshot);
						}
						continue;
					}
					using ID3D11Texture2D desktopTexture = desktopResource.QueryInterface<ID3D11Texture2D>();
					ID3D11Texture2D result2 = TakeCopy(desktopTexture, in frameInfo);
					lastFrameMayShowOwnWindows = !forOwnScreenshot && CaptureExclusion.OwnWindowsShowInFrames;
					return result2;
				}
				finally
				{
					desktopResource?.Dispose();
					duplication.ReleaseFrame();
				}
			}
			catch (SharpGenException ex)
			{
				Log.Warn("Capture", $"desktop duplication of {DeviceName} failed (0x{ex.HResult:X8})");
				Close();
				if (++num3 > 1)
				{
					return null;
				}
			}
		}
	}

	private ID3D11Texture2D? KeptCopy(bool forOwnScreenshot)
	{
		if (!hasLastFrame)
		{
			return null;
		}
		if (forOwnScreenshot && lastFrameMayShowOwnWindows)
		{
			Log.Info("Capture", DeviceName + " showed no new frame after HeyClicky's windows were hidden: the screenshot uses the frame from before, which may show them");
			lastFrameMayShowOwnWindows = false;
		}
		return lastFrameCopy;
	}

	public void KeepPreviousFrame(bool keeps)
	{
		previousFrameUsers = Math.Max(0, previousFrameUsers + (keeps ? 1 : (-1)));
		if (previousFrameUsers <= 0)
		{
			previousFrameCopy?.Dispose();
			previousFrameCopy = null;
			hasPreviousFrame = false;
		}
	}

	private ID3D11Texture2D TakeCopy(ID3D11Texture2D desktopTexture, in OutduplFrameInfo frameInfo)
	{
		Texture2DDescription description = desktopTexture.Description;
		int width = (int)description.Width;
		int height = (int)description.Height;
		if (previousFrameUsers > 0 && hasLastFrame)
		{
			ID3D11Texture2D iD3D11Texture2D = lastFrameCopy;
			ID3D11Texture2D iD3D11Texture2D2 = previousFrameCopy;
			previousFrameCopy = iD3D11Texture2D;
			lastFrameCopy = iD3D11Texture2D2;
			PreviousFramePresentTicks = LastFramePresentTicks;
			hasPreviousFrame = true;
		}
		lastFrameCopy = CopyOfSize(lastFrameCopy, width, height);
		gpu.Context.CopyResource(lastFrameCopy, desktopTexture);
		hasLastFrame = true;
		LastFramePresentTicks = frameInfo.LastPresentTime;
		LastFrameAccumulatedFrames = (int)Math.Min(2147483647u, frameInfo.AccumulatedFrames);
		PresentCount++;
		return lastFrameCopy;
	}

	private ID3D11Texture2D CopyOfSize(ID3D11Texture2D? existing, int width, int height)
	{
		if ((object)existing != null)
		{
			Texture2DDescription description = existing.Description;
			if (description.Width == (uint)width && description.Height == (uint)height)
			{
				return existing;
			}
			existing.Dispose();
		}
		return gpu.CreateSourceCopyTexture(width, height);
	}

	public NewFrameOutcome AcquireNewFrame(uint timeoutMs, out ID3D11Texture2D? frame, out long presentTicks, out string? failure)
	{
		frame = null;
		presentTicks = 0L;
		failure = null;
		try
		{
			EnsureOpen(logsFailure: false);
			OutduplFrameInfo frameInfo;
			IDXGIResource desktopResource;
			Result result = duplication.AcquireNextFrame(timeoutMs, out frameInfo, out desktopResource);
			if (result.Code == Vortice.DXGI.ResultCode.WaitTimeout.Code)
			{
				return NewFrameOutcome.NoNewFrame;
			}
			if (result.Code == Vortice.DXGI.ResultCode.AccessLost.Code || result.Failure)
			{
				failure = $"the duplication was lost (0x{result.Code:X8})";
				Close();
				return NewFrameOutcome.Failed;
			}
			try
			{
				if (frameInfo.LastPresentTime == 0L)
				{
					return NewFrameOutcome.NoNewFrame;
				}
				presentTicks = frameInfo.LastPresentTime;
				using ID3D11Texture2D desktopTexture = desktopResource.QueryInterface<ID3D11Texture2D>();
				frame = TakeCopy(desktopTexture, in frameInfo);
				lastFrameMayShowOwnWindows = CaptureExclusion.OwnWindowsShowInFrames;
				return NewFrameOutcome.NewFrame;
			}
			finally
			{
				desktopResource?.Dispose();
				duplication.ReleaseFrame();
			}
		}
		catch (SharpGenException ex)
		{
			failure = $"the desktop could not be duplicated (0x{ex.HResult:X8})";
			Close();
			return NewFrameOutcome.Failed;
		}
	}

	private unsafe static int DuplicateOutput1(IDXGIOutput5 output, ID3D11Device device, out IDXGIOutputDuplication? duplication)
	{
		duplication = null;
		Format* ptr = stackalloc Format[1];
		*ptr = Format.B8G8R8A8_UNorm;
		nint num = 0;
		int num2 = ((delegate* unmanaged[Stdcall]<nint, nint, uint, uint, Format*, nint*, int>)(*(IntPtr*)((nint)(*(IntPtr*)output.NativePointer) + (nint)26 * (nint)sizeof(nint))))(output.NativePointer, device.NativePointer, 0u, 1u, ptr, &num);
		if (num2 >= 0 && num != 0)
		{
			duplication = new IDXGIOutputDuplication(num);
		}
		return num2;
	}

	public void Close()
	{
		duplication?.Dispose();
		duplication = null;
		hasLastFrame = false;
		hasPreviousFrame = false;
		lastFrameMayShowOwnWindows = false;
		lastFrameCopy?.Dispose();
		lastFrameCopy = null;
		previousFrameCopy?.Dispose();
		previousFrameCopy = null;
	}

	public void Dispose()
	{
		if (!IsDisposed)
		{
			IsDisposed = true;
			Close();
			output.Dispose();
		}
	}
}
