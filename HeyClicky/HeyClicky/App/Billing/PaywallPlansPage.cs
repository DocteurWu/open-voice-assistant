using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using HeyClicky.App.Design;
using HeyClicky.App.UI;
using HeyClicky.Contracts;
using HeyClicky.Core.Billing;
using HeyClicky.Core.Worker;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.UI.Text;

namespace HeyClicky.App.Billing;

public sealed class PaywallPlansPage : StackPanel
{
	public sealed record Setup(IReadOnlyList<PaywallPlanOption> Plans, bool SupportsYearly, string CurrentTier, string? CurrentInterval, PlanCardContext PlanContext, bool SellsMonthlyAllowance, bool ShowsFreeCard, bool OffersFree, bool ShowsTestimonials, bool AllowsDowngrade, string? ResetPriceDisplay, ReferralPaywallDiscount? ReferralDiscount = null, PaywallCase? PaperCase = null, string? Footnote = null, Action<string>? OpenLink = null, string? FeaturedPlanKey = "pro", bool TagsCurrentPlan = false, PaywallResetCardOffer? ResetOffer = null);

	private readonly PaywallPalette pal;

	private readonly Setup setup;

	private readonly Border rowHost;

	private readonly Border? compareHost;

	private readonly Border? footerHost;

	private readonly Border? paperCompareHost;

	private readonly List<(PaywallPlanOption Plan, GelButton Button)> planButtons = new List<(PaywallPlanOption, GelButton)>();

	private GelButton? freeButton;

	private GelButton? resetButton;

	private readonly HashSet<GelButton> heldDisabledButtons = new HashSet<GelButton>();

	private string? launchingPlanKey;

	private bool isComparing;

	private ReferralPaywallDiscount? referralDiscount;

	private readonly List<FrameworkElement> priceAmounts = new List<FrameworkElement>();

	private DispatcherQueueTimer? compareFadeOut;

	private const double FeaturedCardWidthRatio = 1.14;

	private const double FeaturedCardRaise = 14.0;

	private PaywallCompareLink? compareLink;

	public string SelectedInterval { get; private set; }

	public bool IsComparing => isComparing;

	public GelButton? FreeButton => freeButton;

	private bool IsPaperLook => setup.PaperCase.HasValue;

	private bool OffersCompare
	{
		get
		{
			if (!setup.ShowsFreeCard)
			{
				return setup.Plans.Any((PaywallPlanOption p) => p.Key != "max");
			}
			return true;
		}
	}

	private string? CurrentPlanKey
	{
		get
		{
			bool flag;
			switch (setup.CurrentTier)
			{
			case "mini":
			case "pro":
			case "max":
				flag = true;
				break;
			default:
				flag = false;
				break;
			}
			if (!flag)
			{
				return null;
			}
			return setup.CurrentTier;
		}
	}

	public event Action<PaywallPlanOption>? PlanChosen;

	public event Action? FreeChosen;

	public event Action? CompareToggled;

	public PaywallPlansPage(PaywallPalette palette, Setup setup, string selectedInterval, bool isComparing = false)
	{
		pal = palette;
		this.setup = setup;
		SelectedInterval = selectedInterval;
		this.isComparing = isComparing;
		referralDiscount = setup.ReferralDiscount;
		base.Spacing = 20.0;
		IReadOnlyList<PaywallPlanOption> plans = setup.Plans;
		if (IsPaperLook)
		{
			double top = (plans.Any((PaywallPlanOption p) => IsFeatured(p) || ShowsCurrentPlanTag(p)) ? 26 : 8);
			rowHost = new Border
			{
				Margin = new Thickness(0.0, top, 0.0, 10.0),
				Child = Row()
			};
			base.Children.Add(rowHost);
			if (setup.ShowsTestimonials)
			{
				AppRemoteConfig shared = AppRemoteConfig.Shared;
				base.Children.Add(PaywallPaperParts.QuoteStrip(pal, shared.PaywallUserCountDisplay, shared.PaywallQuotes));
			}
			footerHost = new Border
			{
				Child = FooterRow(),
				Margin = new Thickness(0.0, -6.0, 0.0, 0.0)
			};
			base.Children.Add(footerHost);
			paperCompareHost = new Border
			{
				Visibility = ((!isComparing) ? Visibility.Collapsed : Visibility.Visible)
			};
			if (isComparing)
			{
				paperCompareHost.Child = PaperCompareTable(scrollsIntoViewOnLoad: false);
			}
			base.Children.Add(paperCompareHost);
		}
		else
		{
			rowHost = new Border
			{
				Margin = new Thickness(0.0, plans.Any(IsFeatured) ? 22 : 8, 0.0, 10.0),
				Child = Row()
			};
			base.Children.Add(rowHost);
			if (setup.ShowsTestimonials)
			{
				AppRemoteConfig shared2 = AppRemoteConfig.Shared;
				base.Children.Add(PaywallV3Parts.TestimonialRow(pal, shared2.PaywallUserCountDisplay, shared2.PaywallQuotes));
			}
			base.Children.Add(Ui.Text(PaywallV3Parts.Footnote(setup.PlanContext.FreeCountsPerDay, setup.ShowsFreeCard), 11.5, FontWeights.Medium, pal.Secondary, TextAlignment.Left, 0, wrap: true).LineSpacing(2.0));
			if (setup.ShowsFreeCard || plans.Any((PaywallPlanOption p) => p.Key != "max"))
			{
				compareHost = new Border
				{
					Child = CompareSection(scrollsIntoViewOnLoad: false)
				};
				base.Children.Add(compareHost);
			}
		}
	}

