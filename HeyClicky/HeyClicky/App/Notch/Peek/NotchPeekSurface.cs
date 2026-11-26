using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Numerics;
using System.Text.Json.Nodes;
using HeyClicky.App.Design;
using HeyClicky.App.Services;
using HeyClicky.App.Shell;
using HeyClicky.App.UI;
using HeyClicky.Contracts;
using HeyClicky.Core.Billing;
using HeyClicky.Core.Notch;
using HeyClicky.Core.Telemetry;
using Microsoft.UI.Composition;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.Foundation;

namespace HeyClicky.App.Notch.Peek;

public sealed class NotchPeekSurface : NotchSurface
{
	private readonly Grid view = new Grid();

	private readonly Grid body = new Grid();

	private readonly Grid header = new Grid
	{
		Height = 30.0
	};

	private readonly Grid overlayLayer = new Grid();

	private readonly Grid pillLayer = new Grid
	{
		IsHitTestVisible = false,
		VerticalAlignment = VerticalAlignment.Top,
		HorizontalAlignment = HorizontalAlignment.Center
	};

	private readonly NotchTabSwitcher switcher;

	private readonly Grid planPillHost = new Grid
	{
		VerticalAlignment = VerticalAlignment.Center
	};

	private NotchPresenter? presenter;

	private NotchTabs? tabs;

	private FrameworkElement? homeTab;

	private FrameworkElement? chatTab;

	private FrameworkElement? settingsTab;

	private FrameworkElement? documentView;

	private FrameworkElement? documentHeader;

	private FrameworkElement? fullReply;

	private NotchChatView? chat;

	private NotchChatResizeGrips? resizeGrips;

	private NotchSettingsTab? settings;

	private NotchTab shownTab = (NotchTab)(-1);

	private string? shownReplyId;

	private bool attached;

	private bool snapTabs;

	private long? openedAt;

	private string openedOnTab = "";

	private const double MinimumTrackedOpenSeconds = 3.0;

	private string? planPillKind;

	private FrameworkElement? visibleTab;

	private NotchChatShimmer? chatShimmer;

	private bool chatBuildQueued;

	public override FrameworkElement View => view;

	public override bool WantsKeyboard => false;

	public override VerticalAlignment ContentAlignment => VerticalAlignment.Stretch;

	public override bool HoldsKeyboard
	{
		get
		{
			NotchChatView? notchChatView = chat;
			if ((object)notchChatView == null || !notchChatView.ComposerHoldsKeyboard)
			{
				NotchSettingsTab? notchSettingsTab = settings;
				if ((object)notchSettingsTab == null || !notchSettingsTab.HoldsKeyboard)
				{
					return presenter?.NotchChatComposerHasKeyboard ?? false;
				}
			}
			return true;
		}
	}

	public NotchPeekSurface()
	{
		view.Margin = new Thickness(0.0);
		body.Margin = new Thickness(0.0, 38.0, 0.0, 0.0);
		view.Children.Add(body);
		header.VerticalAlignment = VerticalAlignment.Top;
		header.Margin = new Thickness(12.0, 4.0, 12.0, 0.0);
		switcher = new NotchTabSwitcher();
		switcher.PlanPillHost = planPillHost;
		header.Children.Add(switcher);
		view.Children.Add(header);
		view.Children.Add(overlayLayer);
		pillLayer.Margin = new Thickness(0.0, 10.0, 0.0, 0.0);
		view.Children.Add(pillLayer);
	}

	public override bool CanUpdate(NotchPresentation p)
	{
		if (p is NotchPresentation.LiveEvent liveEvent)
		{
			return liveEvent.Event is NotchLiveEvent.AgentPeek;
		}
		return false;
	}

	public override void Update(NotchPresentation p)
	{
		Sync();
	}

