using System;
using System.Numerics;
using System.Threading.Tasks;
using HeyClicky.App.Billing;
using HeyClicky.App.Design;
using HeyClicky.App.Notch.Peek;
using HeyClicky.App.UI;
using HeyClicky.Core.Billing;
using HeyClicky.Core.Telemetry;
using HeyClicky.Core.Worker;
using Microsoft.UI.Composition;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using Windows.Foundation;
using Windows.UI;

namespace HeyClicky.App.Notch.Window;

internal sealed class HeyClickyWindowUsageRing : Grid
{
	private const double Diameter = 13.0;

	private const double Line = 2.5;

	private const int LeaveGraceMilliseconds = 250;

	private readonly BillingUsageRing usage;

	private readonly HeyClickyWindowPalette palette;

	private readonly UsageCardOffers offers;

	private readonly BillingUi? billing;

	private Popup? popup;

	private FrameworkElement? card;

	private bool pointerOnRing;

	private bool pointerOnCard;

	private int hideGeneration;

	public FrameworkElement? CardAnchor { get; set; }

	public HeyClickyWindowUsageRing(BillingUsageRing usage, HeyClickyWindowPalette palette, UsageCardOffers offers, BillingUi? billing)
	{
		HeyClickyWindowUsageRing heyClickyWindowUsageRing = this;
		this.usage = usage;
		this.palette = palette;
		this.offers = offers;
		this.billing = billing;
		base.Padding = new Thickness(3.0);
		base.Background = Ui.Transparent;
		base.VerticalAlignment = VerticalAlignment.Center;
		FrameworkElement item = Glyph(usage.Progress, palette.InkAt(0.18), UsageTint.For(usage.Level, palette.InkAt(0.9)));
		PlanUsageNudge nudge = offers.Nudge;
		if ((object)nudge != null)
		{
			string chipText = nudge.ChipText;
			if (chipText != null && chipText.Length > 0)
			{
				TextBlock textBlock = Ui.Text(CreditsUsageText.ChipText(billing?.State.Credits, DateTimeOffset.Now) ?? nudge.ChipText, 11.0, FontWeights.SemiBold, NotchUsagePill.ChipTextColor(nudge.Level, palette.SecondaryText), TextAlignment.Left, 1);
				textBlock.VerticalAlignment = VerticalAlignment.Center;
				NotchUsagePill.KeepChipCountdownCurrent(this, textBlock, () => billing?.State.Credits);
				base.Children.Add(new StackPanel
				{
					Orientation = Orientation.Horizontal,
					Spacing = 5.0,
					Children = 
					{
						(UIElement)item,
						(UIElement)textBlock
					}
				});
				goto IL_0194;
			}
		}
		base.Children.Add(item);
		goto IL_0194;
		IL_0194:
		base.PointerEntered += delegate
		{
			heyClickyWindowUsageRing.pointerOnRing = true;
			Popup popup = heyClickyWindowUsageRing.popup;
			if ((object)popup == null || !popup.IsOpen)
			{
				PlanCredits planCredits = billing?.State.Credits;
				ClickyAnalytics.TrackUsageCardOpened("window", planCredits?.Mode, planCredits?.UsedPercent, planCredits?.Nudge?.Level);
				PlanUsageNudge nudge2 = offers.Nudge;
				if ((object)nudge2 != null)
				{
					UsageNudgeActions.NoteShown(nudge2, "window_chip_card");
				}
				BillingStateService billingStateService = billing?.State;
				if (billingStateService != null && billingStateService.AuthenticatedUserId != null)
				{
					billingStateService.RefreshIfStaleAsync(TimeSpan.FromSeconds(10L));
				}
			}
			heyClickyWindowUsageRing.ShowCard();
		};
		base.PointerExited += delegate(object _, PointerRoutedEventArgs e)
		{
			if (!PointerFrames.IsStale(e))
			{
				heyClickyWindowUsageRing.pointerOnRing = false;
				heyClickyWindowUsageRing.HideCardIfPointerIsGone();
			}
		};
		base.Unloaded += delegate
		{
			heyClickyWindowUsageRing.HideCard();
		};
		string text = offers.Nudge?.ChipText;
		AutomationProperties.SetName(this, (text != null && text.Length > 0) ? (CreditsUsageText.UsageName(billing?.State.Credits) + ", " + text) : CreditsUsageText.UsageName(billing?.State.Credits));
		AutomationProperties.SetHelpText(this, usage.AccessibilityValue);
	}