	public void SetInterval(string interval)
	{
		if (SelectedInterval == interval)
		{
			return;
		}
		bool down = interval == "year";
		SelectedInterval = interval;
		rowHost.Child = Row();
		RollPrices(down);
		if (isComparing)
		{
			Border border = paperCompareHost;
			if ((object)border != null && (object)border.Child != null)
			{
				paperCompareHost.Child = PaperCompareTable(scrollsIntoViewOnLoad: false);
			}
		}
		if ((object)compareHost != null)
		{
			compareHost.Child = CompareSection(scrollsIntoViewOnLoad: false);
		}
	}

	private void RollPrices(bool down)
	{
		if (Anim.Instant || Anim.ReduceMotion)
		{
			return;
		}
		SwiftSpring spring = new SwiftSpring(0.3, 0.8);
		foreach (FrameworkElement priceAmount in priceAmounts)
		{
			priceAmount.Opacity = 0.0;
			priceAmount.Translation = new Vector3(0f, down ? 12 : (-12), 0f);
			Anim.OpacitySpring(priceAmount, 1f, spring);
			Anim.TranslationSpring(priceAmount, Vector3.Zero, spring);
		}
	}

	public void SetReferralDiscount(ReferralPaywallDiscount? discount)
	{
		if (!(discount == referralDiscount))
		{
			referralDiscount = discount;
			rowHost.Child = Row();
		}
	}

	public void SetLaunchingPlan(string? planKey)
	{
		launchingPlanKey = planKey;
		foreach (var planButton in planButtons)
		{
			var (plan, _) = planButton;
			planButton.Button.Title = PlanButtonTitle(plan);
		}
		SetButtonsEnabled(planKey == null);
	}

	public void SetButtonsEnabled(bool on)
	{
		foreach (GelButton item in planButtons.Select<(PaywallPlanOption, GelButton), GelButton>(((PaywallPlanOption Plan, GelButton Button) p) => p.Button).Append<GelButton>(freeButton).Append<GelButton>(resetButton)
			.OfType<GelButton>())
		{
			if (!on || !heldDisabledButtons.Contains(item))
			{
				item.IsEnabledGel = on;
			}
		}
	}

	public void ToggleCompare()
	{
		if (IsPaperLook)
		{
			if (!OffersCompare || (object)footerHost == null || (object)paperCompareHost == null)
			{
				return;
			}
			isComparing = !isComparing;
			compareLink?.SetOpen(isComparing);
			StopCompareFadeOut();
			if (isComparing)
			{
				paperCompareHost.Child = PaperCompareTable(scrollsIntoViewOnLoad: true);
				paperCompareHost.Visibility = Visibility.Visible;
			}
			else if (paperCompareHost.Child is FrameworkElement e && !Anim.Instant && paperCompareHost.ActualHeight > 0.0)
			{
				paperCompareHost.Margin = new Thickness(0.0, 0.0, 0.0, 0.0 - (paperCompareHost.ActualHeight + base.Spacing));
				paperCompareHost.IsHitTestVisible = false;
				double num = (Anim.ReduceMotion ? 0.12 : 0.28);
				Anim.Opacity(e, 0f, num, Anim.ReduceMotion ? null : PaywallPaperParts.ExpandCurve());
				DispatcherQueueTimer timer = base.DispatcherQueue.CreateTimer().Rooted();
				compareFadeOut = timer;
				timer.Interval = TimeSpan.FromSeconds(num + 0.04);
				timer.IsRepeating = false;
				timer.Tick += delegate
				{
					if (compareFadeOut == timer)
					{
						StopCompareFadeOut();
					}
				};
				timer.Start();
			}
			else
			{
				paperCompareHost.Child = null;
				paperCompareHost.Visibility = Visibility.Collapsed;
			}
			this.CompareToggled?.Invoke();
		}
		else if ((object)compareHost != null)
		{
			isComparing = !isComparing;
			compareHost.Child = CompareSection(isComparing);
			this.CompareToggled?.Invoke();
		}
	}

	private void StopCompareFadeOut()
	{
		DispatcherQueueTimer dispatcherQueueTimer = compareFadeOut;
		if ((object)dispatcherQueueTimer != null && (object)paperCompareHost != null)
		{
			compareFadeOut = null;
			dispatcherQueueTimer.Stop();
			TimerRoots.Release(dispatcherQueueTimer);
			paperCompareHost.Margin = new Thickness(0.0);
			paperCompareHost.IsHitTestVisible = true;
			if (!isComparing)
			{
				paperCompareHost.Child = null;
				paperCompareHost.Visibility = Visibility.Collapsed;
			}
		}
	}

	public void SetResetLaunching(bool launching)
	{
		if ((object)resetButton != null)
		{
			resetButton.IsLoading = launching;
		}
		SetButtonsEnabled(!launching);
	}

	public GelButton? ButtonFor(string planKey)
	{
		return planButtons.FirstOrDefault<(PaywallPlanOption, GelButton)>(((PaywallPlanOption Plan, GelButton Button) p) => p.Plan.Key == planKey).Item2;
	}

	private bool IsFeatured(PaywallPlanOption plan)
	{
		return plan.Key == setup.FeaturedPlanKey;
	}

	private bool ShowsCurrentPlanTag(PaywallPlanOption plan)
	{
		if (setup.TagsCurrentPlan)
		{
			return CurrentPlanKey == plan.Key;
		}
		return false;
	}

