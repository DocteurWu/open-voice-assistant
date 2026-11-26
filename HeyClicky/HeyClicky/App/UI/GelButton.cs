using System;
using HeyClicky.App.Design;
using HeyClicky.App.Home;
using Microsoft.UI;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.UI;

namespace HeyClicky.App.UI;

public sealed class GelButton : Pressable
{
	public enum Sizing
	{
		Normal,
		Large,
		Compact
	}

	public readonly struct QuietSecondaryScope : IDisposable
	{
		public QuietSecondaryScope(bool before)
		{
			_003Cbefore_003EP = before;
		}

		public void Dispose()
		{
			quietSecondary = _003Cbefore_003EP;
		}
	}

	private readonly GelSurface surface;

	private readonly TextBlock label;

	private readonly Grid content;

	private readonly TextBlock? icon;

	private readonly ShadowLayer shadow;

	private readonly GelAppearance appearance;

	private bool loading;

	private readonly ProgressRing? spinner;

	private readonly Color? outlineInk;

	[ThreadStatic]
	private static bool quietSecondary;

	private readonly bool drawsQuiet;

	private readonly Border? quietHover;

	private readonly Color quietInk;

	public bool DrawsQuiet => drawsQuiet;

	public string Title
	{
		get
		{
			return label.Text;
		}
		set
		{
			label.Text = value;
		}
	}

	public string? IconGlyph
	{
		get
		{
			return icon?.Text;
		}
		set
		{
			if ((object)icon != null && value != null)
			{
				icon.Text = value;
			}
		}
	}

	public bool IsEnabledGel
	{
		get
		{
			return base.Enabled;
		}
		set
		{
			base.Enabled = value;
			surface.Enabled = value;
			if (drawsQuiet)
			{
				label.Foreground = Ui.Brush(quietInk.WithAlpha(value ? 1.0 : 0.4));
				if ((object)icon != null)
				{
					icon.Foreground = label.Foreground;
				}
				if (!value && (object)quietHover != null)
				{
					quietHover.Opacity = 0.0;
				}
				return;
			}
			Color obj;
			if (appearance != GelAppearance.SecondaryOutline)
			{
				obj = (value ? Colors.Black : DS.Colors.GelDisabledContent);
			}
			else
			{
				Color? color = outlineInk;
				if (color.HasValue)
				{
					Color valueOrDefault = color.GetValueOrDefault();
					obj = valueOrDefault.WithAlpha(value ? 1.0 : 0.47);
				}
				else
				{
					obj = DS.White(value ? 0.86 : 0.4);
				}
			}
			Color c = obj;
			label.Foreground = Ui.Brush(c);
			if ((object)icon != null)
			{
				icon.Foreground = Ui.Brush(c);
			}
			if (icon?.Parent is Grid embossed)
			{
				Ui.SetEmboss(embossed, value ? 0.8 : 0.18);
			}
			if (label.Parent is Grid embossed2)
			{
				Ui.SetEmboss(embossed2, value ? 0.8 : 0.18);
			}
			shadow.Opacity = (value ? 1.0 : 0.27);
		}
	}

	public bool IsLoading
	{
		get
		{
			return loading;
		}
		set
		{
			loading = value;
			content.Opacity = ((!value) ? 1 : 0);
			if ((object)spinner != null)
			{
				spinner.Visibility = ((!value) ? Visibility.Collapsed : Visibility.Visible);
				spinner.IsActive = value;
			}
		}
	}

	public static QuietSecondaryScope UseQuietSecondary(bool on)
	{
		bool before = quietSecondary;
		quietSecondary = on;
		return new QuietSecondaryScope(before);
	}

