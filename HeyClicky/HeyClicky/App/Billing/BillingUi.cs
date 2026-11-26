using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;
using HeyClicky.Agents.Backend;
using HeyClicky.App.Services;
using HeyClicky.Contracts;
using HeyClicky.Core.Billing;
using HeyClicky.Core.Telemetry;
using HeyClicky.Core.Worker;
using HeyClicky.Platform.Win32;
using Microsoft.UI.Dispatching;

namespace HeyClicky.App.Billing;

public sealed class BillingUi : IPaywallCardHost
{
	private sealed class BillingSignedOutException : Exception
	{
		public BillingSignedOutException()
			: base("not signed in")
		{
		}
	}

	private const string Area = "Billing";

	private readonly WorkerClient worker;

	private readonly DispatcherQueue ui;

	private readonly Action<string> openUrl;

	private readonly Action tuckAway;

	private readonly bool excludeFromCapture;

	private PaywallWindow? window;

	private PaywallCard? card;

	private PaywallSource source;

	private PaywallPayload? payload;

	private int presentation;

	private ReferralPaywallDiscount? previewReferral;

	private DispatcherQueueTimer? paidReturnTimer;

	private DateTimeOffset? lastPaidPlanCelebratedAt;

	private bool creditResetPending;

	private DispatcherQueueTimer? creditResetReturnTimer;

	private bool showingPreview;

	private InviteOfferCard? inviteCard;

	private const double InviteWindowWidth = 440.0;

	private DispatcherQueueTimer? friendWatch;

	private DateTimeOffset friendWatchQuickUntil;

	private DateTimeOffset friendWatchUntil;

	private static readonly string FriendWatchPath = AppPaths.Combine("friend-watch.txt");

	private (PaywallPayload Payload, PaywallSource Source, DateTimeOffset At)? heldBack;

	private DispatcherQueueTimer? quietWatch;

	private static readonly TimeSpan HeldBackLifetime = TimeSpan.FromMinutes(15L);

	public BillingStateService State { get; }

	public BillingPlanCard PlanCard => BillingPlanCard.From(State);

	public Action<BillingPageIntent>? OpenBillingPage { get; set; }

	public BillingPlansPopup PlansPopup { get; }

	public Func<string> CursorColorHex { get; set; } = () => "#3380FF";

	public bool ManagesPlanInApp
	{
		get
		{
			if (State.IsUnlimited && !State.IsTeamManagedPlan && !State.IsReferralProMonth)
			{
				return (object)State.Plan?.Subscription != null;
			}
			return false;
		}
	}

	public Action? OpenInvitesPage { get; set; }

	public bool IsPaywallVisible => window?.IsShowing ?? false;

	private ReferralPaywallDiscount? PaywallReferralDiscount
	{
		get
		{
			if (!State.IsReferralProMonth)
			{
				return State.ReferralDiscount;
			}
			return null;
		}
	}

	public InviteOfferCard? InviteCard
	{
		get
		{
			PaywallWindow? paywallWindow = window;
			if ((object)paywallWindow == null || !paywallWindow.IsShowing)
			{
				return null;
			}
			return inviteCard;
		}
	}

	public static Func<string?> QuietReasonNow { get; set; } = () => (!QuietContext.IgnoredForTests) ? ((QuietContext.QueryNotificationState() != QuietContext.NotificationState.PresentationMode) ? ((!QuietContext.IsAnotherAppUsingMicrophone()) ? null : "on a call") : "presenting") : null;

	public PaywallCard? Card
	{
		get
		{
			PaywallWindow? paywallWindow = window;
			if ((object)paywallWindow == null || !paywallWindow.IsShowing)
			{
				return null;
			}
			return card;
		}
	}

	public PaywallWindow? Window => window;

	public Func<bool> CanSayLine { get; set; } = () => true;

	public Func<string> HoldShortcutDescription { get; set; } = () => "ctrl + alt";

	private string HoldToTalkHint => Strings.Billing.HoldAnytimeToTalk(HoldShortcutDescription());

	public event Action? Changed;

	public event Action<string?, string?>? PlanChangeFinished;

	public event Action<PaywallSource, PaywallPayload>? PaywallShown;

	public event Action<PaywallSource, PaywallCloseKind>? PaywallClosed;

	public event Action<string>? CursorLine;

	public BillingUi(BillingStateService state, WorkerClient worker, DispatcherQueue ui, Action<string> openUrl, Action tuckAway, bool excludeFromCapture)
	{
		BillingUi billingUi = this;
		State = state;
		this.worker = worker;
		this.ui = ui;
		this.openUrl = openUrl;
		this.tuckAway = tuckAway;
		this.excludeFromCapture = excludeFromCapture;
		PlansPopup = new BillingPlansPopup(this, worker, excludeFromCapture);
		PlansPopup.Finished += delegate(string? notice, string? error)
		{
			billingUi.PlanChangeFinished?.Invoke(notice, error);
		};
		state.Changed += delegate
		{
			ui.TryEnqueue(billingUi.OnStateChanged);
		};
		state.PaidPlanStarted += delegate(object? _, string tier)
		{
			ui.TryEnqueue(delegate
			{
				billingUi.OnPaidPlanStarted(tier);
			});
		};
		state.CreditResetApplied += delegate
		{
			ui.TryEnqueue(billingUi.OnCreditResetApplied);
		};
		BillingPaywallDetector.PaywallDetected += delegate(PaywallPayload p, JsonElement raw)
		{
			ui.TryEnqueue(delegate
			{
				billingUi.ShowPaywall(p, PaywallSource.LimitHit);
				billingUi.State.RefreshAsync();
			});
		};
	}

	public Task RefreshAsync()
	{
		return State.RefreshAsync();
	}

	public async Task<string?> RunPlanActionAsync(BillingPlanActionKind kind)
	{
		switch (kind)
		{
		case BillingPlanActionKind.TryAgain:
			await State.RefreshAsync();
			return null;
		case BillingPlanActionKind.Upgrade:
			return ShowPaywall(PaywallSource.SettingsUpgradeButton) ? null : BillingPlanCard.ActionErrorText(signedOut: false);
		case BillingPlanActionKind.FixPayment:
		case BillingPlanActionKind.ManageSubscription:
		{
			Action<BillingPageIntent> openBillingPage2 = OpenBillingPage;
			if (openBillingPage2 != null)
			{
				openBillingPage2(BillingPageIntent.Overview);
				return null;
			}
			return await ManageBillingAsync((kind == BillingPlanActionKind.FixPayment) ? "settings_fix_payment" : "settings_manage_subscription");
		}
		case BillingPlanActionKind.SwitchToYearly:
		{
			bool flag = ManagesPlanInApp;
			if (flag)
			{
				string currentTier = State.CurrentTier;
				bool flag2 = ((currentTier == "pro" || currentTier == "max") ? true : false);
				flag = flag2;
			}
			if (flag)
			{
				ClickyAnalytics.TrackAnnualBillingSwitchClicked(State.CurrentTier);
				PlansPopup.OpenChangeAsync(State.CurrentTier, "year");
				return null;
			}
			return await SwitchToYearlyAsync();
		}
		case BillingPlanActionKind.CancelPlan:
		{
			Action<BillingPageIntent> openBillingPage = OpenBillingPage;
			if (openBillingPage != null)
			{
				openBillingPage(BillingPageIntent.Cancel);
				return null;
			}
			return await CancelPlanAsync();
		}
		case BillingPlanActionKind.ResetCredits:
			return (!ShowCreditResetCard("settings")) ? (await StartCreditResetAsync("settings")) : null;
		case BillingPlanActionKind.EmailForMoreUsage:
		{
			string text = State.Credits?.ContactEmail;
			if (text != null && text.Length > 0)
			{
				EmailForMoreUsage(text, "settings");
			}
			return null;
		}
		case BillingPlanActionKind.SwitchToCredits:
			return await SwitchToCreditsAsync("settings");
		case BillingPlanActionKind.ViewTeam:
			openUrl("https://team.heyclicky.com");
			tuckAway();
			return null;
		default:
			return null;
		}
	}

