using System;
using System.Runtime.InteropServices;
using System.Threading;
using Windows.Win32;
using Windows.Win32.Foundation;
using Windows.Win32.UI.Accessibility;
using Windows.Win32.UI.WindowsAndMessaging;

namespace HeyClicky.Platform.Win32;

internal static class DesktopSwitchWatch
{
	private const uint EventSystemDesktopSwitch = 32u;

	private static readonly object Gate = new object();

	private static Thread? thread;

	private static Action? switched;

	private static readonly WINEVENTPROC Callback = OnSwitch;

	public static event Action Switched
	{
		add
		{
			lock (Gate)
			{
				switched = (Action)Delegate.Combine(switched, value);
				if (thread == null)
				{
					thread = new Thread(Run)
					{
						IsBackground = true,
						Name = "HeyClicky desktop switch watch"
					};
					thread.Start();
				}
			}
		}
		remove
		{
			lock (Gate)
			{
				switched = (Action)Delegate.Remove(switched, value);
			}
		}
	}

	private static void Run()
	{
		using UnhookWinEventSafeHandle unhookWinEventSafeHandle = PInvoke.SetWinEventHook(32u, 32u, null, Callback, 0u, 0u, 0u);
		if (unhookWinEventSafeHandle.IsInvalid)
		{
			Log.Warn("DesktopSwitch", $"SetWinEventHook failed ({Marshal.GetLastPInvokeError()})");
		}
		else
		{
			MSG lpMsg;
			while ((bool)PInvoke.GetMessage(out lpMsg, HWND.Null, 0u, 0u))
			{
				PInvoke.TranslateMessage(in lpMsg);
				PInvoke.DispatchMessage(in lpMsg);
			}
		}
	}

	private static void OnSwitch(HWINEVENTHOOK hook, uint @event, HWND window, int idObject, int idChild, uint eventThread, uint time)
	{
		Action action;
		lock (Gate)
		{
			action = switched;
		}
		try
		{
			action?.Invoke();
		}
		catch
		{
		}
	}
}