	public unsafe GelButton(string title, GelAppearance appearance = GelAppearance.PrimaryBlue, Sizing size = Sizing.Normal, double cornerRadius = 15.0, string? iconGlyph = null, double? labelFontSize = null, double? minimumHeight = null, Color? outlineInk = null)
	{
		this.appearance = appearance;
		this.outlineInk = outlineInk;
		double size2 = labelFontSize ?? (size switch
		{
			Sizing.Large => 14.0, 
			Sizing.Compact => 11.0, 
			_ => 12.5, 
		});
		double num;
		if (labelFontSize.HasValue)
		{
			double valueOrDefault = labelFontSize.GetValueOrDefault();
			num = valueOrDefault * 0.93;
		}
		else
		{
			num = size switch
			{
				Sizing.Large => 13.0, 
				Sizing.Compact => 8.5, 
				_ => 10.5, 
			};
		}
		double size3 = num;
		object obj = size switch
		{
			Sizing.Large => (22, 12.0), 
			Sizing.Compact => (11, 4.5), 
			_ => (15, 8.0), 
		};
		double num2 = ((ValueTuple<int, double>*)(&obj))->Item1;
		double item = ((ValueTuple<int, double>*)(&obj))->Item2;
		bool flag = quietSecondary;
		if (flag)
		{
			flag = (uint)(appearance - 1) <= 1u;
		}
		drawsQuiet = flag && !outlineInk.HasValue;
		quietInk = MessagesPalette.Current.ThemeTextPrimary;
		Color ink = MessagesPalette.Current.Ink;
		bool flag2 = appearance == GelAppearance.SecondaryOutline || drawsQuiet;
		Color color = (drawsQuiet ? quietInk : ((!flag2) ? Colors.Black : (outlineInk ?? DS.White(0.86))));
		shadow = new ShadowLayer(cornerRadius, DS.Black(flag2 ? 0.0 : 0.11), 5.0, 4.0);
		surface = new GelSurface(appearance, cornerRadius);
		label = Ui.Text(title, size2, FontWeights.SemiBold, color);
		label.VerticalAlignment = VerticalAlignment.Center;
		StackPanel stackPanel = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Spacing = ((!string.IsNullOrEmpty(title)) ? 6 : 0),
			VerticalAlignment = VerticalAlignment.Center,
			HorizontalAlignment = HorizontalAlignment.Center
		};
		if (iconGlyph != null)
		{
			icon = Icons.Glyph(iconGlyph, size3, color);
			icon.FontWeight = FontWeights.Bold;
			stackPanel.Children.Add(flag2 ? ((FrameworkElement)icon) : ((FrameworkElement)Ui.Embossed(icon)));
		}
		if (!string.IsNullOrEmpty(title))
		{
			stackPanel.Children.Add(flag2 ? ((FrameworkElement)label) : ((FrameworkElement)Ui.Embossed(label)));
		}
		content = new Grid
		{
			Padding = new Thickness(num2, item, num2, item)
		};
		content.Children.Add(stackPanel);
		if (drawsQuiet)
		{
			base.Children.Add(new Border
			{
				CornerRadius = new CornerRadius(cornerRadius),
				Background = Ui.Brush(ink.WithAlpha(0.08)),
				IsHitTestVisible = false
			}.FitCorners());
			quietHover = new Border
			{
				CornerRadius = new CornerRadius(cornerRadius),
				Background = Ui.Brush(ink.WithAlpha(3.0 / 46.0)),
				Opacity = 0.0,
				IsHitTestVisible = false
			}.FitCorners();
			base.Children.Add(quietHover);
		}
		else
		{
			base.Children.Add(shadow);
			base.Children.Add(surface);
		}
		base.Children.Add(content);
		if (size == Sizing.Large)
		{
			spinner = new ProgressRing
			{
				Width = 16.0,
				Height = 16.0,
				IsActive = false,
				Visibility = Visibility.Collapsed,
				Foreground = Ui.Brush(drawsQuiet ? quietInk.WithAlpha(0.6) : DS.Black(0.6)),
				HorizontalAlignment = HorizontalAlignment.Center,
				VerticalAlignment = VerticalAlignment.Center
			};
			base.Children.Add(spinner);
		}
		if (drawsQuiet)
		{
			base.HoverChanged += delegate(bool h)
			{
				if ((object)quietHover != null)
				{
					Anim.Opacity(quietHover, (h && base.Enabled) ? 1 : 0, 0.15, Easing.EaseOut(Ui.Compositor));
				}
			};
		}
		else
		{
			base.HoverChanged += delegate(bool h)
			{
				surface.Hovered = h;
			};
			WithHoverScale(1.03f);
		}
		base.CornerRadius = new CornerRadius(0.0);
		if (minimumHeight.HasValue)
		{
			double valueOrDefault2 = minimumHeight.GetValueOrDefault();
			base.MinHeight = valueOrDefault2;
		}
	}
}