	public Task<string?> StartCancelFlowAsync()
	{
		return PlansPopup.StartCancelAsync();
	}

	public void ShowBillingPlans(bool allowsDowngrade)
	{
		PlansPopup.ShowPlans(allowsDowngrade);
	}

	public Task ShowPlanChangeAsync(string plan, string interval)
	{
		return PlansPopup.OpenChangeAsync(plan, interval);
	}

	internal void MakeWayForBillingPopup()
	{
		PaywallWindow? paywallWindow = window;
		if ((object)paywallWindow != null && paywallWindow.IsShowing)
		{
			window.Dismiss();
			card = null;
			inviteCard = null;
		}
		try
		{
			tuckAway();
		}
		catch (Exception ex)
		{
			Log.Warn("Billing", "tuck away: " + ex.Message);
		}
	}

	public void OpenStripePage(string url, bool watchForPlanChange = true)
	{
		tuckAway();
		openUrl(url);
		if (watchForPlanChange)
		{
			State.BeginWatchingForBrowserPlanChange();
		}
	}

	public async Task<string?> ManageBillingAsync(string analyticsSource = "settings_manage_subscription")
	{
		try
		{
			await OpenPortalOrThrowAsync(analyticsSource);
			return null;
		}
		catch (Exception ex) when (!(ex is OutOfMemoryException))
		{
			Log.Warn("Billing", "portal launch failed: " + ex.Message);
			return BillingPlanCard.ActionErrorText(IsSignedOut(ex));
		}
	}

	public async Task<string?> CancelPlanAsync()
	{
		_ = 1;
		try
		{
			CancelPlanResponse response;
			try
			{
				response = await worker.CreateCancelPlanSessionAsync();
			}
			catch (WorkerHttpException ex) when ((uint)(ex.Status - 404) <= 1u)
			{
				await OpenPortalOrThrowAsync("settings_cancel_plan");
				return null;
			}
			if ((object)response == null)
			{
				throw new BillingSignedOutException();
			}
			Uri result;
			bool flag = !Uri.TryCreate(response.Url, UriKind.Absolute, out result);
			if (!flag)
			{
				string scheme = result.Scheme;
				bool flag2 = ((scheme == "https" || scheme == "http") ? true : false);
				flag = !flag2;
			}
			if (flag)
			{
				throw new JsonException("cancel URL missing");
			}
			tuckAway();
			openUrl(result.AbsoluteUri);
			State.BeginWatchingForBrowserPlanChange();
			Log.Info("Billing", $"cancel page opened in the browser: offered={response.Offered} host={result.Host}");
			ClickyAnalytics.TrackCancelPlanOpened(response.Offered);
			return null;
		}
		catch (Exception ex2) when (!(ex2 is OutOfMemoryException))
		{
			Log.Warn("Billing", "cancel page launch failed: " + ex2.Message);
			return BillingPlanCard.ActionErrorText(IsSignedOut(ex2));
		}
	}

	public async Task<string?> SwitchToYearlyAsync()
	{
		string currentTier = State.CurrentTier;
		if ((!(currentTier == "pro") && !(currentTier == "max")) || 1 == 0)
		{
			return null;
		}
		ClickyAnalytics.TrackAnnualBillingSwitchClicked(currentTier);
		try
		{
			await OpenCheckoutOrThrowAsync(currentTier, "year", "settings_plan_section", null, null);
			return null;
		}
		catch (Exception ex) when (!(ex is OutOfMemoryException))
		{
			Log.Warn("Billing", "yearly checkout failed: " + ex.Message);
			return BillingPlanCard.ActionErrorText(IsSignedOut(ex));
		}
	}

	public async Task<string?> SwitchToCreditsAsync(string? source)
	{
		Log.Info("Billing", "switch to credits: " + (source ?? "notice"));
		try
		{
			if ((object)(await worker.SwitchToCreditsAsync()) == null)
			{
				ClickyAnalytics.TrackCreditsAction("switch_failed", source);
				return BillingPlanCard.ActionErrorText(signedOut: true);
			}
			ClickyAnalytics.TrackCreditsAction("switched_now", source);
			await State.RefreshAsync();
			SayLine(Strings.Billing.VDoneVoiceAnd);
			return null;
		}
		catch (Exception ex) when (!(ex is OutOfMemoryException))
		{
			Log.Warn("Billing", "switch to credits failed: " + ex.Message);
			ClickyAnalytics.TrackCreditsAction("switch_failed", source);
			string result;
			if (ex is WorkerHttpException ex2 && !IsSignedOut(ex))
			{
				string text = WorkerClient.ServerMessage(ex2.Body);
				if (text != null)
				{
					result = text;
					goto IL_020d;
				}
			}
			result = BillingPlanCard.ActionErrorText(IsSignedOut(ex));
			goto IL_020d;
			IL_020d:
			return result;
		}
	}

	public async Task<string?> StartCreditResetAsync(string source, bool tucksAway = true)
	{
		_ = 1;
		try
		{
			PlanCredits? credits = State.Credits;
			bool flag = (object)credits != null && credits.FreeResets > 0;
			WorkerClient workerClient = worker;
			string purchaseSource = "credit_reset_" + source;
			bool useFreeReset = flag;
			CreditResetResponse creditResetResponse = (await workerClient.CreateCreditResetCheckoutAsync(default(CancellationToken), purchaseSource, useFreeReset)) ?? throw new BillingSignedOutException();
			if (creditResetResponse.Applied == true)
			{
				if (tucksAway)
				{
					tuckAway();
				}
				Log.Info("Billing", "free usage reset applied: source=" + source);
				ClickyAnalytics.TrackCreditsAction("reset_free_applied", source);
				await State.RefreshAsync();
				return null;
			}
			useFreeReset = !Uri.TryCreate(creditResetResponse.Url, UriKind.Absolute, out Uri result);
			if (!useFreeReset)
			{
				purchaseSource = result.Scheme;
				bool flag2 = ((purchaseSource == "https" || purchaseSource == "http") ? true : false);
				useFreeReset = !flag2;
			}
			if (useFreeReset)
			{
				throw new JsonException("reset checkout URL missing");
			}
			if (tucksAway)
			{
				tuckAway();
			}
			openUrl(result.AbsoluteUri);
			creditResetPending = true;
			State.BeginWatchingForCreditReset();
			Log.Info("Billing", "usage reset checkout opened in the browser: source=" + source + " host=" + result.Host);
			ClickyAnalytics.TrackCreditsAction("reset_checkout_opened", source);
			return null;
		}
		catch (Exception ex) when (!(ex is OutOfMemoryException))
		{
			Log.Warn("Billing", "usage reset checkout failed: " + ex.Message);
			ClickyAnalytics.TrackCreditsAction("reset_checkout_failed", source);
			return CreditsFailureMessage(ex);
		}
	}