	public override bool AcceptFiles(IReadOnlyList<string> paths)
	{
		bool flag = presenter == null || tabs == null;
		if (!flag)
		{
			NotchTab selected = tabs.Selected;
			bool flag2 = (uint)(selected - 2) <= 1u;
			flag = flag2;
		}
		if (flag)
		{
			return false;
		}
		string composerOpenSource = presenter.DropFilesOnNotchChat(paths);
		ClickyAnalytics.TrackNotchFilesDropped(paths.Count, composerOpenSource);
		return true;
	}

	public override void SetDropTargeting(bool on)
	{
		chat?.SetDropTargeting(on);
	}

	protected override void OnAttached()
	{
		attached = true;
		presenter = base.Host.Services.Presenter as NotchPresenter;
		tabs = presenter?.Tabs;
		switcher.Bind(base.Host, tabs);
		switcher.SetLooksOnly(NotchExtensions.IsIntroReelNotch());
		BuildPlanPill();
		HeaderPills.Changed += OnPillsChanged;
		if (tabs != null)
		{
			tabs.Changed += OnTabsChanged;
			tabs.SelectionChanged += OnSelectionChanged;
		}
		if (presenter != null)
		{
			presenter.VoicePillChanged += OnVoicePillChanged;
		}
		NotchExtensions.ShowcaseChanged += OnShowcaseChanged;
		NotchChatSize.Changed += OnChatSizeChanged;
		if (base.Host.WindowHandle != 0)
		{
			Displays.Monitor monitor = Displays.ForWindow(base.Host.WindowHandle);
			NotchChatSize.NoteScreenHeight((double)monitor.Bounds.Height / monitor.Scale);
		}
		NotchChat.History?.Refresh();
		NotchChat.HandOffs?.Load();
		BillingStateService billingStateService = base.Host.Services.Billing?.State;
		if (billingStateService != null && billingStateService.AuthenticatedUserId != null)
		{
			billingStateService.RefreshIfStaleAsync();
		}
		settings?.Attached();
		snapTabs = !base.StillShowing;
		Sync();
		snapTabs = false;
		OnVoicePillChanged();
		OnShowcaseChanged();
		openedAt = Environment.TickCount64;
		openedOnTab = (tabs?.Selected ?? NotchTab.Home).RawValue();
	}

	public override void Detached()
	{
		if (!attached)
		{
			return;
		}
		attached = false;
		HeaderPills.Changed -= OnPillsChanged;
		if (tabs != null)
		{
			tabs.Changed -= OnTabsChanged;
			tabs.SelectionChanged -= OnSelectionChanged;
		}
		if (presenter != null)
		{
			presenter.VoicePillChanged -= OnVoicePillChanged;
		}
		NotchExtensions.ShowcaseChanged -= OnShowcaseChanged;
		NotchChatSize.Changed -= OnChatSizeChanged;
		chat?.Detached();
		settings?.Detached();
		presenter?.SetNotchAgentPeekHeldOpen(held: false);
		long? num = openedAt;
		if (num.HasValue)
		{
			long valueOrDefault = num.GetValueOrDefault();
			double num2 = (double)(Environment.TickCount64 - valueOrDefault) / 1000.0;
			if (num2 >= 3.0)
			{
				PeekAction("opened_" + openedOnTab, new JsonObject { ["open_seconds"] = Math.Round(num2 * 10.0, MidpointRounding.AwayFromZero) / 10.0 });
			}
		}
		openedAt = null;
		shownTab = (NotchTab)(-1);
		visibleTab = null;
	}

	private void OnPillsChanged()
	{
		view.DispatcherQueue.TryEnqueue(BuildPlanPill);
	}