	private static FrameworkElement Glyph(double progress, Color track, Color tint)
	{
		Grid grid = new Grid
		{
			Width = 13.0,
			Height = 13.0
		};
		grid.Children.Add(new Ellipse
		{
			Stroke = Ui.Brush(track),
			StrokeThickness = 2.5
		});
		double num = Math.Clamp(Math.Max(0.03, progress), 0.0, 1.0);
		if (num >= 0.999)
		{
			grid.Children.Add(new Ellipse
			{
				Stroke = Ui.Brush(tint),
				StrokeThickness = 2.5
			});
			return grid;
		}
		double num2 = 5.25;
		double num3 = 6.5;
		double num4 = num * 2.0 * Math.PI;
		PathFigure pathFigure = new PathFigure
		{
			StartPoint = new Point(num3, num3 - num2),
			IsClosed = false,
			IsFilled = false
		};
		PathSegmentCollection segments = new PathSegmentCollection
		{
			new ArcSegment
			{
				Point = new Point(num3 + num2 * Math.Sin(num4), num3 - num2 * Math.Cos(num4)),
				Size = new Size(num2, num2),
				SweepDirection = SweepDirection.Clockwise,
				IsLargeArc = (num > 0.5)
			}
		};
		pathFigure.Segments = segments;
		PathGeometry pathGeometry = new PathGeometry();
		pathGeometry.Figures.Add(pathFigure);
		grid.Children.Add(new Path
		{
			Data = pathGeometry,
			Stroke = Ui.Brush(tint),
			StrokeThickness = 2.5,
			StrokeStartLineCap = PenLineCap.Round,
			StrokeEndLineCap = PenLineCap.Round
		});
		return grid;
	}

	private void ShowCard()
	{
		if ((object)base.XamlRoot == null)
		{
			return;
		}
		hideGeneration++;
		if ((object)card == null)
		{
			card = Card(usage, palette, Buttons());
			card.PointerEntered += delegate
			{
				pointerOnCard = true;
				hideGeneration++;
			};
			card.PointerExited += delegate
			{
				pointerOnCard = false;
				HideCardIfPointerIsGone();
			};
		}
		if ((object)popup == null)
		{
			popup = new Popup
			{
				Child = card,
				XamlRoot = base.XamlRoot
			};
		}
		if (!popup.IsOpen)
		{
			card.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
			var (horizontalOffset, verticalOffset) = CardOrigin(card.DesiredSize.Height);
			popup.HorizontalOffset = horizontalOffset;
			popup.VerticalOffset = verticalOffset;
			popup.IsOpen = true;
			card.Opacity = 0.0;
			CubicBezierEasingFunction easing = Easing.EaseOut(Ui.Compositor);
			Anim.Opacity(card, 1f, 0.14, easing);
			card.Scale = new Vector3(0.96f, 0.96f, 1f);
			Anim.Scale(card, 1f, 0.14, easing, new Vector3(0f, (float)card.DesiredSize.Height, 0f));
		}
	}

	private (double Left, double Top) CardOrigin(double cardHeight)
	{
		FrameworkElement cardAnchor = CardAnchor;
		if ((object)cardAnchor != null && (object)cardAnchor.XamlRoot != null)
		{
			Rect rect = cardAnchor.BoundsIn(null);
			double num = rect.X - cardAnchor.Margin.Left;
			return (Left: Math.Max(4.0, num + 14.0), Top: Math.Max(4.0, rect.Y - 6.0 - cardHeight));
		}
		Rect rect2 = this.BoundsIn(null);
		return (Left: Math.Max(4.0, rect2.X - 40.0), Top: rect2.Bottom - 26.0 - cardHeight);
	}

	private async void HideCardIfPointerIsGone()
	{
		int generation = ++hideGeneration;
		await Task.Delay(250);
		if (generation == hideGeneration && !pointerOnRing && !pointerOnCard)
		{
			HideCard();
		}
	}

	private void HideCard()
	{
		hideGeneration++;
		pointerOnRing = (pointerOnCard = false);
		Popup popup = this.popup;
		if ((object)popup != null && popup.IsOpen)
		{
			this.popup.IsOpen = false;
		}
	}

