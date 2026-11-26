using System;
using System.Collections.Generic;
using System.Numerics;
using HeyClicky.App.Design;
using HeyClicky.App.UI;
using HeyClicky.Contracts;
using HeyClicky.Core.Billing;
using HeyClicky.Core.Worker;
using Microsoft.UI.Composition;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Automation.Peers;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Documents;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Microsoft.UI.Xaml.Shapes;
using Windows.Foundation;

namespace HeyClicky.App.Billing;

public static class PaywallPaperParts
{
	private static Geometry Parse(string data)
	{
		return (Geometry)XamlBindingHelper.ConvertValue(typeof(Geometry), data);
	}

	public static FrameworkElement PaperChip(PaywallPaperGlyph glyph, double size, double tilt, double? glyphStrokeWidth = null)
	{
		(string Path, PaywallPaperStock Stock) tuple = PaywallDesign.Glyph(glyph);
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
				Angle = tilt
			}
		};
		grid.Children.Add(new Path
		{
			Data = Parse(PaywallDesign.ChipOutlinePath),
			Fill = Ui.Brush(DS.Hex(item2)),
			Stroke = Ui.Brush(DS.Hex(item3, 0.55)),
			StrokeThickness = 1.1,
			StrokeLineJoin = PenLineJoin.Round
		});
		grid.Children.Add(new Path
		{
			Data = Parse(item),
			Stroke = Ui.Brush(DS.Hex(item3)),
			StrokeThickness = (glyphStrokeWidth ?? PaywallDesign.GlyphStrokeWidth(size)),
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
			IsHitTestVisible = false
		};
		AutomationProperties.SetAccessibilityView(obj, AccessibilityView.Raw);
		return obj;
	}

	public static FrameworkElement FeatureRow(PaywallPalette pal, string text, int rowIndex, bool isUsageLine)
	{
		FrameworkElement frameworkElement = PaperChip(PaywallDesign.GlyphFor(text, isUsageLine), 22.0, PaywallDesign.TiltFor(rowIndex));
		frameworkElement.VerticalAlignment = VerticalAlignment.Center;
		TextBlock textBlock = Ui.Text("", 12.5, FontWeights.Medium, pal.PaywallRowText, TextAlignment.Left, 0, wrap: true).LineSpacing(1.5);
		textBlock.VerticalAlignment = VerticalAlignment.Center;
		if (isUsageLine)
		{
			foreach (var (text2, flag) in PaywallDesign.SplitMultiplier(text))
			{
				textBlock.Inlines.Add(flag ? new Run
				{
					Text = text2,
					FontWeight = FontWeights.ExtraBold,
					Foreground = Ui.Brush(pal.Primary)
				} : new Run
				{
					Text = text2
				});
			}
		}
		else
		{
			textBlock.Text = text;
		}
		Grid obj = new Grid
		{
			ColumnSpacing = 11.0,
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

	public static FrameworkElement MostPopularTag()
	{
		return TapedTag(Strings.Billing.MostPopular, 14149119u, 1784460u);
	}

	public static FrameworkElement YourPlanTag()
	{
		return TapedTag(Strings.Billing.YourPlanTag, 15000804u, 3815996u);
	}

	public static FrameworkElement FreeProTag()
	{
		return TapedTag(Strings.Billing.FreeProTag, 16762849u, 8003381u);
	}

	public static FrameworkElement TapedTag(string text, uint paperHex, uint inkHex)
	{
		Grid obj = new Grid
		{
			HorizontalAlignment = HorizontalAlignment.Right,
			VerticalAlignment = VerticalAlignment.Top,
			Margin = new Thickness(0.0, -13.0, 18.0, 0.0),
			IsHitTestVisible = false,
			RenderTransformOrigin = new Point(0.5, 0.5),
			RenderTransform = new RotateTransform
			{
				Angle = 4.0
			}
		};
		Canvas.SetZIndex(obj, 2);
		obj.Children.Add(new ShadowLayer(3.0, DS.Black(0.3), 2.0, 2.0));
		TextBlock textBlock = Ui.Text(text, 10.5, FontWeights.ExtraBold, DS.Hex(inkHex));
		textBlock.CharacterSpacing = PaywallV3Parts.Kerning(0.6, 10.5);
		obj.Children.Add(new Border
		{
			Child = textBlock,
			Padding = new Thickness(10.0, 5.0, 10.0, 4.0),
			CornerRadius = new CornerRadius(3.0),
			Background = Ui.Brush(DS.Hex(paperHex))
		});
		Grid grid = new Grid
		{
			Width = 34.0,
			Height = 11.0,
			HorizontalAlignment = HorizontalAlignment.Center,
			VerticalAlignment = VerticalAlignment.Top,
			Margin = new Thickness(0.0, -6.0, 0.0, 0.0),
			RenderTransformOrigin = new Point(0.5, 0.5),
			RenderTransform = new RotateTransform
			{
				Angle = -6.0
			}
		};
		grid.Children.Add(new ShadowLayer(0.0, DS.Black(0.22), 0.5, 0.5));
		grid.Children.Add(new Border
		{
			Background = Ui.Brush(DS.White(0.55))
		});
		obj.Children.Add(grid);
		return obj;
	}

	public static CompositionEasingFunction ExpandCurve()
	{
		return Ui.Compositor.CreateCubicBezierEasingFunction(new Vector2(0.25f, 0.1f), new Vector2(0.25f, 1f));
	}

	public static PaywallCompareLink CompareLink(PaywallPalette pal, bool isOpen, Action toggle)
	{
		return new PaywallCompareLink(pal, isOpen, toggle);
	}

	public static FrameworkElement CompareTable(PaywallPalette pal, PaywallCompareTable rows, bool scrollsIntoViewOnLoad)
	{
		FrameworkElement child = PaywallV3Parts.CompareTable(pal, rows, paperLook: true);
		Border section = new Border
		{
			Child = child,
			Padding = new Thickness(17.5, 11.5, 17.5, 11.5),
			CornerRadius = new CornerRadius(16.0),
			Background = Ui.Brush(pal.Primary.WithAlpha(0.035)),
			BorderBrush = Ui.Brush(pal.Primary.WithAlpha(0.07)),
			BorderThickness = new Thickness(0.5)
		};
		if (!Anim.Instant)
		{
			section.Opacity = 0.0;
			section.Loaded += delegate
			{
				Anim.Opacity(section, 1f, Anim.ReduceMotion ? 0.12 : 0.28, Anim.ReduceMotion ? null : ExpandCurve());
			};
		}
		if (scrollsIntoViewOnLoad)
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

	public static FrameworkElement QuoteStrip(PaywallPalette pal, string? userCountDisplay, IReadOnlyList<PaywallQuote> quotes)
	{
		Grid row = new Grid
		{
			ColumnSpacing = 12.0
		};
		StackPanel stackPanel = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			VerticalAlignment = VerticalAlignment.Center
		};
		IReadOnlyList<PaywallQuote> readOnlyList = PaywallDesign.FacesIn((quotes.Count > 0) ? quotes : PaywallQuote.Fallback);
		for (int i = 0; i < readOnlyList.Count; i++)
		{
			PaywallQuote faceQuote = readOnlyList[i];
			Pressable pressable = new Pressable
			{
				Width = 26.0,
				Height = 26.0,
				Margin = new Thickness((i != 0) ? (-8) : 0, 0.0, 0.0, 0.0),
				Background = Ui.Transparent
			};
			Canvas.SetZIndex(pressable, readOnlyList.Count - i);
			pressable.Children.Add(new Ellipse
			{
				Fill = Ui.Brush(pal.Accent.WithAlpha(0.35))
			});
			BitmapImage bitmapImage = PaywallV3Parts.QuotePhoto(faceQuote);
			if ((object)bitmapImage != null)
			{
				pressable.Children.Add(new Ellipse
				{
					Fill = new ImageBrush
					{
						ImageSource = bitmapImage,
						Stretch = Stretch.UniformToFill
					}
				});
			}
			pressable.Children.Add(new Ellipse
			{
				Stroke = Ui.Brush(pal.PaywallCardSurface.WithAlpha(1.0)),
				StrokeThickness = 2.0
			});
			AttachPostCard(pressable, pal, () => faceQuote);
			AutomationProperties.SetName(pressable, faceQuote.Name);
			stackPanel.Children.Add(pressable);
		}
		if (readOnlyList.Count > 0)
		{
			Part(stackPanel, GridLength.Auto);
		}
		if (userCountDisplay != null && userCountDisplay.Length > 0)
		{
			StackPanel stackPanel2 = Ui.H(12.0, Ui.Text(Strings.Billing.UsedByPeople(userCountDisplay), 12.0, FontWeights.SemiBold, pal.Primary, TextAlignment.Left, 1), new Border
			{
				Width = 1.0,
				Height = 16.0,
				Background = Ui.Brush(pal.Primary.WithAlpha(0.14))
			});
			stackPanel2.VerticalAlignment = VerticalAlignment.Center;
			Part(stackPanel2, GridLength.Auto);
		}
		Part(new PaywallQuoteLine(pal, quotes)
		{
			VerticalAlignment = VerticalAlignment.Center
		}, new GridLength(1.0, GridUnitType.Star));
		return new Border
		{
			Child = row,
			Padding = new Thickness(17.0, 9.0, 13.0, 9.0),
			CornerRadius = new CornerRadius(100.0),
			Background = Ui.Brush(pal.PaywallCardSurface),
			BorderBrush = Ui.Brush(pal.Primary.WithAlpha(0.08)),
			BorderThickness = new Thickness(1.0)
		}.Capsule();
		void Part(FrameworkElement part, GridLength width)
		{
			row.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = width
			});
			Grid.SetColumn(part, row.ColumnDefinitions.Count - 1);
			row.Children.Add(part);
		}
	}

	public static void AttachPostCard(Pressable target, PaywallPalette pal, Func<PaywallQuote> quote, Action? opened = null, Action? closed = null)
	{
		bool isOpen = false;
		DispatcherQueueTimer wait = null;
		target.HoverChanged += delegate(bool hovering)
		{
			if ((object)wait != null)
			{
				wait.Stop();
				TimerRoots.Release(wait);
				wait = null;
			}
			if (!(!hovering || isOpen) && (object)target.DispatcherQueue != null)
			{
				DispatcherQueueTimer timer = target.DispatcherQueue.CreateTimer().Rooted();
				wait = timer;
				timer.Interval = TimeSpan.FromMilliseconds(220L, 0L);
				timer.IsRepeating = false;
				timer.Tick += delegate
				{
					TimerRoots.Release(timer);
					if (wait == timer)
					{
						wait = null;
					}
					if (target.IsHovered)
					{
						Open();
					}
				};
				timer.Start();
			}
		};
		target.Click += Open;
		void Open()
		{
			if (!isOpen)
			{
				isOpen = true;
				ShowPostCard(target, pal, quote(), opened, delegate
				{
					isOpen = false;
					closed?.Invoke();
				}, fromHover: true);
			}
		}
	}

	public static void ShowPostCard(FrameworkElement anchor, PaywallPalette pal, PaywallQuote quote, Action? opened = null, Action? closed = null, bool fromHover = false)
	{
		Grid grid = new Grid
		{
			Width = 36.0,
			Height = 36.0,
			VerticalAlignment = VerticalAlignment.Center
		};
		grid.Children.Add(new Ellipse
		{
			Fill = Ui.Brush(pal.Accent.WithAlpha(0.35))
		});
		BitmapImage bitmapImage = PaywallV3Parts.QuotePhoto(quote);
		if ((object)bitmapImage != null)
		{
			grid.Children.Add(new Ellipse
			{
				Fill = new ImageBrush
				{
					ImageSource = bitmapImage,
					Stretch = Stretch.UniformToFill
				}
			});
		}
		else
		{
			grid.Children.Add(new TextBlock
			{
				Text = ((quote.Name.Length > 0) ? quote.Name.Substring(0, 1).ToUpperInvariant() : ""),
				FontSize = 15.0,
				FontWeight = FontWeights.Bold,
				Foreground = Ui.Brush(pal.Primary),
				HorizontalAlignment = HorizontalAlignment.Center,
				VerticalAlignment = VerticalAlignment.Center
			});
		}
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 1.0,
			VerticalAlignment = VerticalAlignment.Center
		};
		stackPanel.Children.Add(Ui.Text(quote.Name, 13.5, FontWeights.Bold, pal.Primary, TextAlignment.Left, 1));
		string text = PaywallDesign.QuoteHandle(quote);
		if (text != null)
		{
			stackPanel.Children.Add(Ui.Text(text, 12.0, FontWeights.Medium, pal.Secondary, TextAlignment.Left, 1));
		}
		Grid grid2 = new Grid
		{
			ColumnSpacing = 10.0
		};
		grid2.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		grid2.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, GridUnitType.Star)
		});
		grid2.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		grid2.Children.Add(grid);
		Grid.SetColumn(stackPanel, 1);
		grid2.Children.Add(stackPanel);
		if (PaywallDesign.IsXPost(quote))
		{
			TextBlock textBlock = Ui.Text("\ud835\udd4f", 15.0, FontWeights.Bold, pal.Primary, TextAlignment.Left, 1);
			textBlock.VerticalAlignment = VerticalAlignment.Center;
			Grid.SetColumn(textBlock, 2);
			grid2.Children.Add(textBlock);
		}
		TextBlock textBlock2 = Ui.Text(quote.Text, 14.0, FontWeights.Normal, pal.Primary, TextAlignment.Left, 0, wrap: true);
		textBlock2.LineHeight = 20.0;
		textBlock2.IsTextSelectionEnabled = true;
		StackPanel stackPanel2 = new StackPanel
		{
			Spacing = 12.0,
			Width = 300.0,
			Children = 
			{
				(UIElement)grid2,
				(UIElement)textBlock2
			}
		};
		Style style = new Style(typeof(FlyoutPresenter));
		style.Setters.Add(new Setter(Control.BackgroundProperty, Ui.Brush(pal.PaywallCardSurface.WithAlpha(1.0))));
		style.Setters.Add(new Setter(Control.PaddingProperty, new Thickness(16.0)));
		style.Setters.Add(new Setter(Control.CornerRadiusProperty, new CornerRadius(14.0)));
		style.Setters.Add(new Setter(FrameworkElement.MaxWidthProperty, 340.0));
		Flyout flyout = new Flyout
		{
			Content = stackPanel2,
			Placement = FlyoutPlacementMode.Top,
			FlyoutPresenterStyle = style
		};
		flyout.Opened += delegate
		{
			opened?.Invoke();
		};
		flyout.Closed += delegate
		{
			closed?.Invoke();
		};
		AutomationProperties.SetName(stackPanel2, quote.Name + ": " + quote.Text);
		if (fromHover)
		{
			flyout.ShowAt(anchor, new FlyoutShowOptions
			{
				Placement = FlyoutPlacementMode.Top,
				ShowMode = FlyoutShowMode.TransientWithDismissOnPointerMoveAway
			});
		}
		else
		{
			flyout.ShowAt(anchor);
		}
	}
}
