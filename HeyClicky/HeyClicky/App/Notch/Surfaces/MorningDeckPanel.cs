using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using HeyClicky.App.Design;
using HeyClicky.App.Interop;
using HeyClicky.App.Proactive;
using HeyClicky.App.Shell;
using HeyClicky.App.UI;
using HeyClicky.Core.Proactive;
using HeyClicky.Drawing.Audio;
using Microsoft.UI.Composition;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;

namespace HeyClicky.App.Notch.Surfaces;

public sealed class MorningDeckPanel
{
	public const double TuckSeconds = 0.2;

	public const double NotchMayCloseAfter = 0.17;

	public const double DropDelay = 0.22;

	public const double PanelWidth = 700.0;

	public const double DeckHeight = 172.0;

	public const double ButtonRowHeight = 40.0;

	public const double BottomPadding = 16.0;

	public const double PanelHeight = 252.0;

	private OverlayWindow? window;

	private MorningDeckRolodex? rolodex;

	private NotchView? notch;

	private double notchHeight;

	private IReadOnlyList<ProactiveSuggestionCard>? frozenCards;

	private DispatcherQueueTimer? clockTimer;

	private DateTimeOffset lastDeckOutSoundAt = DateTimeOffset.MinValue;

	private int tickGeneration;

	public static MorningDeckPanel Shared { get; } = new MorningDeckPanel();

	public bool IsTucked { get; private set; }

	public MorningDeckClock Clock { get; } = new MorningDeckClock();

	public bool IsShowing
	{
		get
		{
			OverlayWindow? overlayWindow = window;
			if ((object)overlayWindow != null && overlayWindow.IsShown)
			{
				return (object)rolodex != null;
			}
			return false;
		}
	}

	public IReadOnlyList<ProactiveSuggestionCard> Cards => frozenCards ?? LiveCards();

	internal FrameworkElement? Root => window?.Root;

	internal nint Hwnd => window?.Hwnd ?? 0;

	public event Action? TuckChanged;

	public static IReadOnlyList<ProactiveSuggestionCard> LiveCards()
	{
		ProactiveCoordinator current = ProactiveCoordinator.Current;
		if (current != null)
		{
			return current.MorningDeckCards();
		}
		return Array.Empty<ProactiveSuggestionCard>();
	}

	public void Freeze()
	{
		if ((object)rolodex != null && frozenCards == null)
		{
			frozenCards = LiveCards();
		}
	}

	public void Show(NotchView notchView, double headerHeight)
	{
		notch = notchView;
		notchHeight = headerHeight;
		if ((object)rolodex != null)
		{
			OverlayWindow? overlayWindow = window;
			if ((object)overlayWindow != null && overlayWindow.IsShown)
			{
				Place();
				return;
			}
		}
		frozenCards = null;
		SetTucked(tucked: false);
		IReadOnlyList<ProactiveSuggestionCard> cards = Cards;
		if (cards.Count == 0)
		{
			return;
		}
		if ((object)window == null)
		{
			window = CreateWindow();
		}
		rolodex = new MorningDeckRolodex(this, cards);
		window.Root.Children.Clear();
		window.Root.Children.Add(rolodex);
		Place();
		window.ShowNoActivate();
		KeepUnderNotch();
		notchView.RaisedToTop += KeepUnderNotch;
		ProactiveCoordinator current = ProactiveCoordinator.Current;
		if (current != null)
		{
			current.Changed += OnCardsChanged;
		}
		Clock.ViewerAppeared(cards.Select((ProactiveSuggestionCard c) => c.Id).ToList());
		ScheduleClock();
		rolodex.HangOut();
		Once.After(1.2, delegate
		{
			if ((object)rolodex != null)
			{
				OverlayWindow? overlayWindow2 = window;
				if ((object)overlayWindow2 != null && overlayWindow2.IsShown)
				{
					ProactiveCoordinator current2 = ProactiveCoordinator.Current;
					if (current2 != null)
					{
						SuggestionsTable.Shared.Prewarm(current2);
					}
				}
			}
		});
		Log.Info("morning", $"deck under the notch with {cards.Count} card(s)");
	}

