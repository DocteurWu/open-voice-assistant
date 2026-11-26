using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HeyClicky.App.Onboarding;
using HeyClicky.App.Shell;
using HeyClicky.App.Wiring;
using HeyClicky.Core.Onboarding;
using HeyClicky.Core.Telemetry;
using HeyClicky.Core.Voice;
using Microsoft.UI.Dispatching;

namespace HeyClicky.App.OneBrain;

public sealed class OnboardingStepPrefetch
{
	private sealed record Invitation(string Words, Func<string, bool> PressAsksForIt);

	private sealed record PressLook(CompanionSession.PrefetchedTurn? Turn);

	private const string Area = "tutorial";

	private readonly string name;

	private readonly TutorialWindow.Step targetStep;

	private readonly string analyticsStep;

	private readonly TutorialWindow.Step[] startSteps;

	private readonly bool comparesScreen;

	private readonly bool keepsTourPanelOutOfScreenshot;

	private readonly Func<AppHost, bool> isReady;

	private readonly Func<AppHost, Invitation?> invitationFor;

	private readonly Func<AppHost, string?> flowNoteFor;

	private CompanionSession.PrefetchedTurn? turn;

	private CompanionSession? companion;

	private Invitation? invitation;

	private bool isStarting;

	private DateTimeOffset startRequestedAt = DateTimeOffset.Now;

	private int generation;

	private volatile bool isOnTargetStep;

	public static OnboardingStepPrefetch DrawStep { get; } = new OnboardingStepPrefetch("draw step", TutorialWindow.Step.DrawDemo, "draw_demo", new TutorialWindow.Step[1] { TutorialWindow.Step.DrawDemo }, comparesScreen: true, keepsTourPanelOutOfScreenshot: true, (AppHost host) => host.IsOnboardingDrawStepPrefetchReady, (AppHost _) => new Invitation("Show me how you'd help me", OnboardingStepPrefetchRules.WordsAskForTheDrawStep), (AppHost _) => (string?)null);

	public static OnboardingStepPrefetch SayHi { get; } = new OnboardingStepPrefetch("say hi", TutorialWindow.Step.VoiceHello, "voice_hello", new TutorialWindow.Step[3]
	{
		TutorialWindow.Step.MicCheck,
		TutorialWindow.Step.SpeakerCheck,
		TutorialWindow.Step.VoiceHello
	}, comparesScreen: false, keepsTourPanelOutOfScreenshot: false, (AppHost host) => host.IsOnboardingSayHiPrefetchReady, delegate(AppHost host)
	{
		OnboardingStepPrefetchRules.SayHiName sayHiName = host.OnboardingSayHiName;
		return ((object)sayHiName == null || OnboardingStepPrefetchRules.SayHiNameToken(sayHiName.FirstName) == null) ? null : new Invitation(OnboardingStepPrefetchRules.SayHiWords(sayHiName.FirstName), (string words) => OnboardingStepPrefetchRules.WordsSayHi(words, sayHiName.FirstName, sayHiName.FullName));
	}, (AppHost host) => host.TourStepNoteFor(OnboardingTutorialStep.VoiceHello));

	public static IReadOnlyList<OnboardingStepPrefetch> All { get; } = new OnboardingStepPrefetch[2] { SayHi, DrawStep };

	public TutorialWindow.Step TargetStep => targetStep;

	private bool IsActive
	{
		get
		{
			if (!isStarting)
			{
				CompanionSession.PrefetchedTurn prefetchedTurn = turn;
				if (prefetchedTurn != null)
				{
					return !prefetchedTurn.IsDropped;
				}
				return false;
			}
			return true;
		}
	}

	public bool IsPrefetching
	{
		get
		{
			CompanionSession.PrefetchedTurn prefetchedTurn = turn;
			if (prefetchedTurn != null && !prefetchedTurn.IsDropped)
			{
				return !prefetchedTurn.IsAdopted;
			}
			return false;
		}
	}

	public int CodeCharactersReady => turn?.CodeCharactersReady ?? 0;

	private OnboardingStepPrefetch(string name, TutorialWindow.Step targetStep, string analyticsStep, TutorialWindow.Step[] startSteps, bool comparesScreen, bool keepsTourPanelOutOfScreenshot, Func<AppHost, bool> isReady, Func<AppHost, Invitation?> invitationFor, Func<AppHost, string?> flowNoteFor)
	{
		this.name = name;
		this.targetStep = targetStep;
		this.analyticsStep = analyticsStep;
		this.startSteps = startSteps;
		this.comparesScreen = comparesScreen;
		this.keepsTourPanelOutOfScreenshot = keepsTourPanelOutOfScreenshot;
		this.isReady = isReady;
		this.invitationFor = invitationFor;
		this.flowNoteFor = flowNoteFor;
	}

