using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using HeyClicky.App.Design;
using HeyClicky.App.Ink;
using HeyClicky.App.Settings;
using HeyClicky.App.UI;
using HeyClicky.Contracts;
using HeyClicky.Core.Billing;
using HeyClicky.Core.Telemetry;
using HeyClicky.Core.Worker;
using Microsoft.UI;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Animation;
using Windows.System;
using Windows.UI;

namespace HeyClicky.App.Billing;

public sealed class BillingPlansPopup
{
	private enum CancelScreen
	{
		None,
		Flow,
		Kept,
		Cancelled
	}

	private const double CancelFlowWidth = 480.0;

	private CancelScreen cancelScreen;

	private BillingCancelOptions? cancelOptions;

	private int cancelStep = 1;

	private string? pickedReason;

	private string cancelNote = "";

	private int pauseMonths = 1;

	private string upgradeInterval = "year";

	private (string Title, string Body)? kept;

	private string? cancelledEndsAt;

	private string? cancelledPlanName;

	private int shownDotsFilled;

	private static readonly SwiftSpring DotSpring = new SwiftSpring(0.32, 0.8);

	private const string CircleRing = "\uea3a";

	private const string Area = "Billing";

	private const double ConfirmWidth = 456.0;

	private const double NewPlanWidth = 600.0;

	private readonly BillingUi billing;

	private readonly WorkerClient worker;

	private readonly bool excludeFromCapture;

	private PaywallWindow? window;

	private PaywallPalette pal = PaywallPalette.Current();

	private BillingOverview? overview;

	private string? overviewAccount;

	private bool allowsDowngrade;

	private bool openedForRunningOut;

	private string? runningOutResetAt;

	private bool showsNewPlan;

	private bool isLaunchingReset;

	private bool isComparing;

	private bool isLoading;

	private string changeInterval = "month";

	private string? busy;

	private string? errorText;

	private BillingChangePreview? preview;

	private PaywallPlansPage? plansPage;

	private BrandMark? mark;

	private int visit;

	private string? tierForTesting;

	private bool isPreview;

	private (BillingOverview? Overview, string? Account)? overviewBeforePreview;

	private string changeSource = "plans_page";

	private string? shownKey;

	private string? bannerShown;

	private string? bannerShownBefore;

	private static string CheckCircleFill => Symbol("checkmark.circle.fill", "\uec61");

	public bool IsShowing => window?.IsShowing ?? false;

	public PaywallWindow? Window => window;

	private BillingStateService State => billing.State;

	private string CurrentTier => tierForTesting ?? State.CurrentTier;

	private bool ShowsResetCard
	{
		get
		{
			if ((object)preview == null && !showsNewPlan && cancelScreen == CancelScreen.None && openedForRunningOut && !allowsDowngrade && CurrentTier == "pro")
			{
				return (object)CreditResetOffer.From(State.Credits, State.IsTeamManagedPlan, "billing_popup") != null;
			}
			return false;
		}
	}

	public event Action<string?, string?>? Finished;

	private void NoteCancelFlowClosedIfOpen()
	{
		if (cancelScreen == CancelScreen.Flow && (object)cancelOptions != null)
		{
			string text = ((cancelStep != 2) ? null : ChosenReason()?.Offer?.Kind);
			ClickyAnalytics.TrackProductEvent("setting_changed", null, null, new JsonObject
			{
				["setting"] = "billing_cancel_flow_closed",
				["value"] = ((text == null) ? "reason" : "offer"),
				["surface"] = pickedReason ?? "none",
				["offer_kind"] = text ?? "none"
			});
		}
	}

	private void ResetCancelFlow()
	{
		cancelScreen = CancelScreen.None;
		cancelOptions = null;
		cancelStep = 1;
		pickedReason = null;
		cancelNote = "";
		pauseMonths = 1;
		shownDotsFilled = 0;
		upgradeInterval = "year";
		kept = null;
		cancelledEndsAt = null;
		cancelledPlanName = null;
	}

	public async Task<string?> StartCancelAsync()
	{
		ForgetIfAccountChanged();
		string account = State.AuthenticatedUserId;
		await ReloadAsync();
		if ((object)overview == null)
		{
			return errorText ?? Strings.Billing.CouldntOpenTheCancel;
		}
		try
		{
			BillingCancelOptions billingCancelOptions = BillingCancelOptions.From(await worker.ManageBillingAsync("cancel_options")) ?? throw new InvalidOperationException("no cancel options");
			if (account != State.AuthenticatedUserId)
			{
				return null;
			}
			preview = null;
			errorText = null;
			ResetCancelFlow();
			cancelOptions = billingCancelOptions;
			cancelScreen = CancelScreen.Flow;
			Present();
			return null;
		}
		catch (Exception ex) when (!(ex is OutOfMemoryException))
		{
			Log.Warn("Billing", "billing popup: cancel options failed: " + ex.Message);
			return ServerMessageOf(ex) ?? Strings.Billing.CouldntOpenTheCancel;
		}
	}