	private static string CreditsFailureMessage(Exception ex)
	{
		if (ex is WorkerHttpException ex2)
		{
			try
			{
				if (JsonNode.Parse(ex2.Body) is JsonObject jsonObject)
				{
					JsonNode? jsonNode = jsonObject["message"];
					if (jsonNode != null && jsonNode.GetValueKind() == JsonValueKind.String)
					{
						string value = jsonObject["message"].GetValue<string>();
						if (value != null && value.Length > 0)
						{
							return value;
						}
					}
				}
			}
			catch (JsonException)
			{
			}
		}
		return Strings.Billing.SomethingWentWrongPlease;
	}

	public void EmailForMoreUsage(string email, string source)
	{
		Log.Info("Billing", "email for more usage (" + source + ")");
		ClickyAnalytics.TrackCreditsAction("email_for_more", source);
		tuckAway();
		openUrl(CreditsUsageText.MoreUsageEmailUrl(email));
	}

	private void OnCreditResetApplied()
	{
		creditResetPending = false;
		creditResetReturnTimer?.Stop();
		creditResetReturnTimer = null;
	}

	public bool ShowPaywall(PaywallSource source)
	{
		PaywallPayload manualUpgradePayload = State.ManualUpgradePayload;
		if ((object)manualUpgradePayload == null)
		{
			Log.Info("Billing", "no upgrade to offer (" + State.CurrentTier + "); paywall not shown");
			return false;
		}
		return ShowPaywall(manualUpgradePayload, source);
	}

	public async Task<bool> ShowOnboardingPaywallAsync()
	{
		string userId = State.AuthenticatedUserId;
		if (userId == null)
		{
			return NotShown("signed out");
		}
		if (IsPaywallVisible)
		{
			return NotShown("a " + source.WireName() + " card is up");
		}
		int generation = presentation;
		await State.RefreshAsync();
		if (State.AuthenticatedUserId != userId)
		{
			return NotShown("the account changed");
		}
		if ((object)State.Plan == null)
		{
			return NotShown("the plan is unknown");
		}
		if (State.CurrentTier != "free" || State.IsTeamManagedPlan)
		{
			return NotShown("a " + (State.IsTeamManagedPlan ? "team" : State.CurrentTier) + " plan");
		}
		if (generation != presentation)
		{
			return NotShown("another card came up");
		}
		PaywallPayload manualUpgradePayload = State.ManualUpgradePayload;
		if ((object)manualUpgradePayload == null)
		{
			return NotShown("no upgrade to offer");
		}
		return ShowPaywall(manualUpgradePayload, PaywallSource.OnboardingCompleted);
		static bool NotShown(string why)
		{
			Log.Info("Billing", "onboarding paywall not shown: " + why);
			return false;
		}
	}

	public bool ShowPaywall(PaywallPayload payload, PaywallSource source, string? previewTier = null, PlanCardContext? previewContext = null)
	{
		bool flag = previewTier != null;
		if (!flag && WaitsOutQuiet(source))
		{
			string text = QuietReasonNow();
			if (text != null)
			{
				heldBack = (payload, source, DateTimeOffset.Now);
				StartQuietWatch();
				Log.Info("Billing", $"paywall held back: {text} (source={source.WireName()})");
				return false;
			}
		}
		heldBack = null;
		if (!flag && !source.OffersFreeOption() && !payload.IsPaymentProblem && ManagesPlanInApp && payload.UpgradeOptions.Count > 0)
		{
			PlansPopup.ShowPlans(allowsDowngrade: false, source == PaywallSource.LimitHit, (source == PaywallSource.LimitHit) ? payload.ResetAt : null);
			Log.Info("Billing", "paywall → billing popup's plans (source=" + source.WireName() + ")");
			return true;
		}
		try
		{
			tuckAway();
		}
		catch (Exception ex)
		{
			Log.Warn("Billing", "tuck away: " + ex.Message);
		}
		presentation++;
		previewReferral = null;
		this.source = source;
		this.payload = payload;
		PaywallPalette palette = PaywallPalette.Current();
		if (flag)
		{
			PlansPopup.Close();
		}
		showingPreview = flag;
		card = new PaywallCard(payload, source, palette, previewTier ?? State.PlansPageTier, (flag && previewTier != "free") ? null : PaywallReferralDiscount, this, State.PlansUseCredits, previewContext ?? PlanCardContext.From(State.Plan, State.PlansUseCredits || (object)payload.Credits != null), (flag || State.IsReferralProMonth) ? null : State.CurrentBillingInterval, flag ? null : State.Credits?.ResetPriceDisplay, previewTier ?? State.CurrentTier, flag);
		inviteCard = null;
		if ((object)window == null)
		{
			window = new PaywallWindow(excludeFromCapture);
		}
		window.Present(card, PaywallCardWidth(payload, source, card.ShowsResetCard), palette);
		Log.Info("Billing", $"paywall shown: source={source.WireName()} surface={payload.Surface} reason={payload.Reason ?? "-"} plans={payload.UpgradeOptions.Count}");
		ClickyAnalytics.TrackPaywallShown(payload.Surface, payload.Reason, payload.CurrentUsage, payload.Limit, payload.PriceDisplay, source.WireName(), source.OffersFreeOption(), payload.UpgradeOptions.Select((PaywallPlanOption o) => o.Key), payload.SupportsYearly, payload.DefaultInterval, payload.Credits?.UsedPercent, (object)payload.Credits?.Reset != null, payload.Credits?.ContactEmail != null, State.Plan?.Pricing?.Currency, State.Credits?.Nudge?.Level, State.IsReferralProMonth);
		if (!flag && WaitsOutQuiet(source))
		{
			StartQuietWatch();
		}
		if (State.AuthenticatedUserId != null)
		{
			State.RefreshReferralAsync();
		}
		this.PaywallShown?.Invoke(source, payload);
		return true;
	}

	internal static double PaywallCardWidth(PaywallPayload payload, PaywallSource source, bool withResetCard = false)
	{
		if (!payload.IsPaymentProblem)
		{
			IReadOnlyList<PaywallPlanOption> readOnlyList = payload.PlanOptions ?? payload.Plans;
			if (readOnlyList == null || readOnlyList.Count != 0)
			{
				if (payload.UpgradeOptions.Count == 0)
				{
					return 400.0;
				}
				return PlansPageWidth(payload.UpgradeOptions.Count + (source.ShowsFreeOption() ? 1 : 0) + (withResetCard ? 1 : 0));
			}
		}
		return 440.0;
	}

	public static double PlansPageWidth(int cardCount)
	{
		int num = ((cardCount <= 1) ? 560 : (cardCount switch
		{
			2 => 760, 
			3 => 1040, 
			_ => 1280, 
		}));
		return num;
	}

	public void DismissPaywall()
	{
		Close(PaywallCloseKind.Dismissed);
	}

	public bool ShowCreditResetCard(string source)
	{
		CreditResetOffer creditResetOffer = CreditResetOffer.From(State.Credits, State.IsTeamManagedPlan, source);
		if ((object)creditResetOffer == null)
		{
			return false;
		}
		return ShowCreditResetCard(creditResetOffer, ((object)State.ManualUpgradePayload == null) ? null : ((Action)delegate
		{
			ShowPaywall(PaywallSource.CreditResetCard);
		}));
	}

