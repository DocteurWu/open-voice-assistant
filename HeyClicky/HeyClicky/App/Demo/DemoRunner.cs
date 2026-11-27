using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using HeyClicky.Agents.Backend;
using HeyClicky.App.Billing;
using HeyClicky.App.Design;
using HeyClicky.App.DevFakes;
using HeyClicky.App.Drive;
using HeyClicky.App.Notch.Peek;
using HeyClicky.App.Notch.Surfaces;
using HeyClicky.App.Onboarding;
using HeyClicky.App.Settings;
using HeyClicky.App.Shell;
using HeyClicky.App.UI;
using HeyClicky.Core.Billing;
using HeyClicky.Core.Proactive;
using HeyClicky.Core.Worker;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Windows.Foundation;
using Windows.UI;

namespace HeyClicky.App.Demo;

public sealed class DemoRunner
{
	private sealed class DemoPaywallHost : IPaywallCardHost
	{
		public Task<string?> StartCheckoutAsync(string plan, string interval, string surface, PaywallSource source)
		{
			return Task.FromResult<string>(null);
		}

		public Task<string?> OpenPortalAsync()
		{
			return Task.FromResult<string>(null);
		}

		public void Close(PaywallCloseKind kind)
		{
		}

		public void ContentResized()
		{
		}
	}

	private readonly AppHost host;

	private readonly List<(string name, Action show, double seconds, Func<UIElement?>? snap)> steps = new List<(string, Action, double, Func<UIElement>)>();

	private readonly Dictionary<string, (Func<nint> hwnd, double after)> windowSnaps = new Dictionary<string, (Func<nint>, double)>();

	public static double DwellSeconds = 1.5;

	private readonly HashSet<string> notchStepNames;

	private const string FilmCloseStepPrefix = "close-";

	private DispatcherQueueTimer? stepTimer;

	private PaywallWindow? demoPaywall;

	private static readonly PlanCardContext DailyContext = new PlanCardContext(PlansUseCredits: true, 0, "5x", 0.4, FreeCountsPerDay: true, 50.0, 5.0, 15.0, 2);

	private static readonly PlanPricing MiniPricing = new PlanPricing("usd", true, new Dictionary<string, PlanPrice> { ["mini"] = new PlanPrice("$8/mo") });

	private INotchPresenter P => host.Services.Presenter;

	public IEnumerable<string> Names => steps.Select<(string, Action, double, Func<UIElement>), string>(((string name, Action show, double seconds, Func<UIElement> snap) s) => s.name);

	public DemoRunner(AppHost host)
	{
		this.host = host;
		if (double.TryParse(Environment.GetEnvironmentVariable("HEYCLICKY_DEMO_DWELL"), CultureInfo.InvariantCulture, out var result))
		{
			DwellSeconds = result;
		}
		BuildNotchSteps();
		notchStepNames = steps.Select<(string, Action, double, Func<UIElement>), string>(((string name, Action show, double seconds, Func<UIElement> snap) s) => s.name).ToHashSet();
		BuildWindowSteps();
		BuildPillSteps();
	}

	private void Live(NotchLiveEvent e)
	{
		P.ShowLiveEvent(e);
	}

	private void Add(string name, Action show, double seconds = 0.0, Func<UIElement?>? snap = null)
	{
		steps.Add((name, show, (seconds <= 0.0) ? DwellSeconds : seconds, snap));
	}