	internal static Pressable ExpandToWindowButton(Action expand)
	{
		Pressable p = new Pressable
		{
			Width = 32.0,
			Height = 32.0,
			VerticalAlignment = VerticalAlignment.Center
		};
		GelSurface gel = new GelSurface(GelAppearance.SecondaryOutline, 16.0);
		TextBlock glyph = Icons.Glyph("\ue740", 11.0, DS.White(0.75));
		glyph.FontWeight = FontWeights.SemiBold;
		glyph.HorizontalAlignment = HorizontalAlignment.Center;
		p.Children.Add(gel);
		p.Children.Add(glyph);
		p.RenderTransformOrigin = new Point(0.5, 0.5);
		p.RenderTransform = new ScaleTransform();
		p.HoverChanged += delegate(bool h)
		{
			gel.Hovered = h;
			glyph.Foreground = Ui.Brush(DS.White(h ? 0.95 : 0.75));
			ScaleTransform obj = (ScaleTransform)p.RenderTransform;
			double scaleX = (((ScaleTransform)p.RenderTransform).ScaleY = (h ? 1.05 : 1.0));
			obj.ScaleX = scaleX;
		};
		p.Click += delegate
		{
			PeekAction("expand_to_window");
			expand();
		};
		p.Tip(Strings.Notch.OpenInAWindow);
		AutomationProperties.SetName(p, Strings.Notch.OpenInAWindow);
		return p;
	}

	private void OnChatSizeChanged()
	{
		base.Host.Relayout();
	}

	private void SyncResizeGrips(NotchTab selected, string? expandedReplyId)
	{
		bool flag = selected == NotchTab.Chat && expandedReplyId == null;
		if (flag && (object)resizeGrips == null)
		{
			resizeGrips = new NotchChatResizeGrips(base.Host)
			{
				Margin = new Thickness(-18.0, -6.0, -18.0, -6.0)
			};
			view.Children.Insert(view.Children.IndexOf(pillLayer), resizeGrips);
		}
		if ((object)resizeGrips != null)
		{
			resizeGrips.Visibility = ((!flag) ? Visibility.Collapsed : Visibility.Visible);
		}
	}

	private void OnTabsChanged()
	{
		view.DispatcherQueue.TryEnqueue(Sync);
	}

	private void OnSelectionChanged(NotchTab _)
	{
		view.DispatcherQueue.TryEnqueue(delegate
		{
			Sync();
			base.Host.Relayout();
		});
	}

	private void OnShowcaseChanged()
	{
		view.DispatcherQueue.TryEnqueue(delegate
		{
			view.IsHitTestVisible = !(presenter?.IsTourShowcaseShowing ?? false);
			switcher.SetLooksOnly(NotchExtensions.IsIntroReelNotch());
		});
	}

	private void BuildPlanPill()
	{
		AppServices services = base.Host.Services;
		string text = (HeaderPills.ShowsUpdate(services) ? "update" : (HeaderPills.ShowsUpgrade(services) ? "upgrade" : "none"));
		if (!(text == planPillKind))
		{
			planPillKind = text;
			planPillHost.Children.Clear();
			if (HeaderPills.ShowsUpdate(services))
			{
				planPillHost.Children.Add(HeaderPills.UpdateButton(services, "notch_peek", compact: true, iconOnly: false, Fold));
			}
			else if (HeaderPills.ShowsUpgrade(services))
			{
				planPillHost.Children.Add(HeaderPills.UpgradeButton(services, PaywallSource.NotchPeekUpgradeButton, compact: true, withIcon: false, Fold));
			}
		}
		void Fold()
		{
			presenter?.DismissNotchAgentPeek();
		}
	}

