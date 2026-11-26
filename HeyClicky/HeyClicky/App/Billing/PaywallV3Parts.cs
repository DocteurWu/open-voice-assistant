using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using HeyClicky.App.Design;
using HeyClicky.App.Ink;
using HeyClicky.App.UI;
using HeyClicky.Contracts;
using HeyClicky.Core.Billing;
using HeyClicky.Core.Worker;
using Microsoft.UI;
using Microsoft.UI.Composition;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Automation.Peers;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Hosting;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Microsoft.UI.Xaml.Shapes;
using Windows.Foundation;
using Windows.Storage.Streams;
using Windows.UI;

namespace HeyClicky.App.Billing;

public static class PaywallV3Parts
{
	public const string GiftPath = "M3,8 h18 v4 h-18 z M4,13 h7 v8 h-7 z M13,13 h7 v8 h-7 z M11,8 h2 v13 h-2 z M12,7.5 C10.5,4 7.5,3 6.6,4.6 C5.7,6.2 8,7.6 12,7.5 Z M12,7.5 C13.5,4 16.5,3 17.4,4.6 C18.3,6.2 16,7.6 12,7.5 Z";

	public const string TagPath = "M3,4 L11,4 L21,14 L14,21 L4,11 Z M7.5,9 A1.5,1.5 0 1 0 7.5,6 A1.5,1.5 0 1 0 7.5,9 Z";

	private static readonly Dictionary<string, BitmapImage> facePhotos = new Dictionary<string, BitmapImage>();

	private static readonly Dictionary<string, BitmapImage> remoteFacePhotos = new Dictionary<string, BitmapImage>();

	public static Func<string> PenColorHex { get; set; } = () => "#3380FF";

	public static string Footnote(bool freeCountsPerDay, bool showsFreeCard)
	{
		return Strings.Billing.UsageLimitsApplyAgents((freeCountsPerDay && showsFreeCard) ? Strings.Billing.FreeResetsDailyPaid : Strings.Billing.ResetsMonthly);
	}

	public static TextBlock LineSpacing(this TextBlock text, double spacing)
	{
		text.LineStackingStrategy = LineStackingStrategy.BlockLineHeight;
		text.LineHeight = Math.Ceiling(text.FontSize * 1.33) + spacing;
		return text;
	}

	public static BrandMark BlinkingBrandMark(PaywallPalette pal)
	{
		BrandMark mark = new BrandMark(40.0, pal.Primary)
		{
			VerticalAlignment = VerticalAlignment.Center
		};
		bool blinked = false;
		mark.Loaded += delegate
		{
			if (!blinked)
			{
				blinked = true;
				DispatcherQueueTimer dispatcherQueueTimer = mark.DispatcherQueue.CreateTimer().Rooted();
				dispatcherQueueTimer.Interval = TimeSpan.FromMilliseconds(350L, 0L);
				dispatcherQueueTimer.IsRepeating = false;
				dispatcherQueueTimer.Tick += delegate(DispatcherQueueTimer t, object obj)
				{
					t.Stop();
					mark.BlinkOnce();
				};
				dispatcherQueueTimer.Start();
			}
		};
		return mark;
	}

	public static GelIconButton CloseButton(PaywallPalette pal, Action close)
	{
		GelIconButton gelIconButton = new GelIconButton("\ue711", GelAppearance.SecondaryOutline, 9.0, 24.0, Strings.Common.Close);
		if (!pal.IsDark)
		{
			TextBlock textBlock = gelIconButton.Children.OfType<TextBlock>().FirstOrDefault();
			if ((object)textBlock != null)
			{
				textBlock.Foreground = Ui.Brush(DS.Black(0.55));
			}
		}
		gelIconButton.Click += close;
		return gelIconButton;
	}

	public static int Kerning(double points, double fontSize)
	{
		return (int)Math.Round(points / fontSize * 1000.0);
	}

