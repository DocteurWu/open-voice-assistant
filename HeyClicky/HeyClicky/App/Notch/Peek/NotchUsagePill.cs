using System;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using HeyClicky.App.Billing;
using HeyClicky.App.Design;
using HeyClicky.App.Home;
using HeyClicky.App.Notch.Window;
using HeyClicky.App.UI;
using HeyClicky.Core.Billing;
using HeyClicky.Core.Notch;
using HeyClicky.Core.Telemetry;
using HeyClicky.Core.Worker;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using Windows.Foundation;
using Windows.UI;

namespace HeyClicky.App.Notch.Peek;

public sealed class NotchUsagePill : Pressable
{
	private const int LeaveGraceMilliseconds = 250;

	private readonly BillingUsageRing usage;

	private readonly INotchHost host;

	private readonly string? upgradeTitle;

	private readonly string? resetTitle;

	private readonly PlanUsageNudge? nudge;

	private Popup? popup;

	private Border? card;

	private bool pointerOnRing;

	private bool pointerOnCard;

	private int hideGeneration;

	private static readonly TimeSpan ChipCountdownInterval = TimeSpan.FromSeconds(30L);

	private DateTime loadedAt = DateTime.UtcNow;

	private int settleGeneration;

	private static readonly TimeSpan NotchSettle = TimeSpan.FromSeconds(0.5);

	public bool IsCardShown => popup?.IsOpen ?? false;

	private NotchPresenter? Presenter => host.Services.Presenter as NotchPresenter;

	public NotchUsagePill(INotchHost host, BillingUsageRing usage, string? upgradeTitle = null, string? resetTitle = null, PlanUsageNudge? nudge = null)
	{
		NotchUsagePill notchUsagePill = this;
		this.usage = usage;
		this.host = host;
		this.nudge = (((object)nudge != null && nudge.HasChip) ? nudge : null);
		this.upgradeTitle = upgradeTitle;
		this.resetTitle = resetTitle;
		base.Height = 32.0;
		base.CornerRadius = new CornerRadius(16.0);
		base.Background = Ui.Brush(NotchHomeTab.FooterPillFill(hovered: false));
		base.Tag = "notch-usage";
		FrameworkElement frameworkElement = Ring(Math.Max(0.03, usage.Progress), DS.White(0.18), UsageTint.For(usage.Level, DS.White(0.9)));
		PlanUsageNudge planUsageNudge = this.nudge;
		if ((object)planUsageNudge != null)
		{
			frameworkElement.HorizontalAlignment = HorizontalAlignment.Left;
			TextBlock textBlock = Ui.Text(CreditsUsageText.ChipText(host.Services.Billing?.State.Credits, DateTimeOffset.Now) ?? planUsageNudge.ChipText, 11.0, FontWeights.SemiBold, ChipTextColor(planUsageNudge.Level));
			textBlock.VerticalAlignment = VerticalAlignment.Center;
			textBlock.TextWrapping = TextWrapping.NoWrap;
			KeepChipCountdownCurrent(this, textBlock, () => host.Services.Billing?.State.Credits);
			base.Children.Add(new StackPanel
			{
				Orientation = Orientation.Horizontal,
				Spacing = 6.0,
				Padding = new Thickness(10.0, 0.0, 10.0, 0.0),
				VerticalAlignment = VerticalAlignment.Center,
				IsHitTestVisible = false,
				Children = 
				{
					(UIElement)frameworkElement,
					(UIElement)textBlock
				}
			});
		}
		else
		{
			base.Width = 32.0;
			base.Children.Add(frameworkElement);
		}
		base.HoverChanged += delegate(bool h)
		{
			notchUsagePill.Background = Ui.Brush(NotchHomeTab.FooterPillFill(h));
			notchUsagePill.pointerOnRing = h;
			if (h)
			{
				if (!notchUsagePill.IsCardShown)
				{
					PlanCredits planCredits = host.Services.Billing?.State.Credits;
					ClickyAnalytics.TrackUsageCardOpened("notch", planCredits?.Mode, planCredits?.UsedPercent, planCredits?.Nudge?.Level);
				}
				notchUsagePill.ShowCardWhenSettled();
				BillingStateService billingStateService = host.Services.Billing?.State;
				if (billingStateService != null && billingStateService.AuthenticatedUserId != null)
				{
					billingStateService.RefreshIfStaleAsync(TimeSpan.FromSeconds(10L));
				}
			}
			else
			{
				notchUsagePill.HideCardIfPointerIsGone();
			}
		};
		base.Click += delegate
		{
			notchUsagePill.HideCard();
			(host.Services.Presenter as NotchPresenter)?.Tabs.ShowSettings(NotchSettingsSection.Account);
		};
		base.Loaded += delegate
		{
			notchUsagePill.loadedAt = DateTime.UtcNow;
		};
		base.Unloaded += delegate
		{
			notchUsagePill.settleGeneration++;
			notchUsagePill.HideCard();
		};
		string text = CreditsUsageText.UsageName(host.Services.Billing?.State.Credits);
		string text2 = this.nudge?.ChipText;
		AutomationProperties.SetName(this, (text2 != null) ? (text + ", " + text2) : text);
		AutomationProperties.SetHelpText(this, usage.AccessibilityValue);
	}

