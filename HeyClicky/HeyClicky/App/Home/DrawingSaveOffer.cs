using System;
using HeyClicky.App.Shell;
using HeyClicky.App.UI;
using HeyClicky.Contracts;
using HeyClicky.Drawing;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.Graphics;

namespace HeyClicky.App.Home;

public sealed class DrawingSaveOffer
{
	private readonly OverlayWindow window;

	private readonly GelButton save;

	private readonly GelButton clear;

	private Action? onSave;

	private Action? onClear;

	private readonly StackPanel row;

	private int motionGeneration;

	private DisplayInfo? shownOn;

	private int placedX;

	private int placedWidth;

	private int placedY = int.MinValue;

	private DispatcherQueue? dq;

	private int placedHeight;

	private int windowY = int.MinValue;

	private DispatcherQueueTimer? slideTimer;

	public bool IsShown { get; private set; }

	public bool IsForPillsOnly { get; private set; }

	public int? BottomPx
	{
		get
		{
			if (!IsShown)
			{
				return null;
			}
			return placedY + placedHeight;
		}
	}

	public int? CenterXPx
	{
		get
		{
			if (!IsShown)
			{
				return null;
			}
			return placedX + placedWidth / 2;
		}
	}

	public DisplayInfo? ShownOn
	{
		get
		{
			if (!IsShown)
			{
				return null;
			}
			return shownOn;
		}
	}

	public nint Hwnd => window.Hwnd;

	internal RectInt32 PlacedRectForSnapshots => new RectInt32(placedX, placedY, placedWidth, placedHeight);

	internal UIElement RootForSnapshots => window.Root;

	internal double RowOpacityForSnapshots => row.Opacity;

	public event Action? ClearPressed;

	public event Action<int?>? Moved;

	public DrawingSaveOffer(bool excludeFromCapture)
	{
		window = new OverlayWindow("HeyClicky save drawing", excludeFromCapture);
		save = new GelButton(Strings.Drawing.SaveDrawing, GelAppearance.PrimaryBlue, GelButton.Sizing.Compact, 100.0, "\ue896");
		clear = new GelButton(Strings.Common.Clear, GelAppearance.SecondaryWhite, GelButton.Sizing.Compact, 100.0, "\ue711");
		save.Click += delegate
		{
			onSave?.Invoke();
		};
		clear.Click += delegate
		{
			this.ClearPressed?.Invoke();
			Hide();
			onClear?.Invoke();
		};
		StackPanel stackPanel = Ui.H(8.0, clear, save);
		stackPanel.HorizontalAlignment = HorizontalAlignment.Center;
		stackPanel.VerticalAlignment = VerticalAlignment.Center;
		window.Root.Children.Add(stackPanel);
		row = stackPanel;
		dq = DispatcherQueue.GetForCurrentThread();
		NotchVisibleSurfaces.Changed += OnNotchChanged;
	}

	public void ShowForPills(DisplayInfo display, Action clear)
	{
		if (!IsShown)
		{
			Show(display, null, clear);
			IsForPillsOnly = true;
		}
	}

	public void HideIfForPillsOnly()
	{
		if (IsForPillsOnly)
		{
			Hide();
		}
	}

	public void Show(DisplayInfo display, Action? save, Action clear)
	{
		IsForPillsOnly = false;
		onSave = save;
		onClear = clear;
		this.save.Visibility = ((save == null) ? Visibility.Collapsed : Visibility.Visible);
		shownOn = display;
		motionGeneration++;
		Place(display, animated: false);
		Anim.Stop(row, "Opacity");
		row.Opacity = 0.0;
		window.ShowNoActivate();
		Anim.Opacity(row, 1f, 0.2, Ui.Compositor.CreateLinearEasingFunction());
		IsShown = true;
		this.Moved?.Invoke(BottomPx);
		Log.Info("lessons", (save == null) ? "clear offer shown (Clear only)" : "save offer shown");
	}