	public static void NoteTourStep(AppHost host, TutorialWindow.Step? step)
	{
		foreach (OnboardingStepPrefetch item in All)
		{
			item.isOnTargetStep = step == item.targetStep;
			if (!item.MayStartOn(step))
			{
				item.DiscardUnlessAdopted((!step.HasValue) ? "the tour ended" : "left its steps");
			}
		}
		foreach (OnboardingStepPrefetch item2 in All)
		{
			if (item2.MayStartOn(step))
			{
				item2.StartIfReady(host);
			}
		}
	}

	public static void StartAllIfReady(AppHost host)
	{
		foreach (OnboardingStepPrefetch item in All)
		{
			item.StartIfReady(host);
		}
	}

	public static Task<CompanionSession.PrefetchedTurn?> TakeForPressAsync(AppHost host, string words, IReadOnlyList<ScreenCaptureFrame> pressFrames)
	{
		foreach (OnboardingStepPrefetch item in All)
		{
			if (item.isOnTargetStep)
			{
				return item.TakeForPressOnItsStepAsync(host, words, pressFrames);
			}
		}
		return Task.FromResult<CompanionSession.PrefetchedTurn>(null);
	}

	public bool MayStartOn(TutorialWindow.Step? step)
	{
		if (step.HasValue)
		{
			TutorialWindow.Step valueOrDefault = step.GetValueOrDefault();
			return startSteps.Contains(valueOrDefault);
		}
		return false;
	}

	public void StartIfReady(AppHost host)
	{
		if (IsActive || !isReady(host))
		{
			return;
		}
		RealStack real = host.Real;
		if (real != null)
		{
			Invitation invitation = invitationFor(host);
			if ((object)invitation != null)
			{
				string flowNote = flowNoteFor(host);
				isStarting = true;
				startRequestedAt = DateTimeOffset.Now;
				this.invitation = invitation;
				StartAsync(host, real, invitation, flowNote, generation);
			}
		}
	}

	private async Task StartAsync(AppHost host, RealStack real, Invitation asked, string? flowNote, int generationAtStart)
	{
		CompanionSession.PrefetchedTurn prepared = null;
		PanelWindow panel = (keepsTourPanelOutOfScreenshot ? host.TourPanelWindow : null);
		panel?.SetTemporarilyHiddenFromOwnCapture(hidden: true);
		try
		{
			prepared = await real.Companion.PreparePrefetchedSpokenTurnAsync(asked.Words, flowNote);
		}
		catch (Exception ex)
		{
			Log.Warn("tutorial", name + " prefetch not started: " + ex.Message);
		}
		finally
		{
			if (!host.IsOnboardingDrawStepStageRunning)
			{
				panel?.SetTemporarilyHiddenFromOwnCapture(hidden: false);
			}
		}
		if (generation != generationAtStart || !isReady(host) || prepared == null)
		{
			if (generation == generationAtStart)
			{
				isStarting = false;
			}
			return;
		}
		isStarting = false;
		if (real.Companion.StartPrefetchedTurn(prepared, null))
		{
			turn = prepared;
			companion = real.Companion;
			Log.Info("tutorial", name + ": prefetching ahead of its press");
		}
	}

	private async Task<CompanionSession.PrefetchedTurn?> TakeForPressOnItsStepAsync(AppHost host, string words, IReadOnlyList<ScreenCaptureFrame> pressFrames)
	{
		PressLook firstLook = await OnUiAsync(host.DispatcherQueue, () => (!host.IsOnUncompletedOnboardingStep(targetStep)) ? null : new PressLook(TurnWorthChecking(words, host.Real?.Core.Auth.UserId))).ConfigureAwait(continueOnCapturedContext: false);
		if ((object)firstLook == null)
		{
			return null;
		}
		bool sameScreen = !comparesScreen;
		if (comparesScreen)
		{
			CompanionSession.PrefetchedTurn prefetchedTurn = firstLook.Turn;
			if (prefetchedTurn != null)
			{
				try
				{
					sameScreen = await prefetchedTurn.ScreenStillLooksTheSameAsync(pressFrames, 0.03).ConfigureAwait(continueOnCapturedContext: false);
				}
				catch (Exception ex)
				{
					Log.Warn("tutorial", name + " prefetch: screens not compared: " + ex.Message);
				}
			}
		}
		return (await OnUiAsync(host.DispatcherQueue, () => new PressLook(TakeForPress(words, host.Real?.Core.Auth.UserId, firstLook.Turn, sameScreen))).ConfigureAwait(continueOnCapturedContext: false))?.Turn;
	}