	private bool ShowCreditResetCard(CreditResetOffer offer, Action? upgrade, bool isPreview = false)
	{
		string text = offer.Source;
		showingPreview = isPreview;
		PaywallWindow? paywallWindow = window;
		if ((object)paywallWindow == null || !paywallWindow.IsShowing)
		{
			try
			{
				tuckAway();
			}
			catch (Exception ex)
			{
				Log.Warn("Billing", "tuck away: " + ex.Message);
			}
			source = PaywallSource.CreditResetCard;
		}
		presentation++;
		heldBack = null;
		card = null;
		inviteCard = null;
		PaywallPalette palette = PaywallPalette.Current();
		if ((object)window == null)
		{
			window = new PaywallWindow(excludeFromCapture);
		}
		window.Present(new CreditResetCard(offer, palette, this, upgrade, isPreview), 440.0, palette);
		Log.Info("Billing", "reset card shown: source=" + text);
		ClickyAnalytics.TrackCreditsAction("reset_card_shown", text, offer.IsFree, offer.FreeResetsAvailable);
		return true;
	}

	public bool ShowFeatureLimitCard(FeatureLimitCard.Offer offer, PaywallPayload payload, string? previewTier = null)
	{
		bool flag = previewTier != null;
		PaywallWindow? paywallWindow = window;
		if ((object)paywallWindow == null || !paywallWindow.IsShowing)
		{
			try
			{
				tuckAway();
			}
			catch (Exception ex)
			{
				Log.Warn("Billing", "tuck away: " + ex.Message);
			}
		}
		source = offer.Source;
		this.payload = null;
		presentation++;
		heldBack = null;
		card = null;
		inviteCard = null;
		showingPreview = flag;
		PaywallPalette paywallPalette = PaywallPalette.Current();
		if ((object)window == null)
		{
			window = new PaywallWindow(excludeFromCapture);
		}
		window.Present(new FeatureLimitCard(offer, paywallPalette, delegate
		{
			Close(PaywallCloseKind.Dismissed);
		}, delegate
		{
			ShowPaywall(payload, offer.Source, previewTier);
		}), 440.0, paywallPalette);
		Log.Info("Billing", $"feature limit card shown: {offer.Kind} (source={offer.Source.WireName()})");
		ClickyAnalytics.TrackPaywallFeatureLimit("shown", offer.Kind, offer.Source.WireName());
		return true;
	}

	public void PreviewConfirmSwitch(BillingConfirmSwitchPreview move)
	{
		MakeWayForBillingPopup();
		PlansPopup.PreviewConfirmSwitch(move);
	}

	public void PreviewPaywall(PaywallPreview kind)
	{
		string resetAt = DateTimeOffset.UtcNow.AddDays(14.0).ToString("O", CultureInfo.InvariantCulture);
		PlanSnapshot plan = State.Plan;
		bool plansUseCredits = true;
		PlanPricing planPricing = PreviewPricing(plan?.Pricing, withMini: false);
		PlanPricing planPricing2 = PreviewPricing(plan?.Pricing, withMini: true);
		PlanSnapshot snapshot = (((object)plan == null) ? null : plan with
		{
			Pricing = planPricing
		});
		switch (kind)
		{
		case PaywallPreview.OnboardingPlans:
		case PaywallPreview.OnboardingPlansWithMini:
		{
			PlanPricing pricing2 = ((kind == PaywallPreview.OnboardingPlansWithMini) ? planPricing2 : planPricing);
			Show(Manual("free", pricing2), PaywallSource.DeveloperOnboardingPreview, "free", pricing2);
			break;
		}
		case PaywallPreview.FreeOutOfUsage:
		case PaywallPreview.FreeOutOfUsageWithMini:
		{
			PlanPricing pricing = ((kind == PaywallPreview.FreeOutOfUsageWithMini) ? planPricing2 : planPricing);
			Show(PaywallPayloads.LocalMessagesLimit(0, 0, null, plan?.ProAgentsCap, plan?.MaxAgentsCap, plan?.ProYearlyAvailable == true, plan?.MaxYearlyAvailable == true, plansUseCredits, pricing, isDailyLimit: true, Context(pricing)), PaywallSource.LimitHit, "free", pricing);
			break;
		}
		case PaywallPreview.MiniOutOfUsage:
			Show(Manual("mini", planPricing), PaywallSource.LimitHit, "mini", planPricing);
			break;
		case PaywallPreview.ProOutOfUsage:
		{
			PaywallPayload paywallPayload2 = Manual("pro", planPricing);
			Show(((object)paywallPayload2 != null) ? paywallPayload2 with
			{
				ResetAt = resetAt
			} : null, PaywallSource.LimitHit, "pro", planPricing);
			break;
		}
		case PaywallPreview.MaxOutOfUsage:
		{
			PaywallPayload paywallPayload3 = Manual("pro", planPricing);
			Show(((object)paywallPayload3 != null) ? paywallPayload3 with
			{
				Plans = Array.Empty<PaywallPlanOption>(),
				PlanOptions = Array.Empty<PaywallPlanOption>(),
				ResetAt = resetAt,
				Credits = new PaywallCredits(100.0, null, "hi@heyclicky.com")
			} : null, PaywallSource.LimitHit, "max", planPricing);
			break;
		}
		case PaywallPreview.AppLimitFirst:
		case PaywallPreview.AppLimitAgain:
		{
			bool flag = kind == PaywallPreview.AppLimitAgain;
			Show(IntegrationLimits.AppLimitPaywall(snapshot, 2, flag ? "Slack" : "Notion", new global::_003C_003Ez__ReadOnlyArray<string>(new string[2] { "Gmail", "Google Calendar" }), (!flag) ? 1 : 4), PaywallSource.IntegrationLimit, "free", planPricing);
			break;
		}
		case PaywallPreview.CustomConnector:
			Show(IntegrationLimits.CustomConnectorPaywall(snapshot), PaywallSource.CustomConnectorLimit, "free", planPricing);
			break;
		case PaywallPreview.PaymentProblem:
		{
			PaywallPayload paywallPayload = Manual("pro", planPricing);
			Show(((object)paywallPayload != null) ? paywallPayload with
			{
				Reason = "payment_problem",
				Plans = null,
				PlanOptions = null,
				Credits = null
			} : null, PaywallSource.LimitHit, "pro", planPricing);
			break;
		}
		case PaywallPreview.ResetWindow:
		{
			PlansPopup.Close();
			CreditResetOffer offer = new CreditResetOffer("$10", 100.0, DateTimeOffset.UtcNow.AddDays(14.0), "developer_preview");
			ShowCreditResetCard(offer, delegate
			{
				PreviewPaywall(PaywallPreview.ProOutOfUsage);
			}, isPreview: true);
			break;
		}
		case PaywallPreview.InviteWindow:
			PreviewInviteOffer();
			break;
		case PaywallPreview.ChangePlan:
			ShowBillingPlans(allowsDowngrade: true);
			break;
		case PaywallPreview.ConfirmSwitch:
			PreviewConfirmSwitch(BillingConfirmSwitchPreview.ProMonthlyToMaxMonthly);
			break;
		case PaywallPreview.SwitchToNewPlan:
			MakeWayForBillingPopup();
			PlansPopup.PreviewScreen(confirmingSwitch: false);
			break;
		}
		PlanCardContext Context(PlanPricing? pricing3)
		{
			PlanSnapshot plan2 = (((object)plan == null) ? null : plan with
			{
				Pricing = pricing3
			});
			return PlanCardContext.From(plan2, plansUseCredits)with
			{
				FreeCountsPerDay = true
			};
		}
		PaywallPayload? Manual(string tier, PlanPricing? pricing3)
		{
			return PaywallPayloads.ManualUpgrade(tier, plan?.ProAgentsCap, plan?.MaxAgentsCap, plan?.ProYearlyAvailable == true, plan?.MaxYearlyAvailable == true, plansUseCredits, pricing3, Context(pricing3));
		}
		void Show(PaywallPayload? payload, PaywallSource source, string tier, PlanPricing? pricing3)
		{
			if ((object)payload == null)
			{
				Log.Warn("Billing", $"preview {kind}: no payload");
			}
			else
			{
				ShowPaywall(payload, source, tier, Context(pricing3));
			}
		}
	}