	private void BuildNotchSteps()
	{
		Add("idle", delegate
		{
			P.ReturnToIdle();
		});
		Add("listening", delegate
		{
			Live(new NotchLiveEvent.ActivityListening());
		});
		Add("thinking", delegate
		{
			Live(new NotchLiveEvent.ActivityThinking());
		});
		Add("speaking", delegate
		{
			Live(new NotchLiveEvent.ActivitySpeaking());
		});
		Add("custom", delegate
		{
			Live(new NotchLiveEvent.ActivityCustomStatus("Searching the web"));
		});
		Add("custom-long", delegate
		{
			Live(new NotchLiveEvent.ActivityCustomStatus("Pulling up places near Union Square, San Francisco"));
		});
		Add("agent-multi", delegate
		{
			SeedAgents();
			Live(new NotchLiveEvent.AgentMultiActivity("Research flights to Tokyo", 2));
		});
		Add("agent-task", delegate
		{
			Live(new NotchLiveEvent.AgentTask("demo-1", "Research flights to Tokyo", "running"));
		});
		Add("custom-agent", delegate
		{
			SeedAgents();
			Live(new NotchLiveEvent.ActivityCustomStatus("Searching the web"));
		});
		Add("dictation-recording", delegate
		{
			Live(new NotchLiveEvent.Dictation("Dictating", IsRecording: true));
		});
		Add("dictation-transcribing", delegate
		{
			Live(new NotchLiveEvent.Dictation("Transcribing", IsRecording: false));
		});
		Add("resting-mark", delegate
		{
			Live(new NotchLiveEvent.RestingMark());
		});
		Add("hatch-peek", delegate
		{
			Live(new NotchLiveEvent.IntroHatchPeek());
		});
		Add("integration-suggestion", delegate
		{
			Live(new NotchLiveEvent.IntegrationSuggestion("gmail", "Gmail"));
		});
		Add("integration-connected", delegate
		{
			Live(new NotchLiveEvent.IntegrationConnected("github"));
		});
		Add("meeting", delegate
		{
			Live(new NotchLiveEvent.MeetingCountdown("Design review", DateTimeOffset.Now.AddSeconds(59.0), new Uri("https://meet.google.com/abc-defg-hij")));
		});
		Add("mic-trouble", delegate
		{
			Live(new NotchLiveEvent.MicrophoneTrouble("USB Microphone isn't sending audio"));
		});
		Add("muted", delegate
		{
			Live(new NotchLiveEvent.VoiceReplyMutedCopiedToClipboard());
		});
		Add("muted-unmute", delegate
		{
			Live(new NotchLiveEvent.VoiceReplyMutedCopiedToClipboard("muted"));
		});
		Add("muted-came-back", delegate
		{
			Live(new NotchLiveEvent.VoiceReplyMutedCopiedToClipboard("sound_came_back"));
		});
		Add("dictation-clipboard", delegate
		{
			Live(new NotchLiveEvent.DictationCopiedToClipboard());
		});
		Add("app-updated", delegate
		{
			Live(new NotchLiveEvent.AppUpdated("0.1.0"));
		});
		Add("clicky-update", delegate
		{
			Live(new NotchLiveEvent.ClickyUpdate("research-buddy", "done"));
		});
		Add("tutorial-invite", delegate
		{
			Live(new NotchLiveEvent.OnboardingTutorialInvite());
		});
		Add("tutorial-resume", delegate
		{
			Live(new NotchLiveEvent.OnboardingTutorialResume());
		});
		Add("morning", delegate
		{
			Live(new NotchLiveEvent.MorningSuggestions(3));
		});
		Add("agent-peek", delegate
		{
			SeedAgents();
			Live(new NotchLiveEvent.AgentPeek());
		});
		Add("handoff-queued", delegate
		{
			Live(new NotchLiveEvent.HandoffQueued(2));
		});
		Add("handoff-sent", delegate
		{
			Live(new NotchLiveEvent.HandoffSent("Terminal"));
		});
		Add("sidecar-suggestion", delegate
		{
			Live(new NotchLiveEvent.SidecarLearningSuggestion("Blender"));
		});
		Add("spotify-tip", delegate
		{
			Live(new NotchLiveEvent.SpotifyVoiceTip());
		});
		Add("dictionary-learned", delegate
		{
			Live(new NotchLiveEvent.DictionaryWordLearned("HeyClicky"));
		});
		Add("document-access", delegate
		{
			Live(new NotchLiveEvent.DocumentFolderAccessDenied("Allow access to your Documents folder", ShowsDontShowAgain: false));
		});
		Add("document-access-repeat", delegate
		{
			Live(new NotchLiveEvent.DocumentFolderAccessDenied("Allow access to your Documents folder", ShowsDontShowAgain: true));
		});
		Add("skill-pinned", delegate
		{
			Live(new NotchLiveEvent.SkillPinned(3, new string[3] { "Figma Pro", "Notion", "Excel Wizard" }));
		});
		Add("intro-skill-ping", delegate
		{
			Live(new NotchLiveEvent.IntroSkillPing());
		});
		Add("intro-skill-ping-grown", delegate
		{
			int token = 0;
			Live(new NotchLiveEvent.IntroSkillPing(++token, LastToggleAdded: true, 0.09));
			DispatcherQueue forCurrentThread = DispatcherQueue.GetForCurrentThread();
			(double, double)[] array = new(double, double)[2]
			{
				(0.25, 0.18),
				(0.5, 0.27)
			};
			for (int i = 0; i < array.Length; i++)
			{
				(double, double) tuple = array[i];
				double item = tuple.Item1;
				double item2 = tuple.Item2;
				double b = item2;
				Once.After(item, delegate
				{
					DemoRunner demoRunner = this;
					int num = token + 1;
					token = num;
					demoRunner.Live(new NotchLiveEvent.IntroSkillPing(num, LastToggleAdded: true, b));
				}, forCurrentThread);
			}
		});
		Add("text-input", delegate
		{
			P.Present(new NotchPresentation.TextInput(""));
		});
		Add("text-input-3-lines", delegate
		{
			P.Present(new NotchPresentation.TextInput("Can you look at the chart on my screen and tell me\nwhy revenue dipped in March?\nAlso suggest two fixes."));
		});
		Add("text-input-attachments", delegate
		{
			P.Present(new NotchPresentation.TextInput("Compare these"));
			Once.After(0.2, delegate
			{
				if (host.NotchUi.ActiveSurfaceForTest is TextInputSurface textInputSurface)
				{
					textInputSurface.Composer.AddAttachments(DemoAttachments());
				}
			}, DispatcherQueue.GetForCurrentThread());
		});
		Add("text-input-drop", delegate
		{
			P.Present(new NotchPresentation.TextInput(""));
			Once.After(0.2, delegate
			{
				host.NotchUi.ActiveSurfaceForTest?.SetDropTargeting(on: true);
			}, DispatcherQueue.GetForCurrentThread());
		});
		Add("text-thinking", delegate
		{
			P.Present(new NotchPresentation.TextResponse("why did revenue dip?", "", IsThinking: true));
		});
		Add("text-response", delegate
		{
			P.Present(new NotchPresentation.TextResponse("why did revenue dip?", "Here's what I see on your screen:\n\n1. The **notch** sits top-center and grows on a spring.\n2. Everything outside it stays *click-through*.\n\nTry `Ctrl+Alt` to talk, or double-tap **Ctrl** to type. More in the [docs](https://heyclicky.com).", IsThinking: false));
		});
		Add("onboarding-welcome", delegate
		{
			P.Present(new NotchPresentation.OnboardingPinned(0));
		});
		Add("onboarding-welcome-granted", delegate
		{
			if (host.Services.Permissions is FakePermissionService fakePermissionService)
			{
				fakePermissionService.Set(PermissionKind.Microphone, PermissionStatus.Granted);
				fakePermissionService.Set(PermissionKind.ScreenCapture, PermissionStatus.Granted);
			}
			P.Present(new NotchPresentation.OnboardingPinned(0));
		});
		Add("onboarding-welcome-micoff", delegate
		{
			if (host.Services.Permissions is FakePermissionService fakePermissionService)
			{
				fakePermissionService.MicrophoneBlockedBy = MicrophoneBlock.DesktopApps;
				fakePermissionService.Set(PermissionKind.ScreenCapture, PermissionStatus.Granted);
				fakePermissionService.Set(PermissionKind.Microphone, PermissionStatus.Denied);
			}
			P.Present(new NotchPresentation.OnboardingPinned(0));
		});
		Add("onboarding-mic", delegate
		{
			P.Present(new NotchPresentation.OnboardingPinned(1));
		});
		Add("onboarding-screen", delegate
		{
			P.Present(new NotchPresentation.OnboardingPinned(2));
		});
		Add("onboarding-allset", delegate
		{
			P.Present(new NotchPresentation.OnboardingPinned(3));
		});
		Add("onboarding-signedout", delegate
		{
			P.Present(new NotchPresentation.OnboardingPinned(-1));
		});
		BuildNotchGroundSteps();
		Add("idle-end", delegate
		{
			P.ReturnToIdle();
		});
	}

	private void SeedAgents()
	{
		if (host.Services.Agents is FakeAgentService fakeAgentService && fakeAgentService.Tasks.Count == 0)
		{
			fakeAgentService.Seed(new AgentTaskSnapshot("demo-1", null, "Research flights to Tokyo", AgentTaskStatus.Running, "Comparing three airlines", null, DateTimeOffset.Now), new AgentTaskSnapshot("demo-2", null, "Draft the launch email", AgentTaskStatus.Running, "Writing the subject line", null, DateTimeOffset.Now), new AgentTaskSnapshot("demo-3", null, "Summarize Q3 metrics", AgentTaskStatus.Finished, "Done. Summary ready.", "## Q3\n\nRevenue grew **12%**.", DateTimeOffset.Now));
		}
	}

	private static IEnumerable<string> DemoAttachments()
	{
		string text = Directory.EnumerateFiles(AppContext.BaseDirectory, "*.png", SearchOption.AllDirectories).FirstOrDefault();
		if (text != null)
		{
			yield return text;
		}
		string processPath = Environment.ProcessPath;
		if (processPath != null)
		{
			yield return processPath;
		}
	}

