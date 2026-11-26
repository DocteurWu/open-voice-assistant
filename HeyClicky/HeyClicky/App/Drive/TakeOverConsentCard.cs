using System;
using System.Linq;
using System.Numerics;
using HeyClicky.App.Design;
using HeyClicky.App.Shell;
using HeyClicky.App.UI;
using HeyClicky.Contracts;
using HeyClicky.Core.Drive;
using Microsoft.UI;
using Microsoft.UI.Composition;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Hosting;
using Microsoft.UI.Xaml.Media.Imaging;
using Windows.Foundation;
using Windows.UI;

namespace HeyClicky.App.Drive;

public sealed class TakeOverConsentCard
{
	private sealed class DispatcherQueueTimerHandle(DispatcherQueueTimer timer)
	{
		public void Stop()
		{
			timer.Stop();
		}
	}

	private const double CardCornerRadius = 26.0;

	private const double SideInset = 30.0;

	private const double TopInset = 14.0;

	private OverlayWindow? window;

	private DispatcherQueueTimerHandle? timeout;

	private int generation;

	private Action? acceptForTest;

	public static string DrivingNote => Strings.Drive.HandsOffTheMouse;

	public bool IsShown => window?.IsShown ?? false;

	internal void AcceptForTest()
	{
		if (IsShown)
		{
			acceptForTest?.Invoke();
		}
	}