	private static PlanPricing PreviewPricing(PlanPricing? pricing, bool withMini)
	{
		IReadOnlyDictionary<string, PlanPrice> readOnlyDictionary = pricing?.Plans;
		Dictionary<string, PlanPrice> dictionary = ((readOnlyDictionary != null) ? new Dictionary<string, PlanPrice>(readOnlyDictionary) : new Dictionary<string, PlanPrice>());
		if (withMini && !dictionary.ContainsKey("mini"))
		{
			dictionary["mini"] = new PlanPrice("$8/mo");
		}
		return new PlanPricing(pricing?.Currency ?? "usd", withMini, dictionary, pricing?.YearlySavingsLabel);
	}

	private bool SwapInInviteOfferInsteadOfClosing()
	{
		PaywallWindow? paywallWindow = window;
		if ((object)paywallWindow != null && paywallWindow.IsShowing && (object)card != null)
		{
			PaywallPayload paywallPayload = payload;
			if ((object)paywallPayload != null && !paywallPayload.IsPaymentProblem && !source.OffersFreeOption())
			{
				if (!(State.CurrentTier != "free") && !State.IsTeamManagedPlan && !State.IsReferralProMonth)
				{
					string authenticatedUserId = State.AuthenticatedUserId;
					if (authenticatedUserId != null)
					{
						UsageOfferHistory shared = UsageOfferHistory.Shared;
						DateTimeOffset now = DateTimeOffset.Now;
						shared.MarkPaywallClosedWithoutSubscribing(authenticatedUserId, now);
						InviteOfferRule.Decision decision = (State.Credits?.InviteOffer ?? InviteOfferRule.Default).Decide(State.SignupDate, shared.InviteHistory(authenticatedUserId), now);
						InviteOfferCardModel inviteOfferCardModel = ((decision == InviteOfferRule.Decision.Due) ? InviteOfferCardModel.From(State.ReferralSnapshot) : null);
						Dictionary<string, object> context = shared.InviteAnalyticsProperties(authenticatedUserId, State.SignupDate, now);
						ClickyAnalytics.TrackPaywallClosedUnpaid(source.WireName(), ((object)inviteOfferCardModel != null) ? "shown" : ((decision == InviteOfferRule.Decision.Due) ? "no_referral_link" : InviteOfferRule.WireName(decision)), context);
						if ((object)inviteOfferCardModel == null)
						{
							return false;
						}
						shared.MarkInviteOfferShown(authenticatedUserId, now);
						presentation++;
						card = null;
						PaywallPalette palette = PaywallPalette.Current();
						inviteCard = CreateInviteCard(inviteOfferCardModel, palette);
						window.Present(inviteCard, 440.0, palette);
						Log.Info("Billing", "invite window shown in place of the paywall (" + source.WireName() + ")");
						ClickyAnalytics.TrackInviteOffer("shown", "window", context);
						return true;
					}
				}
				return false;
			}
		}
		return false;
	}

	private InviteOfferCard CreateInviteCard(InviteOfferCardModel offer, PaywallPalette palette)
	{
		return new InviteOfferCard(offer, palette, delegate
		{
			Close(PaywallCloseKind.Dismissed);
		}, delegate
		{
			Close(PaywallCloseKind.Dismissed);
			OpenInvitesPage?.Invoke();
		}, NoteInviteLinkCopied);
	}

	public void PreviewInviteOffer()
	{
		InviteOfferCardModel offer = InviteOfferCardModel.From(State.ReferralSnapshot) ?? new InviteOfferCardModel("https://heyclicky.com/@you", "heyclicky.com/@you", "25% off", InviteRewards.FriendDiscountDetail(1, appliesToYearly: false), 10, 0);
		PlansPopup.Close();
		try
		{
			tuckAway();
		}
		catch (Exception ex)
		{
			Log.Warn("Billing", "tuck away: " + ex.Message);
		}
		presentation++;
		card = null;
		payload = null;
		source = PaywallSource.DeveloperOnboardingPreview;
		showingPreview = true;
		PaywallPalette palette = PaywallPalette.Current();
		inviteCard = CreateInviteCard(offer, palette);
		if ((object)window == null)
		{
			window = new PaywallWindow(excludeFromCapture);
		}
		window.Present(inviteCard, 440.0, palette);
		Log.Info("Billing", "invite window preview shown");
		if (State.AuthenticatedUserId != null && State.ReferralSnapshot == null)
		{
			State.RefreshReferralAsync();
		}
	}

	internal void OfferResetAfterUpgradeClosedUnpaid()
	{
		string authenticatedUserId = State.AuthenticatedUserId;
		if (authenticatedUserId != null)
		{
			UsageOfferHistory shared = UsageOfferHistory.Shared;
			DateTimeOffset now = DateTimeOffset.Now;
			PlanCredits credits = State.Credits;
			shared.MarkUpgradeClosedUnpaidAfterRunningOut(authenticatedUserId, credits?.ResetsAt, now);
			ResetOfferRule.History history = shared.ResetHistory(authenticatedUserId, credits?.ResetsAt);
			ResetOfferRule.Decision decision = ((State.CurrentTier != "pro" || State.IsTeamManagedPlan || State.IsReferralProMonth) ? ResetOfferRule.Decision.NotPro : (((object)credits != null && (credits.ResetAvailable == true || credits.FreeResets > 0)) ? (credits.ResetOffer ?? ResetOfferRule.Default).Decide(history, now) : ResetOfferRule.Decision.NoResetAvailable));
			bool flag = false;
			if (decision == ResetOfferRule.Decision.Due && ShowCreditResetCard("upgrade_closed"))
			{
				shared.MarkResetOfferShown(authenticatedUserId, now);
				flag = true;
			}
			ClickyAnalytics.TrackUpgradeClosedUnpaid(flag ? "shown" : ((decision == ResetOfferRule.Decision.Due) ? "no_reset_offer" : ResetOfferRule.WireName(decision)), history.UnpaidClosesThisMonth, history.ClosedUnpaidInEarlierMonth, credits?.UsedPercent);
		}
	}

	public void NoteInviteLinkCopied()
	{
		string authenticatedUserId = State.AuthenticatedUserId;
		if (authenticatedUserId != null)
		{
			UsageOfferHistory.Shared.NoteInviteLinkCopied(authenticatedUserId);
		}
		WatchForFriendJoining();
	}

