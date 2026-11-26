using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using HeyClicky.App.Design;
using HeyClicky.App.Home;
using HeyClicky.App.Onboarding;
using HeyClicky.App.UI;
using HeyClicky.Contracts;
using HeyClicky.Core.Billing;
using HeyClicky.Core.Notch;
using HeyClicky.Core.Settings;
using Microsoft.UI;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Automation.Peers;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using Windows.Foundation;
using Windows.UI;
using Windows.UI.Text;

namespace HeyClicky.App.Settings;

public static class SK
{
	public readonly struct PageScope : IDisposable
	{
		public PageScope(SettingsWindow.Page? before)
		{
			_003Cbefore_003EP = before;
		}

		public void Dispose()
		{
			currentPage = _003Cbefore_003EP;
		}
	}

	[ThreadStatic]
	private static SettingsWindow.Page? currentPage;

	public const double HeaderTitleFontSize = 23.0;

	public static readonly Color Destructive = DS.Rgb(1.0, 0.47, 0.44);

	public static readonly Color Positive = DS.Rgb(0.3, 0.83, 0.55);

	public static readonly Color Warning = DS.Rgb(1.0, 0.75, 0.35);

	public const string Chevron = "chevron";

	public const string NoGlyph = "";

	public const string ArrowUpRight = "arrow.up.right";

	public const string PlayFill = "play.fill";

	public static SettingsWindow.Page? CurrentPage => currentPage;

	public static Thickness RowPadding => new Thickness(14.0, 13.0, 14.0, 13.0);

	public static Color Ink => MessagesPalette.Current.Ink;

	public static Color TextPrimary => MessagesPalette.Current.ThemeTextPrimary;

	public static Color TextSecondary => MessagesPalette.Current.ThemeTextSecondary;

	public static Color TextTertiary => MessagesPalette.Current.ThemeTextTertiary;

	public static Color WindowBackground => MessagesPalette.Current.WindowBackground;

	public static PageScope UsePage(SettingsWindow.Page page)
	{
		SettingsWindow.Page? before = currentPage;
		currentPage = page;
		return new PageScope(before);
	}

	public static NotchSettingsSection Section(SettingsWindow.Page page)
	{
		return Enum.Parse<NotchSettingsSection>(page.ToString());
	}

	public static T AsSettingsRow<T>(this T row) where T : FrameworkElement
	{
		row.MinHeight = 56.0;
		if (!(row is Grid grid))
		{
			if (!(row is StackPanel stackPanel))
			{
				if (row is Border border)
				{
					border.Padding = RowPadding;
				}
				else
				{
					row.Margin = RowPadding;
				}
			}
			else
			{
				stackPanel.Padding = RowPadding;
			}
		}
		else
		{
			grid.Padding = RowPadding;
		}
		return row;
	}