	internal static void KeepChipCountdownCurrent(FrameworkElement chip, TextBlock words, Func<PlanCredits?> currentCredits)
	{
		DispatcherQueueTimer countdownTimer;
		if (CreditsUsageText.ChipCountsDown(currentCredits()))
		{
			countdownTimer = null;
			chip.Loaded += delegate
			{
				StartTicking();
			};
			chip.Unloaded += delegate
			{
				countdownTimer?.Stop();
				countdownTimer = null;
			};
			if (chip.IsLoaded)
			{
				StartTicking();
			}
		}
		void StartTicking()
		{
			countdownTimer?.Stop();
			UpdateWords();
			countdownTimer = chip.DispatcherQueue.CreateTimer();
			countdownTimer.Interval = ChipCountdownInterval;
			countdownTimer.IsRepeating = true;
			countdownTimer.Tick += delegate
			{
				UpdateWords();
			};
			countdownTimer.Start();
		}
		void UpdateWords()
		{
			string text = CreditsUsageText.ChipText(currentCredits(), DateTimeOffset.Now);
			if (text != null)
			{
				words.Text = text;
			}
		}
	}

	internal static Color ChipTextColor(string? level, Color? half = null)
	{
		switch (level)
		{
		case "low":
			return UsageTint.Low;
		case "almost_out":
		case "out":
			return UsageTint.AlmostOut;
		default:
			return half ?? DS.White(0.8);
		}
	}

	internal static FrameworkElement Ring(double progress, Color track, Color tint)
	{
		return Ring(progress, track, tint, 13.0, 2.5);
	}