	private void Place(DisplayInfo display, bool animated)
	{
		double scale = display.Scale;
		int num = (int)(300.0 * scale);
		int num2 = (int)(44.0 * scale);
		int num3 = (int)(display.BoundsPx.X + (display.BoundsPx.Width - (double)num) / 2.0);
		int num4 = (int)(display.BoundsPx.Y + 52.0 * scale);
		RectInt32 rectInt = new RectInt32(num3, num4, num, num2);
		RectInt32 b = new RectInt32(num3 - (int)(8.0 * scale), num4 - (int)(8.0 * scale), num + (int)(16.0 * scale), num2 + (int)(16.0 * scale));
		RectInt32? frame = NotchVisibleSurfaces.Frame;
		if (frame.HasValue)
		{
			RectInt32 valueOrDefault = frame.GetValueOrDefault();
			if (NotchVisibleSurfaces.Intersects(valueOrDefault, b))
			{
				num4 = Math.Min((int)(display.BoundsPx.Y + display.BoundsPx.Height - (double)num2 - 12.0 * scale), valueOrDefault.Y + valueOrDefault.Height + (int)(10.0 * scale));
			}
		}
		if (num4 != placedY && IsShown)
		{
			Log.Info("lessons", (num4 == rectInt.Y) ? "save offer back under the notch" : "save offer steps below the open notch surface");
		}
		bool flag = num4 != placedY;
		int num5 = windowY;
		placedX = num3;
		placedWidth = num;
		placedY = num4;
		placedHeight = num2;
		if (animated && flag && IsShown && num5 != int.MinValue && (object)dq != null && !Anim.ReduceMotion && !Anim.Instant)
		{
			SlideWindow(num3, num5, num4, num, num2);
		}
		else
		{
			slideTimer?.Stop();
			window.PlacePx(num3, num4, num, num2);
			windowY = num4;
		}
		if (flag && IsShown)
		{
			this.Moved?.Invoke(BottomPx);
		}
	}

	private void SlideWindow(int x, int fromY, int toY, int w, int h)
	{
		int generationNow = ++motionGeneration;
		long startedAt = Environment.TickCount64;
		DispatcherQueueTimer timer = dq.CreateTimer();
		timer.Interval = TimeSpan.FromMilliseconds(8L, 0L);
		timer.IsRepeating = true;
		slideTimer?.Stop();
		slideTimer = timer;
		timer.Tick += delegate
		{
			if (generationNow != motionGeneration || !IsShown)
			{
				timer.Stop();
			}
			else
			{
				double num = Math.Min(1.0, (double)(Environment.TickCount64 - startedAt) / 1000.0 / 0.22);
				int y = (int)Math.Round((double)fromY + (double)(toY - fromY) * TimingCurve.EaseInEaseOut(num));
				window.PlacePx(x, y, w, h);
				windowY = y;
				if (num >= 1.0)
				{
					timer.Stop();
				}
			}
		};
		timer.Start();
	}

	private void OnNotchChanged()
	{
		dq?.TryEnqueue(delegate
		{
			if (IsShown)
			{
				DisplayInfo displayInfo = shownOn;
				if ((object)displayInfo != null)
				{
					Place(displayInfo, animated: true);
				}
			}
		});
	}

	public void Hide()
	{
		if (!IsShown)
		{
			return;
		}
		IsShown = false;
		IsForPillsOnly = false;
		int generationNow = ++motionGeneration;
		slideTimer?.Stop();
		this.Moved?.Invoke(null);
		if (Anim.Instant || (object)dq == null)
		{
			window.HideWindow();
			return;
		}
		Anim.Opacity(row, 0f, 0.18, Ui.Compositor.CreateLinearEasingFunction());
		DispatcherQueueTimer timer = dq.CreateTimer().Rooted();
		timer.Interval = TimeSpan.FromMilliseconds(190L, 0L);
		timer.IsRepeating = false;
		timer.Tick += delegate
		{
			timer.Stop();
			if (generationNow == motionGeneration && !IsShown)
			{
				window.HideWindow();
			}
		};
		timer.Start();
	}
}