	private FrameworkElement Row()
	{
		priceAmounts.Clear();
		planButtons.Clear();
		heldDisabledButtons.Clear();
		freeButton = null;
		resetButton = null;
		Grid grid = new Grid
		{
			ColumnSpacing = 14.0
		};
		List<(FrameworkElement, bool)> list = new List<(FrameworkElement, bool)>();
		if (setup.ShowsFreeCard)
		{
			list.Add((IsPaperLook ? PaperFreeCard() : FreeCard(), false));
		}
		foreach (PaywallPlanOption plan in setup.Plans)
		{
			list.Add((IsPaperLook ? PaperPlanCard(plan) : PlanCard(plan), IsFeatured(plan)));
		}
		if (IsPaperLook)
		{
			PaywallResetCardOffer resetOffer = setup.ResetOffer;
			if ((object)resetOffer != null)
			{
				list.Add((PaperResetCard(resetOffer), false));
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			var (frameworkElement, flag) = list[i];
			grid.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = new GridLength(flag ? 1.14 : 1.0, GridUnitType.Star)
			});
			if (flag)
			{
				frameworkElement.Margin = new Thickness(0.0, -14.0, 0.0, -14.0);
				Canvas.SetZIndex(frameworkElement, 1);
			}
			Grid.SetColumn(frameworkElement, i);
			grid.Children.Add(frameworkElement);
		}
		return grid;
	}

	private FrameworkElement PlainCardFrame(FrameworkElement content)
	{
		return new Border
		{
			Child = content,
			Padding = new Thickness(21.5),
			CornerRadius = new CornerRadius(16.0),
			Background = Ui.Brush(pal.PlanCardSurface),
			BorderBrush = Ui.Brush(pal.BenefitBorder),
			BorderThickness = new Thickness(0.5),
			VerticalAlignment = VerticalAlignment.Stretch
		};
	}

	private FrameworkElement FeaturedCardFrame(FrameworkElement content)
	{
		Border item = new Border
		{
			Child = content,
			Padding = new Thickness(24.0, 26.0, 24.0, 26.0),
			CornerRadius = new CornerRadius(16.0),
			Background = Ui.Brush(pal.FeaturedPlanCardSurface),
			BorderBrush = Ui.Brush(pal.Accent),
			BorderThickness = new Thickness(2.0)
		};
		Border item2 = new Border
		{
			Margin = new Thickness(-4.0),
			CornerRadius = new CornerRadius(20.0),
			BorderThickness = new Thickness(4.0),
			BorderBrush = Ui.Brush(pal.Accent.WithAlpha(0.1)),
			IsHitTestVisible = false
		};
		ShadowLayer item3 = new ShadowLayer(16.0, DS.Black(0.4), 14.0, 10.0, 0.0, (double)(int)pal.FeaturedPlanCardSurface.A / 255.0, 2.0);
		return new Grid
		{
			VerticalAlignment = VerticalAlignment.Stretch,
			Children = 
			{
				(UIElement)item3,
				(UIElement)item2,
				(UIElement)item
			}
		};
	}

	private FrameworkElement FreeCard()
	{
		PlanCardCopy planCardCopy = PlanCardCopy.For("free", setup.PlanContext with
		{
			PlansUseCredits = true,
			AgentsCap = 0
		});
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 14.0
		};
		stackPanel.Children.Add(Ui.Text(Strings.Common.Free, 22.0, FontWeights.Bold, pal.Primary));
		stackPanel.Children.Add(Subtitle(planCardCopy.Subtitle));
		TextBlock textBlock = Ui.Text("$0", 40.0, FontWeights.ExtraBold, pal.Primary);
		textBlock.CharacterSpacing = PaywallV3Parts.Kerning(-0.5, 40.0);
		stackPanel.Children.Add(textBlock);
		TextBlock textBlock2 = Ui.Text(Strings.Billing.FreeForEveryone, 11.5, FontWeights.Medium, pal.Secondary, TextAlignment.Left, 0, wrap: true);
		textBlock2.MinHeight = 34.0;
		stackPanel.Children.Add(textBlock2);
		if (setup.OffersFree)
		{
			GelButton gelButton = new GelButton(Strings.Billing.UseHeyclickyForFree, GelAppearance.SecondaryWhite, GelButton.Sizing.Normal, 100.0, null, 14.0, 44.0)
			{
				HorizontalAlignment = HorizontalAlignment.Stretch
			};
			gelButton.Click += delegate
			{
				if (launchingPlanKey == null)
				{
					this.FreeChosen?.Invoke();
				}
			};
			if (launchingPlanKey != null)
			{
				gelButton.IsEnabledGel = false;
			}
			freeButton = gelButton;
			stackPanel.Children.Add(gelButton);
		}
		else if (setup.CurrentTier == "free")
		{
			GelButton item = new GelButton(Strings.Billing.YourCurrentPlan, GelAppearance.SecondaryWhite, GelButton.Sizing.Normal, 100.0, null, 14.0, 44.0)
			{
				HorizontalAlignment = HorizontalAlignment.Stretch,
				IsEnabledGel = false
			};
			stackPanel.Children.Add(item);
		}
		else
		{
			stackPanel.Children.Add(new Border
			{
				Height = 44.0
			});
		}
		stackPanel.Children.Add(FeatureHead(Strings.Billing.WhatsIncluded));
		for (int num = 0; num < planCardCopy.Features.Count; num++)
		{
			string text = PlanCardCopy.ForThisComputer(planCardCopy.Features[num]);
			stackPanel.Children.Add(PaywallV3Parts.FeatureRow(pal, (num == 0) ? (text + "*") : text, isUsageLine: false));
		}
		stackPanel.Children.Add(new Border());
		return PlainCardFrame(stackPanel);
	}

	private FrameworkElement PlanCard(PaywallPlanOption plan)
	{
		bool flag = IsFeatured(plan);
		bool flag2 = SelectedInterval == "year" && plan.SupportsYearly;
		(string amount, string period) tuple = SplitPriceDisplay(flag2 ? (plan.YearlyPriceDisplay ?? plan.PriceDisplay) : plan.PriceDisplay);
		string item = tuple.amount;
		string item2 = tuple.period;
		ReferralPaywallDiscount referralPaywallDiscount = referralDiscount;
		string text = (((object)referralPaywallDiscount == null) ? null : (flag2 ? referralPaywallDiscount.YearlyDiscountedAmountText(SplitPriceDisplay(plan.PriceDisplay).amount, item) : referralPaywallDiscount.DiscountedAmountText(item)));
		string text2 = ((text == null || (object)referralPaywallDiscount == null) ? null : (flag2 ? Strings.Billing.DiscountFirstYearThen(item + item2) : Strings.Billing.DiscountFirstMonthsThen(referralPaywallDiscount.Months, item + item2)));
		PlanCardCopy planCardCopy = CardWords(plan);
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 14.0
		};
		StackPanel stackPanel2 = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Spacing = 8.0
		};
		TextBlock textBlock = Ui.Text(PlanShortName(plan.Key), flag ? 26 : 22, FontWeights.Bold, pal.Primary);
		textBlock.VerticalAlignment = VerticalAlignment.Center;
		stackPanel2.Children.Add(textBlock);
		if (flag && plan.Key == "pro")
		{
			stackPanel2.Children.Add(MostPopularBadge());
		}
		stackPanel.Children.Add(stackPanel2);
		stackPanel.Children.Add(Subtitle(plan.Subtitle ?? planCardCopy.Subtitle));
		stackPanel.Children.Add(PriceLine(text ?? item, item2, flag ? 48 : 40, (text == null) ? null : item));
		TextBlock text4;
		if (text2 != null)
		{
			string text3 = text2;
			text4 = Ui.Text(text3, 11.5, FontWeights.SemiBold, pal.Accent, TextAlignment.Left, 0, wrap: true);
		}
		else
		{
			text4 = Ui.Text(FineLineText(plan, flag2), 11.5, FontWeights.Medium, pal.Secondary, TextAlignment.Left, 0, wrap: true);
		}
		TextBlock textBlock2 = text4.LineSpacing(2.0);
		textBlock2.MinHeight = 34.0;
		stackPanel.Children.Add(textBlock2);
		stackPanel.Children.Add(PlanButton(plan, flag));
		stackPanel.Children.Add(FeatureHead(plan.FeaturesHeading ?? planCardCopy.FeaturesHeading));
		IReadOnlyList<string> readOnlyList = CardFeatures(plan);
		for (int i = 0; i < readOnlyList.Count; i++)
		{
			string text5 = PlanCardCopy.ForThisComputer(readOnlyList[i]);
			stackPanel.Children.Add(PaywallV3Parts.FeatureRow(pal, (i == 0) ? (text5 + "*") : text5, i == 0));
		}
		stackPanel.Children.Add(new Border());
		if (!flag)
		{
			return PlainCardFrame(stackPanel);
		}
		return FeaturedCardFrame(stackPanel);
	}

	private PlanCardCopy CardWords(PaywallPlanOption plan)
	{
		return PlanCardCopy.For(plan.Key, setup.PlanContext with
		{
			PlansUseCredits = setup.SellsMonthlyAllowance,
			AgentsCap = plan.AgentsCap
		});
	}

	private IReadOnlyList<string> CardFeatures(PaywallPlanOption plan)
	{
		IReadOnlyList<string> features = plan.Features;
		if (features == null || features.Count <= 0)
		{
			return CardWords(plan).Features;
		}
		return features;
	}

	private FrameworkElement Subtitle(string text)
	{
		TextBlock textBlock = Ui.Text(text, 13.0, FontWeights.Medium, pal.Secondary, TextAlignment.Left, 0, wrap: true);
		textBlock.Margin = new Thickness(0.0, -10.0, 0.0, 0.0);
		return textBlock;
	}

	private FrameworkElement PriceLine(string amount, string period, double amountSize, string? wasAmount = null, bool rolls = true)
	{
		TextBlock amountText = Ui.Text(amount, amountSize, FontWeights.ExtraBold, pal.Primary);
		amountText.CharacterSpacing = PaywallV3Parts.Kerning(-0.5, amountSize);
		amountText.VerticalAlignment = VerticalAlignment.Top;
		if (rolls)
		{
			priceAmounts.Add(amountText);
		}
		StackPanel stackPanel = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Spacing = 4.0
		};
		TextBlock wasText;
		if (wasAmount != null)
		{
			wasText = Ui.Text(wasAmount, Math.Round(amountSize * 0.45), FontWeights.SemiBold, pal.Secondary);
			wasText.TextDecorations = TextDecorations.Strikethrough;
			wasText.VerticalAlignment = VerticalAlignment.Top;
			wasText.Margin = new Thickness(0.0, 0.0, 2.0, 0.0);
			AutomationProperties.SetName(wasText, Strings.Billing.WasPrice(wasAmount));
			stackPanel.Children.Add(wasText);
			amountText.SizeChanged += delegate
			{
				AlignWasBaseline();
			};
			wasText.SizeChanged += delegate
			{
				AlignWasBaseline();
			};
		}
		stackPanel.Children.Add(amountText);
		TextBlock periodText;
		if (period.Length > 0)
		{
			periodText = Ui.Text(period, 13.0, FontWeights.Medium, pal.Secondary);
			periodText.VerticalAlignment = VerticalAlignment.Top;
			stackPanel.Children.Add(periodText);
			amountText.SizeChanged += delegate
			{
				AlignBaselines();
			};
			periodText.SizeChanged += delegate
			{
				AlignBaselines();
			};
		}
		return new Viewbox
		{
			Child = stackPanel,
			Stretch = Stretch.Uniform,
			StretchDirection = StretchDirection.DownOnly,
			HorizontalAlignment = HorizontalAlignment.Left
		};
		void AlignBaselines()
		{
			double num = Math.Max(0.0, amountText.BaselineOffset - periodText.BaselineOffset);
			if (Math.Abs(periodText.Margin.Top - num) > 0.25)
			{
				periodText.Margin = new Thickness(0.0, num, 0.0, 0.0);
			}
		}
		void AlignWasBaseline()
		{
			double num = Math.Max(0.0, amountText.BaselineOffset - wasText.BaselineOffset);
			if (Math.Abs(wasText.Margin.Top - num) > 0.25)
			{
				wasText.Margin = new Thickness(0.0, num, 2.0, 0.0);
			}
		}
	}

	private FrameworkElement FeatureHead(string heading)
	{
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 12.0
		};
		stackPanel.Children.Add(new Border
		{
			Height = 1.0,
			Background = Ui.Brush(pal.Primary.WithAlpha(0.07))
		});
		if (heading.Length > 0)
		{
			stackPanel.Children.Add(Ui.Text(heading, 12.0, FontWeights.SemiBold, pal.Primary, TextAlignment.Left, 0, wrap: true));
		}
		return stackPanel;
	}

	private FrameworkElement MostPopularBadge()
	{
		Grid obj = new Grid
		{
			VerticalAlignment = VerticalAlignment.Center,
			Children = { (UIElement)new GelSurface(GelAppearance.PrimaryBlue, 100.0) }
		};
		TextBlock textBlock = Ui.Text(Strings.Billing.MostPopular, 9.5, FontWeights.ExtraBold, pal.ActionInk);
		textBlock.CharacterSpacing = PaywallV3Parts.Kerning(0.5, 9.5);
		obj.Children.Add(textBlock.Pad(8.0, 3.0, 8.0, 3.0));
		return obj;
	}

	private FrameworkElement FooterRow()
	{
		Grid grid = new Grid
		{
			ColumnSpacing = 32.0
		};
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, GridUnitType.Star)
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		string footnote = setup.Footnote;
		TextBlock textBlock = Ui.Text((footnote != null && footnote.Length > 0) ? footnote : PaywallDesign.UsageFootnote(setup.PlanContext.FreeCountsPerDay), 11.5, FontWeights.Medium, pal.Secondary, TextAlignment.Left, 0, wrap: true).LineSpacing(2.0);
		textBlock.VerticalAlignment = VerticalAlignment.Center;
		grid.Children.Add(textBlock);
		compareLink = null;
		if (OffersCompare)
		{
			compareLink = PaywallPaperParts.CompareLink(pal, isComparing, ToggleCompare);
			Grid.SetColumn(compareLink, 1);
			grid.Children.Add(compareLink);
		}
		return grid;
	}

	private FrameworkElement PaperCompareTable(bool scrollsIntoViewOnLoad)
	{
		return PaywallPaperParts.CompareTable(pal, CompareRows(), scrollsIntoViewOnLoad);
	}

	private FrameworkElement PaperCardFrame(FrameworkElement content)
	{
		return new Border
		{
			Child = content,
			Padding = new Thickness(21.0),
			CornerRadius = new CornerRadius(16.0),
			Background = Ui.Brush(pal.PaywallCardSurface),
			BorderBrush = Ui.Brush(pal.PaywallCardBorder),
			BorderThickness = new Thickness(1.0),
			VerticalAlignment = VerticalAlignment.Stretch
		};
	}

	private FrameworkElement PaperFeaturedCardFrame(FrameworkElement content, FrameworkElement? tag)
	{
		Border item = new Border
		{
			Child = content,
			Padding = new Thickness(22.0),
			CornerRadius = new CornerRadius(16.0),
			Background = Ui.Brush(pal.PaywallFeaturedCardSurface),
			BorderBrush = Ui.Brush(pal.PaywallFeaturedCardBorder),
			BorderThickness = new Thickness(2.0)
		};
		Border item2 = new Border
		{
			Margin = new Thickness(-4.0),
			CornerRadius = new CornerRadius(20.0),
			BorderThickness = new Thickness(4.0),
			BorderBrush = Ui.Brush(pal.PaywallFeaturedCardBorder.WithAlpha(0.1)),
			IsHitTestVisible = false
		};
		ShadowLayer item3 = new ShadowLayer(16.0, DS.Black(0.4), 14.0, 10.0, 0.0, (double)(int)pal.PaywallFeaturedCardSurface.A / 255.0, 2.0);
		Grid grid = new Grid
		{
			VerticalAlignment = VerticalAlignment.Stretch
		};
		grid.Children.Add(item3);
		grid.Children.Add(item2);
		grid.Children.Add(item);
		if ((object)tag != null)
		{
			grid.Children.Add(tag);
		}
		return grid;
	}

	private FrameworkElement PaperFreeCard()
	{
		PlanCardCopy planCardCopy = PlanCardCopy.For("free", setup.PlanContext with
		{
			PlansUseCredits = true,
			AgentsCap = 0
		});
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 12.0
		};
		stackPanel.Children.Add(Ui.Text(Strings.Common.Free, 22.0, FontWeights.Bold, pal.Primary));
		stackPanel.Children.Add(PaperSubtitle(planCardCopy.Subtitle));
		stackPanel.Children.Add(PriceLine("$0", "", 40.0, null, rolls: false));
		stackPanel.Children.Add(FineLine(Strings.Billing.FreeForEveryone));
		if (setup.OffersFree)
		{
			GelButton gelButton = new GelButton(Strings.Billing.UseHeyclickyForFree, GelAppearance.SecondaryWhite, GelButton.Sizing.Normal, 100.0, null, 14.5, 44.0)
			{
				HorizontalAlignment = HorizontalAlignment.Stretch
			};
			gelButton.Click += delegate
			{
				if (launchingPlanKey == null)
				{
					this.FreeChosen?.Invoke();
				}
			};
			if (launchingPlanKey != null)
			{
				gelButton.IsEnabledGel = false;
			}
			freeButton = gelButton;
			stackPanel.Children.Add(gelButton);
		}
		else if (setup.CurrentTier == "free")
		{
			stackPanel.Children.Add(new GelButton(Strings.Billing.YourCurrentPlan, GelAppearance.SecondaryWhite, GelButton.Sizing.Normal, 100.0, null, 14.5, 44.0)
			{
				HorizontalAlignment = HorizontalAlignment.Stretch,
				IsEnabledGel = false
			});
		}
		else
		{
			stackPanel.Children.Add(new Border
			{
				Height = 44.0
			});
		}
		stackPanel.Children.Add(PaperChecklist(Strings.Billing.WhatsIncluded, planCardCopy.Features, hasUsageLine: false));
		stackPanel.Children.Add(new Border());
		return PaperCardFrame(stackPanel);
	}

	private FrameworkElement PaperPlanCard(PaywallPlanOption plan)
	{
		bool flag = IsFeatured(plan);
		bool flag2 = SelectedInterval == "year" && plan.SupportsYearly;
		(string amount, string period) tuple = SplitPriceDisplay(flag2 ? (plan.YearlyPriceDisplay ?? plan.PriceDisplay) : plan.PriceDisplay);
		string item = tuple.amount;
		string item2 = tuple.period;
		ReferralPaywallDiscount referralPaywallDiscount = referralDiscount;
		string text = (((object)referralPaywallDiscount == null) ? null : (flag2 ? referralPaywallDiscount.YearlyDiscountedAmountText(SplitPriceDisplay(plan.PriceDisplay).amount, item) : referralPaywallDiscount.DiscountedAmountText(item)));
		string text2 = ((text == null || (object)referralPaywallDiscount == null) ? null : (flag2 ? Strings.Billing.DiscountFirstYearThen(item + item2) : Strings.Billing.DiscountFirstMonthsThen(referralPaywallDiscount.Months, item + item2)));
		PlanCardCopy planCardCopy = CardWords(plan);
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 12.0
		};
		stackPanel.Children.Add(Ui.Text(PlanShortName(plan.Key), flag ? 24 : 22, FontWeights.Bold, pal.Primary));
		stackPanel.Children.Add(PaperSubtitle(plan.Subtitle ?? planCardCopy.Subtitle));
		stackPanel.Children.Add(PriceLine(text ?? item, item2, flag ? 44 : 40, (text == null) ? null : item));
		UIElementCollection children = stackPanel.Children;
		FrameworkElement item3;
		if (text2 != null)
		{
			string text3 = text2;
			item3 = FineLine(text3, isDiscount: true);
			goto IL_01a2;
		}
		string text4;
		if (flag2)
		{
			string yearlyBilledSummary = plan.YearlyBilledSummary;
			if (yearlyBilledSummary != null)
			{
				text4 = Strings.Billing.PerMonthSummary(yearlyBilledSummary);
				goto IL_0191;
			}
		}
		text4 = Strings.Billing.PerMonthBilledMonthly;
		goto IL_0191;
		IL_01a2:
		children.Add(item3);
		stackPanel.Children.Add(PlanButton(plan, flag, paperLook: true));
		PaywallCardFeatures paywallCardFeatures = PaywallDesign.FeaturesFor(setup.PaperCase.Value, plan, planCardCopy, setup.Plans.All((PaywallPlanOption p) => p.Key == "max"), setup.PlanContext.MaxMultiplierLabel, setup.CurrentTier);
		stackPanel.Children.Add(PaperChecklist(paywallCardFeatures.Heading, paywallCardFeatures.Lines));
		stackPanel.Children.Add(new Border());
		FrameworkElement frameworkElement = (ShowsCurrentPlanTag(plan) ? PaywallPaperParts.YourPlanTag() : ((flag && plan.Key == "pro") ? PaywallPaperParts.MostPopularTag() : null));
		if (flag)
		{
			return PaperFeaturedCardFrame(stackPanel, frameworkElement);
		}
		FrameworkElement frameworkElement2 = PaperCardFrame(stackPanel);
		if ((object)frameworkElement == null)
		{
			return frameworkElement2;
		}
		return new Grid
		{
			VerticalAlignment = VerticalAlignment.Stretch,
			Children = 
			{
				(UIElement)frameworkElement2,
				(UIElement)frameworkElement
			}
		};
		IL_0191:
		item3 = FineLine(text4);
		goto IL_01a2;
	}

	private FrameworkElement PaperResetCard(PaywallResetCardOffer offer)
	{
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 12.0
		};
		stackPanel.Children.Add(Ui.Text(Strings.Billing.ResetThisMonthCard, 22.0, FontWeights.Bold, pal.Primary));
		stackPanel.Children.Add(PaperSubtitle(Strings.Billing.StayOnProStartOverNow));
		stackPanel.Children.Add(PriceLine(offer.IsFree ? Strings.Common.Free : offer.PriceDisplay, offer.IsFree ? "" : Strings.Billing.Once, 40.0, null, rolls: false));
		stackPanel.Children.Add(FineLine(offer.IsFree ? Strings.Billing.FreeFromYourInvite : Strings.Billing.OnePaymentNotANewPlan));
		GelButton button = new GelButton(offer.IsFree ? Strings.Billing.ResetForFree : Strings.Common.ResetFor(offer.PriceDisplay), GelAppearance.SecondaryWhite, GelButton.Sizing.Normal, 100.0, null, 14.5, 44.0)
		{
			HorizontalAlignment = HorizontalAlignment.Stretch
		};
		button.Click += delegate
		{
			if (launchingPlanKey == null && !button.IsLoading)
			{
				offer.Action();
			}
		};
		if (launchingPlanKey != null)
		{
			button.IsEnabledGel = false;
		}
		resetButton = button;
		stackPanel.Children.Add(button);
		StackPanel stackPanel2 = new StackPanel
		{
			Spacing = 12.0,
			Margin = new Thickness(0.0, 2.0, 0.0, 0.0)
		};
		stackPanel2.Children.Add(new Border
		{
			Height = 1.0,
			Background = Ui.Brush(pal.PaywallRule)
		});
		stackPanel2.Children.Add(Ui.Text(Strings.Billing.WhatYouGet, 12.0, FontWeights.SemiBold, pal.Primary, TextAlignment.Left, 0, wrap: true));
		StackPanel stackPanel3 = new StackPanel
		{
			Spacing = 11.0
		};
		stackPanel3.Children.Add(ResetRow(PaywallPaperGlyph.Reset, 2.0, Strings.Billing.BackTo0Right));
		stackPanel3.Children.Add(ResetRow(PaywallPaperGlyph.Clock, -2.0, Strings.Billing.OnlyForThisMonth));
		stackPanel3.Children.Add(ResetRow(PaywallPaperGlyph.Tag, 1.0, Strings.Billing.SamePlanSamePrice));
		stackPanel2.Children.Add(stackPanel3);
		stackPanel.Children.Add(stackPanel2);
		stackPanel.Children.Add(new Border());
		return PaperCardFrame(stackPanel);
	}

	private FrameworkElement ResetRow(PaywallPaperGlyph glyph, double tilt, string text)
	{
		FrameworkElement frameworkElement = PaywallPaperParts.PaperChip(glyph, 22.0, tilt);
		frameworkElement.VerticalAlignment = VerticalAlignment.Center;
		TextBlock textBlock = Ui.Text(text, 12.5, FontWeights.Medium, pal.PaywallRowText, TextAlignment.Left, 1);
		textBlock.TextTrimming = TextTrimming.CharacterEllipsis;
		textBlock.VerticalAlignment = VerticalAlignment.Center;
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

	private FrameworkElement PaperSubtitle(string text)
	{
		TextBlock textBlock = Ui.Text(text, 13.0, FontWeights.Medium, pal.Secondary, TextAlignment.Left, 0, wrap: true);
		textBlock.Margin = new Thickness(0.0, -8.0, 0.0, 0.0);
		return textBlock;
	}

	private FrameworkElement FineLine(string text, bool isDiscount = false)
	{
		TextBlock textBlock = Ui.Text(text, 11.5, isDiscount ? FontWeights.SemiBold : FontWeights.Medium, isDiscount ? pal.Accent : pal.Secondary, TextAlignment.Left, 1);
		textBlock.TextWrapping = TextWrapping.NoWrap;
		FrameworkElement frameworkElement = Ui.Shrink(textBlock);
		frameworkElement.Margin = new Thickness(0.0, -8.0, 0.0, 0.0);
		return frameworkElement;
	}

	private FrameworkElement PaperChecklist(string heading, IReadOnlyList<string> lines, bool hasUsageLine = true)
	{
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 12.0,
			Margin = new Thickness(0.0, 2.0, 0.0, 0.0)
		};
		stackPanel.Children.Add(new Border
		{
			Height = 1.0,
			Background = Ui.Brush(pal.PaywallRule)
		});
		if (heading.Length > 0)
		{
			stackPanel.Children.Add(Ui.Text(heading, 12.0, FontWeights.SemiBold, pal.Primary, TextAlignment.Left, 0, wrap: true));
		}
		StackPanel stackPanel2 = new StackPanel
		{
			Spacing = 11.0
		};
		for (int i = 0; i < lines.Count; i++)
		{
			stackPanel2.Children.Add(PaywallPaperParts.FeatureRow(pal, PlanCardCopy.ForThisComputer(lines[i]), i, hasUsageLine && i == 0));
		}
		stackPanel.Children.Add(stackPanel2);
		return stackPanel;
	}

	private static string PlanShortName(string key)
	{
		if (!(key == "max"))
		{
			if (key == "mini")
			{
				return Strings.Billing.Mini;
			}
			return Strings.Billing.Pro;
		}
		return Strings.Billing.Max;
	}

	private static int Rank(string tierOrPlan)
	{
		return tierOrPlan switch
		{
			"mini" => 1, 
			"pro" => 2, 
			"max" => 3, 
			_ => 0, 
		};
	}

	public string IntervalFor(PaywallPlanOption plan)
	{
		if (!(SelectedInterval == "year") || !plan.SupportsYearly)
		{
			return "month";
		}
		return "year";
	}

	public bool IsCurrentPlan(PaywallPlanOption plan)
	{
		if (CurrentPlanKey == plan.Key)
		{
			return (setup.CurrentInterval ?? "month") == IntervalFor(plan);
		}
		return false;
	}

	private FrameworkElement PlanButton(PaywallPlanOption plan, bool isFeatured, bool paperLook = false)
	{
		bool flag = IsCurrentPlan(plan);
		bool flag2 = Rank(plan.Key) < Rank(setup.CurrentTier);
		double num = (paperLook ? 46 : 50);
		if (flag2 && !setup.AllowsDowngrade)
		{
			return new Border
			{
				Height = (isFeatured ? num : 44.0)
			};
		}
		GelButton gelButton = new GelButton(PlanButtonTitle(plan), (!isFeatured || flag || flag2) ? GelAppearance.SecondaryWhite : GelAppearance.PrimaryBlue, GelButton.Sizing.Normal, 100.0, null, paperLook ? 14.5 : (isFeatured ? 15.5 : 14.0), isFeatured ? num : 44.0)
		{
			HorizontalAlignment = HorizontalAlignment.Stretch
		};
		gelButton.Click += delegate
		{
			if (launchingPlanKey == null && !IsCurrentPlan(plan))
			{
				this.PlanChosen?.Invoke(plan);
			}
		};
		planButtons.Add((plan, gelButton));
		if (flag)
		{
			gelButton.IsEnabledGel = false;
			heldDisabledButtons.Add(gelButton);
		}
		else if (launchingPlanKey != null)
		{
			gelButton.IsEnabledGel = false;
		}
		return gelButton;
	}

	public string PlanButtonTitle(PaywallPlanOption plan)
	{
		if (launchingPlanKey == plan.Key)
		{
			return Strings.Billing.OneMoment;
		}
		string shortDisplayName = PlanShortName(plan.Key);
		if (IsCurrentPlan(plan))
		{
			return Strings.Billing.YourCurrentPlan;
		}
		if (CurrentPlanKey == plan.Key)
		{
			if (!(IntervalFor(plan) == "year"))
			{
				return Strings.Billing.SwitchToMonthly;
			}
			return Strings.Billing.SwitchToYearly;
		}
		if (Rank(plan.Key) < Rank(setup.CurrentTier))
		{
			return Strings.Billing.DowngradeTo(shortDisplayName);
		}
		if (setup.CurrentTier == "free")
		{
			return Strings.Billing.UpgradeTo(shortDisplayName);
		}
		return Strings.Billing.SwitchTo(shortDisplayName);
	}

	private string FineLineText(PaywallPlanOption plan, bool showsYearly)
	{
		if (showsYearly)
		{
			string yearlyBilledSummary = plan.YearlyBilledSummary;
			if (yearlyBilledSummary != null)
			{
				string item = SplitPriceDisplay(plan.PriceDisplay).amount;
				return Strings.Billing.PerMonthWithAnnualDiscountIf(yearlyBilledSummary, item);
			}
		}
		if (SelectedInterval == "year" && !plan.SupportsYearly)
		{
			return Strings.Billing.PerMonthBilledMonthly;
		}
		return Strings.Billing.PerMonth;
	}

	private static (string amount, string period) SplitPriceDisplay(string price)
	{
		int num = price.IndexOf('/');
		if (num >= 0)
		{
			string item = price.Substring(0, num).Trim();
			int num2 = num;
			return (amount: item, period: price.Substring(num2, price.Length - num2));
		}
		return (amount: price, period: "");
	}

	private FrameworkElement CompareSection(bool scrollsIntoViewOnLoad)
	{
		return PaywallV3Parts.CompareSection(pal, isComparing, CompareRows(), ToggleCompare, scrollsIntoViewOnLoad);
	}

	private PaywallCompareTable CompareRows()
	{
		IReadOnlyList<PaywallPlanOption> plans = setup.Plans;
		return PaywallCompareTable.Build(plans.FirstOrDefault((PaywallPlanOption p) => p.Key == "pro"), plans.FirstOrDefault((PaywallPlanOption p) => p.Key == "max"), SelectedInterval == "year", setup.PlanContext.FreeCountsPerDay, setup.PlanContext.FreeConnectedAppsCap, setup.SupportsYearly, setup.ResetPriceDisplay, plans.FirstOrDefault((PaywallPlanOption p) => p.Key == "mini"), delegate(PaywallPlanOption plan)
		{
			IReadOnlyList<string> features = plan.Features;
			return PlanCardCopy.ForThisComputer((features != null && features.Count > 0) ? features[0] : plan.Tagline);
		});
	}
}