	private void BuildWindowSteps()
	{
		IntroWindow.Step[] values = Enum.GetValues<IntroWindow.Step>();
		foreach (IntroWindow.Step step in values)
		{
			IntroWindow.Step step2 = step;
			IntroWindow shownIntro = null;
			string text = "intro-" + Kebab(step2.ToString());
			Add(text, delegate
			{
				host.HideAuxWindows();
				P.ReturnToIdle();
				IntroWindow introWindow = (shownIntro = host.DemoIntro(step2));
				if (step2 == IntroWindow.Step.Hatched)
				{
					introWindow.SettleHatched();
				}
			}, (step2 == IntroWindow.Step.Hatched) ? 4.0 : 0.0, () => host.DemoIntroRoot());
			windowSnaps[text] = (() => shownIntro?.Window.Hwnd ?? 0, 1.2);
		}
		TutorialWindow.Step[] values2 = Enum.GetValues<TutorialWindow.Step>();
		foreach (TutorialWindow.Step step3 in values2)
		{
			TutorialWindow.Step step4 = step3;
			TutorialWindow shownTour = null;
			string text2 = "tutorial-" + Kebab(step4.ToString());
			Add(text2, delegate
			{
				host.HideAuxWindows();
				TutorialWindow tutorialWindow = (shownTour = host.DemoTutorial(step4));
				TutorialWindow.Step step5 = step4;
				if ((step5 == TutorialWindow.Step.VoiceHello || step5 == TutorialWindow.Step.DrawDemo) ? true : false)
				{
					tutorialWindow.MarkCompleted(step4);
				}
			}, (step4 == TutorialWindow.Step.DrawToAsk) ? 3.0 : 0.0, () => host.DemoTutorialRoot());
			windowSnaps[text2] = (() => shownTour?.Window.Hwnd ?? 0, (step4 == TutorialWindow.Step.DrawToAsk) ? 2.5 : 1.2);
		}
		TakeOverOverlay drivePill = new TakeOverOverlay();
		Add("drive-pill", delegate
		{
			host.HideAuxWindows();
			drivePill.Show(Displays.UnderCursor(), DS.Hex(3375359u), "Opening the export settings");
		}, 0.0, () => drivePill.WindowForSnapshot?.Root);
		windowSnaps["drive-pill"] = (() => drivePill.WindowForSnapshot?.Hwnd ?? 0, 2.0);
		Add("drive-pill-end", delegate
		{
			drivePill.Hide(animated: false);
		});
		TutorialWindow hoveredTour = null;
		Add("tutorial-chrome-hovers", delegate
		{
			host.HideAuxWindows();
			hoveredTour = host.DemoTutorial(TutorialWindow.Step.ClickyDrive);
		}, 0.0, () => host.DemoTutorialRoot());
		windowSnaps["tutorial-chrome-hovers"] = (() => hoveredTour?.Window.Hwnd ?? 0, 1.2);
		AddTourPanelSteps();
		AddOnboardingParitySteps();
		Add("cursor-video", delegate
		{
			host.HideAuxWindows();
			string path = Path.Combine(AppContext.BaseDirectory, "Assets", "Video", "onboarding-intro-v2-windows.mp4");
			host.CursorCompanion.PlayVideo(path, Array.Empty<CursorCompanion.Cue>(), delegate
			{
			}, 2.0, 60.0, 5.0, onboardingAnalytics: false);
		}, 5.0, () => host.CursorCompanion.WindowForSnapshot.Root);
		windowSnaps["cursor-video"] = (() => host.CursorCompanion.WindowForSnapshot.Hwnd, 3.5);
		Add("cursor-video-end", delegate
		{
			host.CursorCompanion.DismissVideo();
		});
		AddPaywallSteps();
		AddSuggestionsTableSteps();
		Add("paywall-end", delegate
		{
			demoPaywall?.Dismiss();
		});
		SettingsContent.DemoCatalog = DemoIntegrationCatalog();
		SettingsContent.DemoBillingOverview = DemoBillingOverview();
		SettingsWindow.Page[] values3 = Enum.GetValues<SettingsWindow.Page>();
		foreach (SettingsWindow.Page page in values3)
		{
			SettingsWindow.Page pg = page;
			Add("settings-" + Kebab(pg.ToString()), delegate
			{
				host.HideAuxWindows();
				SettingsWindow settingsWindow = host.DemoSettings(pg);
				if (pg == SettingsWindow.Page.Referral)
				{
					settingsWindow.Content.SetReferralForTests(ReferralFixture.ReferralBody(earned: false));
				}
			}, 0.0, () => host.DemoSettingsRoot());
		}
		Add("settings-integrations-connector", delegate
		{
			host.HideAuxWindows();
			host.DemoSettings(SettingsWindow.Page.Integrations).Content.DemoOpenConnectorEditor();
		}, 0.0, () => host.DemoSettingsRoot());
		Add("settings-referral-earned", delegate
		{
			host.HideAuxWindows();
			host.DemoSettings(SettingsWindow.Page.Referral).Content.SetReferralForTests(ReferralFixture.ReferralBody(earned: true));
		}, 0.0, () => host.DemoSettingsRoot());
		PortraitGallery gallery = null;
		Add("portraits", delegate
		{
			host.HideAuxWindows();
			if (gallery == null)
			{
				gallery = new PortraitGallery(!host.Options.AllowCapture);
			}
			gallery.Window.ShowCentered();
		}, 3.0, () => gallery?.Window.Root);
		Add("windows-end", delegate
		{
			host.HideAuxWindows();
			gallery?.Window.HideWindow();
		});
		DocumentGallery.AddSteps(host, delegate(string name, Action show, double seconds, Func<UIElement?> snap)
		{
			Add(name, show, seconds, snap);
		});
	}

	public void Run(string? only)
	{
		DispatcherQueue dq = DispatcherQueue.GetForCurrentThread();
		List<(string name, Action show, double seconds, Func<UIElement?>? snap)> list = (List<(string name, Action show, double seconds, Func<UIElement?>? snap)>)((only == null) ? ((IList)steps) : ((IList)steps.Where<(string, Action, double, Func<UIElement>)>(((string name, Action show, double seconds, Func<UIElement> snap) s) => s.name.Equals(only, StringComparison.OrdinalIgnoreCase) || (only.EndsWith('*') && s.name.StartsWith(only.TrimEnd('*'), StringComparison.OrdinalIgnoreCase))).ToList()));
		if (list.Count == 0)
		{
			Log.Warn("demo", "no demo state named '" + only + "'. Known: " + string.Join(", ", steps.Select<(string, Action, double, Func<UIElement>), string>(((string name, Action show, double seconds, Func<UIElement> snap) s) => s.name)));
			return;
		}
		if (only == null)
		{
			string environmentVariable = Environment.GetEnvironmentVariable("HEYCLICKY_NOTCH_FILM_DIR");
			if (environmentVariable != null && environmentVariable.Length > 0)
			{
				list = ((Environment.GetEnvironmentVariable("HEYCLICKY_NOTCH_FILM_IN_ORDER") == "1") ? list.Where<(string, Action, double, Func<UIElement>)>(((string name, Action show, double seconds, Func<UIElement> snap) s) => notchStepNames.Contains(s.name)).ToList() : list.Where<(string, Action, double, Func<UIElement>)>(((string name, Action show, double seconds, Func<UIElement> snap) s) => notchStepNames.Contains(s.name) && s.name != "idle").SelectMany<(string, Action, double, Func<UIElement>), (string, Action, double, Func<UIElement>)>(delegate((string name, Action show, double seconds, Func<UIElement> snap) s)
				{
					(string, Action, double, Func<UIElement>)[] array = new(string, Action, double, Func<UIElement>)[2];
					(string, Action, double, Func<UIElement>) tuple = s;
					tuple.Item3 = 1.4;
					array[0] = tuple;
					array[1] = ("close-" + s.name, delegate
					{
						P.ReturnToIdle();
					}, 1.2, null);
					return array;
				}).Prepend(steps[0])
					.ToList());
			}
		}
		int i = 0;
		DispatcherQueueTimer timer = (stepTimer = dq.CreateTimer());
		timer.IsRepeating = false;
		timer.Tick += delegate
		{
			Next();
		};
		Once.After(0.4, Next, dq);
		void Next()
		{
			if (i >= list.Count)
			{
				Log.Info("demo", "DEMO done");
			}
			else
			{
				var (name, action, num, func) = list[i++];
				if (0 == 0)
				{
					try
					{
						action();
						Log.Info("demo", "DEMO " + name);
					}
					catch (Exception ex)
					{
						Log.Error("demo", "DEMO " + name + " failed", ex);
					}
				}
				if (Snapshot.Directory != null)
				{
					Func<UIElement?> target = func;
					Once.After(Math.Min(1.1, Math.Max(0.6, num - 0.3)), async delegate
					{
						UIElement uIElement = target?.Invoke() ?? host.NotchUi.Window.Root;
						if ((object)uIElement != null)
						{
							await Snapshot.SaveAsync(uIElement, name);
						}
					}, dq);
					if (windowSnaps.TryGetValue(name, out var ws))
					{
						Once.After(ws.after, async delegate
						{
							await Snapshot.SaveWindowAsync(ws.hwnd(), name + "-window");
						}, dq);
					}
				}
				string audited = name;
				Once.After(Math.Min(1.1, Math.Max(0.6, num - 0.3)), delegate
				{
					try
					{
						CornerAudit.Check(audited);
					}
					catch (Exception ex2)
					{
						Log.Warn("corners", audited + ": audit failed: " + ex2.Message);
					}
				}, dq);
				if (only == null || list.Count != 1)
				{
					timer.Interval = TimeSpan.FromSeconds(num);
					timer.Start();
				}
			}
		}
	}

