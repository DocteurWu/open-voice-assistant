using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Threading.Tasks;
using HeyClicky.App.Design;
using HeyClicky.App.UI;
using HeyClicky.Contracts;
using HeyClicky.Core.Billing;
using HeyClicky.Core.Telemetry;
using Microsoft.UI;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Documents;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Microsoft.UI.Xaml.Shapes;
using Windows.UI;

namespace HeyClicky.App.Billing;

public sealed class PaywallCard : StackPanel, IScrollableCard
{
	private readonly PaywallPayload payload;

	private readonly PaywallSource source;

	private readonly PaywallPalette pal;

	private readonly string currentTier;

	private readonly string? currentInterval;

	private readonly string? accountResetPriceDisplay;

	private readonly IPaywallCardHost host;

	private readonly bool sellsMonthlyAllowance;

	private ReferralPaywallDiscount? referral;

	private string selectedInterval;

	private string? launchErrorText;

	private bool isLaunchingCheckout;

	private bool isLaunchingReset;

	private readonly List<GelButton> actionButtons = new List<GelButton>();

	private readonly PlanCardContext planContext;

	private readonly PaywallCase paywallCase;

	private readonly PaywallCaseWords words;

	private readonly bool isPreview;

	private readonly string accountTier;

	private readonly Grid header = new Grid();

	private FrameworkElement? headerSwitch;

	private readonly StackPanel body = new StackPanel
	{
		Spacing = 22.0
	};

	private readonly ScrollableCardBody scrollBody;

	private FrameworkElement? referralBanner;

	private PaywallPlansPage? plansPage;

	public ScrollableCardBody ScrollBody => scrollBody;

	public bool ShowsResetCard
	{
		get
		{
			if (IsPlansPage)
			{
				return (object)ProResetCardOffer() != null;
			}
			return false;
		}
	}

	private bool ShowsFreeCard => source.ShowsFreeOption();

	private IReadOnlyList<PaywallPlanOption>? OfferedPlans => payload.PlanOptions ?? payload.Plans;

	private bool IsPlansPage
	{
		get
		{
			if (!payload.IsPaymentProblem)
			{
				IReadOnlyList<PaywallPlanOption> offeredPlans = OfferedPlans;
				if (offeredPlans != null)
				{
					return offeredPlans.Count > 0;
				}
				return false;
			}
			return false;
		}
	}

	private ReferralPaywallDiscount? ReferralDiscount
	{
		get
		{
			if (!IsPlansPage || !(currentTier == "free"))
			{
				return null;
			}
			return referral;
		}
	}

	public string? LaunchErrorText => launchErrorText;

	private bool ShowsIntervalSwitch
	{
		get
		{
			if (IsPlansPage)
			{
				return payload.SupportsYearly;
			}
			return false;
		}
	}

	public PaywallCard(PaywallPayload payload, PaywallSource source, PaywallPalette palette, string currentTier, ReferralPaywallDiscount? referral, IPaywallCardHost host, bool plansUseCredits = false, PlanCardContext? planContext = null, string? currentInterval = null, string? accountResetPriceDisplay = null, string? accountTier = null, bool isPreview = false)
	{
		this.isPreview = isPreview;
		this.accountTier = accountTier ?? currentTier;
		this.planContext = planContext ?? new PlanCardContext(plansUseCredits || (object)payload.Credits != null);
		paywallCase = PaywallDesign.CaseFor(payload, source, currentTier, this.planContext.FreeCountsPerDay);
		words = PaywallDesign.WordsFor(paywallCase, payload, this.planContext.FreeCountsPerDay);
		this.payload = payload;
		sellsMonthlyAllowance = plansUseCredits || (object)payload.Credits != null;
		this.source = source;
		pal = palette;
		this.currentTier = currentTier;
		this.currentInterval = currentInterval;
		this.accountResetPriceDisplay = accountResetPriceDisplay;
		this.host = host;
		this.referral = referral;
		selectedInterval = ((IsPlansPage && payload.SupportsYearly) ? "year" : (payload.DefaultInterval ?? "month"));
		base.Orientation = Orientation.Vertical;
		base.Spacing = 22.0;
		if (paywallCase == PaywallCase.MaxOutOfUsage)
		{
			BuildMaxedOutHeader();
		}
		else if (payload.IsPaymentProblem)
		{
			BuildPaymentProblemHeader();
		}
		else
		{
			BuildHeader();
		}
		BuildBody();
		scrollBody = new ScrollableCardBody(body);
		base.Children.Add(header);
		base.Children.Add(scrollBody);
	}

