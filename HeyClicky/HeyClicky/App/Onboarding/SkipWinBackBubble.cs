using System;
using System.Collections.Generic;
using System.Numerics;
using HeyClicky.App.Design;
using HeyClicky.App.Shell;
using HeyClicky.App.UI;
using HeyClicky.Contracts;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Documents;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using Windows.Foundation;
using Windows.UI;

namespace HeyClicky.App.Onboarding;

public sealed class SkipWinBackBubble : OverlayWindow
{
	private const double ShadowRoom = 24.0;

	private const double TailCenterFromRight = 38.0;

	private const double SkipButtonCenterFromRight = 51.0;

	private const double FadeSeconds = 0.34;

	private static readonly double[] Gaps = new double[7] { 0.05, 0.09, 0.12, 0.05, 0.14, 0.06, 0.08 };

	private static readonly int[] ChunkSizes = new int[8] { 2, 2, 2, 1, 2, 2, 1, 1 };

	private static readonly SwiftSpring PopSpring = new SwiftSpring(0.42, 0.6);

	private static readonly SwiftSpring HopSpring = new SwiftSpring(0.18, 0.5);

	private static readonly SwiftSpring SettleSpring = new SwiftSpring(0.3, 0.65);

	private readonly Grid bubble;

	private readonly BrandMark mark;

	private readonly List<(Run Run, SolidColorBrush Brush, double Start)> chunks = new List<(Run, SolidColorBrush, double)>();

	private readonly DispatcherQueueTimer streamTimer;

	private readonly DispatcherQueueTimer blinkTimer;

	private long streamStartedAt;

	private const double TailWidth = 16.0;

	private const double TailHeight = 8.0;

	internal (Pressable Stay, Pressable Leave)? DemoButtons { get; private set; }

	public event Action? Stayed;

	public event Action? Left;