	internal static Grid Ring(double progress, Color track, Color tint, double size, double thickness)
	{
		Grid obj = new Grid
		{
			Width = size,
			Height = size,
			HorizontalAlignment = HorizontalAlignment.Center,
			VerticalAlignment = VerticalAlignment.Center,
			IsHitTestVisible = false,
			Children = { (UIElement)new Ellipse
			{
				Stroke = Ui.Brush(track),
				StrokeThickness = thickness
			} }
		};
		double num = Math.PI * (size - thickness);
		double item = Math.Max(0.03, Math.Clamp(progress, 0.0, 1.0)) * num / thickness;
		obj.Children.Add(new Ellipse
		{
			Stroke = Ui.Brush(tint),
			StrokeThickness = thickness,
			StrokeDashCap = PenLineCap.Round,
			StrokeStartLineCap = PenLineCap.Round,
			StrokeEndLineCap = PenLineCap.Round,
			StrokeDashArray = new DoubleCollection { item, 1000.0 },
			RenderTransformOrigin = new Point(0.5, 0.5),
			RenderTransform = new RotateTransform
			{
				Angle = -90.0
			}
		});
		return obj;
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
			card = BuildCard();
		}
		if ((object)popup == null)
		{
			popup = new Popup
			{
				Child = card,
				XamlRoot = base.XamlRoot,
				ShouldConstrainToRootBounds = false
			};
		}
		Rect rect = this.BoundsIn(null);
		popup.HorizontalOffset = rect.X;
		popup.VerticalOffset = rect.Bottom + 8.0;
		if (!popup.IsOpen)
		{
			card.Opacity = 0.0;
			popup.IsOpen = true;
			PlanUsageNudge planUsageNudge = nudge;
			if ((object)planUsageNudge != null)
			{
				UsageNudgeActions.NoteShown(planUsageNudge, "chip_card");
			}
			Presenter?.SetNotchAgentPeekHeldOpen(held: true);
			Anim.Opacity(card, 1f, 0.16, Easing.EaseOut(Ui.Compositor));
		}
	}

	private async void ShowCardWhenSettled()
	{
		int generation = ++settleGeneration;
		Point? last = null;
		while (generation == settleGeneration && pointerOnRing && base.IsLoaded && (object)base.XamlRoot != null)
		{
			Point value = TransformToVisual(null).TransformPoint(new Point(0f, 0f));
			if (DateTime.UtcNow - loadedAt >= NotchSettle && last == value)
			{
				ShowCard();
				break;
			}
			last = value;
			await Task.Delay(60);
		}
	}

	public void ShowCardOnceLoaded()
	{
		pointerOnRing = true;
		if (base.IsLoaded)
		{
			ShowCard();
		}
		else
		{
			base.Loaded += ShowOnLoad;
		}
		void ShowOnLoad(object sender, RoutedEventArgs e)
		{
			base.Loaded -= ShowOnLoad;
			ShowCard();
		}
	}

	public void HideCard()
	{
		hideGeneration++;
		pointerOnRing = (pointerOnCard = false);
		Popup popup = this.popup;
		if ((object)popup != null && popup.IsOpen)
		{
			this.popup.IsOpen = false;
			Presenter?.SetNotchAgentPeekHeldOpen(held: false);
		}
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

	private Border BuildCard()
	{
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 6.0,
			Margin = new Thickness(0.0, 2.0, 0.0, 0.0)
		};
		if (upgradeTitle != null)
		{
			stackPanel.Children.Add(UpgradeButton(upgradeTitle));
		}
		if (resetTitle != null)
		{
			stackPanel.Children.Add(ResetButton(resetTitle));
		}
		Border border = UsageCard(usage, (stackPanel.Children.Count > 0) ? stackPanel : null);
		border.PointerEntered += delegate
		{
			pointerOnCard = true;
			hideGeneration++;
		};
		border.PointerExited += delegate
		{
			pointerOnCard = false;
			HideCardIfPointerIsGone();
		};
		return border;
	}

	private GelButton ResetButton(string title)
	{
		GelButton gelButton = new GelButton(title, GelAppearance.SecondaryWhite, GelButton.Sizing.Compact, 100.0);
		gelButton.Width = 150.0;
		gelButton.HorizontalAlignment = HorizontalAlignment.Left;
		gelButton.Click += async delegate
		{
			HideCard();
			Presenter?.DismissNotchAgentPeek();
			BillingUi billing = host.Services.Billing;
			if (billing != null && !billing.ShowCreditResetCard("notch_usage_card"))
			{
				await billing.StartCreditResetAsync("notch_usage_card");
			}
		};
		return gelButton;
	}

	private GelButton UpgradeButton(string title)
	{
		GelButton gelButton = new GelButton(title, GelAppearance.PrimaryBlue, GelButton.Sizing.Compact, 100.0);
		gelButton.Width = 150.0;
		gelButton.HorizontalAlignment = HorizontalAlignment.Left;
		gelButton.Click += delegate
		{
			HideCard();
			ClickyAnalytics.TrackProductEvent("notch_peek_action", null, null, new JsonObject { ["action"] = "usage_card_upgrade" });
			Presenter?.DismissNotchAgentPeek();
			PlanUsageNudge planUsageNudge = nudge;
			if ((object)planUsageNudge != null)
			{
				string ctaLabel = planUsageNudge.CtaLabel;
				if (ctaLabel != null && ctaLabel.Length > 0)
				{
					UsageNudgeActions.RunCallToAction(host.Services.Billing, planUsageNudge, "chip_card");
					return;
				}
			}
			host.Services.Billing?.ShowPaywall(PaywallSource.NotchUsageCardUpgradeButton);
		};
		return gelButton;
	}

	private static Border UsageCard(BillingUsageRing usage, FrameworkElement? upgradeButton)
	{
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 10.0
		};
		stackPanel.Children.Add(Section(usage.Agents));
		BillingUsageSection voice = usage.Voice;
		if ((object)voice != null)
		{
			stackPanel.Children.Add(new Border
			{
				Height = 1.0,
				Background = Ui.Brush(DS.White(0.12))
			});
			stackPanel.Children.Add(Section(voice));
		}
		string resetsLine = usage.ResetsLine;
		if (resetsLine != null)
		{
			stackPanel.Children.Add(Ui.Text(resetsLine, 10.5, FontWeights.Medium, HomeTheme.SecondaryText));
		}
		if ((object)upgradeButton != null)
		{
			stackPanel.Children.Add(upgradeButton);
		}
		return new Border
		{
			Padding = new Thickness(12.0, 10.0, 12.0, 10.0),
			CornerRadius = new CornerRadius(10.0),
			Background = Ui.Brush(HomeTheme.IncomingBubble),
			BorderBrush = Ui.Brush(DS.White(0.08)),
			BorderThickness = new Thickness(1.0),
			Child = stackPanel
		};
	}

	private static FrameworkElement Section(BillingUsageSection usage)
	{
		TextBlock textBlock = Ui.Text(usage.Title, 9.5, FontWeights.Bold, HomeTheme.TertiaryText);
		textBlock.CharacterSpacing = 53;
		TextBlock item = Ui.Text(usage.CountText, 15.0, FontWeights.SemiBold, HomeTheme.PrimaryText);
		StackPanel stackPanel = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Spacing = 4.0,
			Children = { (UIElement)item }
		};
		string capText = usage.CapText;
		if (capText != null)
		{
			TextBlock textBlock2 = Ui.Text(capText, 11.0, FontWeights.Medium, HomeTheme.SecondaryText);
			textBlock2.VerticalAlignment = VerticalAlignment.Bottom;
			textBlock2.Margin = new Thickness(0.0, 0.0, 0.0, 2.0);
			stackPanel.Children.Add(textBlock2);
		}
		Grid grid = new Grid
		{
			Width = 150.0,
			Height = 4.0,
			HorizontalAlignment = HorizontalAlignment.Left
		};
		grid.Children.Add(new Border
		{
			Background = Ui.Brush(DS.White(0.14))
		}.Capsule());
		grid.Children.Add(new Border
		{
			Width = Math.Max(4.0, 150.0 * usage.Progress),
			HorizontalAlignment = HorizontalAlignment.Left,
			Background = Ui.Brush(UsageTint.For(usage.Level, DS.White(0.9)))
		}.Capsule());
		return new StackPanel
		{
			Spacing = 6.0,
			Children = 
			{
				(UIElement)textBlock,
				(UIElement)stackPanel,
				(UIElement)grid
			}
		};
	}
}