	public void Hide()
	{
		MorningDeckRolodex leaving = rolodex;
		if ((object)leaving == null || (object)window == null)
		{
			return;
		}
		Detach();
		if (Anim.Instant || Anim.ReduceMotion)
		{
			Finish(leaving);
			return;
		}
		leaving.IsHitTestVisible = false;
		CubicBezierEasingFunction easing = Easing.EaseIn(Ui.Compositor);
		Anim.Opacity(leaving, 0f, 0.2, easing);
		Anim.Translate(leaving, new Vector3(0f, -28f, 0f), 0.2, easing);
		Once.After(0.22, delegate
		{
			Finish(leaving);
		}, leaving.DispatcherQueue);
	}

	public double CloseAll()
	{
		Freeze();
		MorningDeckRolodex closing = rolodex;
		if ((object)closing == null || (object)window == null)
		{
			return 0.0;
		}
		Detach();
		if (Anim.Instant || Anim.ReduceMotion)
		{
			Finish(closing);
			return 0.0;
		}
		SetTucked(tucked: true);
		closing.Tuck();
		Once.After(0.25, delegate
		{
			Finish(closing);
		}, closing.DispatcherQueue);
		Once.After(0.8, delegate
		{
			if ((object)rolodex == null)
			{
				SetTucked(tucked: false);
			}
		}, closing.DispatcherQueue);
		return 0.17;
	}

	private void Detach()
	{
		if (notch != null)
		{
			notch.RaisedToTop -= KeepUnderNotch;
		}
		ProactiveCoordinator current = ProactiveCoordinator.Current;
		if (current != null)
		{
			current.Changed -= OnCardsChanged;
		}
		Clock.ViewerDisappeared();
		clockTimer?.Stop();
		rolodex = null;
	}

	private void Finish(MorningDeckRolodex leaving)
	{
		if ((object)rolodex == null && (object)window != null)
		{
			window.HideWindow();
			if (window.Root.Children.Contains(leaving))
			{
				window.Root.Children.Remove(leaving);
			}
		}
	}

	private void SetTucked(bool tucked)
	{
		if (IsTucked != tucked)
		{
			IsTucked = tucked;
			this.TuckChanged?.Invoke();
		}
	}

	private OverlayWindow CreateWindow()
	{
		OverlayWindow overlayWindow = new OverlayWindow("HeyClicky morning cards", ProactiveCoordinator.Current?.Host.ExcludeFromCapture ?? false);
		overlayWindow.Root.HorizontalAlignment = HorizontalAlignment.Left;
		overlayWindow.Root.VerticalAlignment = VerticalAlignment.Top;
		return overlayWindow;
	}

	private void Place()
	{
		if ((object)window != null && notch != null)
		{
			Displays.Monitor monitor = notch.Monitor;
			double num = monitor.Scale * notch.ContentScale;
			int num2 = (int)Math.Round(700.0 * num);
			int h = (int)Math.Round(252.0 * num);
			int x = monitor.Bounds.Left + (monitor.Bounds.Width - num2) / 2;
			int y = monitor.Bounds.Top + (int)Math.Round((4.0 + notchHeight - 12.0) * num);
			window.Root.Width = 700.0;
			window.Root.Height = 252.0;
			window.Root.RenderTransform = ((notch.ContentScale == 1.0) ? null : new ScaleTransform
			{
				ScaleX = notch.ContentScale,
				ScaleY = notch.ContentScale
			});
			window.PlacePx(x, y, num2, h);
			double num3 = monitor.Scale * notch.ContentScale;
			double num4 = 39.0;
			double num5 = 0.0;
			nint num6 = Native.CreateRectRgn((int)(num4 * num3), (int)(num5 * num3), (int)((700.0 - num4) * num3), (int)(196.0 * num3));
			double num7 = 191.0;
			nint num8 = Native.CreateRectRgn((int)(num7 * num3), (int)(192.0 * num3), (int)((700.0 - num7) * num3), (int)(242.0 * num3));
			Native.CombineRgn(num6, num6, num8, 2);
			Native.DeleteObject(num8);
			window.SetRegion(num6);
		}
	}