	private static (string? Fill, string? Stroke) TileSymbol(PaywallTileIcon icon)
	{
		return icon switch
		{
			PaywallTileIcon.Chat => (Fill: null, Stroke: "M6.5,4.5 H17.5 A3.5,3.5 0 0 1 21,8 V13.5 A3.5,3.5 0 0 1 17.5,17 H10.5 L6,20.5 V17 H6.5 A3.5,3.5 0 0 1 3,13.5 V8 A3.5,3.5 0 0 1 6.5,4.5 Z"), 
			PaywallTileIcon.Search => (Fill: null, Stroke: "M10.5,4 A6.5,6.5 0 1 1 10.5,17 A6.5,6.5 0 1 1 10.5,4 Z M15.4,15.4 L20.5,20.5"), 
			PaywallTileIcon.Mail => (Fill: null, Stroke: "M5,5.5 H19 A2,2 0 0 1 21,7.5 V16.5 A2,2 0 0 1 19,18.5 H5 A2,2 0 0 1 3,16.5 V7.5 A2,2 0 0 1 5,5.5 Z M3.8,7 L12,13 L20.2,7"), 
			PaywallTileIcon.Clock => (Fill: null, Stroke: "M12,3 A9,9 0 1 1 12,21 A9,9 0 1 1 12,3 Z M12,7 V12 L15.5,14"), 
			PaywallTileIcon.Sparkle => (Fill: "M12,2.5 C12.7,8.2 15.8,11.3 21.5,12 C15.8,12.7 12.7,15.8 12,21.5 C11.3,15.8 8.2,12.7 2.5,12 C8.2,11.3 11.3,8.2 12,2.5 Z", Stroke: null), 
			PaywallTileIcon.Grid => (Fill: null, Stroke: "M5,4 H9 A1,1 0 0 1 10,5 V9 A1,1 0 0 1 9,10 H5 A1,1 0 0 1 4,9 V5 A1,1 0 0 1 5,4 Z M15,4 H19 A1,1 0 0 1 20,5 V9 A1,1 0 0 1 19,10 H15 A1,1 0 0 1 14,9 V5 A1,1 0 0 1 15,4 Z M5,14 H9 A1,1 0 0 1 10,15 V19 A1,1 0 0 1 9,20 H5 A1,1 0 0 1 4,19 V15 A1,1 0 0 1 5,14 Z M15,14 H19 A1,1 0 0 1 20,15 V19 A1,1 0 0 1 19,20 H15 A1,1 0 0 1 14,19 V15 A1,1 0 0 1 15,14 Z"), 
			PaywallTileIcon.Cursor => (Fill: null, Stroke: "M6.5,3.5 V19 L10.4,15.3 L13.1,21 L15.6,19.9 L12.9,14.3 L18.3,14.1 Z"), 
			PaywallTileIcon.Gauge => (Fill: "M12,10.3 A1.7,1.7 0 1 1 12,13.7 A1.7,1.7 0 1 1 12,10.3 Z M6.7,12 A0.9,0.9 0 1 1 8.5,12 A0.9,0.9 0 1 1 6.7,12 Z M11.1,7.6 A0.9,0.9 0 1 1 12.9,7.6 A0.9,0.9 0 1 1 11.1,7.6 Z M15.5,12 A0.9,0.9 0 1 1 17.3,12 A0.9,0.9 0 1 1 15.5,12 Z", Stroke: "M5.5,17.5 A8.5,8.5 0 1 1 18.5,17.5 M12,12 L8.6,8.8"), 
			PaywallTileIcon.Pencil => (Fill: null, Stroke: "M15.2,4.8 L19.2,8.8 L8.6,19.4 L4,20 L4.6,15.4 Z M13.2,6.8 L17.2,10.8"), 
			PaywallTileIcon.List => (Fill: "M4.5,5 A1.5,1.5 0 1 1 4.5,8 A1.5,1.5 0 1 1 4.5,5 Z M4.5,10.5 A1.5,1.5 0 1 1 4.5,13.5 A1.5,1.5 0 1 1 4.5,10.5 Z M4.5,16 A1.5,1.5 0 1 1 4.5,19 A1.5,1.5 0 1 1 4.5,16 Z", Stroke: "M9.5,6.5 H20 M9.5,12 H20 M9.5,17.5 H20"), 
			PaywallTileIcon.Mic => (Fill: null, Stroke: "M12,3 A3,3 0 0 1 15,6 V11.5 A3,3 0 0 1 9,11.5 V6 A3,3 0 0 1 12,3 Z M5.5,11 A6.5,6.5 0 0 0 18.5,11 M12,17.5 V21"), 
			PaywallTileIcon.Apps => (Fill: "M4.5,3 H9.5 A1.5,1.5 0 0 1 11,4.5 V9.5 A1.5,1.5 0 0 1 9.5,11 H4.5 A1.5,1.5 0 0 1 3,9.5 V4.5 A1.5,1.5 0 0 1 4.5,3 Z M14.5,13 H19.5 A1.5,1.5 0 0 1 21,14.5 V19.5 A1.5,1.5 0 0 1 19.5,21 H14.5 A1.5,1.5 0 0 1 13,19.5 V14.5 A1.5,1.5 0 0 1 14.5,13 Z", Stroke: "M7,11 V17 H13"), 
			PaywallTileIcon.Plug => (Fill: null, Stroke: "M9,3 V7 M15,3 V7 M6.5,7 H17.5 V11 A5.5,5.5 0 0 1 6.5,11 Z M12,16.5 V21"), 
			PaywallTileIcon.Cube => (Fill: null, Stroke: "M12,3 L20,7.5 V16.5 L12,21 L4,16.5 V7.5 Z M4.3,7.7 L12,12 L19.7,7.7 M12,12 V20.8"), 
			PaywallTileIcon.Photo => (Fill: "M15.5,7.5 A1.6,1.6 0 1 1 15.5,10.7 A1.6,1.6 0 1 1 15.5,7.5 Z", Stroke: "M5,5 H19 A2,2 0 0 1 21,7 V17 A2,2 0 0 1 19,19 H5 A2,2 0 0 1 3,17 V7 A2,2 0 0 1 5,5 Z M3.5,16.5 L8.5,11.5 L13,16 L15.5,13.5 L20.5,18.5"), 
			_ => (Fill: null, Stroke: "M12,3 A6,6 0 0 1 18,9 V15 A6,6 0 0 1 6,15 V9 A6,6 0 0 1 12,3 Z M12,6.5 V10"), 
		};
	}