	private void BuildNotchGroundSteps()
	{
		Add("voice-offer", delegate
		{
			Live(new NotchLiveEvent.VoiceOffer("hi", IsPreview: true));
		});
		Add("voice-offer-picked", delegate
		{
			Live(new NotchLiveEvent.VoiceOffer("hi", IsPreview: true));
			Once.After(0.3, delegate
			{
				if (host.NotchUi.ActiveSurfaceForTest is VoiceOfferSurface voiceOfferSurface)
				{
					voiceOfferSurface.ShowPickedForDemo(1);
				}
			}, DispatcherQueue.GetForCurrentThread());
		});
		Add("integration-connected-gmail", delegate
		{
			Live(new NotchLiveEvent.IntegrationConnected("gmail", "Gmail"));
		});
		PanelWindow homeWindow = null;
		Add("notch-home-board", delegate
		{
			P.ReturnToIdle();
			if ((object)homeWindow == null)
			{
				homeWindow = new PanelWindow("HeyClicky notch Home", excludeFromCapture: false, showInTaskbar: false, 0.0, DS.Hex(0u), 0.0);
				NotchHomeTab item = new NotchHomeTab(host.NotchUi)
				{
					Width = 500.0,
					Height = NotchPeekLayout.BodyHeight - 6.0
				};
				homeWindow.Panel.Children.Add(new Grid
				{
					Background = Ui.Brush(DS.Hex(0u)),
					Children = { (UIElement)item }
				});
				homeWindow.SetPanelSize(500.0, NotchPeekLayout.BodyHeight - 6.0);
			}
			homeWindow.ShowCentered();
		}, 2.0, () => homeWindow?.Panel);
		windowSnaps["notch-home-board"] = (() => homeWindow?.Hwnd ?? 0, 1.5);
		string[] array = new string[11]
		{
			"voice-offer", "voice-offer-picked", "integration-connected-gmail", "integration-connected", "text-input", "text-response", "agent-peek", "app-updated", "meeting", "onboarding-welcome",
			"clicky-update"
		};
		foreach (string key in array)
		{
			windowSnaps[key] = (() => host.NotchUi.WindowHandle, 1.3);
		}
	}

	private void AddOnboardingParitySteps()
	{
		if (host.Options.DemoOnly == "intro-hatch")
		{
			Add("intro-hatch", delegate
			{
				host.HideAuxWindows();
				P.ReturnToIdle();
				RunIntroHatchFramesAsync(host.DemoIntro(IntroWindow.Step.Hatched));
			}, 8.0, () => host.DemoIntroRoot());
		}
		if (host.Options.DemoOnly == "tutorial-skip-win-back")
		{
			Add("tutorial-skip-win-back", delegate
			{
				host.HideAuxWindows();
				RunSkipWinBackAsync(host.DemoTutorial(TutorialWindow.Step.VoiceHello));
			}, 8.0, () => host.DemoTutorialRoot());
		}
	}

	private static async Task RunIntroHatchFramesAsync(IntroWindow intro)
	{
		_ = 4;
		try
		{
			await Task.Delay(1200);
			double[] array = new double[16]
			{
				0.1, 0.4, 0.7, 0.9, 1.2, 1.5, 1.8, 2.05, 2.17, 2.3,
				2.45, 2.6, 2.75, 2.9, 3.1, 3.4
			};
			foreach (double seconds in array)
			{
				var (num, num2) = HatchScaleAndTurn(seconds);
				intro.DemoHatchPose(seconds, (float)num, (float)num2);
				await Task.Delay(120);
				await Snapshot.SaveAsync(intro.Window.Root, $"intro-hatch-{seconds * 1000.0:0000}ms");
			}
			bool instant = Anim.Instant;
			Anim.Instant = false;
			try
			{
				intro.DemoReplayHatch();
				await Task.Delay(3600);
			}
			finally
			{
				Anim.Instant = instant;
			}
			await Snapshot.SaveAsync(intro.Window.Root, "intro-hatch-timeline-end");
		}
		catch (Exception ex)
		{
			Log.Error("demo", "intro-hatch", ex);
		}
	}

	private static (double Scale, double Rotation) HatchScaleAndTurn(double t)
	{
		if (t < 0.75)
		{
			return (Scale: Spring(0.55, 0.68, 0.3, 0.6, t), Rotation: 0.0);
		}
		(double, double)[] array = new(double, double)[4]
		{
			(0.7, 7.0),
			(0.8, -6.0),
			(0.92, 8.0),
			(1.04, -5.0)
		};
		double num = Spring(0.55, 0.68, 0.3, 0.6, 0.75);
		double num2 = 0.0;
		for (int i = 0; i < array.Length; i++)
		{
			double num3 = 0.75 + 0.3 * (double)i;
			if (t < num3 + 0.3)
			{
				double num4 = EaseInOut((t - num3) / 0.3);
				return (Scale: num + (array[i].Item1 - num) * num4, Rotation: num2 + (array[i].Item2 - num2) * num4);
			}
			(double, double) tuple = array[i];
			num = tuple.Item1;
			num2 = tuple.Item2;
		}
		if (t < 2.17)
		{
			double num5 = EaseIn(Math.Min(1.0, (t - 1.95) / 0.22));
			return (Scale: num + (0.9 - num) * num5, Rotation: num2 + (-4.0 - num2) * num5);
		}
		return (Scale: Spring(0.75, 0.7, 0.9, 1.0, t - 2.17), Rotation: Spring(0.75, 0.7, -4.0, 0.0, t - 2.17));
		static double EaseIn(double x)
		{
			return CubicBezier(0.42, 0.0, 1.0, 1.0, x);
		}
		static double EaseInOut(double x)
		{
			return CubicBezier(0.42, 0.0, 0.58, 1.0, x);
		}
		static double Spring(double response, double damping, double from, double to, double seconds)
		{
			return to + (from - to) * SpringCurve.Basis(new SwiftSpring(response, damping), seconds).A;
		}
	}