	public void WatchForFriendJoining()
	{
		DateTimeOffset now = DateTimeOffset.Now;
		friendWatchQuickUntil = now.AddMinutes(30.0);
		friendWatchUntil = now.AddDays(2.0);
		try
		{
			File.WriteAllText(FriendWatchPath, friendWatchUntil.ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture));
		}
		catch (Exception ex)
		{
			Log.Warn("Billing", "friend watch save: " + ex.Message);
		}
		RunFriendWatch();
	}

	public void ResumeFriendWatchIfNeeded()
	{
		try
		{
			if (File.Exists(FriendWatchPath) && long.TryParse(File.ReadAllText(FriendWatchPath).Trim(), out var result))
			{
				DateTimeOffset dateTimeOffset = DateTimeOffset.FromUnixTimeSeconds(result);
				if (dateTimeOffset <= DateTimeOffset.Now)
				{
					File.Delete(FriendWatchPath);
					return;
				}
				friendWatchQuickUntil = DateTimeOffset.Now;
				friendWatchUntil = dateTimeOffset;
				RunFriendWatch();
			}
		}
		catch (Exception ex)
		{
			Log.Warn("Billing", "friend watch resume: " + ex.Message);
		}
	}

	private void RunFriendWatch()
	{
		friendWatch?.Stop();
		friendWatch = ui.CreateTimer().Rooted();
		friendWatch.IsRepeating = false;
		friendWatch.Tick += delegate
		{
			if (DateTimeOffset.Now >= friendWatchUntil)
			{
				try
				{
					File.Delete(FriendWatchPath);
					return;
				}
				catch
				{
					return;
				}
			}
			if (State.AuthenticatedUserId != null)
			{
				State.RefreshAsync();
			}
			Schedule();
			friendWatch.Start();
		};
		Schedule();
		friendWatch.Start();
		void Schedule()
		{
			friendWatch.Interval = ((DateTimeOffset.Now < friendWatchQuickUntil) ? TimeSpan.FromMinutes(1L) : TimeSpan.FromMinutes(15L));
		}
	}

	private static bool WaitsOutQuiet(PaywallSource source)
	{
		return source == PaywallSource.LimitHit;
	}

	private void StartQuietWatch()
	{
		if ((object)quietWatch == null)
		{
			quietWatch = ui.CreateTimer();
			quietWatch.Interval = TimeSpan.FromSeconds(2L);
			quietWatch.Tick += delegate
			{
				CheckQuiet();
			};
		}
		if (!quietWatch.IsRunning)
		{
			quietWatch.Start();
		}
	}

	private void CheckQuiet()
	{
		string text = QuietReasonNow();
		if (IsPaywallVisible && WaitsOutQuiet(source))
		{
			if (text == null)
			{
				return;
			}
			Log.Info("Billing", $"paywall dismissed: {text} (source={source.WireName()})");
			Close(PaywallCloseKind.Dismissed, isQuietDismissal: true);
		}
		(PaywallPayload, PaywallSource, DateTimeOffset)? tuple = heldBack;
		if (tuple.HasValue)
		{
			(PaywallPayload, PaywallSource, DateTimeOffset) valueOrDefault = tuple.GetValueOrDefault();
			if (DateTimeOffset.Now - valueOrDefault.Item3 > HeldBackLifetime)
			{
				heldBack = null;
				Log.Info("Billing", "held-back paywall dropped (too old)");
			}
			else if (text == null && !IsPaywallVisible)
			{
				heldBack = null;
				Log.Info("Billing", "the call is over: showing the held-back paywall");
				ShowPaywall(valueOrDefault.Item1, valueOrDefault.Item2);
				return;
			}
		}
		tuple = heldBack;
		if (!tuple.HasValue && (!IsPaywallVisible || !WaitsOutQuiet(source)))
		{
			quietWatch?.Stop();
		}
	}

	void IPaywallCardHost.Close(PaywallCloseKind kind)
	{
		Close(kind);
	}

	private void Close(PaywallCloseKind kind, bool isQuietDismissal = false)
	{
		if ((object)window == null || !window.IsShowing)
		{
			return;
		}
		bool flag = showingPreview;
		showingPreview = false;
		if (!flag && kind == PaywallCloseKind.Dismissed && !isQuietDismissal && SwapInInviteOfferInsteadOfClosing())
		{
			return;
		}
		int num;
		if (!flag && kind == PaywallCloseKind.Dismissed && !isQuietDismissal)
		{
			PaywallCard paywallCard = card;
			if ((object)paywallCard != null && !paywallCard.ShowsResetCard && source == PaywallSource.LimitHit && State.CurrentTier == "pro" && !State.IsTeamManagedPlan)
			{
				num = ((!State.IsReferralProMonth) ? 1 : 0);
				goto IL_008e;
			}
		}
		num = 0;
		goto IL_008e;
		IL_008e:
		window.Dismiss();
		card = null;
		inviteCard = null;
		if (num != 0)
		{
			DispatcherQueueTimer dispatcherQueueTimer = ui.CreateTimer().Rooted();
			dispatcherQueueTimer.Interval = TimeSpan.FromSeconds(0.6);
			dispatcherQueueTimer.IsRepeating = false;
			dispatcherQueueTimer.Tick += delegate
			{
				OfferResetAfterUpgradeClosedUnpaid();
			};
			dispatcherQueueTimer.Start();
		}
		Log.Info("Billing", $"paywall closed: {kind} (source={source.WireName()})");
		this.PaywallClosed?.Invoke(source, kind);
	}

	void IPaywallCardHost.ContentResized()
	{
		PaywallWindow? paywallWindow = window;
		if ((object)paywallWindow != null && paywallWindow.IsShowing)
		{
			ui.TryEnqueue(DispatcherQueuePriority.Low, delegate
			{
				window?.Fit();
			});
		}
	}

	void IPaywallCardHost.ContentResizedKeepingTop()
	{
		PaywallWindow? paywallWindow = window;
		if ((object)paywallWindow != null && paywallWindow.IsShowing)
		{
			ui.TryEnqueue(DispatcherQueuePriority.Low, delegate
			{
				window?.FitKeepingTop();
			});
		}
	}

	async Task<string?> IPaywallCardHost.StartCheckoutAsync(string plan, string interval, string surface, PaywallSource source)
	{
		if (ManagesPlanInApp)
		{
			Close(PaywallCloseKind.HandedOff);
			PlansPopup.OpenChangeAsync(plan, interval);
			return null;
		}
		try
		{
			string analyticsSource = ((source == PaywallSource.DeveloperOnboardingPreview) ? "developer_paywall_preview" : (source.OffersFreeOption() ? "onboarding_paywall" : "paywall"));
			await OpenCheckoutOrThrowAsync(plan, interval, analyticsSource, surface, source.WireName());
			return null;
		}
		catch (Exception ex) when (!(ex is OutOfMemoryException))
		{
			Log.Warn("Billing", $"checkout launch failed (plan={plan} interval={interval}): {ex.Message}");
			ReportCheckoutFailure("checkout_launch", ex, $"plan={plan} interval={interval} ");
			return CheckoutFailureMessage(ex);
		}
	}

	Task<string?> IPaywallCardHost.StartCreditResetAsync(string surface, PaywallSource source)
	{
		return StartCreditResetAsync("paywall");
	}

	bool IPaywallCardHost.ShowCreditResetCard()
	{
		return ShowCreditResetCard("paywall");
	}

	Task<string?> IPaywallCardHost.StartCreditResetFromCardAsync(string source)
	{
		return StartCreditResetAsync(source);
	}

	void IPaywallCardHost.EmailForMoreUsage(string email)
	{
		EmailForMoreUsage(email, "paywall");
	}

	void IPaywallCardHost.OpenLink(string url)
	{
		openUrl(url);
	}

	async Task<string?> IPaywallCardHost.OpenPortalAsync()
	{
		Action<BillingPageIntent> openBillingPage = OpenBillingPage;
		if (openBillingPage != null)
		{
			Close(PaywallCloseKind.HandedOff);
			openBillingPage(BillingPageIntent.Overview);
			return null;
		}
		try
		{
			await OpenPortalOrThrowAsync("paywall_payment_problem");
			return null;
		}
		catch (Exception ex) when (!(ex is OutOfMemoryException))
		{
			Log.Warn("Billing", "portal launch failed: " + ex.Message);
			ReportCheckoutFailure("portal_launch", ex, "legacy_cta payment_problem=true ");
			return CheckoutFailureMessage(ex);
		}
	}

	private void OnStateChanged()
	{
		card?.SetReferral(previewReferral ?? PaywallReferralDiscount);
		PlansPopup.ForgetIfAccountChanged();
		this.Changed?.Invoke();
	}

	private async Task OpenCheckoutOrThrowAsync(string plan, string interval, string analyticsSource, string? surface, string? presentationSource)
	{
		WorkerClient workerClient = worker;
		string purchaseSource = presentationSource ?? analyticsSource;
		Uri result;
		bool flag = !Uri.TryCreate(((await workerClient.CreateCheckoutAsync(plan, interval, null, default(CancellationToken), purchaseSource)) ?? throw new BillingSignedOutException()).Url, UriKind.Absolute, out result);
		if (!flag)
		{
			purchaseSource = result.Scheme;
			bool flag2 = ((purchaseSource == "https" || purchaseSource == "http") ? true : false);
			flag = !flag2;
		}
		if (flag)
		{
			throw new JsonException("checkout URL missing");
		}
		tuckAway();
		openUrl(result.AbsoluteUri);
		string authenticatedUserId = State.AuthenticatedUserId;
		if (authenticatedUserId != null)
		{
			UsageOfferHistory.Shared.NoteCheckoutStarted(authenticatedUserId, DateTimeOffset.Now);
		}
		State.BeginWatchingForBrowserPlanChange();
		Log.Info("Billing", $"checkout opened in the browser: plan={plan} interval={interval} source={analyticsSource} host={result.Host}");
		ClickyAnalytics.TrackCheckoutStarted(analyticsSource, surface, plan, interval, presentationSource);
		SayCheckoutOpened(plan);
	}

	private async Task OpenPortalOrThrowAsync(string analyticsSource)
	{
		Uri result;
		bool flag = !Uri.TryCreate(((await worker.CreatePortalSessionAsync()) ?? throw new BillingSignedOutException()).Url, UriKind.Absolute, out result);
		if (!flag)
		{
			string scheme = result.Scheme;
			bool flag2 = ((scheme == "https" || scheme == "http") ? true : false);
			flag = !flag2;
		}
		if (flag)
		{
			throw new JsonException("portal URL missing");
		}
		tuckAway();
		openUrl(result.AbsoluteUri);
		State.BeginWatchingForBrowserPlanChange();
		Log.Info("Billing", "customer portal opened in the browser: source=" + analyticsSource + " host=" + result.Host);
		ClickyAnalytics.TrackCustomerPortalOpened(analyticsSource);
	}

	private static bool IsSignedOut(Exception ex)
	{
		if (!(ex is BillingSignedOutException))
		{
			if (ex is WorkerHttpException ex2)
			{
				return BillingStateService.IsAuthFailure(ex2.Status, ex2.Body);
			}
			return false;
		}
		return true;
	}

	public static string CheckoutFailureMessage(Exception ex)
	{
		if (ex is WorkerHttpException ex2)
		{
			string body = ex2.Body;
			if (ServerField(body, "code") == "invalid_discount_code")
			{
				string text = ServerField(body, "error");
				if (text != null)
				{
					return text;
				}
			}
		}
		string detail;
		if (!IsSignedOut(ex))
		{
			if (!(ex is WorkerHttpException ex3))
			{
				detail = ((ex is JsonException) ? Strings.Billing.WeCouldntReadThe : ((!(ex is HttpRequestException) && !(ex is TaskCanceledException) && !(ex is IOException)) ? ex.Message : Strings.Billing.ANetworkProblemReaching));
			}
			else
			{
				string text2 = ServerField(ex3.Body, "error");
				detail = ((text2 != null) ? Strings.Billing.Http(text2, ex3.Status) : Strings.Billing.TheServerReturnedHttp(ex3.Status));
			}
		}
		else
		{
			detail = Strings.Billing.YouAppearToBe;
		}
		return Strings.Billing.CouldntStartCheckoutPlease(detail, "hi@heyclicky.com");
	}

	private static void ReportCheckoutFailure(string stage, Exception ex, string detailPrefix)
	{
		if (ex is WorkerHttpException ex2)
		{
			string body = ex2.Body;
			if (ServerField(body, "code") == "invalid_discount_code")
			{
				return;
			}
		}
		Exception ex3 = ex;
		string text = (IsSignedOut(ex) ? "not_authenticated" : ((ex3 is WorkerHttpException ex4) ? $"http_{ex4.Status}" : ((ex3 is JsonException) ? "decode_failure" : ((!(ex3 is HttpRequestException) && !(ex3 is TaskCanceledException) && !(ex3 is IOException)) ? "other" : "transport"))));
		string distinguishingKey = text;
		ex3 = ex;
		text = (IsSignedOut(ex) ? "kind=not_authenticated" : ((ex3 is WorkerHttpException ex5) ? $"kind=bad_response http_status={ex5.Status} server={ServerField(ex5.Body, "error") ?? ((ex5.Body.Length > 200) ? ex5.Body.Substring(0, 200) : ex5.Body)}" : ((ex3 is JsonException ex6) ? ("kind=decode_failure underlying=" + ex6.Message) : ((!(ex3 is HttpRequestException) && !(ex3 is TaskCanceledException) && !(ex3 is IOException)) ? ("kind=other description=" + ex.Message) : ("kind=transport type=" + ex.GetType().Name)))));
		string text2 = text;
		ClickyAnalytics.ReportInternalError("billing", stage, ex, detailPrefix + text2, CrashReportLevel.Error, distinguishingKey);
	}

	private static string? ServerField(string body, string name)
	{
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(body);
			object result;
			if (jsonDocument.RootElement.ValueKind == JsonValueKind.Object && jsonDocument.RootElement.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String)
			{
				string text = value.GetString()?.Trim();
				if (text != null && text.Length > 0)
				{
					result = text;
					goto IL_0064;
				}
			}
			result = null;
			goto IL_0064;
			IL_0064:
			return (string?)result;
		}
		catch (JsonException)
		{
			return null;
		}
	}

	public void HandleCheckoutComplete(CheckoutCompleteLink link)
	{
		State.HandleCheckoutCompleteAsync(link);
		if (link.IsCreditReset)
		{
			creditResetPending = false;
			creditResetReturnTimer?.Stop();
			creditResetReturnTimer = null;
			if (link.IsCanceled)
			{
				SayLine(Strings.Billing.NoWorriesNothingWasChargedIm);
				return;
			}
			ClickyAnalytics.TrackCreditsAction("reset_returned");
			SayLine(Strings.Billing.VYoureResetBack(HoldToTalkHint));
			return;
		}
		if (link.IsCanceled)
		{
			SayLine(Strings.Billing.NoWorriesNothingWasChargedIm);
			return;
		}
		if (link.IsPortal)
		{
			SayLine(Strings.Billing.WelcomeBack);
			return;
		}
		paidReturnTimer?.Stop();
		paidReturnTimer = ui.CreateTimer();
		paidReturnTimer.Interval = TimeSpan.FromSeconds(6L);
		paidReturnTimer.IsRepeating = false;
		paidReturnTimer.Tick += delegate
		{
			paidReturnTimer = null;
			DateTimeOffset? dateTimeOffset = lastPaidPlanCelebratedAt;
			if (dateTimeOffset.HasValue)
			{
				DateTimeOffset valueOrDefault = dateTimeOffset.GetValueOrDefault();
				if (DateTimeOffset.Now - valueOrDefault < TimeSpan.FromMinutes(10L))
				{
					SayLine(Strings.Billing.HiImHere);
					return;
				}
			}
			if (State.CurrentTier != "free")
			{
				SayLine(Strings.Billing.VYoureAllSet(HoldToTalkHint));
			}
			else
			{
				SayLine(Strings.Billing.VPaymentsThroughYourPlanWill);
			}
		};
		paidReturnTimer.Start();
	}

	private void SayCheckoutOpened(string plan)
	{
		string line = ((plan == "max") ? Strings.Billing.OLetsGoMax : ((!(plan == "mini")) ? Strings.Billing.LetsGoProIll : Strings.Billing.LetsGoMiniIll));
		SayLine(line);
	}

	private void OnPaidPlanStarted(string tier)
	{
		paidReturnTimer?.Stop();
		paidReturnTimer = null;
		lastPaidPlanCelebratedAt = DateTimeOffset.Now;
		string text = ((tier == "max") ? Strings.Billing.OWelcomeToMax : ((!(tier == "mini")) ? Strings.Billing.WelcomeToProThank : Strings.Billing.WelcomeToMiniThank));
		string text2 = text;
		SayLine(text2 + " " + HoldToTalkHint);
	}

	public void SayLine(string line)
	{
		if (!CanSayLine())
		{
			Log.Info("Billing", "cursor line skipped (busy or onboarding): " + line);
			return;
		}
		Log.Info("Billing", "cursor line: " + line);
		this.CursorLine?.Invoke(line);
	}

	private PlanCardContext PreviewContext(PlanPricing? pricing)
	{
		PlanSnapshot plan = State.Plan;
		PlanSnapshot plan2 = (((object)plan != null) ? plan with
		{
			Pricing = pricing
		} : null);
		return PlanCardContext.From(plan2, plansUseCredits: true)with
		{
			FreeCountsPerDay = true
		};
	}

	public void PreviewOnboardingPaywall(bool? withMini)
	{
		object obj;
		if (!withMini.HasValue)
		{
			obj = State.Plan?.Pricing;
		}
		else
		{
			bool valueOrDefault = withMini == true;
			obj = PreviewPricing(State.Plan?.Pricing, valueOrDefault);
		}
		PlanPricing pricing = (PlanPricing)obj;
		PlanSnapshot plan = State.Plan;
		PaywallPayload paywallPayload = PaywallPayloads.ManualUpgrade("free", plan?.ProAgentsCap, plan?.MaxAgentsCap, plan?.ProYearlyAvailable == true, plan?.MaxYearlyAvailable == true, plansUseCredits: true, pricing, PreviewContext(pricing));
		if ((object)paywallPayload == null)
		{
			Log.Warn("Billing", "onboarding preview: no payload");
		}
		else
		{
			ShowPaywall(paywallPayload, PaywallSource.DeveloperOnboardingPreview, "free", PreviewContext(pricing));
		}
	}

	public void PreviewInvitedPaywall(bool limitHit, bool? appliesToYearlyPlans = null)
	{
		ReferralPaywallDiscount referral = ReferralPaywallDiscount.Preview(State.ReferralSnapshot, appliesToYearlyPlans);
		PlanPricing pricing = PreviewPricing(State.Plan?.Pricing, withMini: false);
		PlanSnapshot plan = State.Plan;
		PaywallPayload paywallPayload = (limitHit ? PaywallPayloads.LocalMessagesLimit(0, 0, null, plan?.ProAgentsCap, plan?.MaxAgentsCap, plan?.ProYearlyAvailable == true, plan?.MaxYearlyAvailable == true, plansUseCredits: true, pricing, isDailyLimit: true, PreviewContext(pricing)) : PaywallPayloads.ManualUpgrade("free", plan?.ProAgentsCap, plan?.MaxAgentsCap, plan?.ProYearlyAvailable == true, plan?.MaxYearlyAvailable == true, plansUseCredits: true, pricing, PreviewContext(pricing)));
		if ((object)paywallPayload == null)
		{
			Log.Warn("Billing", "invited preview: no payload");
		}
		else if (ShowPaywall(paywallPayload, (!limitHit) ? PaywallSource.DeveloperOnboardingPreview : PaywallSource.LimitHit, "free", PreviewContext(pricing)))
		{
			previewReferral = referral;
			card?.SetReferral(referral);
		}
	}

	public void PreviewFeatureLimitWindow(bool customConnector)
	{
		PlanPricing pricing = PreviewPricing(State.Plan?.Pricing, withMini: false);
		PlanSnapshot plan = State.Plan;
		PlanSnapshot snapshot = (((object)plan != null) ? plan with
		{
			Pricing = pricing
		} : null);
		if (customConnector)
		{
			ShowFeatureLimitCard(new FeatureLimitCard.Offer(IsCustomConnector: true, 0, null, Array.Empty<AgentIntegration>(), PaywallSource.CustomConnectorLimit), IntegrationLimits.CustomConnectorPaywall(snapshot), "free");
			return;
		}
		IReadOnlyList<AgentIntegration> obj = ConnectedApps.Catalog?.Integrations ?? Array.Empty<AgentIntegration>();
		AgentIntegration blockedApp = obj.FirstOrDefault((AgentIntegration app) => app.Id.Contains("notion", StringComparison.OrdinalIgnoreCase));
		List<AgentIntegration> connectedApps = obj.Where((AgentIntegration app) => app.Id.Equals("gmail", StringComparison.OrdinalIgnoreCase) || app.Id.Equals("googlecalendar", StringComparison.OrdinalIgnoreCase)).ToList();
		PaywallPayload paywallPayload = IntegrationLimits.AppLimitPaywall(snapshot, 2, "Notion", new global::_003C_003Ez__ReadOnlyArray<string>(new string[2] { "Gmail", "Google Calendar" }));
		ShowFeatureLimitCard(new FeatureLimitCard.Offer(IsCustomConnector: false, 2, blockedApp, connectedApps, PaywallSource.IntegrationLimit), paywallPayload, "free");
	}
}