	public static FrameworkElement FeatureTile(PaywallTileIcon icon, double size = 22.0, double symbolSize = 10.5)
	{
		(uint Fill, uint Ink) tuple = PaywallTileIcons.Colors(icon);
		uint item = tuple.Fill;
		uint item2 = tuple.Ink;
		(string? Fill, string? Stroke) tuple2 = TileSymbol(icon);
		string item3 = tuple2.Fill;
		string item4 = tuple2.Stroke;
		Grid obj = new Grid
		{
			Width = size,
			Height = size,
			IsHitTestVisible = false,
			Children = 
			{
				(UIElement)new Border
				{
					CornerRadius = new CornerRadius(size * 0.3),
					Background = Ui.Brush(DS.Hex(item))
				},
				(UIElement)Icons.Vector(symbolSize * 1.32, DS.Hex(item2), item3, item4, 2.3)
			}
		};
		AutomationProperties.SetAccessibilityView(obj, AccessibilityView.Raw);
		return obj;
	}

	public static FrameworkElement FeatureRow(PaywallPalette pal, string text, bool isUsageLine)
	{
		FrameworkElement frameworkElement = FeatureTile(isUsageLine ? PaywallTileIcon.Gauge : PaywallTileIcons.ForFeature(text));
		frameworkElement.VerticalAlignment = VerticalAlignment.Top;
		frameworkElement.Margin = new Thickness(0.0, -2.0, 0.0, 0.0);
		TextBlock textBlock = Ui.Text(text, 12.5, isUsageLine ? FontWeights.Bold : FontWeights.Normal, isUsageLine ? pal.Accent : pal.Primary, TextAlignment.Left, 0, wrap: true).LineSpacing(1.5);
		textBlock.VerticalAlignment = VerticalAlignment.Top;
		Grid obj = new Grid
		{
			ColumnSpacing = 10.0,
			ColumnDefinitions = 
			{
				new ColumnDefinition
				{
					Width = GridLength.Auto
				},
				new ColumnDefinition
				{
					Width = new GridLength(1.0, GridUnitType.Star)
				}
			},
			Children = { (UIElement)frameworkElement }
		};
		Grid.SetColumn(textBlock, 1);
		obj.Children.Add(textBlock);
		return obj;
	}

	public static FrameworkElement IntervalSwitch(PaywallPalette pal, string selected, string? savingsLabel, Action<string> choose)
	{
		return new PaywallIntervalSwitch(pal, selected, savingsLabel, choose);
	}