	private static double CubicBezier(double x1, double y1, double x2, double y2, double x)
	{
		double num = 0.0;
		double num2 = 1.0;
		double num3 = x;
		for (int i = 0; i < 40; i++)
		{
			num3 = (num + num2) / 2.0;
			if (B(x1, x2, num3) < x)
			{
				num = num3;
			}
			else
			{
				num2 = num3;
			}
		}
		return B(y1, y2, num3);
		static double B(double a, double b, double t)
		{
			return 3.0 * a * (1.0 - t) * (1.0 - t) * t + 3.0 * b * (1.0 - t) * t * t + t * t * t;
		}
	}

	private static async Task RunSkipWinBackAsync(TutorialWindow tour)
	{
		_ = 4;
		try
		{
			await Task.Delay(1200);
			tour.DemoOpenWinBack();
			await Task.Delay(1500);
			SkipWinBackBubble bubble = tour.DemoWinBack;
			if ((object)bubble == null)
			{
				Log.Warn("demo", "tutorial-skip-win-back: no bubble");
				return;
			}
			Log.Info("demo", $"tutorial-skip-win-back: bubble at {bubble.RectPx}, tour at {tour.Window.RectPx}");
			await Snapshot.SaveWindowAsync(bubble.Hwnd, "tutorial-skip-win-back-bubble");
			await Snapshot.SaveAsync(bubble.Root, "tutorial-skip-win-back-xaml");
			await Snapshot.SaveWindowAsync(tour.Window.Hwnd, "tutorial-skip-win-back-tour");
		}
		catch (Exception ex)
		{
			Log.Error("demo", "tutorial-skip-win-back", ex);
		}
	}

	private void AddPaywallSteps()
	{
		string text = DateTimeOffset.UtcNow.AddDays(12.0).ToString("O");
		Paywall("paywall-limit", PaywallPayloads.LocalMessagesLimit(25, 25, text, 150, 1000, proYearlyAvailable: true, maxYearlyAvailable: true), PaywallSource.LimitHit, "free", null);
		Paywall("paywall-upgrade", PaywallPayloads.ManualUpgrade("free", 150, 1000, proYearlyAvailable: true, maxYearlyAvailable: true), PaywallSource.SettingsUpgradeButton, "free", null);
		Paywall("paywall-upgrade-max", PaywallPayloads.ManualUpgrade("pro", 150, 1000, proYearlyAvailable: true, maxYearlyAvailable: true), PaywallSource.SettingsUpgradeButton, "pro", null);
		Paywall("paywall-onboarding", PaywallPayloads.ManualUpgrade("free", 150, 1000, proYearlyAvailable: true, maxYearlyAvailable: true), PaywallSource.OnboardingCompleted, "free", null);
		Paywall("paywall-referral", PaywallPayloads.ManualUpgrade("free", 150, 1000, proYearlyAvailable: true, maxYearlyAvailable: true), PaywallSource.SettingsUpgradeButton, "free", new ReferralPaywallDiscount(50.0, 3, AppliesToYearlyPlans: false, "Sam", null));
		Paywall("paywall-compare", PaywallPayloads.ManualUpgrade("free", 150, 1000, proYearlyAvailable: true, maxYearlyAvailable: true), PaywallSource.SettingsUpgradeButton, "free", null, delegate(PaywallCard card)
		{
			card.ToggleCompareForTesting();
		});
		PaywallPayload paywallPayload = PaywallPayloads.ManualUpgrade("pro", 150, 1000, proYearlyAvailable: true, maxYearlyAvailable: true)with
		{
			Title = "You've used this month's usage",
			Body = "It starts over on Dec 3. Move to Max for 5x more, or reset this month.",
			Credits = new PaywallCredits(100.0, new PaywallCreditReset("$10"))
		};
		Paywall("paywall-pro-out", paywallPayload, PaywallSource.LimitHit, "pro", null, null, "month");
		PaywallPayload payload = paywallPayload with
		{
			Body = "You've used all of Max this month. It starts over on Dec 3. Need more sooner? Email us at hi@heyclicky.com.",
			Plans = Array.Empty<PaywallPlanOption>(),
			PlanOptions = Array.Empty<PaywallPlanOption>(),
			Credits = new PaywallCredits(100.0, null, "hi@heyclicky.com")
		};
		Paywall("paywall-max-out", payload, PaywallSource.LimitHit, "max", null, null, "month");
		PaywallPayload payload2 = paywallPayload with
		{
			Reason = "payment_problem",
			Title = "Your payment didn't go through",
			Body = "We couldn't charge your card for HeyClicky Pro.",
			CtaLabel = "Update payment",
			Credits = null
		};
		Paywall("paywall-payment", payload2, PaywallSource.LimitHit, "pro", null, null, "month");
		Add("paywall-invite", delegate
		{
			host.HideAuxWindows();
			PaywallPalette palette = PaywallPalette.Current();
			InviteOfferCardModel offer = new InviteOfferCardModel("https://heyclicky.com/@demo-user", "heyclicky.com/@demo-user", "25% off", InviteRewards.FriendDiscountDetail(1, appliesToYearly: false), 10, 2);
			if ((object)demoPaywall == null)
			{
				demoPaywall = new PaywallWindow(!host.Options.AllowCapture);
			}
			demoPaywall.Present(new InviteOfferCard(offer, palette, delegate
			{
			}, delegate
			{
			}, delegate
			{
			}), 440.0, palette);
		}, 0.0, () => demoPaywall?.Root);
		AddEveryPaywallSteps(text);
	}