	private void Sync()
	{
		if (tabs == null)
		{
			return;
		}
		NotchTab selected = tabs.Selected;
		bool flag = selected == NotchTab.Document;
		NotchTab notchTab = (flag ? tabs.TabBeforeDocument : selected);
		if (notchTab == NotchTab.Document)
		{
			notchTab = NotchTab.Home;
		}
		bool flag2 = (uint)(selected - 1) <= 2u;
		bool shows = flag2;
		base.Host.SetPaneBackdrop(shows, !snapTabs);
		if ((object)chatTab != null && (object)chatShimmer != null && chatShimmer != visibleTab)
		{
			DropChatShimmer();
		}
		FrameworkElement frameworkElement = notchTab switch
		{
			NotchTab.Chat => chatTab ?? ChatStandIn(), 
			NotchTab.Settings => settingsTab ?? (settingsTab = BuildSettings()), 
			_ => homeTab ?? (homeTab = new NotchHomeTab(base.Host)), 
		};
		if (selected != shownTab)
		{
			FrameworkElement frameworkElement2 = (flag ? null : frameworkElement);
			foreach (FrameworkElement item in body.Children.OfType<FrameworkElement>().ToList())
			{
				if (!(item == frameworkElement2) && !(item == documentView))
				{
					if (item == settingsTab && visibleTab == settingsTab)
					{
						settings?.Hidden();
					}
					if (snapTabs)
					{
						SnapTab(item, shows: false);
					}
					else
					{
						FadeOutTab(item);
					}
				}
			}
			if (!body.Children.Contains(frameworkElement))
			{
				body.Children.Insert(0, frameworkElement);
				frameworkElement.Opacity = 0.0;
				if (flag)
				{
					frameworkElement.Visibility = Visibility.Collapsed;
				}
			}
			visibleTab = frameworkElement2;
			if ((object)frameworkElement2 != null)
			{
				if (snapTabs)
				{
					SnapTab(frameworkElement2, shows: true);
				}
				else
				{
					FadeInTab(frameworkElement2);
				}
				if (frameworkElement2 == settingsTab)
				{
					settings?.Shown();
				}
				if (frameworkElement2 == chatTab)
				{
					chat?.Shown();
				}
				if (frameworkElement2 == homeTab)
				{
					(homeTab as NotchHomeTab)?.Refresh();
				}
			}
			if (flag)
			{
				if ((object)documentView == null)
				{
					documentView = new NotchDocumentViewer(base.Host);
				}
				if (!body.Children.Contains(documentView))
				{
					body.Children.Add(documentView);
				}
				documentView.Opacity = 0.0;
				documentView.IsHitTestVisible = true;
				Anim.Opacity(documentView, 1f, 0.18, Easing.EaseOut(Ui.Compositor));
			}
			else if ((object)documentView != null && body.Children.Contains(documentView))
			{
				FrameworkElement leaving = documentView;
				leaving.IsHitTestVisible = false;
				if (snapTabs)
				{
					body.Children.Remove(leaving);
				}
				else
				{
					Anim.Opacity(leaving, 0f, 0.18, Easing.EaseOut(Ui.Compositor));
					After(0.2, delegate
					{
						NotchTabs? notchTabs = tabs;
						if (notchTabs == null || notchTabs.Selected != NotchTab.Document)
						{
							body.Children.Remove(leaving);
						}
					});
				}
			}
			bool flag3 = header.Children.Count > 0 && header.Children[0] != switcher;
			if (flag && !flag3)
			{
				header.Children.Clear();
				documentHeader = new NotchDocumentHeaderRow(base.Host);
				header.Children.Add(documentHeader);
			}
			else if (!flag && (flag3 || header.Children.Count == 0))
			{
				header.Children.Clear();
				header.Children.Add(switcher);
			}
			shownTab = selected;
			NotchExtensions.HomeDock?.NotchShowsHome(selected == NotchTab.Home);
		}
		if (flag)
		{
			(documentView as NotchDocumentViewer)?.Show(tabs.DocumentPath, tabs.DocumentThreadId);
		}
		switcher.Select(selected, animated: true);
		SyncFullReply((selected == NotchTab.Chat) ? tabs.ExpandedReplyEntryId : null);
		SyncResizeGrips(selected, tabs.ExpandedReplyEntryId);
	}