	private CompanionSession.PrefetchedTurn? TurnWorthChecking(string words, string? currentAccountId)
	{
		CompanionSession.PrefetchedTurn prefetchedTurn = turn;
		if (prefetchedTurn != null && !prefetchedTurn.IsDropped && !prefetchedTurn.IsAdopted && !prefetchedTurn.DidFail && prefetchedTurn.AccountId == currentAccountId)
		{
			Invitation? obj = invitation;
			if ((object)obj != null && obj.PressAsksForIt(words))
			{
				return prefetchedTurn;
			}
		}
		return null;
	}

	private CompanionSession.PrefetchedTurn? TakeForPress(string words, string? currentAccountId, CompanionSession.PrefetchedTurn? checkedTurn, bool sameScreen)
	{
		if (!IsActive)
		{
			Track("none", 0, 0);
			return null;
		}
		CompanionSession.PrefetchedTurn prefetchedTurn = turn;
		object obj2;
		if (prefetchedTurn != null)
		{
			if (!prefetchedTurn.DidFail)
			{
				if (!(prefetchedTurn.AccountId != currentAccountId))
				{
					Invitation? obj = invitation;
					obj2 = (((object)obj == null || !obj.PressAsksForIt(words)) ? "words_differ" : ((prefetchedTurn != checkedTurn) ? "not_ready" : ((!sameScreen) ? "screen_changed" : "adopted")));
				}
				else
				{
					obj2 = "other_account";
				}
			}
			else
			{
				obj2 = "failed";
			}
		}
		else
		{
			obj2 = "not_ready";
		}
		string text = (string)obj2;
		int num = (int)(DateTimeOffset.Now - (prefetchedTurn?.StartedAt ?? startRequestedAt)).TotalSeconds;
		int num2 = prefetchedTurn?.CodeCharactersReady ?? 0;
		if (text == "adopted")
		{
			if (prefetchedTurn != null)
			{
				CompanionSession companionSession = companion;
				if (companionSession != null && companionSession.AdoptPrefetchedTurn(prefetchedTurn))
				{
					goto IL_00eb;
				}
			}
			text = "none";
		}
		goto IL_00eb;
		IL_00eb:
		Track(text, num, num2);
		if (prefetchedTurn != null && prefetchedTurn.DidFail)
		{
			Log.Info("tutorial", name + " prefetch failed (" + prefetchedTurn.Failure + "): the press runs live");
		}
		Log.Info("tutorial", $"{name} prefetch: {text} ({num}s ahead, {num2} characters ready)");
		Reset((text == "adopted") ? "the press plays it" : "the press runs live");
		if (!(text == "adopted"))
		{
			return null;
		}
		return prefetchedTurn;
	}

	private void Track(string outcome, int secondsAhead, int codeCharactersReady)
	{
		ClickyAnalytics.TrackOnboardingTutorialPrefetch(analyticsStep, outcome, Math.Max(0, secondsAhead), codeCharactersReady);
	}

	public void DiscardUnlessAdopted(string reason)
	{
		if (IsActive)
		{
			CompanionSession.PrefetchedTurn? prefetchedTurn = turn;
			if (prefetchedTurn == null || !prefetchedTurn.IsAdopted)
			{
				Log.Info("tutorial", name + " prefetch dropped: " + reason);
				Reset(reason);
			}
		}
	}

	public void Reset(string reason = "reset")
	{
		generation++;
		CompanionSession.PrefetchedTurn prefetchedTurn = turn;
		if (prefetchedTurn != null && !prefetchedTurn.IsAdopted && !prefetchedTurn.IsDropped)
		{
			companion?.DropPrefetchedTurn(reason);
		}
		turn = null;
		companion = null;
		invitation = null;
		isStarting = false;
	}

	private static Task<T?> OnUiAsync<T>(DispatcherQueue queue, Func<T?> work) where T : class
	{
		if (queue.HasThreadAccess)
		{
			return Task.FromResult(work());
		}
		TaskCompletionSource<T?> done = new TaskCompletionSource<T>(TaskCreationOptions.RunContinuationsAsynchronously);
		if (!queue.TryEnqueue(delegate
		{
			try
			{
				done.TrySetResult(work());
			}
			catch (Exception exception)
			{
				done.TrySetException(exception);
			}
		}))
		{
			done.TrySetResult(null);
		}
		return done.Task;
	}
}