	private void KeepUnderNotch()
	{
		if ((object)window != null && notch != null)
		{
			Native.SetWindowPos(window.Hwnd, notch.WindowHandle, 0, 0, 0, 0, 19u);
		}
	}

	private void OnCardsChanged()
	{
		if ((object)rolodex == null || frozenCards != null)
		{
			return;
		}
		IReadOnlyList<ProactiveSuggestionCard> readOnlyList = LiveCards();
		if (readOnlyList.Count != 0 && !readOnlyList.Select((ProactiveSuggestionCard c) => c.Id).SequenceEqual(rolodex.CardIds))
		{
			Clock.ViewerAppeared(readOnlyList.Select((ProactiveSuggestionCard c) => c.Id).ToList(), isNewViewer: false);
			rolodex.SetCards(readOnlyList);
			ScheduleClock();
		}
	}

	private void ScheduleClock()
	{
		DispatcherQueue dispatcherQueue = rolodex?.DispatcherQueue ?? DispatcherQueue.GetForCurrentThread();
		if ((object)clockTimer == null)
		{
			clockTimer = dispatcherQueue.CreateTimer().Rooted();
		}
		clockTimer.Stop();
		if (Clock.IsRunning && (object)rolodex != null)
		{
			int generation = Clock.Generation;
			clockTimer.IsRepeating = false;
			clockTimer.Interval = MorningDeck.SecondsPerCard;
			clockTimer.Tick -= OnClockTick;
			clockTimer.Tick += OnClockTick;
			tickGeneration = generation;
			clockTimer.Start();
		}
	}

	private void OnClockTick(DispatcherQueueTimer sender, object args)
	{
		if (Clock.Tick(tickGeneration))
		{
			rolodex?.TurnTo(Clock.FrontIndex, Anim.ReduceMotion ? ((SwiftSpring?)null) : new SwiftSpring?(new SwiftSpring(0.45, 0.82)));
			ScheduleClock();
		}
	}

	internal void BringToFront(int index)
	{
		Clock.BringToFront(index);
		rolodex?.TurnTo(Clock.FrontIndex, Anim.ReduceMotion ? ((SwiftSpring?)null) : new SwiftSpring?(new SwiftSpring(0.42, 0.8)));
		ScheduleClock();
	}

	internal void Step(int delta)
	{
		int frontIndex = Clock.FrontIndex;
		Clock.Step(delta);
		if (Clock.FrontIndex != frontIndex)
		{
			rolodex?.TurnTo(Clock.FrontIndex, Anim.ReduceMotion ? ((SwiftSpring?)null) : new SwiftSpring?(new SwiftSpring(0.42, 0.8)));
			ScheduleClock();
		}
	}

	internal void PlayDeckOutSound()
	{
		ProactiveCoordinator? current = ProactiveCoordinator.Current;
		if (current == null || !current.PlaysDrawingSounds || (DateTimeOffset.Now - lastDeckOutSoundAt).TotalSeconds <= 1.0)
		{
			return;
		}
		lastDeckOutSoundAt = DateTimeOffset.Now;
		try
		{
			ScreenDrawingSounds.Play("slide", 0.2f, 0.0, this);
			ScreenDrawingSounds.Play("paper-place", 0.16f, 0.24, this);
		}
		catch (Exception ex)
		{
			Log.Warn("morning", "deck sound: " + ex.Message);
		}
	}
}