	public void Present(string goal, string? line, Color accent, Action onAccept, Action onDecline, Action<string, double>? playChime = null, Action? onTimedOut = null, string? note = null, string? acceptTitle = null, bool asksTheUser = false, int timeoutSeconds = 45, string? alwaysTitle = null, Action? onAlways = null)
	{
		if (note == null)
		{
			note = DrivingNote;
		}
		Dismiss(animated: false);
		DriveNotchOwnership.SetConsentShown(shown: true);
		int presentGeneration = ++generation;
		Displays.Monitor monitor = Displays.UnderCursor();
		double scale = monitor.Scale;
		double width = ((alwaysTitle == null) ? Math.Max(360.0, 500.0) : Math.Max(460.0, 600.0));
		double num = 4.0;
		double num2 = width - 60.0 - 42.0;
		object obj;
		if (line != null)
		{
			string text = ClickyDriveLines.Sentence(line);
			obj = ((text != null && text.Length > 0) ? text : null);
		}
		else
		{
			obj = null;
		}
		string text2 = (string)obj;
		TextBlock textBlock = Ui.Text(text2 ?? ClickyDriveLines.Brief(goal), (text2 == null) ? 11 : 14, (text2 == null) ? FontWeights.Normal : FontWeights.SemiBold, Colors.White, TextAlignment.Left, 0, wrap: true);
		double num3 = DriveArt.Stamp(Strings.Drive.You, DriveArt.NeedsYouOnBlack, 7.5, scale).Width + 8.0;
		textBlock.Measure(new Size((text2 == null) ? num2 : (num2 - num3), double.PositiveInfinity));
		double height = textBlock.DesiredSize.Height;
		TextBlock textBlock2 = Ui.Text(note, 11.0, FontWeights.Normal, Colors.White);
		textBlock2.TextWrapping = TextWrapping.WrapWholeWords;
		textBlock2.Measure(new Size(num2, double.PositiveInfinity));
		double num4 = ((textBlock2.DesiredSize.Height > 16.0) ? 14 : 0);
		double height2 = 4.0 + num4 + (double)((text2 != null) ? ((height > 20.0) ? 128 : 110) : ((height > 16.0) ? 138 : 124));
		if ((object)window == null)
		{
			window = new OverlayWindow("HeyClicky drive", excludeFromCapture: true, clickThroughEverywhere: false, activatable: false, topmost: true, showInTaskbar: false, hiddenFromOwnCapture: true);
		}
		int x = monitor.Bounds.Left + (int)Math.Round(((double)monitor.Bounds.Width - width * scale) / 2.0);
		double num5 = num + height2 + 30.0;
		window.PlacePx(x, monitor.Bounds.Top, (int)Math.Ceiling(width * scale), (int)Math.Ceiling(num5 * scale));
		window.SetRegionPx(0, 0, (int)Math.Ceiling(width * scale), (int)Math.Ceiling(num5 * scale));
		Grid grid = new Grid
		{
			Width = width,
			Height = num5,
			VerticalAlignment = VerticalAlignment.Top
		};
		Grid grid2 = new Grid
		{
			Width = width,
			Height = height2,
			VerticalAlignment = VerticalAlignment.Top,
			Margin = new Thickness(0.0, num, 0.0, 0.0)
		};
		grid.Children.Add(grid2);
		Compositor c = Ui.Compositor;
		ShapeVisual shapeVisual = c.CreateShapeVisual();
		shapeVisual.Size = new Vector2((float)width, (float)height2);
		CompositionSpriteShape compositionSpriteShape = c.CreateSpriteShape(Island());
		compositionSpriteShape.FillBrush = c.CreateColorBrush(Colors.Black);
		shapeVisual.Shapes.Add(compositionSpriteShape);
		ShapeVisual shapeVisual2 = c.CreateShapeVisual();
		shapeVisual2.Size = shapeVisual.Size;
		CompositionSpriteShape compositionSpriteShape2 = c.CreateSpriteShape(Island());
		compositionSpriteShape2.FillBrush = c.CreateColorBrush(Colors.Black);
		shapeVisual2.Shapes.Add(compositionSpriteShape2);
		CompositionVisualSurface compositionVisualSurface = c.CreateVisualSurface();
		compositionVisualSurface.SourceVisual = shapeVisual2;
		compositionVisualSurface.SourceSize = shapeVisual.Size;
		CompositionSurfaceBrush compositionSurfaceBrush = c.CreateSurfaceBrush(compositionVisualSurface);
		compositionSurfaceBrush.Stretch = CompositionStretch.None;
		DropShadow dropShadow = c.CreateDropShadow();
		dropShadow.Color = DS.Black(0.45);
		dropShadow.BlurRadius = 36f;
		dropShadow.Offset = new Vector3(0f, 8f, 0f);
		dropShadow.Mask = compositionSurfaceBrush;
		SpriteVisual spriteVisual = c.CreateSpriteVisual();
		spriteVisual.Size = shapeVisual.Size;
		spriteVisual.Shadow = dropShadow;
		ContainerVisual containerVisual = c.CreateContainerVisual();
		containerVisual.Size = shapeVisual.Size;
		containerVisual.Children.InsertAtTop(spriteVisual);
		containerVisual.Children.InsertAtTop(shapeVisual);
		grid2.FollowsAppLanguage();
		Grid grid3 = new Grid().StaysLeftToRight();
		ElementCompositionPreview.SetElementChildVisual(grid3, containerVisual);
		grid2.Children.Add(grid3);
		Image item = new Image
		{
			FlowDirection = FlowDirection.LeftToRight,
			Width = 44.0,
			Height = 44.0,
			Margin = new Thickness(-6.0),
			Source = (asksTheUser ? DriveArt.YourTurnChip(32.0, 44.0, scale) : DriveArt.DriveChip(32.0, 44.0, scale)),
			VerticalAlignment = VerticalAlignment.Top
		};
		TextBlock textBlock3 = Ui.Text(text2 ?? Strings.Drive.WantMeToDo, 14.0, FontWeights.SemiBold, DS.White(0.95), TextAlignment.Left, 2);
		textBlock3.TextWrapping = TextWrapping.WrapWholeWords;
		(WriteableBitmap? Image, double Width, double Height) tuple = DriveArt.Stamp(Strings.Drive.You, DriveArt.NeedsYouOnBlack, 7.5, scale);
		WriteableBitmap item2 = tuple.Image;
		double item3 = tuple.Width;
		double item4 = tuple.Height;
		Image image = new Image
		{
			FlowDirection = FlowDirection.LeftToRight,
			Source = item2,
			Width = item3,
			Height = item4,
			Opacity = 0.92,
			VerticalAlignment = VerticalAlignment.Top,
			Rotation = -5f,
			CenterPoint = new Vector3((float)item3 / 2f, (float)item4 / 2f, 0f)
		};
		Grid grid4 = new Grid
		{
			ColumnSpacing = 8.0
		};
		grid4.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, GridUnitType.Auto)
		});
		grid4.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, GridUnitType.Star)
		});
		grid4.Children.Add(textBlock3);
		Grid.SetColumn(image, 1);
		image.HorizontalAlignment = HorizontalAlignment.Left;
		grid4.Children.Add(image);
		textBlock3.MaxWidth = num2 - item3 - 8.0;
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 3.0
		};
		stackPanel.Children.Add(grid4);
		if (text2 == null)
		{
			TextBlock item5 = Ui.Text(ClickyDriveLines.Brief(goal), 11.0, FontWeights.Normal, DS.White(0.62), TextAlignment.Left, 2);
			stackPanel.Children.Add(item5);
		}
		TextBlock textBlock4 = Ui.Text(note, 11.0, FontWeights.Normal, DS.White(0.42), TextAlignment.Left, 2);
		textBlock4.TextWrapping = TextWrapping.WrapWholeWords;
		stackPanel.Children.Add(textBlock4);
		Grid grid5 = new Grid
		{
			ColumnSpacing = 10.0
		};
		grid5.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		grid5.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, GridUnitType.Star)
		});
		grid5.Children.Add(item);
		Grid.SetColumn(stackPanel, 1);
		grid5.Children.Add(stackPanel);
		GelButton gelButton = ((alwaysTitle == null) ? null : new GelButton(alwaysTitle, GelAppearance.PrimaryBlue, GelButton.Sizing.Normal, 100.0, "infinity", 13.0, 34.0));
		GelButton gelButton2 = new GelButton(acceptTitle ?? Strings.Common.GoAhead, ((object)gelButton != null) ? GelAppearance.SecondaryWhite : GelAppearance.PrimaryBlue, GelButton.Sizing.Normal, 100.0, null, 13.0, 34.0);
		GelButton gelButton3 = new GelButton(Strings.Common.NotNow, ((object)gelButton == null) ? GelAppearance.SecondaryWhite : GelAppearance.SecondaryOutline, GelButton.Sizing.Normal, 100.0, null, 13.0, 34.0);
		StackPanel stackPanel2 = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Spacing = 8.0,
			Margin = new Thickness(42.0, 0.0, 0.0, 0.0)
		};
		if ((object)gelButton != null)
		{
			stackPanel2.Children.Add(gelButton);
		}
		stackPanel2.Children.Add(gelButton2);
		stackPanel2.Children.Add(gelButton3);
		StackPanel stackPanel3 = new StackPanel
		{
			Spacing = 9.0,
			VerticalAlignment = VerticalAlignment.Top,
			Margin = new Thickness(30.0, 14.0, 30.0, 0.0)
		};
		stackPanel3.Children.Add(grid5);
		stackPanel3.Children.Add(stackPanel2);
		grid2.Children.Add(stackPanel3);
		bool answered = false;
		gelButton2.Click += Accept;
		acceptForTest = Accept;
		if ((object)gelButton != null)
		{
			gelButton.Click += delegate
			{
				if (!answered)
				{
					answered = true;
					Dismiss(animated: false);
					onAlways?.Invoke();
				}
			};
		}
		gelButton3.Click += delegate
		{
			if (!answered)
			{
				answered = true;
				Dismiss();
				onDecline();
			}
		};
		window.Root.Children.Clear();
		window.Root.Children.Add(grid);
		window.ShowNoActivate();
		playChime?.Invoke("agent-needs-you", 0.5);
		SwiftSpring spring = new SwiftSpring(0.42, 0.78);
		grid2.CenterPoint = new Vector3((float)width / 2f, 0f, 0f);
		stackPanel3.Opacity = 0.0;
		if (Anim.ReduceMotion)
		{
			Anim.OpacitySpring(stackPanel3, 1f, spring);
		}
		else
		{
			grid2.Scale = Vector3.One;
			Vector3KeyFrameAnimation vector3KeyFrameAnimation = SpringCurve.Scale(c, spring, new Vector3(0.4f, 0.2f, 1f), Vector3.One);
			vector3KeyFrameAnimation.Target = "Scale";
			grid2.StartAnimation(vector3KeyFrameAnimation);
			Anim.OpacitySpring(stackPanel3, 1f, spring);
		}
		DispatcherQueueTimer dispatcherQueueTimer = window.DispatcherQueue.CreateTimer();
		dispatcherQueueTimer.Interval = TimeSpan.FromSeconds(timeoutSeconds);
		dispatcherQueueTimer.IsRepeating = false;
		dispatcherQueueTimer.Tick += delegate
		{
			if (!(generation != presentGeneration || answered))
			{
				OverlayWindow? overlayWindow = window;
				if ((object)overlayWindow != null && overlayWindow.IsShown)
				{
					answered = true;
					Dismiss();
					(onTimedOut ?? onDecline)();
				}
			}
		};
		dispatcherQueueTimer.Start();
		timeout = new DispatcherQueueTimerHandle(dispatcherQueueTimer);
		void Accept()
		{
			if (!answered)
			{
				answered = true;
				Dismiss(animated: false);
				onAccept();
			}
		}
		CompositionRoundedRectangleGeometry Island()
		{
			CompositionRoundedRectangleGeometry compositionRoundedRectangleGeometry = c.CreateRoundedRectangleGeometry();
			compositionRoundedRectangleGeometry.Size = new Vector2((float)width, (float)height2);
			compositionRoundedRectangleGeometry.CornerRadius = new Vector2((float)Math.Min(26.0, height2 / 2.0));
			return compositionRoundedRectangleGeometry;
		}
	}

	public void Dismiss(bool animated = true)
	{
		timeout?.Stop();
		timeout = null;
		DriveNotchOwnership.SetConsentShown(shown: false);
		if ((object)window == null || !window.IsShown)
		{
			return;
		}
		int dismissGeneration = ++generation;
		OverlayWindow closing = window;
		if (!animated)
		{
			closing.HideWindow();
			closing.Root.Children.Clear();
			return;
		}
		UIElement uIElement = closing.Root.Children.FirstOrDefault();
		if ((object)uIElement != null)
		{
			Anim.Opacity(uIElement, 0f, 0.18);
		}
		DispatcherQueueTimer dispatcherQueueTimer = closing.DispatcherQueue.CreateTimer();
		dispatcherQueueTimer.Interval = TimeSpan.FromSeconds(0.18);
		dispatcherQueueTimer.IsRepeating = false;
		dispatcherQueueTimer.Tick += delegate
		{
			if (generation == dismissGeneration)
			{
				closing.HideWindow();
				closing.Root.Children.Clear();
			}
		};
		dispatcherQueueTimer.Start();
	}
}