	public void SetReferral(ReferralPaywallDiscount? discount)
	{
		if (!(discount == referral))
		{
			referral = discount;
			RefreshReferralBanner();
			plansPage?.SetReferralDiscount(ReferralDiscount);
			host.ContentResized();
		}
	}

	private void RefreshReferralBanner()
	{
		if ((object)referralBanner != null)
		{
			body.Children.Remove(referralBanner);
		}
		ReferralPaywallDiscount referralDiscount = ReferralDiscount;
		referralBanner = (((object)referralDiscount != null) ? ReferralBanner(referralDiscount) : null);
		if ((object)referralBanner != null)
		{
			body.Children.Insert(0, referralBanner);
		}
	}

	public void ToggleCompareForTesting()
	{
		plansPage?.ToggleCompare();
	}

	private void BuildHeader()
	{
		header.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, GridUnitType.Star)
		});
		header.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		header.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		BrandMark item = PaywallV3Parts.BlinkingBrandMark(pal);
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 3.0,
			VerticalAlignment = VerticalAlignment.Center
		};
		TextBlock textBlock = Ui.Text(words.Title, IsPlansPage ? 22 : 20, FontWeights.Bold, pal.Primary, TextAlignment.Left, 0, wrap: true);
		if (IsPlansPage)
		{
			textBlock.CharacterSpacing = PaywallV3Parts.Kerning(-0.2, 22.0);
		}
		stackPanel.Children.Add(textBlock);
		string line = words.Line;
		if (line != null && line.Length > 0)
		{
			stackPanel.Children.Add(Ui.Text(line, 12.5, FontWeights.Medium, pal.Secondary, TextAlignment.Left, 0, wrap: true));
		}
		Grid grid = new Grid
		{
			ColumnSpacing = 12.0,
			VerticalAlignment = VerticalAlignment.Top
		};
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, GridUnitType.Star)
		});
		grid.Children.Add(item);
		Grid.SetColumn(stackPanel, 1);
		grid.Children.Add(stackPanel);
		header.Children.Add(grid);
		if (ShowsIntervalSwitch)
		{
			SetHeaderSwitch();
		}
		GelIconButton gelIconButton = PaywallV3Parts.CloseButton(pal, delegate
		{
			ClickyAnalytics.TrackPaywallDismissed(source.WireName());
			host.Close(PaywallCloseKind.Dismissed);
		});
		gelIconButton.VerticalAlignment = VerticalAlignment.Top;
		gelIconButton.Margin = new Thickness(ShowsIntervalSwitch ? 12 : 32, 0.0, 0.0, 0.0);
		Grid.SetColumn(gelIconButton, 2);
		header.Children.Add(gelIconButton);
	}

	private void SetHeaderSwitch()
	{
		if ((object)headerSwitch != null)
		{
			header.Children.Remove(headerSwitch);
		}
		headerSwitch = PaywallV3Parts.IntervalSwitch(pal, selectedInterval, payload.YearlySavingsLabel, ChooseInterval);
		headerSwitch.VerticalAlignment = VerticalAlignment.Top;
		headerSwitch.Margin = new Thickness(32.0, 0.0, 0.0, 0.0);
		Grid.SetColumn(headerSwitch, 1);
		header.Children.Add(headerSwitch);
	}

	private void BuildMaxedOutHeader()
	{
		header.Children.Add(PaywallSmallWindowParts.Header(pal, PaywallPaperGlyph.Star, 3.0, words.Title, words.Line, delegate
		{
			ClickyAnalytics.TrackPaywallDismissed(source.WireName());
			host.Close(PaywallCloseKind.Dismissed);
		}));
	}

	private void BuildPaymentProblemHeader()
	{
		string plan = accountTier switch
		{
			"mini" => Strings.Billing.Mini, 
			"pro" => Strings.Billing.Pro, 
			"max" => Strings.Billing.Max, 
			_ => Strings.Billing.YourPlan, 
		};
		header.Children.Add(PaywallSmallWindowParts.Header(pal, PaywallPaperGlyph.Card, -3.0, Strings.Billing.YourPaymentDidntGoThrough, Strings.Billing.UpdateYourCardToKeepPlan(plan), delegate
		{
			ClickyAnalytics.TrackPaywallDismissed(source.WireName());
			host.Close(PaywallCloseKind.Dismissed);
		}));
	}

	private void ChooseInterval(string interval)
	{
		if (!(selectedInterval == interval))
		{
			selectedInterval = interval;
			ClickyAnalytics.TrackPaywallIntervalToggled(payload.Surface, interval, payload.DefaultInterval ?? "month", source.WireName());
			if (!(headerSwitch is PaywallIntervalSwitch paywallIntervalSwitch) || paywallIntervalSwitch.Selected != interval)
			{
				SetHeaderSwitch();
			}
			ReferralPaywallDiscount referralDiscount = ReferralDiscount;
			if ((object)referralDiscount != null && referralDiscount.AppliesToYearlyPlans)
			{
				RefreshReferralBanner();
			}
			plansPage?.SetInterval(interval);
			host.ContentResized();
		}
	}

	private void BuildBody()
	{
		body.Children.Clear();
		actionButtons.Clear();
		ReferralPaywallDiscount referralDiscount = ReferralDiscount;
		referralBanner = (((object)referralDiscount != null) ? ReferralBanner(referralDiscount) : null);
		if ((object)referralBanner != null)
		{
			body.Children.Add(referralBanner);
		}
		foreach (FrameworkElement item in ContentSection())
		{
			body.Children.Add(item);
		}
		string text = launchErrorText;
		if (text != null)
		{
			body.Children.Add(ErrorRow(text));
		}
	}

	private IEnumerable<FrameworkElement> ContentSection()
	{
		if (IsPlansPage)
		{
			StackPanel stackPanel = new StackPanel
			{
				Spacing = 14.0
			};
			plansPage = new PaywallPlansPage(pal, new PaywallPlansPage.Setup(OfferedPlans, payload.SupportsYearly, currentTier, currentInterval, planContext, sellsMonthlyAllowance, ShowsFreeCard, source.OffersFreeOption(), currentTier == "free", AllowsDowngrade: true, accountResetPriceDisplay, ReferralDiscount, paywallCase, ((object)ProResetCardOffer() != null) ? Strings.Billing.AnythingYouDontUseDoesnt : words.Footnote, host.OpenLink, OfferedPlans.Any((PaywallPlanOption p) => p.Key == "pro") ? "pro" : OfferedPlans.FirstOrDefault()?.Key, TagsCurrentPlan: false, ProResetCardOffer()), selectedInterval);
			plansPage.PlanChosen += delegate(PaywallPlanOption plan)
			{
				OnTapPlanAsync(plan);
			};
			plansPage.FreeChosen += delegate
			{
				ClickyAnalytics.TrackPaywallFreeSelected(source.WireName());
				host.Close(PaywallCloseKind.FreeChosen);
			};
			plansPage.CompareToggled += host.ContentResizedKeepingTop;
			stackPanel.Children.Add(plansPage);
			FrameworkElement frameworkElement = CreditsAction();
			if ((object)frameworkElement != null)
			{
				stackPanel.Children.Add(frameworkElement);
			}
			yield return stackPanel;
		}
		else if (paywallCase == PaywallCase.MaxOutOfUsage)
		{
			FrameworkElement frameworkElement2 = MaxOutOfUsageActions();
			if ((object)frameworkElement2 != null)
			{
				yield return frameworkElement2;
			}
		}
		else if (paywallCase == PaywallCase.MaxedOut)
		{
			yield return BenefitRow(Loc.Server(payload.Body), ((object)payload.Credits != null) ? Strings.Billing.YourUsageResetsEach : Strings.Billing.YourAgentMessagesRefresh);
			FrameworkElement frameworkElement3 = CreditsAction();
			if ((object)frameworkElement3 != null)
			{
				yield return frameworkElement3;
			}
		}
		else
		{
			yield return CtaButton();
		}
	}

	private PaywallResetCardOffer? ProResetCardOffer()
	{
		if (currentTier != "pro" || source != PaywallSource.LimitHit || paywallCase != PaywallCase.ProOutOfUsage)
		{
			return null;
		}
		string text = payload.Credits?.Reset?.PriceDisplay;
		object obj;
		if (text == null || text.Length <= 0)
		{
			string text2 = accountResetPriceDisplay;
			obj = ((text2 != null && text2.Length > 0) ? text2 : (isPreview ? "$10" : null));
		}
		else
		{
			obj = text;
		}
		string text3 = (string)obj;
		if (text3 == null)
		{
			return null;
		}
		return new PaywallResetCardOffer(text3, IsFree: false, delegate
		{
			if (!isPreview)
			{
				ResetAsync();
			}
		});
	}

	private async Task OnTapPlanAsync(PaywallPlanOption plan)
	{
		PaywallPlansPage page = plansPage;
		if ((object)page != null && !isLaunchingReset && !isPreview)
		{
			page.SetLaunchingPlan(plan.Key);
			SetActionButtonsEnabled(on: false);
			SetError(null);
			string interval = page.IntervalFor(plan);
			ClickyAnalytics.TrackPaywallCTAClicked(payload.Surface, plan.Key, interval, source.WireName());
			string text;
			try
			{
				text = await host.StartCheckoutAsync(plan.Key, interval, payload.Surface, source);
			}
			catch (Exception ex)
			{
				text = ex.Message;
			}
			page.SetLaunchingPlan(null);
			SetActionButtonsEnabled(on: true);
			if (text == null)
			{
				host.Close(PaywallCloseKind.HandedOff);
			}
			else
			{
				SetError(text);
			}
		}
	}

	private FrameworkElement? CreditsAction()
	{
		PaywallCredits credits = payload.Credits;
		if ((object)credits == null)
		{
			return null;
		}
		PaywallCreditReset reset = credits.Reset;
		if ((object)reset != null)
		{
			if (paywallCase != PaywallCase.ProOutOfUsage)
			{
				return ResetButton(reset);
			}
			return null;
		}
		string contactEmail = credits.ContactEmail;
		if (contactEmail != null && contactEmail.Length > 0)
		{
			return EmailUsButton(contactEmail);
		}
		return null;
	}

	private FrameworkElement ResetButton(PaywallCreditReset reset)
	{
		string title = Strings.Billing.OrResetThisMonth(reset.PriceDisplay);
		Color? outlineInk = (pal.IsDark ? ((Color?)null) : new Color?(DS.Black(0.7)));
		GelButton gelButton = new GelButton(title, GelAppearance.SecondaryOutline, GelButton.Sizing.Normal, 100.0, null, null, null, outlineInk)
		{
			HorizontalAlignment = HorizontalAlignment.Stretch
		};
		gelButton.Click += delegate
		{
			ResetAsync();
		};
		actionButtons.Add(gelButton);
		return gelButton;
	}

	private async Task ResetAsync()
	{
		if (isLaunchingReset || isPreview)
		{
			return;
		}
		SetError(null);
		if (!host.ShowCreditResetCard())
		{
			isLaunchingReset = true;
			plansPage?.SetButtonsEnabled(on: false);
			SetActionButtonsEnabled(on: false);
			Log.Info("Billing", $"paywall: reset clicked (surface={payload.Surface}, source={source.WireName()})");
			string text;
			try
			{
				text = await host.StartCreditResetAsync(payload.Surface, source);
			}
			catch (Exception ex)
			{
				text = ex.Message;
			}
			isLaunchingReset = false;
			plansPage?.SetButtonsEnabled(on: true);
			SetActionButtonsEnabled(on: true);
			if (text == null)
			{
				host.Close(PaywallCloseKind.HandedOff);
			}
			else
			{
				SetError(text);
			}
		}
	}

	private FrameworkElement EmailUsButton(string email)
	{
		GelButton gelButton = new GelButton(Strings.Billing.NeedMoreEmailUs, GelAppearance.SecondaryWhite, GelButton.Sizing.Large, 100.0)
		{
			HorizontalAlignment = HorizontalAlignment.Stretch
		};
		gelButton.Click += delegate
		{
			Log.Info("Billing", "paywall: email us clicked (surface=" + payload.Surface + ")");
			host.EmailForMoreUsage(email);
			host.Close(PaywallCloseKind.HandedOff);
		};
		actionButtons.Add(gelButton);
		return gelButton;
	}

	private void SetActionButtonsEnabled(bool on)
	{
		foreach (GelButton actionButton in actionButtons)
		{
			actionButton.IsEnabledGel = on;
		}
	}

	private FrameworkElement CtaButton()
	{
		GelButton cta = (payload.IsPaymentProblem ? PaywallSmallWindowParts.Button(Strings.Billing.UpdateCard, GelAppearance.PrimaryBlue) : new GelButton(payload.CtaLabel, GelAppearance.PrimaryBlue, GelButton.Sizing.Large, 100.0, "\uf4a5")
		{
			HorizontalAlignment = HorizontalAlignment.Stretch
		});
		cta.IsLoading = isLaunchingCheckout;
		cta.Click += async delegate
		{
			if (!isLaunchingCheckout && !isPreview)
			{
				isLaunchingCheckout = true;
				cta.IsLoading = true;
				cta.IsEnabledGel = false;
				SetError(null);
				ClickyAnalytics.TrackPaywallCTAClicked(payload.Surface, null, null, source.WireName());
				string text2;
				try
				{
					string text = ((!payload.IsPaymentProblem) ? (await host.StartCheckoutAsync("pro", "month", payload.Surface, source)) : (await host.OpenPortalAsync()));
					text2 = text;
				}
				catch (Exception ex)
				{
					text2 = ex.Message;
				}
				isLaunchingCheckout = false;
				cta.IsLoading = false;
				cta.IsEnabledGel = true;
				if (text2 == null)
				{
					host.Close(PaywallCloseKind.HandedOff);
				}
				else
				{
					SetError(text2);
				}
			}
		};
		return cta;
	}

	private void SetError(string? error)
	{
		if (error == launchErrorText)
		{
			return;
		}
		launchErrorText = error;
		if (body.Children.Count > 0)
		{
			UIElementCollection children = body.Children;
			if (children[children.Count - 1] is FrameworkElement { Tag: string tag } frameworkElement && tag == "error")
			{
				body.Children.Remove(frameworkElement);
			}
		}
		if (error != null)
		{
			FrameworkElement frameworkElement2 = ErrorRow(error);
			body.Children.Add(frameworkElement2);
			if (!Anim.Instant)
			{
				frameworkElement2.Opacity = 0.0;
				frameworkElement2.Translation = new Vector3(0f, -3f, 0f);
				Anim.OpacitySpring(frameworkElement2, 1f, new SwiftSpring(0.35, 0.75));
				Anim.TranslationSpring(frameworkElement2, Vector3.Zero, new SwiftSpring(0.35, 0.75));
			}
		}
		host.ContentResized();
	}

	private FrameworkElement ErrorRow(string text)
	{
		TextBlock textBlock = Icons.Glyph("\ue7ba", 10.0, pal.ErrorText);
		textBlock.VerticalAlignment = VerticalAlignment.Top;
		textBlock.Margin = new Thickness(0.0, 1.0, 0.0, 0.0);
		TextBlock textBlock2 = Ui.Text(text, 11.0, FontWeights.Normal, pal.ErrorText, TextAlignment.Left, 0, wrap: true);
		Grid obj = new Grid
		{
			ColumnSpacing = 6.0,
			Tag = "error",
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
			Children = { (UIElement)textBlock }
		};
		Grid.SetColumn(textBlock2, 1);
		obj.Children.Add(textBlock2);
		return obj;
	}

	private FrameworkElement ReferralBanner(ReferralPaywallDiscount d)
	{
		Grid row = new Grid
		{
			ColumnSpacing = 8.0
		};
		Path path = Icons.PathIcon("M3,8 h18 v4 h-18 z M4,13 h7 v8 h-7 z M13,13 h7 v8 h-7 z M11,8 h2 v13 h-2 z M12,7.5 C10.5,4 7.5,3 6.6,4.6 C5.7,6.2 8,7.6 12,7.5 Z M12,7.5 C13.5,4 16.5,3 17.4,4.6 C18.3,6.2 16,7.6 12,7.5 Z", 12.0, pal.Accent);
		path.VerticalAlignment = VerticalAlignment.Center;
		Part(path, GridLength.Auto);
		string referrerFirstName = d.ReferrerFirstName;
		if (referrerFirstName != null)
		{
			Grid grid = new Grid
			{
				Width = 20.0,
				Height = 20.0,
				VerticalAlignment = VerticalAlignment.Center
			};
			grid.Children.Add(new Ellipse
			{
				Fill = Ui.Brush(pal.Accent)
			});
			grid.Children.Add(Ui.Text(referrerFirstName.Substring(0, 1).ToUpperInvariant(), 10.0, FontWeights.Bold, Colors.White).Center());
			string referrerAvatarUrl = d.ReferrerAvatarUrl;
			if (referrerAvatarUrl != null)
			{
				Ellipse item = new Ellipse
				{
					FlowDirection = FlowDirection.LeftToRight,
					Fill = new ImageBrush
					{
						ImageSource = new BitmapImage(new Uri(referrerAvatarUrl)),
						Stretch = Stretch.UniformToFill
					}
				};
				grid.Children.Add(item);
			}
			grid.Children.Add(new Ellipse
			{
				Stroke = Ui.Brush(DS.White(0.8)),
				StrokeThickness = 1.0
			});
			Part(grid, GridLength.Auto);
		}
		TextBlock textBlock = Ui.Text("", 12.5, FontWeights.Medium, pal.Primary);
		textBlock.VerticalAlignment = VerticalAlignment.Center;
		textBlock.TextWrapping = TextWrapping.NoWrap;
		textBlock.TextTrimming = TextTrimming.CharacterEllipsis;
		string[] array = d.InviteSentenceFor(payload.SupportsYearly && selectedInterval == "year").Split("**");
		for (int i = 0; i < array.Length; i++)
		{
			textBlock.Inlines.Add((i % 2 == 1) ? new Run
			{
				Text = array[i],
				FontWeight = FontWeights.Bold
			} : new Run
			{
				Text = array[i]
			});
		}
		Part(textBlock, new GridLength(1.0, GridUnitType.Star));
		return new Border
		{
			Child = row,
			Padding = new Thickness(11.5, 8.5, 11.5, 8.5),
			CornerRadius = new CornerRadius(12.0),
			Background = Ui.Brush(pal.Accent.WithAlpha(0.1)),
			BorderBrush = Ui.Brush(pal.Accent.WithAlpha(0.25)),
			BorderThickness = new Thickness(0.5)
		};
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

	private FrameworkElement? MaxOutOfUsageActions()
	{
		string email = payload.Credits?.ContactEmail;
		if (email == null || email.Length <= 0)
		{
			return null;
		}
		GelButton gelButton = new GelButton(Strings.Common.EmailUs, GelAppearance.PrimaryBlue, GelButton.Sizing.Large, 100.0)
		{
			HorizontalAlignment = HorizontalAlignment.Stretch
		};
		gelButton.Click += delegate
		{
			Log.Info("Billing", "paywall: email us clicked (surface=" + payload.Surface + ")");
			host.EmailForMoreUsage(email);
			host.Close(PaywallCloseKind.HandedOff);
		};
		actionButtons.Add(gelButton);
		return gelButton;
	}

	private FrameworkElement BenefitRow(string title, string subtitle)
	{
		Ellipse item = new Ellipse
		{
			Width = 6.0,
			Height = 6.0,
			Fill = Ui.Brush(pal.Accent),
			VerticalAlignment = VerticalAlignment.Top,
			Margin = new Thickness(5.0, 7.0, 5.0, 0.0)
		};
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 2.0
		};
		stackPanel.Children.Add(Ui.Text(title, 14.0, FontWeights.SemiBold, pal.Primary, TextAlignment.Left, 0, wrap: true));
		TextBlock textBlock = Ui.Text(subtitle, 11.0, FontWeights.Normal, pal.Secondary, TextAlignment.Left, 2, wrap: true);
		textBlock.TextTrimming = TextTrimming.CharacterEllipsis;
		stackPanel.Children.Add(textBlock);
		Grid grid = new Grid
		{
			ColumnSpacing = 11.0
		};
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, GridUnitType.Star)
		});
		grid.Children.Add(item);
		Grid.SetColumn(stackPanel, 1);
		grid.Children.Add(stackPanel);
		return new Border
		{
			Child = grid,
			Padding = new Thickness(11.5, 9.5, 11.5, 9.5),
			CornerRadius = new CornerRadius(12.0),
			Background = Ui.Brush(pal.BenefitSurface),
			BorderBrush = Ui.Brush(pal.BenefitBorder),
			BorderThickness = new Thickness(0.5)
		};
	}
}