	public static FrameworkElement CompareSection(PaywallPalette pal, bool isOpen, PaywallCompareTable rows, Action toggle, bool scrollsIntoViewOnLoad = false)
	{
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 6.0
		};
		Pressable pressable = new Pressable
		{
			Height = 44.0
		};
		Grid grid = new Grid();
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, GridUnitType.Star)
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		StackPanel stackPanel2 = Ui.H(6.0, Ui.Text(Strings.Billing.ComparePlans, 14.0, FontWeights.Bold, pal.Primary));
		if (!isOpen)
		{
			stackPanel2.Children.Add(Ui.Text(Strings.Billing.SeeEveryFeatureSide, 12.0, FontWeights.Medium, pal.Secondary));
		}
		stackPanel2.VerticalAlignment = VerticalAlignment.Center;
		TextBlock textBlock = Icons.Glyph("\ue70d", 11.0, pal.Secondary);
		textBlock.FontWeight = FontWeights.Bold;
		textBlock.VerticalAlignment = VerticalAlignment.Center;
		textBlock.RenderTransformOrigin = new Point(0.5, 0.5);
		textBlock.RenderTransform = new RotateTransform
		{
			Angle = (isOpen ? 180 : 0)
		};
		Grid.SetColumn(textBlock, 1);
		grid.Children.Add(stackPanel2);
		grid.Children.Add(textBlock);
		pressable.Children.Add(grid);
		pressable.Click += toggle;
		AutomationProperties.SetName(pressable, isOpen ? Strings.Billing.ComparePlansShown : Strings.Billing.ComparePlansHidden);
		stackPanel.Children.Add(pressable);
		if (isOpen)
		{
			FrameworkElement table = CompareTable(pal, rows);
			table.Margin = new Thickness(0.0, 0.0, 0.0, 12.0);
			if (!Anim.Instant)
			{
				table.Opacity = 0.0;
				table.Loaded += delegate
				{
					Anim.Opacity(table, 1f, Anim.ReduceMotion ? 0.12 : 0.28);
				};
			}
			stackPanel.Children.Add(table);
		}
		Border section = new Border
		{
			Child = stackPanel,
			Padding = new Thickness(18.0, 4.0, 18.0, 4.0),
			CornerRadius = new CornerRadius(16.0),
			Background = Ui.Brush(pal.Primary.WithAlpha(0.035)),
			BorderBrush = Ui.Brush(pal.Primary.WithAlpha(0.07)),
			BorderThickness = new Thickness(0.5)
		};
		if (isOpen && scrollsIntoViewOnLoad)
		{
			section.Loaded += delegate
			{
				DispatcherQueueTimer dispatcherQueueTimer = section.DispatcherQueue.CreateTimer();
				dispatcherQueueTimer.Interval = TimeSpan.FromMilliseconds(Anim.ReduceMotion ? 150 : 330, 0L);
				dispatcherQueueTimer.IsRepeating = false;
				dispatcherQueueTimer.Tick += delegate(DispatcherQueueTimer t, object obj)
				{
					t.Stop();
					if (section.IsLoaded)
					{
						section.StartBringIntoView(new BringIntoViewOptions
						{
							TargetRect = new Rect(0.0, 0.0, section.ActualWidth, 1.0),
							VerticalAlignmentRatio = 0.5,
							AnimationDesired = !Anim.ReduceMotion
						});
					}
				};
				dispatcherQueueTimer.Start();
			};
		}
		return section;
	}

	private static FrameworkElement PenUnderlinedTitle(string title, int seed, Color textColor)
	{
		TextBlock text = Ui.Text(title, 13.0, FontWeights.Bold, textColor);
		text.Margin = new Thickness(0.0, 0.0, 0.0, 4.0);
		Color c = DS.CursorColor(PenColorHex());
		Microsoft.UI.Xaml.Shapes.Path underline = new Microsoft.UI.Xaml.Shapes.Path
		{
			Stroke = Ui.Brush(c),
			StrokeThickness = 2.2,
			StrokeStartLineCap = PenLineCap.Round,
			StrokeEndLineCap = PenLineCap.Round,
			StrokeLineJoin = PenLineJoin.Round,
			IsHitTestVisible = false
		};
		Canvas canvas = new Canvas
		{
			IsHitTestVisible = false
		}.StaysLeftToRight();
		Grid box = new Grid
		{
			Height = 8.0,
			HorizontalAlignment = HorizontalAlignment.Left,
			VerticalAlignment = VerticalAlignment.Bottom,
			Margin = new Thickness(0.0, 0.0, 0.0, -5.0),
			IsHitTestVisible = false,
			Children = 
			{
				(UIElement)canvas,
				(UIElement)underline
			}
		};
		box.StaysLeftToRight();
		DropShadow glow = Ui.Compositor.CreateDropShadow();
		glow.Color = c.WithAlpha(0.55);
		glow.BlurRadius = 6f;
		glow.Offset = Vector3.Zero;
		SpriteVisual glowSprite = Ui.Compositor.CreateSpriteVisual();
		glowSprite.Shadow = glow;
		ElementCompositionPreview.SetElementChildVisual(canvas, glowSprite);
		double drawnWidth = -1.0;
		text.SizeChanged += delegate
		{
			Draw();
		};
		underline.Loaded += delegate
		{
			Draw();
		};
		return new Grid
		{
			HorizontalAlignment = HorizontalAlignment.Left,
			Margin = new Thickness(0.0, 16.0, 0.0, 10.0),
			Children = 
			{
				(UIElement)text,
				(UIElement)box
			}
		};
		void Draw()
		{
			double actualWidth = text.ActualWidth;
			if (!(actualWidth <= 0.0) && !(Math.Abs(actualWidth - drawnWidth) < 0.25))
			{
				drawnWidth = actualWidth;
				box.Width = actualWidth;
				IReadOnlyList<(double, double)> readOnlyList = PaywallDesign.PenUnderlinePoints(seed, actualWidth, 8.0);
				PathFigure pathFigure = new PathFigure
				{
					StartPoint = new Point(readOnlyList[0].Item1, readOnlyList[0].Item2),
					IsClosed = false,
					IsFilled = false
				};
				foreach (var (tuple2, tuple3) in PaywallDesign.PenUnderlineSegments(readOnlyList))
				{
					pathFigure.Segments.Add(new QuadraticBezierSegment
					{
						Point1 = new Point(tuple2.Item1, tuple2.Item2),
						Point2 = new Point(tuple3.Item1, tuple3.Item2)
					});
				}
				PathGeometry data = new PathGeometry
				{
					Figures = { pathFigure }
				};
				underline.Data = data;
				glow.Mask = underline.GetAlphaMask();
				glowSprite.Size = new Vector2((float)actualWidth, 8f);
			}
		}
	}

	internal static FrameworkElement CompareTable(PaywallPalette pal, PaywallCompareTable table, bool paperLook = false)
	{
		Grid grid = new Grid
		{
			ColumnSpacing = 12.0
		};
		int columnCount = table.Columns.Count + 1;
		for (int i = 0; i < columnCount; i++)
		{
			grid.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = new GridLength(1.0, GridUnitType.Star)
			});
		}
		int r = 0;
		AddRow();
		TextBlock textBlock = Ui.Text("FEATURES", 11.0, FontWeights.Bold, pal.Secondary);
		textBlock.CharacterSpacing = Kerning(0.4, 11.0);
		textBlock.VerticalAlignment = VerticalAlignment.Center;
		textBlock.Margin = new Thickness(0.0, 8.0, 0.0, 8.0);
		grid.Children.Add(textBlock);
		for (int j = 0; j < table.Columns.Count; j++)
		{
			(string Name, string Price) tuple = table.Columns[j];
			string item = tuple.Name;
			string item2 = tuple.Price;
			StackPanel stackPanel = new StackPanel
			{
				Spacing = 2.0,
				HorizontalAlignment = HorizontalAlignment.Center,
				VerticalAlignment = VerticalAlignment.Center,
				Margin = new Thickness(0.0, 8.0, 0.0, 8.0)
			};
			stackPanel.Children.Add(Ui.Text(item, 13.0, FontWeights.Bold, (item == "Pro") ? pal.Accent : pal.Primary, TextAlignment.Center));
			stackPanel.Children.Add(Ui.Text(item2, 10.5, FontWeights.Medium, pal.Secondary, TextAlignment.Center));
			Grid.SetColumn(stackPanel, j + 1);
			grid.Children.Add(stackPanel);
		}
		int num = 0;
		foreach (var (text, readOnlyList) in table.Sections)
		{
			Divider();
			r++;
			AddRow();
			FrameworkElement frameworkElement;
			if (paperLook)
			{
				frameworkElement = PenUnderlinedTitle(text, num, pal.Primary);
			}
			else
			{
				TextBlock textBlock2 = Ui.Text(text.ToUpperInvariant(), 10.5, FontWeights.Bold, pal.Accent);
				textBlock2.CharacterSpacing = Kerning(0.5, 10.5);
				textBlock2.Margin = new Thickness(0.0, 12.0, 0.0, 6.0);
				frameworkElement = textBlock2;
			}
			num++;
			Grid.SetRow(frameworkElement, r);
			Grid.SetColumnSpan(frameworkElement, columnCount);
			grid.Children.Add(frameworkElement);
			foreach (var (text2, array) in readOnlyList)
			{
				Divider();
				r++;
				AddRow();
				TextBlock textBlock3 = Ui.Text(text2, 12.5, FontWeights.Medium, pal.Primary, TextAlignment.Left, 0, wrap: true);
				textBlock3.Margin = new Thickness(0.0, 9.0, 0.0, 9.0);
				textBlock3.VerticalAlignment = VerticalAlignment.Center;
				Grid.SetRow(textBlock3, r);
				grid.Children.Add(textBlock3);
				for (int k = 0; k < array.Length && k < table.Columns.Count; k++)
				{
					string text3 = (paperLook ? PaywallDesign.CompareCell(array[k]) : array[k]);
					bool flag = paperLook && text3 == "✓";
					TextBlock textBlock4 = Ui.Text(text3, flag ? 13.5 : 12.5, table.IsFreeEmphasis(k, array[k]) ? FontWeights.Bold : FontWeights.Medium, flag ? pal.Accent : (PaywallCompareTable.IsQuiet(array[k]) ? pal.Primary.WithAlpha(0.35) : pal.Primary.WithAlpha(0.85)), TextAlignment.Center, 0, wrap: true);
					textBlock4.Margin = new Thickness(0.0, 9.0, 0.0, 9.0);
					textBlock4.VerticalAlignment = VerticalAlignment.Center;
					Grid.SetRow(textBlock4, r);
					Grid.SetColumn(textBlock4, k + 1);
					grid.Children.Add(textBlock4);
				}
			}
		}
		return grid;
		void AddRow()
		{
			grid.RowDefinitions.Add(new RowDefinition
			{
				Height = GridLength.Auto
			});
		}
		void Divider()
		{
			r++;
			AddRow();
			Border border = new Border
			{
				Height = 1.0,
				Background = Ui.Brush(pal.Separator)
			};
			Grid.SetRow(border, r);
			Grid.SetColumnSpan(border, columnCount);
			grid.Children.Add(border);
		}
	}

	internal static BitmapImage? FacePhoto(string name)
	{
		if (facePhotos.TryGetValue(name, out BitmapImage value))
		{
			return value;
		}
		string text = System.IO.Path.Combine(AppContext.BaseDirectory, "Assets", "Testimonials", "paywall-testimonial-" + name + ".png");
		try
		{
			if (!File.Exists(text))
			{
				Log.Warn("Billing", "testimonial photo missing: " + text);
				return null;
			}
			BitmapImage bitmapImage = new BitmapImage
			{
				DecodePixelWidth = 64,
				DecodePixelType = DecodePixelType.Logical
			};
			bitmapImage.ImageFailed += delegate(object _, ExceptionRoutedEventArgs e)
			{
				Log.Warn("Billing", "testimonial photo " + name + " failed to decode: " + e.ErrorMessage);
			};
			InMemoryRandomAccessStream inMemoryRandomAccessStream = new InMemoryRandomAccessStream();
			using (DataWriter dataWriter = new DataWriter(inMemoryRandomAccessStream))
			{
				dataWriter.WriteBytes(File.ReadAllBytes(text));
				dataWriter.StoreAsync().AsTask().GetAwaiter()
					.GetResult();
				dataWriter.DetachStream();
			}
			inMemoryRandomAccessStream.Seek(0uL);
			bitmapImage.SetSource(inMemoryRandomAccessStream);
			facePhotos[name] = bitmapImage;
			return bitmapImage;
		}
		catch (Exception ex) when (!(ex is OutOfMemoryException))
		{
			Log.Warn("Billing", "testimonial photo " + name + ": " + ex.Message);
			return null;
		}
	}

	internal static BitmapImage? QuotePhoto(PaywallQuote quote)
	{
		string text = PaywallDesign.QuotePhotoUrl(quote);
		if (text != null)
		{
			if (remoteFacePhotos.TryGetValue(text, out BitmapImage value))
			{
				return value;
			}
			try
			{
				BitmapImage bitmapImage = new BitmapImage
				{
					DecodePixelWidth = 72,
					DecodePixelType = DecodePixelType.Logical
				};
				bitmapImage.ImageFailed += delegate(object _, ExceptionRoutedEventArgs e)
				{
					Log.Warn("Billing", "quote photo for " + quote.Name + " failed to load: " + e.ErrorMessage);
				};
				bitmapImage.UriSource = new Uri(text);
				remoteFacePhotos[text] = bitmapImage;
				return bitmapImage;
			}
			catch (Exception ex) when (((ex is UriFormatException || ex is ArgumentException) ? 1 : 0) != 0)
			{
				Log.Warn("Billing", "quote photo for " + quote.Name + ": " + ex.Message);
			}
		}
		string text2 = PaywallDesign.FaceFor(quote.Name);
		if (text2 == null)
		{
			return null;
		}
		return FacePhoto(text2);
	}

	public static FrameworkElement TestimonialRow(PaywallPalette pal, string? userCountDisplay, IReadOnlyList<PaywallQuote> quotes)
	{
		Grid grid = new Grid
		{
			ColumnSpacing = 12.0
		};
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, GridUnitType.Star)
		});
		StackPanel stackPanel = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			VerticalAlignment = VerticalAlignment.Center
		};
		IReadOnlyList<PaywallQuote> readOnlyList = PaywallDesign.FacesIn((quotes.Count > 0) ? quotes : PaywallQuote.Fallback);
		for (int i = 0; i < readOnlyList.Count; i++)
		{
			Grid grid2 = new Grid
			{
				Width = 26.0,
				Height = 26.0,
				Margin = new Thickness((i != 0) ? (-8) : 0, 0.0, 0.0, 0.0)
			};
			Canvas.SetZIndex(grid2, readOnlyList.Count - i);
			grid2.Children.Add(new Ellipse
			{
				Fill = Ui.Brush(pal.Accent.WithAlpha(0.35))
			});
			BitmapImage bitmapImage = QuotePhoto(readOnlyList[i]);
			if ((object)bitmapImage != null)
			{
				grid2.Children.Add(new Ellipse
				{
					Fill = new ImageBrush
					{
						ImageSource = bitmapImage,
						Stretch = Stretch.UniformToFill
					}
				});
			}
			grid2.Children.Add(new Ellipse
			{
				Stroke = Ui.Brush(pal.CardSurface),
				StrokeThickness = 2.0
			});
			stackPanel.Children.Add(grid2);
		}
		grid.Children.Add(stackPanel);
		if (userCountDisplay != null && userCountDisplay.Length > 0)
		{
			StackPanel stackPanel2 = Ui.H(12.0, Ui.Text(Strings.Billing.UsedByPeople(userCountDisplay), 12.0, FontWeights.SemiBold, pal.Primary, TextAlignment.Left, 1), new Border
			{
				Width = 1.0,
				Height = 16.0,
				Background = Ui.Brush(pal.Primary.WithAlpha(0.14))
			});
			stackPanel2.VerticalAlignment = VerticalAlignment.Center;
			Grid.SetColumn(stackPanel2, 1);
			grid.Children.Add(stackPanel2);
		}
		PaywallRotatingQuote paywallRotatingQuote = new PaywallRotatingQuote(pal, quotes)
		{
			VerticalAlignment = VerticalAlignment.Center
		};
		Grid.SetColumn(paywallRotatingQuote, 2);
		grid.Children.Add(paywallRotatingQuote);
		return new Border
		{
			Child = grid,
			Padding = new Thickness(18.0, 10.0, 14.0, 10.0),
			CornerRadius = new CornerRadius(22.0),
			Background = Ui.Brush(pal.Primary.WithAlpha(0.045)),
			BorderBrush = Ui.Brush(pal.Primary.WithAlpha(0.08)),
			BorderThickness = new Thickness(0.5)
		};
	}

	public static FrameworkElement PaperOfferNote(ClickyPaperStock stock, int seed, double tilt, string iconPath, string label, string figure, string detail, double figureSize = 20.0, double? minHeight = null, double verticalPadding = 13.0)
	{
		StackPanel stackPanel = new StackPanel
		{
			Spacing = ((!minHeight.HasValue) ? 3 : 6)
		};
		StackPanel item = Ui.H(5.0, Icons.PathIcon(iconPath, 10.0, stock.Deep()), Ui.Text(label, 11.5, FontWeights.Bold, stock.Deep()));
		stackPanel.Children.Add(item);
		stackPanel.Children.Add(Ui.Shrink(Ui.Text(figure, figureSize, FontWeights.ExtraBold, stock.Ink(), TextAlignment.Left, 1), HorizontalAlignment.Left, 0.6));
		TextBlock textBlock = Ui.Text(detail, 11.0, FontWeights.Medium, stock.Ink().WithAlpha(0.72), TextAlignment.Left, 0, wrap: true).LineSpacing(1.5);
		textBlock.Margin = new Thickness(0.0, 2.0, 0.0, 0.0);
		stackPanel.Children.Add(textBlock);
		stackPanel.Padding = new Thickness(13.0, verticalPadding + 3.0, 13.0, verticalPadding);
		Grid grid = new Grid
		{
			RenderTransformOrigin = new Point(0.5, 0.5),
			RenderTransform = new RotateTransform
			{
				Angle = tilt
			}
		};
		if (minHeight.HasValue)
		{
			double valueOrDefault = minHeight.GetValueOrDefault();
			grid.MinHeight = valueOrDefault;
		}
		grid.Children.Add(new PaperSurface(new ClickySketchRect(10.0, seed), PaperFill.Of(stock.Wash())));
		grid.Children.Add(new PaperSurface(new ClickySketchRect(10.0, seed + 9, 0.6), PaperFill.Of(Colors.Transparent)).WithOutline(new PaperStroke(stock.Deep().WithAlpha(0.45), 1.1)));
		grid.Children.Add(stackPanel);
		Grid grid2 = new Grid
		{
			Width = 38.0,
			Height = 11.0,
			VerticalAlignment = VerticalAlignment.Top,
			HorizontalAlignment = HorizontalAlignment.Center,
			Margin = new Thickness(0.0, -5.0, 0.0, 0.0),
			IsHitTestVisible = false,
			RenderTransformOrigin = new Point(0.5, 0.5),
			RenderTransform = new RotateTransform
			{
				Angle = (0.0 - tilt) * 2.0
			}
		};
		grid2.Children.Add(new ShadowLayer(0.0, DS.Black(0.18), 0.6, 0.4));
		grid2.Children.Add(new Border
		{
			Background = Ui.Brush(Colors.White.WithAlpha(0.55))
		});
		grid.Children.Add(grid2);
		AutomationProperties.SetName(grid, $"{label}: {figure}. {detail}");
		return grid;
	}

	public static FrameworkElement GiftChip(double size)
	{
		ClickyPaperStock stock = ClickyPaperStock.Blush;
		Grid obj = new Grid
		{
			Width = size + 8.0,
			Height = size + 8.0,
			IsHitTestVisible = false
		};
		Grid grid = new Grid
		{
			Width = size,
			Height = size,
			HorizontalAlignment = HorizontalAlignment.Center,
			VerticalAlignment = VerticalAlignment.Center
		};
		Grid grid2 = new Grid
		{
			Width = size,
			Height = size,
			RenderTransformOrigin = new Point(0.5, 0.5),
			RenderTransform = new RotateTransform
			{
				Angle = 2.0
			}
		};
		double radius = 5.0 * size / 24.0;
		grid2.Children.Add(new PaperSurface(new ClickySketchRect(radius, 5L), PaperFill.Of(stock.Wash())));
		grid2.Children.Add(new PaperSurface(new ClickySketchRect(radius, 14L, 0.6), PaperFill.Of(Colors.Transparent)).WithOutline(new PaperStroke(stock.Deep().WithAlpha(0.55), 1.1)));
		Microsoft.UI.Xaml.Shapes.Path path = Icons.PathIcon("M3,8 h18 v4 h-18 z M4,13 h7 v8 h-7 z M13,13 h7 v8 h-7 z M11,8 h2 v13 h-2 z M12,7.5 C10.5,4 7.5,3 6.6,4.6 C5.7,6.2 8,7.6 12,7.5 Z M12,7.5 C13.5,4 16.5,3 17.4,4.6 C18.3,6.2 16,7.6 12,7.5 Z", size * 11.0 / 24.0, stock.Deep());
		path.HorizontalAlignment = HorizontalAlignment.Center;
		path.VerticalAlignment = VerticalAlignment.Center;
		grid2.Children.Add(path);
		grid.Children.Add(grid2);
		Grid grid3 = new Grid
		{
			Width = size * 0.62,
			Height = size * 0.24,
			HorizontalAlignment = HorizontalAlignment.Left,
			VerticalAlignment = VerticalAlignment.Top,
			RenderTransformOrigin = new Point(0.5, 0.5),
			RenderTransform = new TransformGroup
			{
				Children = 
				{
					(Transform)new RotateTransform
					{
						Angle = -32.0
					},
					(Transform)new TranslateTransform
					{
						X = (0.0 - size) * 0.16,
						Y = (0.0 - size) * 0.02
					}
				}
			}
		};
		grid3.Children.Add(new ShadowLayer(0.0, DS.Black(0.25), 0.6, 0.4));
		grid3.Children.Add(new Border
		{
			Background = Ui.Brush(stock.Wash().WithAlpha(0.9))
		});
		grid.Children.Add(grid3);
		obj.Children.Add(grid);
		return obj;
	}
}