	private void FadeInTab(FrameworkElement tab)
	{
		bool flag = tab.Visibility == Visibility.Collapsed;
		tab.Visibility = Visibility.Visible;
		tab.IsHitTestVisible = true;
		if (Anim.Instant)
		{
			Anim.Stop(tab, "Opacity");
			tab.Opacity = 1.0;
			return;
		}
		Compositor compositor = Ui.Compositor;
		ScalarKeyFrameAnimation scalarKeyFrameAnimation = compositor.CreateScalarKeyFrameAnimation();
		if (flag)
		{
			scalarKeyFrameAnimation.InsertKeyFrame(0f, 0f);
		}
		scalarKeyFrameAnimation.InsertKeyFrame(1f, 1f, Easing.EaseOut(compositor));
		scalarKeyFrameAnimation.Duration = TimeSpan.FromSeconds(Anim.ReduceMotion ? 0.12 : 0.18);
		scalarKeyFrameAnimation.Target = "Opacity";
		tab.StartAnimation(scalarKeyFrameAnimation);
	}

	private static void SnapTab(FrameworkElement tab, bool shows)
	{
		tab.Visibility = ((!shows) ? Visibility.Collapsed : Visibility.Visible);
		tab.IsHitTestVisible = shows;
		Anim.Opacity(tab, shows ? 1 : 0, 0.001);
	}

	private void FadeOutTab(FrameworkElement tab)
	{
		tab.IsHitTestVisible = false;
		if (tab.Visibility == Visibility.Collapsed)
		{
			return;
		}
		Anim.Opacity(tab, 0f, 0.18, Easing.EaseOut(Ui.Compositor));
		After(0.2, delegate
		{
			if (tab != visibleTab)
			{
				tab.Visibility = Visibility.Collapsed;
			}
		});
	}

	private void After(double seconds, Action action)
	{
		DispatcherQueueTimer t = view.DispatcherQueue.CreateTimer().Rooted();
		t.Interval = TimeSpan.FromSeconds(seconds);
		t.IsRepeating = false;
		t.Tick += delegate
		{
			t.Stop();
			action();
		};
		t.Start();
	}

	private FrameworkElement BuildChat()
	{
		chat = new NotchChatView(base.Host);
		return chat;
	}

	private FrameworkElement ChatStandIn()
	{
		if ((object)chatShimmer == null)
		{
			chatShimmer = new NotchChatShimmer(NotchChatSize.ContentWidth, NotchChatSize.BodyHeight - 6.0, withComposer: true);
		}
		QueueChatBuild();
		return chatShimmer;
	}

	private void QueueChatBuild()
	{
		int frames;
		if (!chatBuildQueued && (object)chatTab == null)
		{
			chatBuildQueued = true;
			frames = 0;
			CompositionTarget.Rendering += OnRendering;
		}
		void OnRendering(object? sender, object e)
		{
			if (++frames >= 2)
			{
				CompositionTarget.Rendering -= OnRendering;
				view.DispatcherQueue.TryEnqueue(DispatcherQueuePriority.Low, BuildChatBehindShimmer);
			}
		}
	}

	private void BuildChatBehindShimmer()
	{
		Stopwatch clock;
		FrameworkElement built;
		long constructedMs;
		if ((object)chatTab == null)
		{
			clock = Stopwatch.StartNew();
			built = BuildChat();
			chatTab = built;
			constructedMs = clock.ElapsedMilliseconds;
			built.Opacity = 0.0;
			built.IsHitTestVisible = false;
			built.Loaded += OnLoaded;
			int index = (((object)chatShimmer != null && body.Children.Contains(chatShimmer)) ? body.Children.IndexOf(chatShimmer) : 0);
			body.Children.Insert(index, built);
		}
		void OnLoaded(object sender, RoutedEventArgs e)
		{
			built.Loaded -= OnLoaded;
			Log.Info("notch", $"chat built in {constructedMs} ms, first rows in {clock.ElapsedMilliseconds} ms");
			view.DispatcherQueue.TryEnqueue(DispatcherQueuePriority.Low, RevealBuiltChat);
		}
	}