	private BillingPopupCard CancelFlowCard()
	{
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 16.0
		};
		string text = errorText;
		if (text != null)
		{
			stackPanel.Children.Add(Banner(text, isError: true));
		}
		FrameworkElement item = cancelScreen switch
		{
			CancelScreen.Kept => KeptScreen(), 
			CancelScreen.Cancelled => CancelledScreen(), 
			_ => ((object)cancelOptions != null && (object)overview != null) ? ((cancelStep != 2 || (object)ChosenReason()?.Offer == null) ? ReasonStep(cancelOptions) : OfferStep(overview, cancelOptions, ChosenReason())) : LoadingRow(Strings.Billing.OneMoment), 
		};
		stackPanel.Children.Add(item);
		return new BillingPopupCard(CancelFlowHeader(), stackPanel);
	}

	private BillingCancelReasonWithOffer? ChosenReason()
	{
		return cancelOptions?.ReasonsWithOffers.FirstOrDefault((BillingCancelReasonWithOffer r) => r.Value == pickedReason);
	}

	private FrameworkElement CancelFlowHeader()
	{
		Grid grid = new Grid
		{
			MinHeight = 24.0
		};
		int num = ((cancelScreen != CancelScreen.Flow) ? 2 : ((cancelStep != 2 || (object)ChosenReason()?.Offer == null) ? 1 : 2));
		FrameworkElement frameworkElement = StepDots(num, shownDotsFilled);
		shownDotsFilled = num;
		frameworkElement.HorizontalAlignment = HorizontalAlignment.Center;
		frameworkElement.VerticalAlignment = VerticalAlignment.Center;
		grid.Children.Add(frameworkElement);
		if (cancelScreen == CancelScreen.Flow && num == 2)
		{
			FrameworkElement frameworkElement2 = BackButton(Strings.Common.Back, delegate
			{
				if (busy == null)
				{
					ClickyAnalytics.TrackProductEvent("setting_changed", null, null, new JsonObject
					{
						["setting"] = "billing_cancel_back",
						["value"] = ChosenReason()?.Offer?.Kind ?? "none",
						["surface"] = pickedReason ?? "none"
					});
					cancelStep = 1;
					errorText = null;
					Present();
				}
			});
			frameworkElement2.HorizontalAlignment = HorizontalAlignment.Left;
			frameworkElement2.VerticalAlignment = VerticalAlignment.Center;
			grid.Children.Add(frameworkElement2);
		}
		GelIconButton gelIconButton = PaywallV3Parts.CloseButton(pal, Close);
		gelIconButton.HorizontalAlignment = HorizontalAlignment.Right;
		gelIconButton.VerticalAlignment = VerticalAlignment.Center;
		grid.Children.Add(gelIconButton);
		return grid;
	}

	private static FrameworkElement StepDots(int filledCount, int fromFilledCount = 0)
	{
		StackPanel stackPanel = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Spacing = 7.0
		};
		bool flag = fromFilledCount > 0 && fromFilledCount != filledCount && !Anim.Instant && !Anim.ReduceMotion;
		for (int i = 0; i < 2; i++)
		{
			bool flag2 = i < filledCount;
			double num = ((i == filledCount - 1) ? 22 : 6);
			double num2 = (flag2 ? 1.0 : 0.3);
			Grid grid = new Grid
			{
				Width = num,
				Height = 6.0,
				Opacity = num2
			};
			grid.Children.Add(new GelSurface((!flag2) ? GelAppearance.SecondaryWhite : GelAppearance.PrimaryBlue, 3.0));
			stackPanel.Children.Add(grid);
			if (!flag)
			{
				continue;
			}
			double num3 = ((i == fromFilledCount - 1) ? 22 : 6);
			double num4 = ((i < fromFilledCount) ? 1.0 : 0.3);
			if (Math.Abs(num4 - num2) > 0.01)
			{
				grid.Opacity = num4;
				Anim.OpacitySpring(grid, (float)num2, DotSpring);
			}
			if (Math.Abs(num3 - num) > 0.5)
			{
				DoubleAnimation doubleAnimation = new DoubleAnimation
				{
					From = num3,
					To = num,
					EnableDependentAnimation = true,
					Duration = TimeSpan.FromSeconds(0.36),
					EasingFunction = new ExponentialEase
					{
						Exponent = 5.0,
						EasingMode = EasingMode.EaseOut
					}
				};
				Storyboard.SetTarget(doubleAnimation, grid);
				Storyboard.SetTargetProperty(doubleAnimation, "Width");
				Storyboard storyboard = new Storyboard
				{
					Children = { (Timeline)doubleAnimation }
				};
				grid.Loaded += delegate
				{
					storyboard.Begin();
				};
			}
		}
		AutomationProperties.SetName(stackPanel, Strings.Billing.StepOf2(filledCount));
		return stackPanel;
	}

	private FrameworkElement ReasonStep(BillingCancelOptions options)
	{
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 24.0
		};
		stackPanel.Children.Add(StepHeading(null, Strings.Billing.WhyAreYouCancelling, Strings.Billing.PickTheClosestOne));
		StackPanel stackPanel2 = new StackPanel
		{
			Spacing = 8.0
		};
		foreach (BillingCancelReasonWithOffer reasonsWithOffer in options.ReasonsWithOffers)
		{
			stackPanel2.Children.Add(ReasonRow(reasonsWithOffer));
		}
		stackPanel.Children.Add(stackPanel2);
		BillingCancelReasonWithOffer billingCancelReasonWithOffer = ChosenReason();
		bool flag = (object)billingCancelReasonWithOffer != null && (object)billingCancelReasonWithOffer.Offer == null;
		GelButton gelButton = LargeButton(BillingCancelFlow.ReasonStepButtonTitle(billingCancelReasonWithOffer, busy == "cancel"), flag ? GelAppearance.SecondaryOutline : GelAppearance.PrimaryBlue, ContinueFromReason);
		gelButton.IsEnabledGel = (object)billingCancelReasonWithOffer != null && busy == null;
		FrameworkElement frameworkElement = TextLink(Strings.Billing.SkipJustCancel, delegate
		{
			if (busy == null)
			{
				CancelPlanAsync(null, "");
			}
		});
		frameworkElement.HorizontalAlignment = HorizontalAlignment.Center;
		stackPanel.Children.Add(new StackPanel
		{
			Spacing = 12.0,
			Children = 
			{
				(UIElement)gelButton,
				(UIElement)frameworkElement
			}
		});
		return stackPanel;
	}

	private void ContinueFromReason()
	{
		if (busy != null)
		{
			return;
		}
		BillingCancelReasonWithOffer billingCancelReasonWithOffer = ChosenReason();
		if ((object)billingCancelReasonWithOffer != null)
		{
			BillingCancelReasonOffer offer = billingCancelReasonWithOffer.Offer;
			if ((object)offer != null)
			{
				ClickyAnalytics.TrackProductEvent("setting_changed", null, null, new JsonObject
				{
					["setting"] = "billing_cancel_offer_shown",
					["value"] = offer.Kind,
					["surface"] = billingCancelReasonWithOffer.Value
				});
				upgradeInterval = "year";
				cancelStep = 2;
				Present();
			}
			else
			{
				CancelPlanAsync(billingCancelReasonWithOffer.Value, "");
			}
		}
	}

	private FrameworkElement ReasonRow(BillingCancelReasonWithOffer reason)
	{
		bool picked = pickedReason == reason.Value;
		Pressable row = new Pressable
		{
			CornerRadius = new CornerRadius(14.0),
			Padding = new Thickness(14.0, 11.0, 14.0, 11.0)
		};
		Grid grid = new Grid
		{
			ColumnSpacing = 11.0
		};
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(18.0)
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition());
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		TextBlock textBlock = Icons.Glyph(ReasonGlyph(reason.Value), 12.0, pal.Accent);
		textBlock.FontWeight = FontWeights.SemiBold;
		textBlock.HorizontalAlignment = HorizontalAlignment.Center;
		textBlock.VerticalAlignment = VerticalAlignment.Center;
		grid.Children.Add(textBlock);
		TextBlock textBlock2 = Ui.Text(reason.Label, 13.5, FontWeights.SemiBold, pal.Primary, TextAlignment.Left, 0, wrap: true);
		textBlock2.VerticalAlignment = VerticalAlignment.Center;
		Grid.SetColumn(textBlock2, 1);
		grid.Children.Add(textBlock2);
		TextBlock textBlock3 = Icons.Glyph(picked ? CheckCircleFill : "\uea3a", 15.0, picked ? pal.Accent : pal.Primary.WithAlpha(0.22));
		textBlock3.FontWeight = FontWeights.SemiBold;
		textBlock3.VerticalAlignment = VerticalAlignment.Center;
		Grid.SetColumn(textBlock3, 2);
		grid.Children.Add(textBlock3);
		row.Children.Add(grid);
		Paint(hovered: false);
		row.HoverChanged += Paint;
		row.WithPressScale();
		row.Click += delegate
		{
			if (busy == null)
			{
				pickedReason = reason.Value;
				pauseMonths = 1;
				cancelNote = "";
				Present();
			}
		};
		AutomationProperties.SetName(row, reason.Label);
		if (picked)
		{
			AutomationProperties.SetItemStatus(row, Strings.Notch.Selected);
		}
		return row;
		void Paint(bool hovered)
		{
			row.Background = Ui.Brush(picked ? pal.FeaturedPlanCardSurface : Faded(pal.PlanCardSurface, hovered ? 1.0 : 0.7));
			row.BorderBrush = Ui.Brush(picked ? pal.Accent : pal.BenefitBorder);
			row.BorderThickness = new Thickness(picked ? 1.5 : 0.5);
		}
	}

	private static string ReasonGlyph(string reason)
	{
		return reason switch
		{
			"too_expensive" => Symbol("tag", "\ue8ec"), 
			"not_using" => Symbol("moon", "\ue708"), 
			"running_out" => "\ueba2", 
			"doesnt_work" => Symbol("exclamationmark.triangle", "\ue7ba"), 
			"switching_tools" => "\ue8ab", 
			"temporary" => Symbol("flag", "\ue7c1"), 
			_ => Symbol("ellipsis", "\ue712"), 
		};
	}

	private static string Symbol(string name, string fallback)
	{
		return ClickyInkIcon.Resolve(name)?.ToString() ?? fallback;
	}

	private static Color Faded(Color color, double factor)
	{
		return Color.FromArgb((byte)Math.Round((double)(int)color.A * factor), color.R, color.G, color.B);
	}

	private FrameworkElement OfferStep(BillingOverview current, BillingCancelOptions options, BillingCancelReasonWithOffer chosen)
	{
		BillingCancelReasonOffer offer = chosen.Offer;
		string reason = chosen.Value;
		BillingUpgradeOfferPrices billingUpgradeOfferPrices = BillingUpgradeOfferPrices.From(offer, current, State.Plan?.Pricing);
		(string, string)? upgradeDisplay = billingUpgradeOfferPrices?.DisplayFor(upgradeInterval);
		BillingCancelOfferPresentation presentation = BillingCancelOfferPresentation.For(offer, reason, current, options, pauseMonths, upgradeDisplay);
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 20.0
		};
		stackPanel.Children.Add(StepHeading(chosen.Label, presentation.Title, presentation.Body));
		if ((object)billingUpgradeOfferPrices != null && billingUpgradeOfferPrices.OffersBothIntervals)
		{
			BillingUpgradeOfferPrices billingUpgradeOfferPrices2 = billingUpgradeOfferPrices;
			FrameworkElement frameworkElement = PaywallV3Parts.IntervalSwitch(pal, upgradeInterval, billingUpgradeOfferPrices2.SavingsLabel, delegate(string interval)
			{
				if (!(upgradeInterval == interval))
				{
					upgradeInterval = interval;
					ClickyAnalytics.TrackProductEvent("setting_changed", null, null, new JsonObject
					{
						["setting"] = "billing_cancel_upgrade_interval",
						["value"] = interval
					});
					Present();
				}
			});
			frameworkElement.HorizontalAlignment = HorizontalAlignment.Left;
			stackPanel.Children.Add(frameworkElement);
		}
		(string, string, string)? box = presentation.Box;
		if (box.HasValue)
		{
			(string, string, string) valueOrDefault = box.GetValueOrDefault();
			stackPanel.Children.Add(OfferBox(valueOrDefault.Item1, valueOrDefault.Item2, valueOrDefault.Item3));
		}
		if (offer.Kind == "pause")
		{
			IReadOnlyList<int> monthsOptions = offer.MonthsOptions;
			if (monthsOptions != null && monthsOptions.Count > 1)
			{
				StackPanel stackPanel2 = new StackPanel
				{
					Orientation = Orientation.Horizontal,
					Spacing = 6.0
				};
				foreach (int monthCount in monthsOptions)
				{
					stackPanel2.Children.Add(Chip(Strings.Common.MonthsPlural(monthCount), pauseMonths == monthCount, delegate
					{
						pauseMonths = monthCount;
						Present();
					}));
				}
				stackPanel.Children.Add(stackPanel2);
			}
		}
		GelButton accept = null;
		GelButton cancel = null;
		string textHint = presentation.TextHint;
		if (textHint != null)
		{
			stackPanel.Children.Add(NoteField(textHint, delegate
			{
				if (!(offer.Kind != "note") && (object)accept != null && (object)cancel != null)
				{
					bool flag2 = cancelNote.Trim().Length == 0;
					bool flag3 = BillingCancelFlow.IsOptionalNote(reason);
					accept.Title = ((flag3 && flag2) ? Strings.Billing.KeepMyPlan : presentation.AcceptLabel);
					cancel.Title = ((flag3 && flag2) ? Strings.Billing.CancelPlan : presentation.CancelLabel);
					accept.IsEnabledGel = busy == null && (flag3 || !flag2);
				}
			}));
			if (offer.Kind == "note")
			{
				stackPanel.Children.Add(Ui.Text(Strings.Billing.FarzaAndTeamRead, 11.5, FontWeights.Medium, pal.Primary.WithAlpha(0.5), TextAlignment.Left, 0, wrap: true));
			}
		}
		bool flag = BillingCancelFlow.IsUnsentOptionalNote(offer, reason, cancelNote);
		accept = LargeButton(busy switch
		{
			"offer" => Strings.Common.Applying, 
			"pause" => Strings.Billing.Pausing, 
			"preview" => Strings.Billing.OneMoment, 
			_ => flag ? Strings.Billing.KeepMyPlan : presentation.AcceptLabel, 
		}, GelAppearance.PrimaryBlue, delegate
		{
			AcceptOfferAsync(offer, reason, current);
		});
		accept.IsEnabledGel = busy == null && (!(offer.Kind == "note") || cancelNote.Trim().Length != 0 || BillingCancelFlow.IsOptionalNote(reason));
		cancel = LargeButton((busy == "cancel") ? Strings.Billing.Cancelling : (flag ? Strings.Billing.CancelPlan : presentation.CancelLabel), GelAppearance.SecondaryOutline, delegate
		{
			SendNoteThenCancelAsync(offer, reason);
		});
		stackPanel.Children.Add(new StackPanel
		{
			Spacing = 10.0,
			Margin = new Thickness(0.0, 4.0, 0.0, 0.0),
			Children = 
			{
				(UIElement)accept,
				(UIElement)cancel
			}
		});
		return stackPanel;
	}

	private FrameworkElement OfferBox(string title, string price, string line)
	{
		Grid grid = new Grid
		{
			ColumnSpacing = 12.0
		};
		grid.ColumnDefinitions.Add(new ColumnDefinition());
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		grid.Children.Add(Ui.Text(title, 17.0, FontWeights.Bold, pal.Primary, TextAlignment.Left, 0, wrap: true));
		if (price.Length > 0)
		{
			TextBlock textBlock = Ui.Text(price, 13.0, FontWeights.Bold, pal.Accent);
			textBlock.VerticalAlignment = VerticalAlignment.Bottom;
			textBlock.Margin = new Thickness(0.0, 0.0, 0.0, 2.0);
			Grid.SetColumn(textBlock, 1);
			grid.Children.Add(textBlock);
		}
		TextBlock textBlock2 = Ui.Text(line, 12.0, FontWeights.Medium, pal.Primary.WithAlpha(0.6), TextAlignment.Left, 0, wrap: true);
		textBlock2.LineHeight = 17.0;
		return new Border
		{
			Child = new StackPanel
			{
				Spacing = 8.0,
				Children = 
				{
					(UIElement)grid,
					(UIElement)textBlock2
				}
			},
			Padding = new Thickness(18.0, 16.0, 18.0, 16.0),
			CornerRadius = new CornerRadius(14.0),
			Background = Ui.Brush(pal.FeaturedPlanCardSurface),
			BorderBrush = Ui.Brush(pal.Accent),
			BorderThickness = new Thickness(1.0)
		};
	}

	private FrameworkElement Chip(string label, bool selected, Action pick)
	{
		Pressable chip = new Pressable
		{
			CornerRadius = new CornerRadius(100.0)
		};
		GelSurface gel = null;
		if (selected)
		{
			gel = new GelSurface(GelAppearance.PrimaryBlue, 100.0);
			chip.Children.Add(gel);
		}
		else
		{
			chip.Background = Ui.Brush(pal.Primary.WithAlpha(0.07));
		}
		TextBlock textBlock = Ui.Text(label, 11.5, FontWeights.SemiBold, selected ? Colors.Black : pal.Secondary);
		textBlock.Margin = new Thickness(13.0, 6.0, 13.0, 6.0);
		chip.Children.Add(textBlock);
		chip.HoverChanged += delegate(bool hovered)
		{
			if ((object)gel != null)
			{
				gel.Hovered = hovered;
			}
			else
			{
				chip.Background = Ui.Brush(pal.Primary.WithAlpha(hovered ? 0.13 : 0.07));
			}
		};
		chip.Click += delegate
		{
			if (busy == null)
			{
				pick();
			}
		};
		AutomationProperties.SetName(chip, label);
		return chip;
	}

	private FrameworkElement NoteField(string hint, Action changed)
	{
		TextBox field = new TextBox
		{
			TextReadingOrder = TextReadingOrder.DetectFromContent,
			PlaceholderText = hint,
			Text = cancelNote,
			AcceptsReturn = true,
			TextWrapping = TextWrapping.Wrap,
			MaxLength = 500,
			FontSize = 13.0,
			FontWeight = FontWeights.Medium,
			FontFamily = DS.Fonts.Text,
			Padding = new Thickness(12.0, 10.0, 12.0, 10.0),
			MinHeight = 74.0,
			MaxHeight = 112.0,
			CornerRadius = new CornerRadius(12.0),
			BorderThickness = new Thickness(1.0),
			IsSpellCheckEnabled = true,
			IsTextScaleFactorEnabled = false,
			Foreground = Ui.Brush(pal.Primary)
		};
		ResourceDictionary resources = field.Resources;
		string[] array = new string[3] { "TextControlBackground", "TextControlBackgroundPointerOver", "TextControlBackgroundFocused" };
		foreach (string key in array)
		{
			resources[key] = Ui.Brush(pal.Primary.WithAlpha(0.06));
		}
		array = new string[2] { "TextControlBorderBrush", "TextControlBorderBrushPointerOver" };
		foreach (string key2 in array)
		{
			resources[key2] = Ui.Brush(pal.Primary.WithAlpha(0.14));
		}
		resources["TextControlBorderBrushFocused"] = Ui.Brush(pal.Primary.WithAlpha(0.28));
		resources["TextControlBorderThemeThicknessFocused"] = new Thickness(1.0);
		array = new string[3] { "TextControlForeground", "TextControlForegroundPointerOver", "TextControlForegroundFocused" };
		foreach (string key3 in array)
		{
			resources[key3] = Ui.Brush(pal.Primary);
		}
		object obj = (resources["TextControlPlaceholderForegroundFocused"] = Ui.Brush(pal.Primary.WithAlpha(0.4)));
		object value = (resources["TextControlPlaceholderForegroundPointerOver"] = obj);
		resources["TextControlPlaceholderForeground"] = value;
		field.TextChanged += delegate
		{
			cancelNote = field.Text;
			changed();
		};
		return field;
	}

	private FrameworkElement StepHeading(string? eyebrow, string title, string? line)
	{
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 6.0
		};
		if (eyebrow != null)
		{
			TextBlock textBlock = Ui.Text(eyebrow.ToUpper(CultureInfo.CurrentCulture), 10.5, FontWeights.Bold, pal.Secondary);
			textBlock.CharacterSpacing = PaywallV3Parts.Kerning(0.5, 10.5);
			stackPanel.Children.Add(textBlock);
		}
		stackPanel.Children.Add(Ui.Text(title, 20.0, FontWeights.Bold, pal.Primary, TextAlignment.Left, 0, wrap: true));
		if (line != null && line.Length > 0)
		{
			TextBlock textBlock2 = Ui.Text(line, 12.5, FontWeights.Normal, pal.Secondary, TextAlignment.Left, 0, wrap: true);
			textBlock2.LineHeight = 18.0;
			stackPanel.Children.Add(textBlock2);
		}
		return stackPanel;
	}

	private GelButton LargeButton(string title, GelAppearance appearance, Action press)
	{
		Color? outlineInk = (pal.IsDark ? ((Color?)null) : new Color?(DS.Black(0.7)));
		GelButton gelButton = new GelButton(title, appearance, GelButton.Sizing.Large, 100.0, null, null, null, outlineInk);
		gelButton.HorizontalAlignment = HorizontalAlignment.Stretch;
		gelButton.IsEnabledGel = busy == null;
		gelButton.Click += delegate
		{
			if (busy == null)
			{
				press();
			}
		};
		return gelButton;
	}

	private FrameworkElement KeptScreen()
	{
		(string Title, string Body) obj = kept ?? (Strings.Billing.GladYoureStaying, Strings.Billing.YourPlanStaysAs);
		string item = obj.Title;
		string item2 = obj.Body;
		GelButton gelButton = LargeButton(Strings.Billing.BackToHeyclicky, GelAppearance.PrimaryBlue, Close);
		gelButton.HorizontalAlignment = HorizontalAlignment.Center;
		gelButton.Width = 240.0;
		return EndScreen(item, item2, gelButton);
	}

	private FrameworkElement CancelledScreen()
	{
		GelButton item = LargeButton((busy == "resume") ? Strings.Common.KeepingIt : Strings.Billing.KeepMyPlanAfter, GelAppearance.SecondaryWhite, delegate
		{
			ResumeAsync();
		});
		GelButton gelButton = LargeButton(Strings.Common.Done, GelAppearance.PrimaryBlue, Close);
		Grid grid = new Grid
		{
			ColumnSpacing = 10.0,
			MaxWidth = 480.0
		};
		grid.ColumnDefinitions.Add(new ColumnDefinition());
		grid.ColumnDefinitions.Add(new ColumnDefinition());
		Grid.SetColumn(gelButton, 1);
		grid.Children.Add(item);
		grid.Children.Add(gelButton);
		string message = BillingCancelFlow.CancelledMessage(cancelledEndsAt, cancelledPlanName ?? overview?.Plan.Name ?? Strings.Billing.YourPlan);
		return EndScreen(Strings.Billing.YourPlanIsCancelled, message, grid);
	}

	private FrameworkElement EndScreen(string title, string message, FrameworkElement buttons)
	{
		BrandMark brandMark = BillingPageParts.BlinkingMark(76.0, pal.Primary, 1.1);
		brandMark.HorizontalAlignment = HorizontalAlignment.Center;
		brandMark.Margin = new Thickness(0.0, 20.0, 0.0, 10.0);
		TextBlock item = Ui.Text(title, 24.0, FontWeights.ExtraBold, pal.Primary, TextAlignment.Center, 0, wrap: true);
		TextBlock textBlock = Ui.Text(message, 13.5, FontWeights.Medium, pal.Primary.WithAlpha(0.65), TextAlignment.Center, 0, wrap: true);
		textBlock.MaxWidth = 440.0;
		textBlock.LineHeight = 20.0;
		buttons.Margin = new Thickness(0.0, 8.0, 0.0, 0.0);
		return new StackPanel
		{
			Spacing = 14.0,
			Padding = new Thickness(0.0, 0.0, 0.0, 8.0),
			HorizontalAlignment = HorizontalAlignment.Stretch,
			Children = 
			{
				(UIElement)brandMark,
				(UIElement)item,
				(UIElement)textBlock,
				(UIElement)buttons
			}
		};
	}

	private async Task CancelPlanAsync(string? reason, string comment)
	{
		await RunAsync("cancel", async delegate
		{
			JsonObject jsonObject = new JsonObject();
			if (reason != null)
			{
				jsonObject["reason"] = reason;
			}
			string text = comment.Trim();
			if (text != null && text.Length > 0)
			{
				jsonObject["comment"] = text;
			}
			JsonObject jsonObject2 = await worker.ManageBillingAsync("cancel", jsonObject);
			ClickyAnalytics.TrackProductEvent("setting_changed", null, null, new JsonObject
			{
				["setting"] = "billing_plan_canceled",
				["value"] = reason ?? "none",
				["surface"] = "billing_page"
			});
			cancelledEndsAt = ((jsonObject2 == null) ? null : BillingJson.Str(jsonObject2, "ends_at"));
			cancelledPlanName = overview?.Plan.Name;
			cancelScreen = CancelScreen.Cancelled;
			await AfterPlanChangedAsync();
		});
	}

	private async Task SendNoteThenCancelAsync(BillingCancelReasonOffer offer, string reason)
	{
		string comment = cancelNote;
		if ((offer.Kind == "note" || reason == "switching_tools") && comment.Trim().Length > 0)
		{
			await SendNoteAsync(reason, comment);
		}
		await CancelPlanAsync(reason, comment);
	}

	private async Task AcceptOfferAsync(BillingCancelReasonOffer offer, string reason, BillingOverview current)
	{
		if (busy != null)
		{
			return;
		}
		ClickyAnalytics.TrackProductEvent("setting_changed", null, null, new JsonObject
		{
			["setting"] = "billing_cancel_offer_taken",
			["value"] = (BillingCancelFlow.IsUnsentOptionalNote(offer, reason, cancelNote) ? "keep_without_note" : offer.Kind),
			["surface"] = reason
		});
		string startedAccount = State.AuthenticatedUserId;
		int startedVisit = visit;
		string note = cancelNote;
		if (reason == "switching_tools" && note.Trim().Length > 0)
		{
			await SendNoteAsync(reason, note);
		}
		string kind = offer.Kind;
		if (kind == null)
		{
			return;
		}
		string plan;
		string interval;
		BillingChangeOption billingChangeOption;
		switch (kind.Length)
		{
		case 5:
			switch (kind[0])
			{
			case 'p':
				if (kind == "pause")
				{
					await RunAsync("pause", async delegate
					{
						JsonObject jsonObject = await worker.ManageBillingAsync("accept_offer", new JsonObject
						{
							["offer"] = "pause",
							["months"] = pauseMonths,
							["reason"] = reason
						});
						ShowKept(BillingCancelFlow.PauseKept((jsonObject == null) ? null : BillingJson.Str(jsonObject, "paused_until")));
						await AfterPlanChangedAsync();
					});
				}
				break;
			case 'r':
			{
				if (!(kind == "reset"))
				{
					break;
				}
				PlanCredits? credits = State.Credits;
				bool isFree = (object)credits != null && credits.FreeResets > 0;
				busy = "offer";
				Present();
				string text = await billing.StartCreditResetAsync("cancel_flow", tucksAway: false);
				if (StillOpen())
				{
					busy = null;
					if (text != null)
					{
						errorText = text;
						Present();
					}
					else
					{
						ShowKept((Title: isFree ? Strings.Billing.YourUsageIsBack : Strings.Billing.FinishTheResetIn, Body: isFree ? Strings.Billing.YourPlanStaysAsItIsEnjoyThe : Strings.Billing.OnceItsPaidThis));
						Present();
					}
				}
				break;
			}
			case 'e':
				if (kind == "email")
				{
					billing.EmailForMoreUsage(offer.Email ?? "hi@heyclicky.com", "cancel_flow");
					if (StillOpen())
					{
						ShowKept((Title: Strings.Billing.EmailOpened, Body: Strings.Billing.YourPlanStaysAsItIs));
						Present();
					}
				}
				break;
			}
			break;
		case 8:
			if (!(kind == "discount"))
			{
				break;
			}
			await RunAsync("offer", async delegate
			{
				JsonObject jsonObject = await worker.ManageBillingAsync("accept_offer");
				int? obj;
				if (jsonObject != null)
				{
					int num = (int)BillingJson.Long(jsonObject, "percent_off");
					obj = ((num > 0) ? new int?(num) : ((int?)null));
				}
				else
				{
					obj = null;
				}
				int? percentOff = obj;
				int? obj2;
				if (jsonObject != null)
				{
					int num2 = (int)BillingJson.Long(jsonObject, "months");
					obj2 = ((num2 > 0) ? new int?(num2) : ((int?)null));
				}
				else
				{
					obj2 = null;
				}
				int? months = obj2;
				ShowKept(BillingCancelFlow.DiscountKept(percentOff, months, offer.PriceDisplay, offer.RegularPriceDisplay));
				await AfterPlanChangedAsync();
			});
			break;
		case 7:
			if (!(kind == "upgrade"))
			{
				break;
			}
			goto IL_03e5;
		case 11:
			if (!(kind == "move_to_pro"))
			{
				break;
			}
			goto IL_03e5;
		case 12:
			if (!(kind == "move_to_mini"))
			{
				break;
			}
			goto IL_03e5;
		case 4:
			if (!(kind == "note"))
			{
				break;
			}
			if (note.Trim().Length == 0)
			{
				ShowKept((Title: Strings.Billing.GladYoureStaying, Body: Strings.Billing.YourPlanStaysAs));
			}
			else
			{
				await SendNoteAsync(reason, note);
				if (!StillOpen())
				{
					break;
				}
				ShowKept((Title: Strings.Billing.ThanksWeGotIt, Body: Strings.Billing.FarzaAndTeamWill));
			}
			Present();
			break;
		case 6:
		case 9:
		case 10:
			break;
			IL_03e5:
			plan = offer.Plan ?? ((offer.Kind == "move_to_mini") ? "mini" : "pro");
			interval = ((!(offer.Kind == "upgrade")) ? (offer.Interval ?? "month") : (BillingUpgradeOfferPrices.From(offer, current, State.Plan?.Pricing)?.IntervalFor(upgradeInterval) ?? offer.Interval ?? "month"));
			billingChangeOption = current.ChangeOptions.FirstOrDefault((BillingChangeOption o) => o.Plan == plan && o.Interval == interval && !o.Current);
			if ((object)billingChangeOption == null)
			{
				ShowPlans(allowsDowngrade: true);
				break;
			}
			await PreviewAsync(billingChangeOption, "cancel_flow");
			if ((object)preview != null)
			{
				ResetCancelFlow();
			}
			break;
		}
		bool StillOpen()
		{
			if (visit == startedVisit && startedAccount == State.AuthenticatedUserId)
			{
				return IsShowing;
			}
			return false;
		}
	}

	private async Task ResumeAsync()
	{
		await RunAsync("resume", async delegate
		{
			await worker.ManageBillingAsync("resume");
			ClickyAnalytics.TrackProductEvent("setting_changed", null, null, new JsonObject
			{
				["setting"] = "billing_plan_resumed",
				["value"] = overview?.Plan.Tier ?? "unknown",
				["surface"] = "cancelled_screen"
			});
			ShowKept((Title: Strings.Billing.YoureStayingOn(cancelledPlanName ?? overview?.Plan.Name), Body: Strings.Billing.YourPlanKeepsRenewing));
			await AfterPlanChangedAsync();
		});
	}

	private async Task SendNoteAsync(string? reason, string comment)
	{
		string text = comment.Trim();
		if (text.Length == 0)
		{
			return;
		}
		JsonObject jsonObject = new JsonObject { ["comment"] = text };
		if (reason != null)
		{
			jsonObject["reason"] = reason;
		}
		try
		{
			await worker.ManageBillingAsync("send_note", jsonObject);
		}
		catch (Exception ex) when (!(ex is OutOfMemoryException))
		{
			Log.Warn("Billing", "billing popup: send_note failed: " + ex.Message);
		}
	}

	private void ShowKept((string Title, string Body) outcome)
	{
		kept = outcome;
		cancelScreen = CancelScreen.Kept;
	}

	private async Task AfterPlanChangedAsync()
	{
		this.Finished?.Invoke(null, null);
		await ReloadAsync();
		await State.RefreshAsync();
	}

	public BillingPlansPopup(BillingUi billing, WorkerClient worker, bool excludeFromCapture)
	{
		this.billing = billing;
		this.worker = worker;
		this.excludeFromCapture = excludeFromCapture;
	}

	public void ShowPlans(bool allowsDowngrade, bool openedForRunningOut = false, string? runningOutResetAt = null)
	{
		ForgetIfAccountChanged();
		this.allowsDowngrade = allowsDowngrade;
		this.openedForRunningOut = openedForRunningOut;
		this.runningOutResetAt = (openedForRunningOut ? runningOutResetAt : null);
		showsNewPlan = false;
		errorText = null;
		preview = null;
		isComparing = false;
		ResetCancelFlow();
		bool flag = overview?.ChangeOptions.Any((BillingChangeOption o) => o.Interval == "year") ?? (State.Plan?.ProYearlyAvailable == true);
		changeInterval = (flag ? "year" : "month");
		isLoading = (object)overview == null;
		Present();
		ReloadAsync();
	}

	public async Task OpenChangeAsync(string plan, string interval)
	{
		ForgetIfAccountChanged();
		errorText = null;
		await ReloadAsync();
		BillingOverview billingOverview = overview;
		if ((object)billingOverview == null || !billingOverview.HasPersonalPlan || billingOverview.Plan.Cancelling || billingOverview.Plan.NeedsPayment)
		{
			Log.Info("Billing", $"plan change not offered (plan={plan} interval={interval})");
			return;
		}
		changeInterval = interval;
		BillingChangeOption billingChangeOption = billingOverview.ChangeOptions.FirstOrDefault((BillingChangeOption o) => o.Plan == plan && o.Interval == interval);
		if ((object)billingChangeOption != null && !billingChangeOption.Current)
		{
			allowsDowngrade = false;
			openedForRunningOut = false;
			await PreviewAsync(billingChangeOption, "paywall");
		}
		else
		{
			ShowPlans(allowsDowngrade: false);
		}
	}

	public void Close()
	{
		if ((object)window == null || !window.IsShowing)
		{
			return;
		}
		NoteCancelFlowClosedIfOpen();
		bool num = (object)preview == null && openedForRunningOut && !ShowsResetCard;
		visit++;
		tierForTesting = null;
		EndPreviewIfAny();
		window.Dismiss();
		plansPage = null;
		preview = null;
		busy = null;
		mark = null;
		showsNewPlan = false;
		isLaunchingReset = false;
		ResetCancelFlow();
		shownKey = null;
		if (num)
		{
			Microsoft.UI.Dispatching.DispatcherQueueTimer dispatcherQueueTimer = Microsoft.UI.Dispatching.DispatcherQueue.GetForCurrentThread().CreateTimer().Rooted();
			dispatcherQueueTimer.Interval = TimeSpan.FromSeconds(0.4);
			dispatcherQueueTimer.IsRepeating = false;
			dispatcherQueueTimer.Tick += delegate
			{
				billing.OfferResetAfterUpgradeClosedUnpaid();
			};
			dispatcherQueueTimer.Start();
		}
	}

	public void ForgetIfAccountChanged()
	{
		if (overviewAccount != null && !(overviewAccount == State.AuthenticatedUserId))
		{
			overview = null;
			overviewAccount = null;
			errorText = null;
			if (IsShowing)
			{
				Close();
			}
		}
	}

	public void PreviewScreen(bool confirmingSwitch)
	{
		if (confirmingSwitch)
		{
			PreviewConfirmSwitch(BillingConfirmSwitchPreview.ProMonthlyToMaxMonthly);
			return;
		}
		InstallPreviewOverview("pro", yearly: false);
		showsNewPlan = true;
		preview = null;
		Present();
	}

	public void PreviewConfirmSwitch(BillingConfirmSwitchPreview move)
	{
		string renewsAt = InstallPreviewOverview(BillingConfirmSwitchPreviews.FromTier(move), BillingConfirmSwitchPreviews.FromYearly(move));
		showsNewPlan = false;
		changeInterval = overview?.Plan.Interval ?? "month";
		preview = BillingConfirmSwitchPreviews.Preview(move, renewsAt, DateTimeOffset.UtcNow);
		Present();
	}

	private string InstallPreviewOverview(string tier, bool yearly)
	{
		if (!isPreview)
		{
			overviewBeforePreview = (overview, overviewAccount);
		}
		isPreview = true;
		tierForTesting = tier;
		(BillingOverview Overview, string RenewsAt) tuple = BillingConfirmSwitchPreviews.Overview(tier, yearly, DateTimeOffset.UtcNow);
		BillingOverview item = tuple.Overview;
		string item2 = tuple.RenewsAt;
		overview = item;
		overviewAccount = State.AuthenticatedUserId;
		errorText = null;
		isLoading = false;
		busy = null;
		ResetCancelFlow();
		allowsDowngrade = false;
		openedForRunningOut = false;
		runningOutResetAt = null;
		changeInterval = "month";
		return item2;
	}

	private void EndPreviewIfAny()
	{
		if (isPreview)
		{
			isPreview = false;
			(BillingOverview, string)? tuple = overviewBeforePreview;
			if (tuple.HasValue)
			{
				(overview, overviewAccount) = tuple.GetValueOrDefault();
			}
			overviewBeforePreview = null;
		}
	}

	private async Task ReloadAsync()
	{
		if (isPreview)
		{
			EndPreviewIfAny();
			tierForTesting = null;
		}
		string account = State.AuthenticatedUserId;
		isLoading = (object)overview == null;
		try
		{
			BillingOverview billingOverview = BillingOverview.From(await worker.ManageBillingAsync("overview"));
			if (account != State.AuthenticatedUserId)
			{
				return;
			}
			if ((object)billingOverview != null)
			{
				overview = billingOverview;
				overviewAccount = account;
				errorText = null;
				if ((billingOverview.Plan.Cancelling || billingOverview.Plan.NeedsPayment) && (object)preview != null)
				{
					preview = null;
				}
			}
		}
		catch (Exception ex) when (!(ex is OutOfMemoryException))
		{
			Log.Warn("Billing", "billing popup: overview failed: " + ex.Message);
			if ((object)overview == null && account == State.AuthenticatedUserId)
			{
				errorText = ServerMessageOf(ex) ?? Strings.Billing.CouldntLoadYourBilling;
			}
		}
		isLoading = false;
		if (IsShowing)
		{
			Present();
		}
	}

	private async Task PreviewAsync(BillingChangeOption option, string source)
	{
		changeSource = source;
		if (isPreview)
		{
			return;
		}
		int startedVisit = visit;
		string account = State.AuthenticatedUserId;
		await RunAsync("preview", async delegate
		{
			BillingChangePreview billingChangePreview = BillingChangePreview.From(await worker.ManageBillingAsync("preview_change", new JsonObject
			{
				["plan"] = option.Plan,
				["interval"] = option.Interval
			})) ?? throw new InvalidOperationException("no preview");
			if (visit == startedVisit && !(account != State.AuthenticatedUserId))
			{
				preview = billingChangePreview;
				Present();
			}
		});
	}

	private async Task ConfirmAsync(BillingChangePreview change)
	{
		await RunAsync("change", async delegate
		{
			if (!isPreview)
			{
				JsonObject jsonObject = await worker.ManageBillingAsync("change", new JsonObject
				{
					["plan"] = change.Plan,
					["interval"] = change.Interval,
					["proration_date"] = change.ProrationDate,
					["source"] = changeSource
				});
				string text = null;
				string text2 = null;
				if (jsonObject != null && BillingJson.Str(jsonObject, "status") == "needs_payment")
				{
					string text3 = BillingJson.Str(jsonObject, "pay_url");
					if (text3 != null)
					{
						billing.OpenStripePage(text3);
						text = Strings.Billing.ConfirmThePaymentIn;
					}
					else
					{
						text2 = BillingJson.Str(jsonObject, "message") ?? Strings.Billing.YourBankNeedsTo;
					}
				}
				openedForRunningOut = false;
				preview = null;
				Close();
				this.Finished?.Invoke(text, text2);
				if (text == null && text2 == null)
				{
					await State.RefreshAsync();
				}
			}
		});
	}

	private async Task RunAsync(string name, Func<Task> work)
	{
		if (busy != null)
		{
			return;
		}
		busy = name;
		errorText = null;
		if (IsShowing && ((object)preview != null || cancelScreen != CancelScreen.None))
		{
			Present();
		}
		string account = State.AuthenticatedUserId;
		int startedVisit = visit;
		try
		{
			await work();
		}
		catch (Exception ex) when (!(ex is OutOfMemoryException))
		{
			Log.Warn("Billing", "billing popup: " + name + " failed: " + ex.Message);
			errorText = ServerMessageOf(ex) ?? Strings.Billing.SomethingWentWrongPlease;
		}
		busy = null;
		if (account != State.AuthenticatedUserId)
		{
			ForgetIfAccountChanged();
			return;
		}
		if (visit != startedVisit)
		{
			errorText = null;
			return;
		}
		if (!IsShowing && errorText != null && name == "preview")
		{
			string text = errorText;
			ShowPlans(allowsDowngrade: false);
			errorText = text;
		}
		if (IsShowing)
		{
			Present();
		}
	}

	private static string? ServerMessageOf(Exception ex)
	{
		if (!(ex is WorkerHttpException ex2))
		{
			return null;
		}
		return WorkerClient.ServerMessage(ex2.Body);
	}

	private IReadOnlyList<PaywallPlanOption> PopupPlans()
	{
		return BillingChangeWords.PopupPlans(PaywallPayloads.PlansPage(State.Plan).UpgradeOptions, overview, CurrentTier, allowsDowngrade);
	}

	private void Present()
	{
		pal = PaywallPalette.Current();
		bannerShownBefore = bannerShown;
		bannerShown = null;
		IReadOnlyList<PaywallPlanOption> readOnlyList = PopupPlans();
		bool flag = (object)preview == null && cancelScreen != CancelScreen.None;
		bool flag2 = (object)preview == null && !flag && showsNewPlan;
		double width = (((object)preview != null) ? 456.0 : (flag ? 480.0 : (flag2 ? 600.0 : BillingUi.PlansPageWidth(readOnlyList.Count + (ShowsResetCard ? 1 : 0)))));
		BillingChangePreview billingChangePreview = preview;
		BillingPopupCard billingPopupCard = (((object)billingChangePreview != null) ? ConfirmCard(billingChangePreview) : (flag ? CancelFlowCard() : (flag2 ? NewPlanCard() : PlansCard(readOnlyList))));
		if ((object)window == null)
		{
			window = NewWindow();
		}
		string text = ScreenKey();
		string text2 = shownKey;
		bool flag3 = text2 != null && IsCancelFlowKey(text2);
		if (window.IsShowing && flag3 && IsCancelFlowKey(text))
		{
			window.ReplaceAnimated(billingPopupCard, width, text != shownKey, !IsCancelStepKey(text) || !IsCancelStepKey(shownKey));
		}
		else if (window.IsShowing && shownKey == "plans-loading" && text == "plans")
		{
			window.ReplaceAnimated(billingPopupCard, width, crossFade: true, scales: false);
		}
		else if (window.IsShowing)
		{
			window.Replace(billingPopupCard, width);
		}
		else
		{
			billing.MakeWayForBillingPopup();
			window.Present(billingPopupCard, width, pal);
		}
		shownKey = text;
	}

	private string ScreenKey()
	{
		if ((object)preview != null)
		{
			return "confirm";
		}
		switch (cancelScreen)
		{
		case CancelScreen.Flow:
			if ((object)cancelOptions == null)
			{
				return "cancel-loading";
			}
			return (cancelStep == 2 && (object)ChosenReason()?.Offer != null) ? "cancel-offer" : "cancel-reasons";
		case CancelScreen.Kept:
			return "cancel-kept";
		case CancelScreen.Cancelled:
			return "cancel-cancelled";
		default:
			if (showsNewPlan)
			{
				return "new-plan";
			}
			return ((object)overview == null) ? "plans-loading" : "plans";
		}
	}

	private static bool IsCancelFlowKey(string key)
	{
		return key.StartsWith("cancel-", StringComparison.Ordinal);
	}

	private static bool IsCancelStepKey(string key)
	{
		if (key == "cancel-reasons" || key == "cancel-offer")
		{
			return true;
		}
		return false;
	}

	private PaywallWindow NewWindow()
	{
		PaywallWindow paywallWindow = new PaywallWindow(excludeFromCapture);
		paywallWindow.CanActivate = true;
		paywallWindow.Root.KeyDown += delegate(object _, KeyRoutedEventArgs e)
		{
			if (e.Key == VirtualKey.Escape)
			{
				e.Handled = true;
				Close();
			}
		};
		return paywallWindow;
	}

	private BillingPopupCard PlansCard(IReadOnlyList<PaywallPlanOption> plans)
	{
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 16.0
		};
		string text = errorText;
		if (text != null)
		{
			stackPanel.Children.Add(Banner(text, isError: true));
		}
		if ((object)overview != null)
		{
			PlanCardContext planCardContext = PlanCardContext.From(State.Plan, State.PlansUseCredits);
			plansPage = new PaywallPlansPage(pal, new PaywallPlansPage.Setup(plans, overview.ChangeOptions.Any((BillingChangeOption o) => o.Interval == "year"), CurrentTier, overview.Plan.Interval ?? "month", planCardContext, State.PlansUseCredits, ShowsFreeCard: false, OffersFree: false, ShowsTestimonials: false, allowsDowngrade, State.Credits?.ResetPriceDisplay, null, BillingChangeWords.PopupListCase(CurrentTier), PlansFootnote(planCardContext.FreeCountsPerDay), null, BillingChangeWords.FeaturedPlanKey(plans, CurrentTier), allowsDowngrade, PlansResetOffer()), changeInterval, isComparing);
			plansPage.PlanChosen += delegate(PaywallPlanOption plan)
			{
				ChooseAsync(plan);
			};
			plansPage.CompareToggled += delegate
			{
				isComparing = plansPage?.IsComparing ?? false;
				window?.FitKeepingTop();
			};
			stackPanel.Children.Add(plansPage);
		}
		else
		{
			plansPage = null;
			if (isLoading || errorText == null)
			{
				stackPanel.Children.Add(LoadingRow(Strings.Billing.LoadingYourBilling));
			}
			else
			{
				GelButton gelButton = new GelButton(Strings.Common.TryAgain, GelAppearance.SecondaryWhite, GelButton.Sizing.Normal, 100.0)
				{
					HorizontalAlignment = HorizontalAlignment.Left
				};
				gelButton.Click += delegate
				{
					errorText = null;
					isLoading = true;
					Present();
					ReloadAsync();
				};
				stackPanel.Children.Add(gelButton);
			}
		}
		return new BillingPopupCard(PlansHeader(plans), stackPanel);
	}

	private FrameworkElement PlansHeader(IReadOnlyList<PaywallPlanOption> plans)
	{
		if (mark?.Parent is Panel panel)
		{
			panel.Children.Remove(mark);
		}
		if ((object)mark == null)
		{
			mark = PaywallV3Parts.BlinkingBrandMark(pal);
		}
		Grid grid = new Grid();
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, GridUnitType.Star)
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		grid.Children.Add(mark);
		FrameworkElement frameworkElement = Ui.Shrink(Ui.Text(RunningOutWords()?.Title ?? BillingChangeWords.PopupTitle(allowsDowngrade, plans), 22.0, FontWeights.Bold, pal.Primary), HorizontalAlignment.Left, 0.8);
		frameworkElement.VerticalAlignment = VerticalAlignment.Center;
		frameworkElement.Margin = new Thickness(12.0, 0.0, 0.0, 0.0);
		Grid.SetColumn(frameworkElement, 1);
		grid.Children.Add(frameworkElement);
		bool flag = overview?.ChangeOptions.Any((BillingChangeOption o) => o.Interval == "year") ?? false;
		if (flag)
		{
			FrameworkElement frameworkElement2 = PaywallV3Parts.IntervalSwitch(pal, changeInterval, State.Plan?.Pricing?.YearlySavingsLabel ?? Strings.Billing.Save20, ChooseInterval);
			frameworkElement2.VerticalAlignment = VerticalAlignment.Center;
			frameworkElement2.Margin = new Thickness(32.0, 0.0, 0.0, 0.0);
			Grid.SetColumn(frameworkElement2, 2);
			grid.Children.Add(frameworkElement2);
		}
		GelIconButton gelIconButton = PaywallV3Parts.CloseButton(pal, Close);
		gelIconButton.VerticalAlignment = VerticalAlignment.Center;
		gelIconButton.Margin = new Thickness(flag ? 12 : 32, 0.0, 0.0, 0.0);
		Grid.SetColumn(gelIconButton, 3);
		grid.Children.Add(gelIconButton);
		TextBlock textBlock = Ui.Text(RunningOutWords()?.Line ?? BillingChangeWords.PopupLine(allowsDowngrade), 12.5, FontWeights.Medium, pal.Primary.WithAlpha(0.6), TextAlignment.Left, 0, wrap: true);
		textBlock.Margin = new Thickness(52.0, 0.0, 0.0, 0.0);
		return new StackPanel
		{
			Spacing = 4.0,
			Children = 
			{
				(UIElement)grid,
				(UIElement)textBlock
			}
		};
	}

	private PaywallCaseWords? RunningOutWords()
	{
		if (!openedForRunningOut || allowsDowngrade)
		{
			return null;
		}
		return PaywallDesign.OutOfUsageWords(CurrentTier, runningOutResetAt);
	}

	private string PlansFootnote(bool freeCountsPerDay)
	{
		if (allowsDowngrade)
		{
			return BillingChangeWords.PopupFootnote(allowsDowngrade: true, freeCountsPerDay);
		}
		if (ShowsResetCard)
		{
			return Strings.Billing.AnythingYouDontUseDoesnt;
		}
		return RunningOutWords()?.Footnote ?? BillingChangeWords.PopupFootnote(allowsDowngrade: false, freeCountsPerDay);
	}

	private PaywallResetCardOffer? PlansResetOffer()
	{
		if (ShowsResetCard)
		{
			CreditResetOffer creditResetOffer = CreditResetOffer.From(State.Credits, State.IsTeamManagedPlan, "billing_popup");
			if ((object)creditResetOffer != null)
			{
				return new PaywallResetCardOffer(creditResetOffer.PriceDisplay, creditResetOffer.IsFree, delegate
				{
					StartResetAsync();
				});
			}
		}
		return null;
	}

	private async Task StartResetAsync()
	{
		if (isLaunchingReset || busy != null || isPreview)
		{
			return;
		}
		isLaunchingReset = true;
		plansPage?.SetResetLaunching(launching: true);
		int startedVisit = visit;
		ClickyAnalytics.TrackCreditsAction("reset_card_shown", "billing_popup");
		string text;
		try
		{
			text = await billing.StartCreditResetAsync("billing_popup");
		}
		catch (Exception ex) when (!(ex is OutOfMemoryException))
		{
			text = ex.Message;
		}
		isLaunchingReset = false;
		if (visit != startedVisit)
		{
			return;
		}
		plansPage?.SetResetLaunching(launching: false);
		if (text == null)
		{
			openedForRunningOut = false;
			Close();
			return;
		}
		errorText = text;
		if (IsShowing)
		{
			Present();
		}
	}

	private void ChooseInterval(string interval)
	{
		if (!(changeInterval == interval))
		{
			changeInterval = interval;
			Present();
		}
	}

	private async Task ChooseAsync(PaywallPlanOption plan)
	{
		if (busy != null)
		{
			return;
		}
		PaywallPlansPage paywallPlansPage = plansPage;
		if ((object)paywallPlansPage == null)
		{
			return;
		}
		string interval = paywallPlansPage.IntervalFor(plan);
		BillingChangeOption billingChangeOption = overview?.ChangeOptions.FirstOrDefault((BillingChangeOption o) => o.Plan == plan.Key && o.Interval == interval);
		if ((object)billingChangeOption != null && !billingChangeOption.Current)
		{
			paywallPlansPage.SetLaunchingPlan(plan.Key);
			await PreviewAsync(billingChangeOption, "plans_page");
			if ((object)preview == null)
			{
				plansPage?.SetLaunchingPlan(null);
			}
		}
	}

	private BillingPopupCard ConfirmCard(BillingChangePreview change)
	{
		FrameworkElement header = PaywallSmallWindowParts.ChipRow(pal, PaywallPaperGlyph.Up, 2.0, Close);
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 16.0
		};
		string text = errorText;
		if (text != null)
		{
			stackPanel.Children.Add(Banner(text, isError: true));
		}
		StackPanel stackPanel2 = new StackPanel
		{
			Spacing = 18.0
		};
		string text2 = BillingChangeWords.SwitchTitle(CurrentTier, change);
		stackPanel2.Children.Add(PaywallSmallWindowParts.Titles(pal, text2, BillingChangeWords.ConfirmLine(CurrentTier, change)));
		stackPanel2.Children.Add(PaywallSmallWindowParts.FactsBox(pal, (from fact in BillingChangeWords.ConfirmFacts(change)
			select new PaywallSmallWindowParts.Fact(fact.Label, fact.Value, fact.IsBold, fact.IsCredit ? new Color?(SK.Positive) : ((Color?)null))).ToList()));
		GelButton gelButton = PaywallSmallWindowParts.Button((busy == "change") ? Strings.Common.Switching : (change.ChargesToday ? Strings.Billing.PayAndSwitch(change.DueTodayDisplay) : text2), GelAppearance.PrimaryBlue);
		gelButton.IsEnabledGel = busy == null;
		gelButton.Click += delegate
		{
			if (busy == null)
			{
				ConfirmAsync(change);
			}
		};
		stackPanel2.Children.Add(gelButton);
		FrameworkElement frameworkElement = PaywallSmallWindowParts.QuietLink(pal, Strings.Billing.BackToPlans, delegate
		{
			if (busy == null)
			{
				preview = null;
				errorText = null;
				bool flag = overview?.ChangeOptions.Any((BillingChangeOption o) => o.Interval == "year") ?? false;
				changeInterval = (flag ? "year" : "month");
				Present();
			}
		});
		frameworkElement.Margin = new Thickness(0.0, -6.0, 0.0, 0.0);
		stackPanel2.Children.Add(frameworkElement);
		stackPanel.Children.Add(stackPanel2);
		return new BillingPopupCard(header, stackPanel);
	}

	public async Task<string?> ShowSwitchToNewPlanAsync()
	{
		ForgetIfAccountChanged();
		await ReloadAsync();
		BillingOverview billingOverview = overview;
		if ((object)billingOverview == null || !billingOverview.HasPersonalPlan)
		{
			return errorText ?? Strings.Billing.CouldntLoadYourBilling;
		}
		preview = null;
		errorText = null;
		ResetCancelFlow();
		allowsDowngrade = false;
		openedForRunningOut = false;
		showsNewPlan = true;
		Present();
		return null;
	}

	private BillingPopupCard NewPlanCard()
	{
		FrameworkElement header = PaywallSmallWindowParts.ChipRow(pal, PaywallPaperGlyph.Sparkle, -2.0, Close);
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 16.0
		};
		string text = errorText;
		if (text != null)
		{
			stackPanel.Children.Add(Banner(text, isError: true));
		}
		string planName = overview?.Plan.Name ?? "Pro";
		stackPanel.Children.Add(PaywallSmallWindowParts.Titles(pal, Strings.Billing.TheNewPlanName(planName), Strings.Billing.YoureOnTheOriginalPlanAnd(planName)));
		Grid comparison = new Grid
		{
			ColumnSpacing = 14.0
		};
		comparison.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		comparison.ColumnDefinitions.Add(new ColumnDefinition());
		comparison.ColumnDefinitions.Add(new ColumnDefinition());
		comparison.RowDefinitions.Add(new RowDefinition
		{
			Height = GridLength.Auto
		});
		string[] array = new string[3]
		{
			"",
			Strings.Billing.YourPlanNow,
			Strings.Billing.TheNewPlan
		};
		for (int i = 0; i < array.Length; i++)
		{
			TextBlock textBlock = Ui.Text(array[i], 10.5, FontWeights.Bold, pal.Secondary);
			textBlock.CharacterSpacing = 40;
			textBlock.Margin = new Thickness(0.0, 8.0, 0.0, 8.0);
			AddCell(textBlock, 0, i);
		}
		IReadOnlyList<(string, string, string)> readOnlyList = BillingNewPlan.ComparisonRows(State.Plan?.Usage.Agents.Cap, overview?.Plan.PriceDisplay);
		for (int j = 0; j < readOnlyList.Count; j++)
		{
			int rowIndex = j + 1;
			comparison.RowDefinitions.Add(new RowDefinition
			{
				Height = GridLength.Auto
			});
			Border border = new Border
			{
				Height = 1.0,
				Background = Ui.Brush(pal.PaywallRule),
				VerticalAlignment = VerticalAlignment.Top
			};
			Grid.SetColumnSpan(border, 3);
			AddCell(border, rowIndex, 0);
			(string, string, string) tuple = readOnlyList[j];
			string item = tuple.Item1;
			string item2 = tuple.Item2;
			string item3 = tuple.Item3;
			TextBlock textBlock2 = Ui.Text(item, 12.5, FontWeights.SemiBold, pal.Primary);
			textBlock2.Margin = new Thickness(0.0, 9.0, 0.0, 9.0);
			AddCell(textBlock2, rowIndex, 0);
			TextBlock textBlock3 = Ui.Text(item2, 12.5, FontWeights.Medium, pal.Secondary, TextAlignment.Left, 0, wrap: true);
			textBlock3.Margin = new Thickness(0.0, 9.0, 0.0, 9.0);
			AddCell(textBlock3, rowIndex, 1);
			TextBlock textBlock4 = Ui.Text(item3, 12.5, FontWeights.Medium, pal.Secondary, TextAlignment.Left, 0, wrap: true);
			textBlock4.Margin = new Thickness(0.0, 9.0, 0.0, 9.0);
			AddCell(textBlock4, rowIndex, 2);
		}
		stackPanel.Children.Add(PaywallSmallWindowParts.Plate(pal, comparison, new Thickness(15.0, 5.0, 15.0, 5.0)));
		StackPanel stackPanel2 = new StackPanel
		{
			Spacing = 6.0
		};
		foreach (string item4 in BillingNewPlan.Notes(overview?.Plan.Tier == "max"))
		{
			stackPanel2.Children.Add(Ui.Text(item4, 11.5, FontWeights.Medium, pal.Secondary, TextAlignment.Left, 0, wrap: true));
		}
		stackPanel.Children.Add(stackPanel2);
		GelButton gelButton = PaywallSmallWindowParts.Button(Strings.Billing.KeepMyPlan, GelAppearance.SecondaryWhite);
		gelButton.IsEnabledGel = busy == null;
		gelButton.Click += delegate
		{
			if (busy == null)
			{
				Close();
			}
		};
		GelButton gelButton2 = PaywallSmallWindowParts.Button((busy == "switch_plan") ? Strings.Common.Switching : Strings.Billing.SwitchToTheNew, GelAppearance.PrimaryBlue);
		gelButton2.IsEnabledGel = busy == null;
		gelButton2.Click += delegate
		{
			if (busy == null)
			{
				SwitchToNewPlanAsync();
			}
		};
		FrameworkElement frameworkElement = PaywallSmallWindowParts.ButtonRow(gelButton, gelButton2);
		frameworkElement.Margin = new Thickness(0.0, 4.0, 0.0, 0.0);
		stackPanel.Children.Add(frameworkElement);
		return new BillingPopupCard(header, stackPanel);
		void AddCell(FrameworkElement cell, int value, int columnIndex)
		{
			Grid.SetRow(cell, value);
			Grid.SetColumn(cell, columnIndex);
			comparison.Children.Add(cell);
		}
	}

	private async Task SwitchToNewPlanAsync()
	{
		await RunAsync("switch_plan", async delegate
		{
			if (!isPreview)
			{
				string planName = overview?.Plan.Name ?? "Pro";
				CreditsSwitchResponse creditsSwitchResponse;
				try
				{
					creditsSwitchResponse = await worker.SwitchToCreditsAsync();
				}
				catch
				{
					ClickyAnalytics.TrackCreditsAction("switch_failed", "billing");
					throw;
				}
				if ((object)creditsSwitchResponse == null)
				{
					ClickyAnalytics.TrackCreditsAction("switch_failed", "billing");
					errorText = BillingStateService.SignedOutMessage;
				}
				else
				{
					ClickyAnalytics.TrackCreditsAction("switched_now", "billing");
					showsNewPlan = false;
					kept = (BillingNewPlan.KeptTitle(planName), BillingNewPlan.KeptBody);
					cancelScreen = CancelScreen.Kept;
					await AfterPlanChangedAsync();
				}
			}
		});
	}

	private FrameworkElement BackButton(string title, Action action)
	{
		TextBlock chevron = Icons.Glyph("\ue76b", 10.5, pal.Primary.WithAlpha(0.6));
		chevron.FontWeight = FontWeights.Bold;
		TextBlock label = Ui.Text(title, 12.5, FontWeights.SemiBold, pal.Primary.WithAlpha(0.6));
		Pressable pressable = new Pressable();
		pressable.Background = Ui.Transparent;
		pressable.Children.Add(new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Spacing = 5.0,
			Children = 
			{
				(UIElement)chevron,
				(UIElement)label
			}
		});
		pressable.HoverChanged += delegate(bool hovered)
		{
			SolidColorBrush foreground = Ui.Brush(pal.Primary.WithAlpha(hovered ? 0.95 : 0.6));
			chevron.Foreground = foreground;
			label.Foreground = foreground;
		};
		pressable.Click += action;
		AutomationProperties.SetName(pressable, title);
		return pressable;
	}

	private FrameworkElement TextLink(string title, Action action)
	{
		TextBlock label = Ui.Text(title, 12.5, FontWeights.SemiBold, pal.Primary.WithAlpha(0.55));
		Pressable pressable = new Pressable();
		pressable.Background = Ui.Transparent;
		pressable.Children.Add(label);
		pressable.HoverChanged += delegate(bool hovered)
		{
			label.Foreground = Ui.Brush(pal.Primary.WithAlpha(hovered ? 0.95 : 0.55));
		};
		pressable.Click += action;
		AutomationProperties.SetName(pressable, title);
		return pressable;
	}

	private FrameworkElement Banner(string text, bool isError)
	{
		bannerShown = text;
		return BillingPageParts.Banner(text, isError, pal.Primary, bannerShownBefore != text);
	}

	private FrameworkElement LoadingRow(string text)
	{
		ProgressRing item = new ProgressRing
		{
			Width = 16.0,
			Height = 16.0,
			IsActive = true,
			Foreground = Ui.Brush(pal.Primary.WithAlpha(0.6))
		};
		return new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Spacing = 8.0,
			HorizontalAlignment = HorizontalAlignment.Center,
			Margin = new Thickness(0.0, 20.0, 0.0, 20.0),
			Children = 
			{
				(UIElement)item,
				(UIElement)Ui.Text(text, 12.0, FontWeights.Medium, pal.Primary.WithAlpha(0.5))
			}
		};
	}
}