	private void AddEveryPaywallSteps(string reset)
	{
		Paywall("paywall-onboarding-mini", Manual("free", MiniPricing), PaywallSource.OnboardingCompleted, "free", null, null, null, DailyContext);
		Paywall("paywall-free-out", FreeOut(), PaywallSource.LimitHit, "free", null, null, null, DailyContext);
		Paywall("paywall-free-out-mini", FreeOut(MiniPricing), PaywallSource.LimitHit, "free", null, null, null, DailyContext);
		Paywall("paywall-mini-out", Manual("mini")with
		{
			ResetAt = reset
		}, PaywallSource.LimitHit, "mini", null, null, "month", DailyContext);
		Paywall("paywall-pro-out-reset", Manual("pro")with
		{
			ResetAt = reset,
			Credits = new PaywallCredits(100.0, new PaywallCreditReset("$10"))
		}, PaywallSource.LimitHit, "pro", null, null, "month", DailyContext);
		Paywall("paywall-maxed-out", Manual("pro")with
		{
			Title = "You've used all your agent messages this month.",
			Body = "You're on Max, our biggest plan. They come back on Dec 3.",
			Plans = Array.Empty<PaywallPlanOption>(),
			PlanOptions = Array.Empty<PaywallPlanOption>()
		}, PaywallSource.LimitHit, "max", null, null, null, DailyContext);
		Paywall("paywall-app-limit", IntegrationLimits.AppLimitPaywall(null, 2, "Notion", new global::_003C_003Ez__ReadOnlyArray<string>(new string[2] { "Gmail", "Google Calendar" })), PaywallSource.IntegrationLimit, "free", null, null, null, DailyContext);
		Paywall("paywall-app-limit-again", IntegrationLimits.AppLimitPaywall(null, 2, "Slack", new global::_003C_003Ez__ReadOnlyArray<string>(new string[2] { "Gmail", "Google Calendar" }), 4), PaywallSource.IntegrationLimit, "free", null, null, null, DailyContext);
		Paywall("paywall-custom-connector", IntegrationLimits.CustomConnectorPaywall(null), PaywallSource.CustomConnectorLimit, "free", null, null, null, DailyContext);
		FeatureLimit("paywall-feature-limit-apps", new FeatureLimitCard.Offer(IsCustomConnector: false, 2, DemoApp("notion", "Notion"), new global::_003C_003Ez__ReadOnlyArray<AgentIntegration>(new AgentIntegration[2]
		{
			DemoApp("gmail", "Gmail"),
			DemoApp("googlecalendar", "Google Calendar")
		}), PaywallSource.IntegrationLimit));
		FeatureLimit("paywall-feature-limit-apps-unknown", new FeatureLimitCard.Offer(IsCustomConnector: false, 2, null, Array.Empty<AgentIntegration>(), PaywallSource.IntegrationLimit));
		FeatureLimit("paywall-feature-limit-connector", new FeatureLimitCard.Offer(IsCustomConnector: true, 0, null, Array.Empty<AgentIntegration>(), PaywallSource.CustomConnectorLimit));
		Paywall("paywall-invited-yearly", Manual("free"), PaywallSource.DeveloperOnboardingPreview, "free", ReferralPaywallDiscount.Preview(null, true), null, null, DailyContext);
		Paywall("paywall-invited-monthly-only", Manual("free"), PaywallSource.DeveloperOnboardingPreview, "free", ReferralPaywallDiscount.Preview(null, false), null, null, DailyContext);
		Paywall("paywall-invited-limit", FreeOut(), PaywallSource.LimitHit, "free", ReferralPaywallDiscount.Preview(null), null, null, DailyContext);
		Paywall("paywall-compare-mini", Manual("free", MiniPricing), PaywallSource.SettingsUpgradeButton, "free", null, delegate(PaywallCard card)
		{
			card.ToggleCompareForTesting();
		}, null, DailyContext);
		Paywall("paywall-compare-closed", Manual("free"), PaywallSource.SettingsUpgradeButton, "free", null, delegate(PaywallCard card)
		{
			card.ToggleCompareForTesting();
			card.ToggleCompareForTesting();
		}, null, DailyContext);
		static PaywallPayload FreeOut(PlanPricing? pricing = null)
		{
			return PaywallPayloads.LocalMessagesLimit(0, 0, null, 150, 1000, proYearlyAvailable: true, maxYearlyAvailable: true, plansUseCredits: true, pricing, isDailyLimit: true, DailyContext);
		}
		static PaywallPayload Manual(string tier, PlanPricing? pricing = null)
		{
			return PaywallPayloads.ManualUpgrade(tier, 150, 1000, proYearlyAvailable: true, maxYearlyAvailable: true, plansUseCredits: true, pricing, DailyContext);
		}
	}

	private static AgentIntegration DemoApp(string id, string name)
	{
		return new AgentIntegration(id, name, "", "connected", 1, 1, new global::_003C_003Ez__ReadOnlySingleElementList<AgentIntegrationToolkit>(new AgentIntegrationToolkit(id, name, null, IsConnected: true)), Array.Empty<AgentIntegrationAccount>());
	}

	private void FeatureLimit(string name, FeatureLimitCard.Offer offer)
	{
		Add(name, delegate
		{
			host.HideAuxWindows();
			PaywallPalette paywallPalette = PaywallPalette.Current();
			if ((object)demoPaywall == null)
			{
				demoPaywall = new PaywallWindow(!host.Options.AllowCapture);
			}
			demoPaywall.Present(new FeatureLimitCard(offer, paywallPalette, delegate
			{
			}, delegate
			{
			}), 440.0, paywallPalette);
		}, 0.0, () => demoPaywall?.Root);
	}

	private void Paywall(string name, PaywallPayload payload, PaywallSource source, string tier, ReferralPaywallDiscount? referral, Action<PaywallCard>? then = null, string? currentInterval = null, PlanCardContext? context = null)
	{
		Add(name, delegate
		{
			host.HideAuxWindows();
			PaywallPalette palette = PaywallPalette.Current();
			PaywallCard paywallCard = new PaywallCard(payload, source, palette, tier, referral, new DemoPaywallHost(), plansUseCredits: false, context, currentInterval, null, null, isPreview: true);
			if ((object)demoPaywall == null)
			{
				demoPaywall = new PaywallWindow(!host.Options.AllowCapture);
			}
			demoPaywall.Present(paywallCard, BillingUi.PaywallCardWidth(payload, source, paywallCard.ShowsResetCard), palette);
			if (then != null)
			{
				then(paywallCard);
				demoPaywall.FitKeepingTop();
			}
		}, 0.0, () => demoPaywall?.Root);
	}

	private void BuildPillSteps()
	{
	}

	private void AddSuggestionsTableSteps()
	{
	}