	private static FrameworkElement PageHeader(string title, string description, SettingsWindow.Page? page)
	{
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 3.0,
			VerticalAlignment = VerticalAlignment.Center,
			Children = 
			{
				(UIElement)Ui.Text(title, 23.0, FontWeights.Bold, TextPrimary, TextAlignment.Left, 0, wrap: true),
				(UIElement)Ui.Text(description, 12.0, FontWeights.Medium, TextSecondary, TextAlignment.Left, 0, wrap: true)
			}
		};
		if (page.HasValue)
		{
			SettingsWindow.Page valueOrDefault = page.GetValueOrDefault();
			Grid obj = new Grid
			{
				ColumnSpacing = 12.0,
				ColumnDefinitions = 
				{
					new ColumnDefinition
					{
						Width = GridLength.Auto
					},
					new ColumnDefinition()
				}
			};
			FrameworkElement frameworkElement = PageChip(valueOrDefault, 40.0);
			frameworkElement.VerticalAlignment = VerticalAlignment.Center;
			obj.Children.Add(frameworkElement);
			Grid.SetColumn(stackPanel, 1);
			obj.Children.Add(stackPanel);
			return obj;
		}
		return stackPanel;
	}

	private static Geometry ParseGeometry(string data)
	{
		return (Geometry)XamlBindingHelper.ConvertValue(typeof(Geometry), data);
	}

	public static FrameworkElement PageChip(SettingsWindow.Page page, double size)
	{
		NotchSettingsSection page2 = Section(page);
		(string Path, PaywallPaperStock Stock) tuple = SettingsPageLook.Chip(page2);
		string item = tuple.Path;
		(uint Wash, uint Deep) tuple2 = PaywallDesign.StockColors(tuple.Stock);
		uint item2 = tuple2.Wash;
		uint item3 = tuple2.Deep;
		Grid grid = new Grid
		{
			Width = 24.0,
			Height = 24.0,
			RenderTransformOrigin = new Point(0.5, 0.5),
			RenderTransform = new RotateTransform
			{
				Angle = SettingsPageLook.ChipTilt(page2)
			}
		};
		grid.Children.Add(new Path
		{
			Data = ParseGeometry(PaywallDesign.ChipOutlinePath),
			Fill = Ui.Brush(DS.Hex(item2)),
			Stroke = Ui.Brush(DS.Hex(item3, 0.55)),
			StrokeThickness = 1.1,
			StrokeLineJoin = PenLineJoin.Round
		});
		grid.Children.Add(new Path
		{
			Data = ParseGeometry(item),
			Stroke = Ui.Brush(DS.Hex(item3)),
			StrokeThickness = SettingsPageLook.GlyphLineWidth(size),
			StrokeStartLineCap = PenLineCap.Round,
			StrokeEndLineCap = PenLineCap.Round,
			StrokeLineJoin = PenLineJoin.Round,
			RenderTransform = new CompositeTransform
			{
				ScaleX = 0.475,
				ScaleY = 0.475,
				TranslateX = 6.3,
				TranslateY = 6.3
			}
		});
		Viewbox obj = new Viewbox
		{
			Width = size,
			Height = size,
			Child = grid,
			Stretch = Stretch.Uniform,
			IsHitTestVisible = false,
			FlowDirection = FlowDirection.LeftToRight
		};
		AutomationProperties.SetAccessibilityView(obj, AccessibilityView.Raw);
		return obj;
	}

	public static FrameworkElement PageChipPhoto(SettingsWindow.Page page, ImageSource photo)
	{
		NotchSettingsSection page2 = Section(page);
		(uint Wash, uint Deep) tuple = PaywallDesign.StockColors(SettingsPageLook.Chip(page2).Stock);
		uint item = tuple.Wash;
		uint item2 = tuple.Deep;
		double num = 21.0;
		double uniformRadius = 3.5;
		return new Grid
		{
			Width = num,
			Height = num,
			IsHitTestVisible = false,
			FlowDirection = FlowDirection.LeftToRight,
			RenderTransformOrigin = new Point(0.5, 0.5),
			RenderTransform = new RotateTransform
			{
				Angle = SettingsPageLook.ChipTilt(page2)
			},
			Children = 
			{
				(UIElement)new Border
				{
					CornerRadius = new CornerRadius(uniformRadius),
					Background = Ui.Brush(DS.Hex(item))
				},
				(UIElement)new Border
				{
					CornerRadius = new CornerRadius(uniformRadius),
					Background = new ImageBrush
					{
						ImageSource = photo,
						Stretch = Stretch.UniformToFill
					}
				},
				(UIElement)new Border
				{
					CornerRadius = new CornerRadius(uniformRadius),
					BorderBrush = Ui.Brush(DS.Hex(item2, 0.55)),
					BorderThickness = new Thickness(1.2)
				}
			}
		};
	}

	public static Border DottedCardBorder(double cornerRadius = 16.0)
	{
		return MarkDottedCard(new Border
		{
			CornerRadius = new CornerRadius(cornerRadius),
			Background = Ui.Brush(Ink.WithAlpha(0.045)),
			BorderBrush = Ui.Brush(Ink.WithAlpha(0.08)),
			BorderThickness = new Thickness(1.0)
		});
	}

	public static T MarkDottedCard<T>(T element) where T : FrameworkElement
	{
		SettingsDotGround.SetIsCard(element, value: true);
		return element;
	}

	public static StackPanel SkeletonGroup(double? headingWidth, params FrameworkElement[] content)
	{
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 8.0,
			IsHitTestVisible = false
		};
		if (headingWidth.HasValue)
		{
			double valueOrDefault = headingWidth.GetValueOrDefault();
			Border border = SkeletonBar(valueOrDefault);
			border.VerticalAlignment = VerticalAlignment.Center;
			stackPanel.Children.Add(new Grid
			{
				Height = 15.0,
				Padding = new Thickness(4.0, 0.0, 4.0, 0.0),
				Children = { (UIElement)border }
			});
		}
		StackPanel stackPanel2 = new StackPanel();
		foreach (FrameworkElement item in content)
		{
			stackPanel2.Children.Add(item);
		}
		Grid grid = new Grid
		{
			CornerRadius = new CornerRadius(16.0)
		};
		grid.Children.Add(DottedCardBorder());
		grid.Children.Add(stackPanel2);
		AddShimmerSweep(grid, 16.0, Ink.WithAlpha(0.05));
		stackPanel.Children.Add(MarkDottedCard(grid));
		AutomationProperties.SetAccessibilityView(stackPanel, AccessibilityView.Raw);
		return stackPanel;
	}

	public static Border SkeletonBar(double? width, double height = 9.0)
	{
		Border border = new Border
		{
			Height = height,
			CornerRadius = new CornerRadius(height / 2.0),
			Background = Ui.Brush(Ink.WithAlpha(0.09)),
			HorizontalAlignment = ((!width.HasValue) ? HorizontalAlignment.Stretch : HorizontalAlignment.Left)
		};
		if (width.HasValue)
		{
			double valueOrDefault = width.GetValueOrDefault();
			border.Width = valueOrDefault;
		}
		return border;
	}

	public static Grid SkeletonRow(bool showsAvatar = false, double titleWidth = 120.0, double? subtitleWidth = 80.0, double? trailingWidth = null)
	{
		Grid grid = new Grid
		{
			ColumnSpacing = 12.0
		}.AsSettingsRow();
		int num = 0;
		if (showsAvatar)
		{
			grid.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = GridLength.Auto
			});
			grid.Children.Add(new Ellipse
			{
				Width = 30.0,
				Height = 30.0,
				Fill = Ui.Brush(Ink.WithAlpha(0.09)),
				VerticalAlignment = VerticalAlignment.Center
			});
			num++;
		}
		grid.ColumnDefinitions.Add(new ColumnDefinition());
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 7.0,
			VerticalAlignment = VerticalAlignment.Center,
			Children = { (UIElement)SkeletonBar(titleWidth, 10.0) }
		};
		if (subtitleWidth.HasValue)
		{
			double valueOrDefault = subtitleWidth.GetValueOrDefault();
			stackPanel.Children.Add(SkeletonBar(valueOrDefault, 7.0));
		}
		Grid.SetColumn(stackPanel, num++);
		grid.Children.Add(stackPanel);
		if (trailingWidth.HasValue)
		{
			double valueOrDefault2 = trailingWidth.GetValueOrDefault();
			grid.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = GridLength.Auto
			});
			Border border = new Border
			{
				Width = valueOrDefault2,
				Height = 24.0,
				CornerRadius = new CornerRadius(12.0),
				Background = Ui.Brush(Ink.WithAlpha(0.08)),
				VerticalAlignment = VerticalAlignment.Center
			};
			Grid.SetColumn(border, num);
			grid.Children.Add(border);
		}
		return grid;
	}

	public static void AddShimmerSweep(Grid block, double cornerRadius, Color color)
	{
		Border band = new Border
		{
			HorizontalAlignment = HorizontalAlignment.Left,
			IsHitTestVisible = false,
			Background = Ui.Horizontal((0.0, color.WithAlpha(0.0)), (0.5, color), (1.0, color.WithAlpha(0.0)))
		};
		block.Children.Add(band);
		double loopedWidth = -1.0;
		block.SizeChanged += delegate(object _, SizeChangedEventArgs e)
		{
			double width = e.NewSize.Width;
			if (!(width <= 0.0))
			{
				band.Width = width * 0.7;
				band.Height = e.NewSize.Height;
				band.Translation = new Vector3((float)(0.0 - width), 0f, 0f);
				if (!Anim.Instant && !Anim.ReduceMotion && !(Math.Abs(width - loopedWidth) < 0.5))
				{
					loopedWidth = width;
					Anim.LoopVector3(band, "Translation", 1.4, (double t) => new Vector3((float)(width * (-1.0 + 2.3 * (t / 1.4))), 0f, 0f));
				}
			}
		};
		Ui.ClipRounded(block, cornerRadius);
	}

	public static Grid Scaffold(string title, string description, IEnumerable<FrameworkElement?> sections, double sectionSpacing = 24.0, SettingsWindow.Page? page = null)
	{
		StackPanel stackPanel = new StackPanel
		{
			Spacing = sectionSpacing
		};
		foreach (FrameworkElement section in sections)
		{
			if ((object)section != null)
			{
				stackPanel.Children.Add(section);
			}
		}
		StackPanel stackPanel2 = new StackPanel
		{
			Spacing = 26.0,
			Margin = new Thickness(32.0, 10.0, 32.0, 32.0),
			Children = 
			{
				(UIElement)PageHeader(title, description, page ?? CurrentPage),
				(UIElement)stackPanel
			}
		};
		Grid grid = new Grid
		{
			HorizontalAlignment = HorizontalAlignment.Stretch
		};
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, GridUnitType.Star),
			MaxWidth = 684.0
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(0.0, GridUnitType.Pixel)
		});
		grid.Children.Add(stackPanel2);
		return new Grid
		{
			HorizontalAlignment = HorizontalAlignment.Stretch,
			VerticalAlignment = VerticalAlignment.Stretch,
			Children = 
			{
				(UIElement)new SettingsDotGround(stackPanel2),
				(UIElement)grid
			}
		};
	}

	public static StackPanel Group(string? label, string? footnote, IEnumerable<FrameworkElement?> rows, double dividerInset = 14.0, string? caption = null)
	{
		StackPanel stackPanel = new StackPanel();
		bool flag = true;
		foreach (FrameworkElement row in rows)
		{
			if ((object)row != null)
			{
				if (!flag)
				{
					stackPanel.Children.Add(Divider(dividerInset));
				}
				stackPanel.Children.Add(row);
				flag = false;
			}
		}
		Border border = DottedCardBorder();
		border.Child = stackPanel;
		border.HorizontalAlignment = HorizontalAlignment.Stretch;
		StackPanel stackPanel2 = new StackPanel
		{
			Spacing = 8.0
		};
		if (label != null)
		{
			stackPanel2.Children.Add(GroupHeading(label, caption));
		}
		stackPanel2.Children.Add(border);
		if (footnote != null)
		{
			TextBlock textBlock = Ui.Text(footnote, 11.0, FontWeights.Normal, TextTertiary, TextAlignment.Left, 0, wrap: true);
			textBlock.LineHeight = 16.130000000000003;
			textBlock.LineStackingStrategy = LineStackingStrategy.BlockLineHeight;
			textBlock.Margin = new Thickness(4.0, 2.0, 4.0, 0.0);
			stackPanel2.Children.Add(textBlock);
		}
		return stackPanel2;
	}

	public static FrameworkElement GroupHeading(string label, string? caption = null)
	{
		TextBlock textBlock = Ui.Text(label, 12.5, FontWeights.SemiBold, TextSecondary);
		if (caption == null)
		{
			textBlock.Margin = new Thickness(4.0, 0.0, 4.0, 0.0);
			return textBlock;
		}
		TextBlock textBlock2 = Ui.Text(caption, 11.0, FontWeights.Normal, TextSecondary);
		textBlock2.VerticalAlignment = VerticalAlignment.Bottom;
		textBlock2.Margin = new Thickness(0.0, 0.0, 0.0, 1.0);
		StackPanel stackPanel = Ui.H(8.0, textBlock, textBlock2);
		stackPanel.Margin = new Thickness(4.0, 0.0, 4.0, 0.0);
		return stackPanel;
	}

	public static StackPanel Group(string? label, params FrameworkElement?[] rows)
	{
		return Group(label, null, rows);
	}

	public static TextBlock MicroLabel(string text, double size, FontWeight weight, int spacing)
	{
		TextBlock textBlock = Ui.Text(text.ToUpperInvariant(), size, weight, TextTertiary);
		textBlock.CharacterSpacing = spacing;
		textBlock.Margin = new Thickness(4.0, 0.0, 4.0, 0.0);
		return textBlock;
	}

	public static Border Divider(double leadingInset = 14.0)
	{
		return new Border
		{
			Height = 1.0,
			Background = Ui.Brush(Ink.WithAlpha(0.06)),
			Margin = new Thickness(leadingInset, 0.0, 14.0, 0.0)
		};
	}

	public static Grid Row(string title, string? subtitle, FrameworkElement? trailing, Color? titleColor = null)
	{
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 2.5,
			VerticalAlignment = VerticalAlignment.Center,
			Children = { (UIElement)Ui.Text(title, 13.0, FontWeights.Medium, titleColor ?? TextPrimary, TextAlignment.Left, 0, wrap: true) }
		};
		if (!string.IsNullOrEmpty(subtitle))
		{
			stackPanel.Children.Add(Ui.Text(subtitle, 11.5, FontWeights.Normal, TextSecondary, TextAlignment.Left, 0, wrap: true));
		}
		Grid grid = new Grid
		{
			Padding = RowPadding,
			MinHeight = 56.0,
			ColumnSpacing = 12.0
		};
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, GridUnitType.Star)
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		grid.Children.Add(stackPanel);
		if ((object)trailing != null)
		{
			Grid.SetColumn(trailing, 1);
			trailing.VerticalAlignment = VerticalAlignment.Center;
			grid.Children.Add(trailing);
		}
		if (trailing is Pressable && string.IsNullOrEmpty(AutomationProperties.GetName(trailing)))
		{
			AutomationProperties.SetName(trailing, title);
		}
		return grid;
	}

	public static Grid ToggleRow(string title, string? subtitle, bool isOn, Action<bool> changed)
	{
		return Row(title, subtitle, Switch(isOn, changed));
	}

	public static FrameworkElement TrailingSymbol(string glyph)
	{
		string glyph2;
		switch (glyph)
		{
		case "arrow.up.right":
			return Icons.Vector(8.5, TextTertiary, null, "M3.5,20.5 L20,4 M7,4 L20,4 L20,17", 3.6);
		case "play.fill":
			return Icons.Vector(9.0, TextTertiary, "M5,3.5 C5,2.4 6.2,1.7 7.2,2.3 L20.6,10.7 C21.5,11.3 21.5,12.7 20.6,13.3 L7.2,21.7 C6.2,22.3 5,21.6 5,20.5 Z");
		default:
			glyph2 = glyph;
			break;
		case "chevron":
			glyph2 = Icons.ChevronForward;
			break;
		}
		TextBlock textBlock = Icons.Glyph(glyph2, 10.0, TextTertiary);
		textBlock.FontWeight = FontWeights.SemiBold;
		return textBlock;
	}

	public static Pressable ActionRow(string title, string? subtitle, Action onClick, string? trailingText = null, string? trailingGlyph = "chevron", bool destructive = false)
	{
		Pressable p = new Pressable();
		StackPanel stackPanel = Ui.H(7.0);
		if (trailingText != null)
		{
			TextBlock textBlock = Ui.Text(trailingText, 11.5, FontWeights.Medium, TextTertiary, TextAlignment.Left, 1);
			textBlock.MaxWidth = 220.0;
			textBlock.TextAlignment = TextAlignment.Right;
			stackPanel.Children.Add(textBlock);
		}
		if (trailingGlyph != null && trailingGlyph.Length > 0)
		{
			stackPanel.Children.Add(TrailingSymbol(trailingGlyph));
		}
		p.Children.Add(Row(title, subtitle, (stackPanel.Children.Count > 0) ? stackPanel : null, destructive ? new Color?(Destructive) : ((Color?)null)));
		Color ink = Ink;
		p.HoverChanged += delegate(bool h)
		{
			if (p.Enabled)
			{
				p.Background = Ui.Brush(ink.WithAlpha(h ? 0.05 : 0.0));
			}
		};
		p.Click += onClick;
		return p;
	}

	public static Pressable Switch(bool on, Action<bool> changed)
	{
		Pressable p = new Pressable
		{
			Width = 46.0,
			Height = 24.0,
			AccessibleToggleState = on
		};
		Color ink = Ink;
		Color windowBackground = WindowBackground;
		ShadowLayer glow = new ShadowLayer(12.0, ink.WithAlpha(0.25), 5.0, 0.0)
		{
			Opacity = 0.0
		};
		Border track = new Border
		{
			Background = Ui.Brush(on ? ink : ink.WithAlpha(0.16))
		}.Capsule();
		GelSurface gel = new GelSurface(GelAppearance.PrimaryBlue, 12.0)
		{
			Opacity = (on ? 1.0 : 0.16),
			ShowsHoverSheen = false
		};
		Border rim = new Border
		{
			BorderThickness = new Thickness(1.0),
			BorderBrush = Ui.Brush(ink.WithAlpha(on ? 0.0 : 0.1)),
			IsHitTestVisible = false
		}.Capsule();
		ShadowLayer item = new ShadowLayer(9.0, DS.Black(on ? 0.18 : 0.08), 1.5, 0.5);
		Border knob = new Border
		{
			Background = Ui.Brush(on ? windowBackground : ink.WithAlpha(0.65))
		}.Capsule();
		Grid knobHost = new Grid
		{
			Width = 18.0,
			Height = 18.0,
			HorizontalAlignment = HorizontalAlignment.Left,
			Margin = new Thickness(3.0, 0.0, 0.0, 0.0),
			Children = 
			{
				(UIElement)item,
				(UIElement)knob
			}
		};
		knobHost.Translation = new Vector3(on ? ((float)Travel()) : 0f, 0f, 0f);
		p.Children.Add(glow);
		p.Children.Add(track);
		p.Children.Add(gel);
		p.Children.Add(rim);
		p.Children.Add(knobHost);
		p.HoverChanged += delegate(bool h)
		{
			gel.Hovered = h;
			glow.Opacity = ((on && h) ? 1 : 0);
		};
		p.PressedChanged += delegate(bool pressed)
		{
			knobHost.Width = (pressed ? 23.0 : 18.0);
			Slide(0.18);
		};
		p.Click += delegate
		{
			on = !on;
			p.AccessibleToggleState = on;
			track.Background = Ui.Brush(on ? ink : ink.WithAlpha(0.16));
			gel.Opacity = (on ? 1.0 : 0.16);
			rim.BorderBrush = Ui.Brush(ink.WithAlpha(on ? 0.0 : 0.1));
			knob.Background = Ui.Brush(on ? windowBackground : ink.WithAlpha(0.65));
			glow.Opacity = ((on && p.IsHovered) ? 1 : 0);
			Slide(0.28);
			changed(on);
		};
		return p;
		void Slide(double seconds)
		{
			Anim.Translate(knobHost, new Vector3(on ? ((float)Travel()) : 0f, 0f, 0f), seconds, Easing.EaseInOut(Ui.Compositor));
		}
		double Travel()
		{
			return 46.0 - knobHost.Width - 6.0;
		}
	}

	public static Pressable Chip(string label, bool selected, bool gelSelection, Action onClick)
	{
		Pressable p = new Pressable
		{
			CornerRadius = new CornerRadius(100.0)
		};
		Color ink = Ink;
		GelSurface gel = null;
		if (selected && gelSelection)
		{
			gel = new GelSurface(GelAppearance.PrimaryBlue, 100.0);
			p.Children.Add(gel);
		}
		else
		{
			p.Background = Ui.Brush(selected ? Ink : Ink.WithAlpha(0.07));
		}
		TextBlock textBlock = Ui.Text(label, 11.5, FontWeights.SemiBold, (!selected) ? TextSecondary : (gelSelection ? Colors.Black : WindowBackground));
		textBlock.Margin = new Thickness(13.0, 6.0, 13.0, 6.0);
		p.Children.Add(textBlock);
		p.HoverChanged += delegate(bool h)
		{
			if ((object)gel != null)
			{
				gel.Hovered = h;
			}
			else if (!selected)
			{
				p.Background = Ui.Brush(ink.WithAlpha(h ? 0.13 : 0.07));
			}
		};
		p.Click += onClick;
		return p;
	}

	public static Pressable PillButton(string label, Action onClick, bool prominent = false, bool destructive = false, bool warning = false, IReadOnlyList<string>? sizedToFit = null)
	{
		Pressable p = new Pressable
		{
			CornerRadius = new CornerRadius(100.0)
		};
		Color color = (prominent ? WindowBackground : (destructive ? Destructive : (warning ? Warning : TextPrimary)));
		Color ink = Ink;
		p.Background = Ui.Brush(Bg(hover: false));
		TextBlock textBlock = Ui.Text(label, 11.0, FontWeights.SemiBold, color);
		textBlock.HorizontalAlignment = HorizontalAlignment.Center;
		Grid grid = new Grid
		{
			Margin = new Thickness(12.0, 5.5, 12.0, 5.5)
		};
		foreach (string item in sizedToFit ?? Array.Empty<string>())
		{
			grid.Children.Add(new TextBlock
			{
				Text = item,
				FontSize = 11.0,
				FontWeight = FontWeights.SemiBold,
				FontFamily = textBlock.FontFamily,
				Opacity = 0.0,
				IsHitTestVisible = false,
				IsTextScaleFactorEnabled = false
			});
		}
		grid.Children.Add(textBlock);
		p.Children.Add(grid);
		p.HoverChanged += delegate(bool h)
		{
			p.Background = Ui.Brush(Bg(h));
		};
		p.Click += onClick;
		return p;
		Color Bg(bool hover)
		{
			if (!prominent)
			{
				return (warning ? Warning : ink).WithAlpha(hover ? 0.18 : (warning ? 0.12 : 0.08));
			}
			return ink;
		}
	}

	public static Pressable MenuPicker(IReadOnlyList<string> options, int selected, Action<int> picked, IReadOnlyList<string>? labels = null)
	{
		Pressable p = new Pressable
		{
			Padding = new Thickness(2.0, 3.0, 2.0, 3.0)
		};
		if (labels == null)
		{
			labels = options;
		}
		TextBlock label = Ui.Text(labels[Math.Clamp(selected, 0, options.Count - 1)], 11.5, FontWeights.Medium, TextSecondary, TextAlignment.Left, 1);
		TextBlock chevron = Icons.Glyph("\ue70d", 8.0, TextSecondary);
		chevron.FontWeight = FontWeights.Bold;
		p.Children.Add(Ui.H(5.0, label, chevron));
		MenuFlyout menu = new MenuFlyout
		{
			Placement = FlyoutPlacementMode.BottomEdgeAlignedRight
		};
		for (int i = 0; i < options.Count; i++)
		{
			int index = i;
			ToggleMenuFlyoutItem item = new ToggleMenuFlyoutItem
			{
				Text = options[i],
				IsChecked = (i == selected)
			};
			item.Click += delegate
			{
				label.Text = labels[index];
				foreach (ToggleMenuFlyoutItem item2 in menu.Items.OfType<ToggleMenuFlyoutItem>())
				{
					item2.IsChecked = item2 == item;
				}
				picked(index);
			};
			menu.Items.Add(item);
		}
		Color primary = TextPrimary;
		Color secondary = TextSecondary;
		p.HoverChanged += delegate(bool h)
		{
			label.Foreground = Ui.Brush(h ? primary : secondary);
			chevron.Foreground = label.Foreground;
		};
		p.Click += delegate
		{
			menu.ShowAt(p);
		};
		return p;
	}

	public static (Grid Box, TextBox Input) SearchField(string placeholder, string text, Action<string> changed, bool magnifier = true, double fontSize = 12.0, Color? placeholderColor = null)
	{
		TextBox input = new TextBox
		{
			TextReadingOrder = TextReadingOrder.DetectFromContent,
			PlaceholderText = placeholder,
			Text = text,
			FontSize = fontSize,
			FontFamily = DS.Fonts.Text,
			Padding = new Thickness(magnifier ? 26 : 11, 6.0, 9.0, 6.0),
			MinHeight = 0.0,
			IsSpellCheckEnabled = false,
			IsTextScaleFactorEnabled = false,
			BorderThickness = new Thickness(0.0),
			CornerRadius = new CornerRadius(9.0),
			Foreground = Ui.Brush(TextPrimary),
			VerticalAlignment = VerticalAlignment.Center
		};
		ResourceDictionary resources = input.Resources;
		string[] array = new string[3] { "TextControlBackground", "TextControlBackgroundPointerOver", "TextControlBackgroundFocused" };
		foreach (string key in array)
		{
			resources[key] = Ui.Brush(Ink.WithAlpha(0.07));
		}
		array = new string[3] { "TextControlBorderBrush", "TextControlBorderBrushPointerOver", "TextControlBorderBrushFocused" };
		foreach (string key2 in array)
		{
			resources[key2] = Ui.Transparent;
		}
		array = new string[3] { "TextControlForeground", "TextControlForegroundPointerOver", "TextControlForegroundFocused" };
		foreach (string key3 in array)
		{
			resources[key3] = Ui.Brush(TextPrimary);
		}
		object obj = (resources["TextControlPlaceholderForegroundFocused"] = Ui.Brush(placeholderColor ?? TextTertiary));
		object value = (resources["TextControlPlaceholderForegroundPointerOver"] = obj);
		resources["TextControlPlaceholderForeground"] = value;
		resources["TextControlBorderThemeThicknessFocused"] = new Thickness(0.0);
		input.TextChanged += delegate
		{
			changed(input.Text);
		};
		Grid grid = new Grid();
		grid.Children.Add(input);
		if (magnifier)
		{
			TextBlock textBlock = Icons.Glyph("\ue721", 11.0, TextTertiary);
			textBlock.HorizontalAlignment = HorizontalAlignment.Left;
			textBlock.Margin = new Thickness(10.0, 0.0, 0.0, 0.0);
			textBlock.IsHitTestVisible = false;
			grid.Children.Add(textBlock);
		}
		return (Box: grid, Input: input);
	}

	public static StackPanel KeyCaps(HotkeyBinding binding, bool rendersDoubleTapAsPair = true, bool settingsStyle = false)
	{
		StackPanel stackPanel = Ui.H(4.0).StaysLeftToRight();
		IReadOnlyList<string> keyNames = binding.KeyNames;
		bool flag = binding.Trigger == HotkeyTrigger.DoubleTap && rendersDoubleTapAsPair;
		bool flag2 = flag && settingsStyle;
		List<string> obj = ((flag && !flag2) ? keyNames.Concat(keyNames).ToList() : keyNames.ToList());
		Color ink = Ink;
		Color textPrimary = TextPrimary;
		foreach (string item in obj)
		{
			TextBlock textBlock = Ui.Text(item, 11.0, FontWeights.SemiBold, settingsStyle ? textPrimary : DS.Colors.TextPrimary, TextAlignment.Left, 1);
			stackPanel.Children.Add(settingsStyle ? new Border
			{
				CornerRadius = new CornerRadius(5.0),
				Padding = new Thickness(7.0, 3.5, 7.0, 3.5),
				MinWidth = 24.0,
				MinHeight = 22.0,
				Background = Ui.Brush(ink.WithAlpha(0.07)),
				BorderBrush = Ui.Brush(ink.WithAlpha(0.12)),
				BorderThickness = new Thickness(1.0),
				Child = textBlock.Align(HorizontalAlignment.Center, VerticalAlignment.Center)
			} : new Border
			{
				CornerRadius = new CornerRadius(5.0),
				Padding = new Thickness(6.0, 3.0, 6.0, 3.0),
				Background = Ui.Brush(DS.Hex(4210752u)),
				Child = textBlock
			});
		}
		if (flag2)
		{
			TextBlock textBlock2 = Ui.Text(Strings.App.KeysTappedTwice, 11.0, FontWeights.SemiBold, TextSecondary);
			textBlock2.VerticalAlignment = VerticalAlignment.Center;
			textBlock2.Margin = new Thickness(2.0, 0.0, 0.0, 0.0);
			stackPanel.Children.Add(textBlock2);
		}
		string text = string.Join(" + ", keyNames);
		string value = (flag ? Strings.App.PressedTwice(text) : text);
		ToolTipService.SetToolTip(stackPanel, value);
		AutomationProperties.SetName(stackPanel, value);
		return stackPanel;
	}

	public static Pressable Tile(FrameworkElement content, bool selected, double radius, Action onClick, double checkSize = 20.0, bool topRightCheck = true)
	{
		Color ink = Ink;
		Pressable tile = new Pressable
		{
			CornerRadius = new CornerRadius(radius),
			Background = Ui.Brush(ink.WithAlpha(selected ? 0.09 : 0.04))
		};
		if (!selected)
		{
			tile.Children.Add(new Border
			{
				CornerRadius = new CornerRadius(radius),
				BorderBrush = Ui.Brush(ink.WithAlpha(0.12)),
				BorderThickness = new Thickness(1.0),
				IsHitTestVisible = false
			});
		}
		tile.Children.Add(content);
		if (selected)
		{
			tile.Children.Add(new GelSelectionBorder(radius)
			{
				Margin = new Thickness(0.0)
			});
			if (topRightCheck)
			{
				FrameworkElement frameworkElement = IntroWindow.GelCheckmark(checkSize);
				frameworkElement.HorizontalAlignment = HorizontalAlignment.Right;
				frameworkElement.VerticalAlignment = VerticalAlignment.Top;
				frameworkElement.Margin = new Thickness(0.0, 8.0, 8.0, 0.0);
				tile.Children.Add(frameworkElement);
			}
		}
		tile.HoverChanged += delegate(bool h)
		{
			if (!selected)
			{
				tile.Background = Ui.Brush(ink.WithAlpha(h ? 0.07 : 0.04));
			}
		};
		tile.Click += onClick;
		return MarkDottedCard(tile);
	}

	public static FrameworkElement Alert(string text, Color color)
	{
		TextBlock textBlock = Icons.Glyph("\ue7ba", 10.0, color);
		TextBlock textBlock2 = Ui.Text(text, 11.0, FontWeights.SemiBold, color, TextAlignment.Left, 0, wrap: true);
		Grid obj = new Grid
		{
			ColumnSpacing = 6.0,
			ColumnDefinitions = 
			{
				new ColumnDefinition
				{
					Width = GridLength.Auto
				},
				new ColumnDefinition()
			}
		};
		textBlock.VerticalAlignment = VerticalAlignment.Top;
		textBlock.Margin = new Thickness(0.0, 2.0, 0.0, 0.0);
		Grid.SetColumn(textBlock2, 1);
		obj.Children.Add(textBlock);
		obj.Children.Add(textBlock2);
		return obj;
	}

	public static WrapPanel Wrap(double spacing)
	{
		return new WrapPanel
		{
			Spacing = spacing
		};
	}
}