	private FrameworkElement? Buttons()
	{
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 6.0,
			Margin = new Thickness(0.0, 2.0, 0.0, 0.0)
		};
		string upgradeTitle = offers.UpgradeTitle;
		if (upgradeTitle != null)
		{
			GelButton gelButton = new GelButton(upgradeTitle, GelAppearance.PrimaryBlue, GelButton.Sizing.Compact, 100.0)
			{
				Width = 150.0,
				HorizontalAlignment = HorizontalAlignment.Left
			};
			gelButton.Click += delegate
			{
				HideCard();
				PlanUsageNudge nudge = offers.Nudge;
				if ((object)nudge != null)
				{
					string ctaLabel = nudge.CtaLabel;
					if (ctaLabel != null && ctaLabel.Length > 0)
					{
						UsageNudgeActions.RunCallToAction(billing, nudge, "window_chip_card");
						return;
					}
				}
				billing?.ShowPaywall(PaywallSource.WindowUsageCardUpgradeButton);
			};
			stackPanel.Children.Add(gelButton);
		}
		string resetTitle = offers.ResetTitle;
		if (resetTitle != null)
		{
			GelButton gelButton2 = new GelButton(resetTitle, GelAppearance.SecondaryWhite, GelButton.Sizing.Compact, 100.0)
			{
				Width = 150.0,
				HorizontalAlignment = HorizontalAlignment.Left
			};
			gelButton2.Click += async delegate
			{
				HideCard();
				if (billing != null && !billing.ShowCreditResetCard("window_usage_card"))
				{
					await billing.StartCreditResetAsync("window_usage_card");
				}
			};
			stackPanel.Children.Add(gelButton2);
		}
		if (stackPanel.Children.Count <= 0)
		{
			return null;
		}
		return stackPanel;
	}

	private static FrameworkElement Card(BillingUsageRing usage, HeyClickyWindowPalette palette, FrameworkElement? buttons)
	{
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 10.0,
			Padding = new Thickness(12.0, 10.0, 12.0, 10.0)
		};
		stackPanel.Children.Add(Section(usage.Agents, palette));
		BillingUsageSection voice = usage.Voice;
		if ((object)voice != null)
		{
			stackPanel.Children.Add(new Border
			{
				Height = 1.0,
				Background = Ui.Brush(palette.InkAt(0.12))
			});
			stackPanel.Children.Add(Section(voice, palette));
		}
		string resetsLine = usage.ResetsLine;
		if (resetsLine != null)
		{
			stackPanel.Children.Add(Ui.Text(resetsLine, 10.5, FontWeights.Medium, palette.SecondaryText));
		}
		if ((object)buttons != null)
		{
			stackPanel.Children.Add(buttons);
		}
		Border item = new Border
		{
			CornerRadius = new CornerRadius(10.0),
			Background = Ui.Brush(palette.CardPlate),
			BorderBrush = Ui.Brush(palette.InkAt(0.08)),
			BorderThickness = new Thickness(1.0),
			Child = stackPanel
		};
		return new Grid
		{
			Children = 
			{
				(UIElement)new ShadowLayer(10.0, DS.Black(0.3), 10.0, 4.0),
				(UIElement)item
			}
		};
	}

	private static FrameworkElement Section(BillingUsageSection section, HeyClickyWindowPalette palette)
	{
		StackPanel obj = new StackPanel
		{
			Spacing = 6.0
		};
		TextBlock textBlock = Ui.Text(section.Title, 9.5, FontWeights.Bold, palette.TertiaryText, TextAlignment.Left, 1);
		textBlock.CharacterSpacing = 50;
		obj.Children.Add(textBlock);
		StackPanel stackPanel = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Spacing = 4.0
		};
		stackPanel.Children.Add(Ui.Text(section.CountText, 15.0, FontWeights.SemiBold, palette.PrimaryText, TextAlignment.Left, 1));
		string capText = section.CapText;
		if (capText != null)
		{
			TextBlock textBlock2 = Ui.Text(capText, 11.0, FontWeights.Medium, palette.SecondaryText, TextAlignment.Left, 1);
			textBlock2.VerticalAlignment = VerticalAlignment.Bottom;
			textBlock2.Margin = new Thickness(0.0, 0.0, 0.0, 2.0);
			stackPanel.Children.Add(textBlock2);
		}
		obj.Children.Add(stackPanel);
		Color c = UsageTint.For(section.Level, palette.InkAt(0.9));
		Grid grid = new Grid
		{
			Width = 150.0,
			Height = 4.0,
			HorizontalAlignment = HorizontalAlignment.Left
		};
		grid.Children.Add(new Border
		{
			CornerRadius = new CornerRadius(2.0),
			Background = Ui.Brush(palette.InkAt(0.14))
		});
		grid.Children.Add(new Border
		{
			CornerRadius = new CornerRadius(2.0),
			Background = Ui.Brush(c),
			HorizontalAlignment = HorizontalAlignment.Left,
			Width = Math.Max(4.0, 150.0 * Math.Clamp(section.Progress, 0.0, 1.0))
		});
		obj.Children.Add(grid);
		return obj;
	}
}