	private static IReadOnlyList<ProactiveSuggestionCard> SuggestionsTableDemoCards()
	{
		return new global::_003C_003Ez__ReadOnlyArray<ProactiveSuggestionCard>(new ProactiveSuggestionCard[5]
		{
			new ProactiveSuggestionCard
			{
				Title = "Get the double Figma charge refunded",
				Description = "You were billed twice on Nov 3. I'll write to Figma support with both receipts and ask for the second one back.",
				AgentPrompt = "-",
				CheckReason = ProactiveCheckReason.Debug,
				IntegrationName = "Gmail",
				FinishesOnItsOwn = true,
				Minutes = 6,
				Gets = "Refund requested",
				ResultKind = "receipt",
				Sketch = "receipt $45 x2",
				Plan = new global::_003C_003Ez__ReadOnlyArray<string>(new string[3] { "Find both Figma receipts in Gmail", "Write to Figma support with them attached", "Ask for the duplicate $45 back" }),
				Result = "$45 back on your card",
				ResultWhere = "In your chat when it's done",
				Social = new ProactiveSuggestionSocial(1240, new global::_003C_003Ez__ReadOnlyArray<string>(new string[3] { "demo:1", "demo:2", "demo:3" }))
			},
			new ProactiveSuggestionCard
			{
				Title = "Shortlist apartments under $3k near the Mission",
				Description = "You've been looking at listings all week. I'll pull the ones that fit and put them in one sheet with commute times.",
				AgentPrompt = "-",
				CheckReason = ProactiveCheckReason.Debug,
				Minutes = 20,
				Gets = "12 listings",
				ResultKind = "sheet",
				Plan = new global::_003C_003Ez__ReadOnlyArray<string>(new string[3] { "Search Zillow, Craigslist and Padmapper", "Keep the ones under $3,000 with in-unit laundry", "Add the bike time to your office" }),
				Result = "A sheet of 12 apartments",
				ResultWhere = "In your Google Drive"
			},
			new ProactiveSuggestionCard
			{
				Title = "Watch flight prices to Tokyo",
				Description = "Your trip in March is still unbooked. I'll check the fares each morning and tell you when they drop.",
				AgentPrompt = "-",
				CheckReason = ProactiveCheckReason.Debug,
				Routine = new ProactiveRoutine(1440, "Tokyo fares"),
				Gets = "Daily price check",
				Sketch = "chart down -12%",
				Plan = new global::_003C_003Ez__ReadOnlyArray<string>(new string[3] { "Check SFO to Tokyo fares for March 12 to 22", "Compare against yesterday's lowest", "Message you if it drops by $50 or more" }),
				Result = "A note when the price drops"
			},
			new ProactiveSuggestionCard
			{
				Title = "Draft replies to the 6 emails waiting on you",
				Description = "Six threads have been sitting since Monday. I'll draft a reply to each in your voice, ready for you to send.",
				AgentPrompt = "-",
				CheckReason = ProactiveCheckReason.Debug,
				IntegrationName = "Gmail",
				Minutes = 12,
				Gets = "6 drafts",
				ResultKind = "email",
				Plan = new global::_003C_003Ez__ReadOnlyArray<string>(new string[3] { "Read the six threads", "Draft a reply to each", "Leave them in your drafts" }),
				Result = "Six drafts in Gmail",
				ResultWhere = "In your Gmail drafts",
				Social = new ProactiveSuggestionSocial(318, Array.Empty<string>())
			},
			new ProactiveSuggestionCard
			{
				Title = "Prep notes for Thursday's investor call",
				Description = "You're meeting Sarah at Accel on Thursday. I'll pull her recent posts and your last update into a one-page brief.",
				AgentPrompt = "-",
				CheckReason = ProactiveCheckReason.Debug,
				IntegrationName = "Google Calendar",
				Minutes = 8,
				Gets = "One-page brief",
				Drawing = "box 20 12 50 52 white ; shape 20 12 70 12 70 26 20 26 pink ; text 45 23 \"THU\" size 11 center ; text 45 50 \"2:00\" size 16 center dark ; line 62 58 68 66 84 46 green thick",
				Plan = new global::_003C_003Ez__ReadOnlyArray<string>(new string[3] { "Read Sarah's last 10 posts", "Pull the numbers from your October update", "Write the three things to lead with" }),
				Result = "A one-page brief",
				ResultWhere = "In your chat, before the call"
			}
		});
	}

	private void AddTourPanelSteps()
	{
		if (host.Options.DemoOnly != "tutorial-panel")
		{
			return;
		}
		Add("tutorial-panel", delegate
		{
			host.HideAuxWindows();
			if (TourDrive.StepContent == null)
			{
				TourDrive.StepContent = delegate(Color accent, FrameworkElement askRow, Func<bool> _)
				{
					FrameworkElement frameworkElement = OnboardingDriveDemo.Shared.CreateWindowView(accent);
					frameworkElement.HorizontalAlignment = HorizontalAlignment.Center;
					return new StackPanel
					{
						Spacing = 12.0,
						Children = 
						{
							(UIElement)frameworkElement,
							(UIElement)askRow,
							(UIElement)new Grid
							{
								Height = 14.0
							}
						}
					};
				};
			}
			host.DemoTutorial(TutorialWindow.Step.VoiceHello);
			RunTourPanelAsync(DispatcherQueue.GetForCurrentThread());
		}, 40.0, () => host.DemoTutorialRoot());
	}

	private async Task RunTourPanelAsync(DispatcherQueue dq)
	{
		_ = 15;
		try
		{
			TutorialWindow tour = host.DemoTutorialWindow();
			Grid root = tour.Window.Root;
			await Task.Delay(1500);
			await FramesAsync("tutorial-panel-grow-timing", delegate
			{
				tour.Go(TutorialWindow.Step.ClickyInterview);
			}, tour, snapshots: false);
			await Task.Delay(600);
			await FramesAsync("tutorial-panel-shrink-timing", delegate
			{
				tour.Go(TutorialWindow.Step.DrawDemo);
			}, tour, snapshots: false);
			await Task.Delay(600);
			tour.Go(TutorialWindow.Step.VoiceHello);
			await Task.Delay(1500);
			await FramesAsync("tutorial-panel-grow", delegate
			{
				tour.Go(TutorialWindow.Step.ClickyInterview);
			}, tour);
			await Task.Delay(800);
			Log.Info("demo", "tutorial-panel: interview step open, focus: " + Focused(root));
			for (int i = 0; i < 40; i++)
			{
				TextBox textBox = FindElement<TextBox>(root);
				if ((object)textBox == null || textBox.IsEnabled)
				{
					break;
				}
				await Task.Delay(250);
			}
			TextBox box = FindElement<TextBox>(root);
			if ((object)box != null)
			{
				Log.Info("demo", "tutorial-panel: the field is " + (box.IsEnabled ? "enabled" : "disabled") + ", focus: " + Focused(root));
				await Attempt("a programmatic focus on the field", () => box.Focus(FocusState.Programmatic));
				await Attempt("a keyboard-state focus with no direction (an activation restore)", () => box.Focus(FocusState.Keyboard));
				Log.Info("demo", "tutorial-panel: XAML's first focusable element: " + (FocusManager.FindFirstFocusableElement(root)?.GetType().Name ?? "none"));
				await Attempt("a pointer focus on the field (a click)", () => box.Focus(FocusState.Pointer));
				await Snapshot.SaveAsync(root, "tutorial-panel-field-clicked");
			}
			await FramesAsync("tutorial-panel-shrink", delegate
			{
				tour.Go(TutorialWindow.Step.DrawDemo);
			}, tour);
			tour.Go(TutorialWindow.Step.ClickyDrive);
			await Task.Delay(1200);
			await Snapshot.SaveAsync(root, "tutorial-panel-drive");
			OnboardingDriveDemo shared = OnboardingDriveDemo.Shared;
			string[] array = new string[5] { "row0.field", "row0.check", "row1.field", "row1.check", "row2.field" };
			foreach (string text in array)
			{
				Log.Info("demo", $"tutorial-panel: drive target {text} at {shared.ScreenCenter(text)} (window {tour.Window.RectPx})");
			}
			TextBlock textBlock = FindElement(root, (TextBlock t) => t.Text == "Your list");
			if ((object)textBlock != null)
			{
				Point point = textBlock.TransformToVisual(root).TransformPoint(new Point(0f, 0f));
				Log.Info("demo", $"tutorial-panel: \"Your list\" title at y {point.Y:0.0} (panel top {(root.ActualHeight - tour.Window.PanelHeight) / 2.0:0.0})");
			}
			async Task Attempt(string what, Func<bool> focus)
			{
				bool result = focus();
				await Task.Delay(150);
				Log.Info("demo", $"tutorial-panel: {what}: {result}, focus a moment later: {Focused(root)}");
			}
		}
		catch (Exception ex)
		{
			Log.Error("demo", "tutorial-panel", ex);
		}
	}