	public SkipWinBackBubble(bool excludeFromCapture, Color theme)
		: base("HeyClicky skip", excludeFromCapture, clickThroughEverywhere: false, activatable: false, topmost: false)
	{
		SolidColorBrush solidColorBrush = Ui.Brush(Hex(2829363u));
		TextBlock textBlock = Ui.Text(Strings.Onboarding.MyLordAreYouSure, 13.0, FontWeights.SemiBold, DS.Colors.TextPrimary);
		textBlock.TextWrapping = TextWrapping.NoWrap;
		TextBlock textBlock2 = new TextBlock
		{
			FontSize = 12.0,
			Width = 232.0,
			TextWrapping = TextWrapping.Wrap,
			LineHeight = 17.0
		};
		BuildChunks(textBlock2, Strings.Onboarding.YouWereDestinedForThis);
		GelButton gelButton = new GelButton(Strings.Onboarding.FineIllKeepGoing, GelAppearance.PrimaryBlue, GelButton.Sizing.Compact, 100.0, null, 12.0, 28.0)
		{
			HorizontalAlignment = HorizontalAlignment.Left,
			VerticalAlignment = VerticalAlignment.Center
		};
		gelButton.Click += delegate
		{
			this.Stayed?.Invoke();
		};
		Pressable pressable = QuietButton(Strings.Onboarding.NahImGood);
		pressable.Click += delegate
		{
			this.Left?.Invoke();
		};
		StackPanel stackPanel = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Spacing = 6.0,
			Children = 
			{
				(UIElement)gelButton,
				(UIElement)pressable
			}
		};
		DemoButtons = (gelButton, pressable);
		mark = new BrandMark(26.0, DS.Colors.TextPrimary, 1.4)
		{
			VerticalAlignment = VerticalAlignment.Top,
			Margin = new Thickness(0.0, 2.0, 0.0, 0.0)
		};
		StackPanel child = Ui.H(12.0, mark, Ui.V(10.0, Ui.V(2.0, textBlock, textBlock2), stackPanel));
		Border item = new Border
		{
			Padding = new Thickness(14.0, 12.0, 16.0, 12.0),
			CornerRadius = new CornerRadius(13.0),
			Background = solidColorBrush,
			BorderBrush = Ui.Brush(DS.White(0.08)),
			BorderThickness = new Thickness(0.5),
			Child = child
		};
		Path path = new Path
		{
			Data = TailGeometry(16.0, 8.0),
			Fill = solidColorBrush,
			Width = 16.0,
			Height = 8.0,
			HorizontalAlignment = HorizontalAlignment.Right,
			Margin = new Thickness(0.0, -1.0, 30.0, 0.0)
		};
		bubble = new Grid
		{
			Margin = new Thickness(24.0),
			HorizontalAlignment = HorizontalAlignment.Left,
			VerticalAlignment = VerticalAlignment.Top
		};
		bubble.RowDefinitions.Add(new RowDefinition
		{
			Height = GridLength.Auto
		});
		bubble.RowDefinitions.Add(new RowDefinition
		{
			Height = GridLength.Auto
		});
		Grid item2 = new Grid
		{
			Children = 
			{
				(UIElement)new ShadowLayer(13.0, DS.Black(0.4), 17.0, 7.0),
				(UIElement)item
			}
		};
		Grid.SetRow(path, 1);
		bubble.Children.Add(item2);
		bubble.Children.Add(path);
		base.Root.Children.Add(bubble);
		base.Root.RequestedTheme = ElementTheme.Dark;
		DispatcherQueue forCurrentThread = DispatcherQueue.GetForCurrentThread();
		streamTimer = forCurrentThread.CreateTimer();
		streamTimer.Interval = TimeSpan.FromMilliseconds(16L, 0L);
		streamTimer.Tick += delegate
		{
			StepStream();
		};
		blinkTimer = forCurrentThread.CreateTimer();
		blinkTimer.Interval = TimeSpan.FromSeconds(4L);
		blinkTimer.Tick += delegate
		{
			mark.BlinkOnce();
		};
	}

	private static Color Hex(uint rgb)
	{
		return Color.FromArgb(byte.MaxValue, (byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb);
	}

	private static PathGeometry TailGeometry(double width, double height)
	{
		PathFigure pathFigure = new PathFigure
		{
			StartPoint = new Point(0f, 0f),
			IsClosed = true,
			IsFilled = true
		};
		pathFigure.Segments.Add(new QuadraticBezierSegment
		{
			Point1 = new Point(width / 2.0 - width * 0.12, height - height * 0.2),
			Point2 = new Point(width / 2.0, height)
		});
		pathFigure.Segments.Add(new QuadraticBezierSegment
		{
			Point1 = new Point(width / 2.0 + width * 0.12, height - height * 0.2),
			Point2 = new Point(width, 0.0)
		});
		return new PathGeometry
		{
			Figures = { pathFigure }
		};
	}

	private static Pressable QuietButton(string title)
	{
		TextBlock label = Ui.Medium(title, 12.0, DS.Colors.TextSecondary);
		label.TextWrapping = TextWrapping.NoWrap;
		label.MaxLines = 1;
		Border capsule = new Border
		{
			CornerRadius = new CornerRadius(100.0),
			Background = Ui.Brush(DS.White(0.09)),
			Opacity = 0.0,
			IsHitTestVisible = false
		}.Capsule();
		Pressable pressable = new Pressable();
		pressable.Padding = new Thickness(0.0);
		pressable.ShowsDefaultHover = false;
		pressable.VerticalAlignment = VerticalAlignment.Center;
		pressable.Children.Add(capsule);
		pressable.Children.Add(new Border
		{
			Padding = new Thickness(10.0, 6.0, 10.0, 6.0),
			Child = label
		});
		pressable.HoverChanged += delegate(bool hovering)
		{
			label.Foreground = Ui.Brush(hovering ? DS.Colors.TextPrimary : DS.Colors.TextSecondary);
			Anim.Opacity(capsule, hovering ? 1 : 0, 0.14, Easing.EaseOut(Ui.Compositor));
		};
		pressable.WithPressScale();
		AutomationProperties.SetName(pressable, title);
		return pressable;
	}

	private void BuildChunks(TextBlock line, string text)
	{
		List<string> list = new List<string>();
		if (text.Contains(' '))
		{
			string[] array = text.Split(' ');
			int num = 0;
			int num2 = 0;
			while (num < array.Length)
			{
				int num3 = ChunkSizes[num2++ % ChunkSizes.Length];
				int num4 = Math.Min(array.Length, num + num3);
				string text2 = string.Join(' ', array[num..num4]);
				list.Add((list.Count == 0) ? text2 : (" " + text2));
				num = num4;
			}
		}
		else
		{
			for (int i = 0; i < text.Length; i += 3)
			{
				list.Add(text.Substring(i, Math.Min(3, text.Length - i)));
			}
		}
		double num5 = 0.42;
		for (int j = 0; j < list.Count; j++)
		{
			SolidColorBrush solidColorBrush = new SolidColorBrush(DS.Colors.TextSecondary)
			{
				Opacity = 0.0
			};
			Run run = new Run
			{
				Text = list[j],
				Foreground = solidColorBrush
			};
			line.Inlines.Add(run);
			chunks.Add((run, solidColorBrush, num5));
			num5 += Gaps[j % Gaps.Length];
		}
	}

	private void StepStream()
	{
		double num = (double)(Environment.TickCount64 - streamStartedAt) / 1000.0;
		bool flag = true;
		foreach (var chunk in chunks)
		{
			SolidColorBrush item = chunk.Brush;
			double item2 = chunk.Start;
			double num2 = Math.Clamp((num - item2) / 0.34, 0.0, 1.0);
			item.Opacity = 1.0 - Math.Pow(1.0 - num2, 2.0);
			if (num2 < 1.0)
			{
				flag = false;
			}
		}
		if (flag)
		{
			streamTimer.Stop();
		}
	}

	public void ShowAbove(int cardRightPx, int cardTopPx, double scale)
	{
		bubble.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
		Size desiredSize = bubble.DesiredSize;
		double num = desiredSize.Width;
		double num2 = desiredSize.Height;
		if (num < 100.0 || num2 < 60.0)
		{
			num = 360.0;
			num2 = 170.0;
		}
		int num3 = (int)Math.Ceiling(num * scale);
		int num4 = (int)Math.Ceiling(num2 * scale);
		int x = (int)Math.Round((double)cardRightPx + -13.0 * scale + 24.0 * scale - (double)num3);
		int y = (int)Math.Round((double)cardTopPx - 4.0 * scale + 24.0 * scale - (double)num4);
		PlacePx(x, y, num3, num4);
		ShowNoActivate();
		streamStartedAt = Environment.TickCount64;
		if (Anim.ReduceMotion || Anim.Instant)
		{
			foreach (var chunk in chunks)
			{
				chunk.Brush.Opacity = 1.0;
			}
		}
		else
		{
			foreach (var chunk2 in chunks)
			{
				chunk2.Brush.Opacity = 0.0;
			}
			streamTimer.Start();
			bubble.UpdateLayout();
			Vector3 value = new Vector3((float)(bubble.ActualWidth * 0.86), (float)bubble.ActualHeight, 0f);
			bubble.Opacity = 0.0;
			bubble.Scale = new Vector3(0.55f, 0.55f, 1f);
			bubble.Translation = new Vector3(0f, 22f, 0f);
			Anim.OpacitySpring(bubble, 1f, PopSpring);
			Anim.ScaleSpring(bubble, 1f, PopSpring, value);
			Anim.TranslationSpring(bubble, Vector3.Zero, PopSpring);
			After(0.42, delegate
			{
				mark.BlinkOnce();
				Anim.TranslationSpring(mark, new Vector3(0f, -3f, 0f), HopSpring);
				After(0.12, delegate
				{
					Anim.TranslationSpring(mark, Vector3.Zero, SettleSpring);
				});
			});
		}
		blinkTimer.Start();
	}

	public void Close(bool animated)
	{
		streamTimer.Stop();
		blinkTimer.Stop();
		if (!animated || Anim.ReduceMotion || Anim.Instant)
		{
			HideWindow();
			return;
		}
		Anim.Opacity(bubble, 0f, 0.14);
		After(0.15, base.HideWindow);
	}

	private void After(double seconds, Action action)
	{
		DispatcherQueueTimer dispatcherQueueTimer = DispatcherQueue.GetForCurrentThread().CreateTimer();
		dispatcherQueueTimer.Interval = TimeSpan.FromSeconds(seconds);
		dispatcherQueueTimer.IsRepeating = false;
		dispatcherQueueTimer.Tick += delegate
		{
			action();
		};
		dispatcherQueueTimer.Start();
	}
}