	private void RevealBuiltChat()
	{
		if ((object)chatTab != null)
		{
			if ((object)chatShimmer != null && visibleTab == chatShimmer)
			{
				visibleTab = chatTab;
				FadeInTab(chatTab);
				chat?.Shown();
			}
			else if (visibleTab != chatTab)
			{
				chatTab.Visibility = Visibility.Collapsed;
				chatTab.IsHitTestVisible = false;
			}
			DropChatShimmer();
		}
	}

	private void DropChatShimmer()
	{
		NotchChatShimmer shimmer = chatShimmer;
		if ((object)shimmer == null)
		{
			return;
		}
		chatShimmer = null;
		if (!body.Children.Contains(shimmer))
		{
			return;
		}
		if (shimmer.Visibility == Visibility.Collapsed || Anim.Instant)
		{
			body.Children.Remove(shimmer);
			return;
		}
		shimmer.IsHitTestVisible = false;
		Anim.Opacity(shimmer, 0f, 0.18, Easing.EaseOut(Ui.Compositor));
		After(0.22, delegate
		{
			body.Children.Remove(shimmer);
		});
	}

	private FrameworkElement BuildSettings()
	{
		settings = new NotchSettingsTab(base.Host);
		return settings;
	}

	private void SyncFullReply(string? entryId)
	{
		if (entryId != null && (object)NotchChat.HandOffs?.Entry(entryId) == null)
		{
			entryId = null;
		}
		if (entryId == shownReplyId)
		{
			return;
		}
		shownReplyId = entryId;
		FrameworkElement frameworkElement = fullReply;
		if ((object)frameworkElement != null)
		{
			FrameworkElement leaving = frameworkElement;
			Anim.Opacity(leaving, 0f, 0.18, Easing.EaseOut(Ui.Compositor));
			DispatcherQueueTimer dispatcherQueueTimer = view.DispatcherQueue.CreateTimer().Rooted();
			dispatcherQueueTimer.Interval = TimeSpan.FromSeconds(0.2);
			dispatcherQueueTimer.IsRepeating = false;
			dispatcherQueueTimer.Tick += delegate
			{
				overlayLayer.Children.Remove(leaving);
			};
			dispatcherQueueTimer.Start();
			fullReply = null;
		}
		NotchFullReply reply;
		SwiftSpring spring;
		if (entryId != null)
		{
			reply = new NotchFullReply(base.Host, entryId);
			fullReply = reply;
			overlayLayer.Children.Add(reply);
			reply.Opacity = 0.0;
			spring = new SwiftSpring(0.32, 0.88);
			if (!Anim.ReduceMotion)
			{
				reply.SizeChanged += Grow;
			}
			else
			{
				Anim.OpacitySpring(reply, 1f, spring);
			}
		}
		void Grow(object sender, SizeChangedEventArgs e)
		{
			reply.SizeChanged -= Grow;
			Anim.ScaleUpFrom(reply, 0.98f, spring, new Vector3((float)e.NewSize.Width / 2f, 0f, 0f));
			Anim.OpacitySpring(reply, 1f, spring);
		}
	}

	private void OnVoicePillChanged()
	{
		view.DispatcherQueue.TryEnqueue(delegate
		{
			(NotchActivityPhase, string)? phase = presenter?.VoicePill;
			NotchPresenter? notchPresenter = presenter;
			if (notchPresenter != null && notchPresenter.IsNotchHeldOpenByArc)
			{
				phase = null;
			}
			NotchVoicePill.Update(pillLayer, phase, base.Host);
		});
	}

	internal static void PeekAction(string action, JsonObject? extra = null)
	{
		JsonObject jsonObject = extra ?? new JsonObject();
		jsonObject["action"] = action;
		ClickyAnalytics.TrackProductEvent("notch_peek_action", null, null, jsonObject);
	}
}