	private static async Task FramesAsync(string name, Action change, TutorialWindow tour, bool snapshots = true)
	{
		bool instant = Anim.Instant;
		Anim.Instant = false;
		Stopwatch clock = Stopwatch.StartNew();
		try
		{
			change();
		}
		finally
		{
			Anim.Instant = instant;
		}
		List<string> sizes = new List<string>();
		while (clock.Elapsed.TotalSeconds < 1.1)
		{
			double totalMilliseconds = clock.Elapsed.TotalMilliseconds;
			sizes.Add($"{totalMilliseconds:0}ms {tour.Window.ShownWidth:0.0}x{tour.Window.ShownHeight:0.0}");
			if (snapshots)
			{
				await Snapshot.SaveAsync(tour.Window.Root, $"{name}-{totalMilliseconds:0000}ms");
			}
			else
			{
				await Task.Delay(50);
			}
		}
		Log.Info("demo", name + ": " + string.Join(", ", sizes));
	}

	private static string Focused(FrameworkElement root)
	{
		object focusedElement = FocusManager.GetFocusedElement(root.XamlRoot);
		if (focusedElement != null)
		{
			if (focusedElement is TextBox textBox)
			{
				return "the text box \"" + textBox.PlaceholderText + "\"";
			}
			return focusedElement.GetType().Name;
		}
		return "nothing";
	}

	private static T? FindElement<T>(DependencyObject root, Func<T, bool>? match = null) where T : class
	{
		for (int i = 0; i < VisualTreeHelper.GetChildrenCount(root); i++)
		{
			DependencyObject child = VisualTreeHelper.GetChild(root, i);
			if (child is T val && (match == null || match(val)))
			{
				return val;
			}
			T val2 = FindElement(child, match);
			if (val2 != null)
			{
				return val2;
			}
		}
		return null;
	}

	private static AgentIntegrationCatalog DemoIntegrationCatalog()
	{
		return new AgentIntegrationCatalog(ComposioConfigured: true, new global::_003C_003Ez__ReadOnlyArray<AgentIntegration>(new AgentIntegration[6]
		{
			new AgentIntegration("gmail", "Gmail", "Read, search and draft email.", "connected", 1, 1, new global::_003C_003Ez__ReadOnlySingleElementList<AgentIntegrationToolkit>(Kit("gmail", "Gmail", on: true)), new global::_003C_003Ez__ReadOnlyArray<AgentIntegrationAccount>(new AgentIntegrationAccount[2]
			{
				Account("ca_1", "maya@acme.com", "Work"),
				Account("ca_2", "maya.lee@gmail.com", null)
			})),
			new AgentIntegration("github", "GitHub", "Issues, pull requests and code.", "connected", 1, 1, new global::_003C_003Ez__ReadOnlySingleElementList<AgentIntegrationToolkit>(Kit("github", "GitHub", on: true)), Array.Empty<AgentIntegrationAccount>()),
			new AgentIntegration("googlecalendar", "Google Calendar", "See and schedule events.", "needs_reconnect", 0, 1, new global::_003C_003Ez__ReadOnlySingleElementList<AgentIntegrationToolkit>(Kit("googlecalendar", "Google Calendar", on: false)), new global::_003C_003Ez__ReadOnlySingleElementList<AgentIntegrationAccount>(Account("ca_3", "maya@acme.com", null, "expired"))),
			new AgentIntegration("slack", "Slack", "Read channels and send messages.", "not_connected", 0, 1, new global::_003C_003Ez__ReadOnlySingleElementList<AgentIntegrationToolkit>(Kit("slack", "Slack", on: false)), Array.Empty<AgentIntegrationAccount>()),
			new AgentIntegration("notion", "Notion", "Pages, databases and docs.", "not_connected", 0, 1, new global::_003C_003Ez__ReadOnlySingleElementList<AgentIntegrationToolkit>(Kit("notion", "Notion", on: false)), Array.Empty<AgentIntegrationAccount>()),
			new AgentIntegration("linear", "Linear", "Track issues and projects.", "not_connected", 0, 1, new global::_003C_003Ez__ReadOnlySingleElementList<AgentIntegrationToolkit>(Kit("linear", "Linear", on: false)), Array.Empty<AgentIntegrationAccount>())
		}));
		static AgentIntegrationAccount Account(string id, string? name, string? label, string status = "connected")
		{
			return new AgentIntegrationAccount(id, name, label, null, null, status, DateTimeOffset.Now.AddDays(-12.0).ToString("O"));
		}
		static AgentIntegrationToolkit Kit(string slug, string name, bool on)
		{
			return new AgentIntegrationToolkit(slug, name, null, on);
		}
	}

	private static BillingOverview? DemoBillingOverview()
	{
		string text = string.Join(",", Invoice("0006", "2026-11-12", "open", "$20.00"), Invoice("0005", "2026-10-12", "paid", "$20.00"), Invoice("0004", "2026-09-12", "paid", "$20.00", "refunded"), Invoice("0003", "2026-08-12", "paid", "$20.00", null, pdf: false), Invoice("0002", "2026-07-12", "paid", "$20.00"), Invoice("0001", "2026-06-12", "paid", "$20.00"));
		return BillingOverview.From(JsonNode.Parse("{\n  \"email\": \"maya@acme.com\",\n  \"plan\": { \"tier\": \"pro\", \"name\": \"Pro\", \"source\": \"personal\", \"interval\": \"month\", \"status\": \"active\", \"price_display\": \"$20/mo\",\n            \"cancelling\": false, \"renews_at\": \"2026-12-12T12:00:00.000Z\", \"next_bill_display\": \"$20.00\", \"needs_payment\": false },\n  \"change_options\": [\n    { \"plan\": \"pro\", \"interval\": \"month\", \"name\": \"Pro\", \"price_display\": \"$20/mo\", \"current\": true },\n    { \"plan\": \"max\", \"interval\": \"month\", \"name\": \"Max\", \"price_display\": \"$100/mo\", \"current\": false }\n  ],\n  \"payment_method\": { \"label\": \"Visa\", \"detail\": \"•••• 4242\", \"expires\": \"Expires 02/29\" },\n  \"billing_info\": { \"name\": \"Maya Lee\", \"email\": \"maya@acme.com\",\n    \"address\": { \"line1\": \"1 Market St\", \"line2\": \"\", \"city\": \"San Francisco\", \"state\": \"CA\", \"postal_code\": \"94105\", \"country\": \"US\" },\n    \"tax_ids\": [] },\n  \"invoices\": [" + text + "]\n}") as JsonObject);
		static string Invoice(string id, string date, string status, string amount, string? refund = null, bool pdf = true)
		{
			return $"{{ \"id\": \"{id}\", \"date\": \"{date}T12:00:00.000Z\", \"number\": \"HC-{id}\", \"status\": \"{status}\", \"amount_display\": \"{amount}\", \"url\": \"https://invoice.stripe.com/i/{id}\", \"pdf_url\": {(pdf ? ("\"https://pay.stripe.com/" + id + "/pdf\"") : "null")}{((refund == null) ? "" : (", \"refund_status\": \"" + refund + "\""))} }}";
		}
	}

	private static string Kebab(string s)
	{
		return string.Concat(s.Select((char ch, int i) => (!char.IsUpper(ch) || i <= 0) ? char.ToLowerInvariant(ch).ToString() : ("-" + char.ToLowerInvariant(ch))));
	}
}
