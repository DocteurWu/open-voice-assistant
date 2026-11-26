using System;
using System.Collections.Generic;
using System.Linq;
using HeyClicky.App.Design;
using HeyClicky.App.Dock;
using HeyClicky.App.Services;
using HeyClicky.App.UI;
using HeyClicky.Contracts;
using HeyClicky.Core.Billing;
using HeyClicky.Core.Notch;
using HeyClicky.Core.Telemetry;
using HeyClicky.Core.Worker;
using Microsoft.UI;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Documents;
using Microsoft.UI.Xaml.Shapes;
using Windows.UI;

namespace HeyClicky.App.Notch.Peek;

public sealed class NotchHomeTab : Grid
{
	private readonly INotchHost host;

	private readonly TextBlock greeting;

	private readonly TextBlock status;

	private readonly Grid footer = new Grid
	{
		ColumnSpacing = 8.0
	};

	private bool listening;

	private NotchUsagePill? usagePill;

	private string? footerLook;

	public Grid DockSlot { get; } = new Grid
	{
		Tag = "home-dock-slot"
	};

	public NotchHomeTab(INotchHost host)
	{
		this.host = host;
		base.RowDefinitions.Add(new RowDefinition
		{
			Height = new GridLength(58.0)
		});
		base.RowDefinitions.Add(new RowDefinition
		{
			Height = new GridLength(1.0, GridUnitType.Star)
		});
		base.RowDefinitions.Add(new RowDefinition
		{
			Height = new GridLength(44.0)
		});
		NotchFadedDots notchFadedDots = new NotchFadedDots(DS.White(0.12), (double height) => (From: 0.0, To: height * 0.18));
		Grid.SetRowSpan(notchFadedDots, 3);
		base.Children.Add(notchFadedDots);
		greeting = Ui.Text("", 19.0, FontWeights.SemiBold, DS.White(0.95));
		greeting.HorizontalAlignment = HorizontalAlignment.Center;
		status = Ui.Text("", 12.0, FontWeights.Medium, DS.White(0.55), TextAlignment.Left, 1);
		status.HorizontalAlignment = HorizontalAlignment.Center;
		status.TextTrimming = TextTrimming.CharacterEllipsis;
		StackPanel item = new StackPanel
		{
			Spacing = 4.0,
			VerticalAlignment = VerticalAlignment.Center,
			Children = 
			{
				(UIElement)greeting,
				(UIElement)status
			}
		};
		base.Children.Add(item);
		Grid.SetRow(DockSlot, 1);
		base.Children.Add(DockSlot);
		footer.Margin = new Thickness(12.0, 0.0, 12.0, 0.0);
		footer.VerticalAlignment = VerticalAlignment.Top;
		footer.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		footer.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, GridUnitType.Star)
		});
		footer.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		Grid.SetRow(footer, 2);
		base.Children.Add(footer);
		RegisterPropertyChangedCallback(UIElement.IsHitTestVisibleProperty, delegate
		{
			if (!base.IsHitTestVisible)
			{
				usagePill?.HideCard();
			}
		});
		base.Loaded += delegate
		{
			Refresh();
			BuildFooter();
			if (!listening)
			{
				listening = true;
				ConnectedApps.Changed += OnAppsChanged;
				HeaderPills.Changed += OnAppsChanged;
				NotchExtensions.ShowcaseChanged += OnAppsChanged;
				INotchHomeDock homeDock = NotchExtensions.HomeDock;
				if (homeDock != null)
				{
					homeDock.FrontCardSizeChanged += OnDockChanged;
				}
			}
			DockSlot.Children.Clear();
			FrameworkElement frameworkElement = NotchExtensions.HomeDock?.CreateHomeSlot();
			if ((object)frameworkElement != null)
			{
				DockSlot.Children.Add(frameworkElement);
			}
		};
		base.Unloaded += delegate
		{
			if (!base.IsLoaded && listening)
			{
				listening = false;
				ConnectedApps.Changed -= OnAppsChanged;
				HeaderPills.Changed -= OnAppsChanged;
				NotchExtensions.ShowcaseChanged -= OnAppsChanged;
				INotchHomeDock homeDock = NotchExtensions.HomeDock;
				if (homeDock != null)
				{
					homeDock.FrontCardSizeChanged -= OnDockChanged;
				}
			}
		};
	}

	public static Color FooterPillFill(bool hovered)
	{
		return DS.Rgb(hovered ? 0.17 : 0.11, hovered ? 0.17 : 0.11, hovered ? 0.17 : 0.11);
	}

	private void OnAppsChanged()
	{
		base.DispatcherQueue.TryEnqueue(BuildFooter);
	}

	private void OnDockChanged()
	{
		base.DispatcherQueue.TryEnqueue(delegate
		{
			Refresh();
			host.Relayout();
		});
	}

	public void Refresh()
	{
		greeting.Text = NotchGreeting.Greeting(host.Services.Auth.User);
		string text = NotchExtensions.HomeDock?.StatusLine;
		string line = ((text != null && text.Length > 0) ? text : Strings.Agents.HoldAndTellMe(host.Services.Settings.PushToTalkDisplay));
		ShowStatus(line);
	}

	private void ShowStatus(string line)
	{
		int count = ArcIdeasWindow.Cards().Count;
		string text = TopArcGreetingLayout.IdeasPart(count);
		status.Inlines.Clear();
		if (count == 0 || !line.StartsWith(text, StringComparison.Ordinal))
		{
			status.Text = line;
			return;
		}
		Hyperlink hyperlink = new Hyperlink
		{
			UnderlineStyle = UnderlineStyle.None,
			Foreground = Ui.Brush(DS.White(0.78))
		};
		hyperlink.Inlines.Add(new Run
		{
			Text = text
		});
		hyperlink.Click += delegate
		{
			ArcIdeasWindow.OpenTable();
		};
		AutomationProperties.SetHelpText(hyperlink, "Pours today's suggestion cards onto the table.");
		status.Inlines.Add(hyperlink);
		InlineCollection inlines = status.Inlines;
		Run run = new Run();
		int length = text.Length;
		run.Text = line.Substring(length, line.Length - length);
		inlines.Add(run);
	}

	private void BuildFooter()
	{
		IReadOnlyList<string> showcaseSampleIntegrationIds = NotchExtensions.ShowcaseSampleIntegrationIds;
		IEnumerable<string> enumerable2;
		if (showcaseSampleIntegrationIds.Count != 0)
		{
			IEnumerable<string> enumerable = showcaseSampleIntegrationIds;
			enumerable2 = enumerable;
		}
		else
		{
			enumerable2 = from a in ConnectedApps.Connected()
				select a.Id + "=" + a.LogoUrl;
		}
		IEnumerable<string> values = enumerable2;
		BillingStateService billingStateService = host.Services.Billing?.State;
		BillingUsageRing billingUsageRing = BillingUsageRing.From(billingStateService?.Plan, billingStateService?.UsageResetsPhrase);
		UsageCardOffers.For(billingStateService, billingUsageRing).Deconstruct(out string UpgradeTitle, out string ResetTitle, out PlanUsageNudge Nudge);
		string text = UpgradeTitle;
		string text2 = ResetTitle;
		PlanUsageNudge planUsageNudge = Nudge;
		string text3 = $"{planUsageNudge?.Level}|{planUsageNudge?.ChipText}|{text2}|{HeaderPills.HidesPromotionalButtons()}|{NotchPreferences.HasClickedHomeReferralButton}|{string.Join(",", values)}|{billingUsageRing?.AccessibilityValue}|{billingUsageRing?.ResetsLine}|{text}";
		if (text3 == footerLook && footer.Children.Count > 0)
		{
			return;
		}
		footerLook = text3;
		bool flag = usagePill?.IsCardShown ?? false;
		usagePill?.HideCard();
		usagePill = null;
		footer.Children.Clear();
		StackPanel stackPanel = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Spacing = 8.0
		};
		if (!HeaderPills.HidesPromotionalButtons())
		{
			stackPanel.Children.Add(ReferralButton());
		}
		if ((object)billingUsageRing != null)
		{
			stackPanel.Children.Add(usagePill = new NotchUsagePill(host, billingUsageRing, text, text2, planUsageNudge));
			if (flag)
			{
				usagePill.ShowCardOnceLoaded();
			}
		}
		footer.Children.Add(stackPanel);
		if (!NotchExtensions.IsIntroReelNotch())
		{
			FrameworkElement frameworkElement = AppsPill();
			Grid.SetColumn(frameworkElement, 2);
			footer.Children.Add(frameworkElement);
		}
	}

	private FrameworkElement ReferralButton()
	{
		bool highlighted = !NotchPreferences.HasClickedHomeReferralButton;
		Pressable p = new Pressable
		{
			Height = 32.0,
			CornerRadius = new CornerRadius(100.0),
			Tag = "notch-referral"
		};
		Path gift = Icons.PathIcon("M2.5,8.2 h8.6 v3.8 h-8.6 z M12.9,8.2 h8.6 v3.8 h-8.6 z M4,13.4 h7.1 v8.1 h-5.6 a1.5,1.5 0 0 1 -1.5,-1.5 z M12.9,13.4 h7.1 v6.6 a1.5,1.5 0 0 1 -1.5,1.5 h-5.6 z M12,7.6 C10.6,4.6 7.8,2.8 6.6,4.2 C5.6,5.4 6.6,7.4 12,7.6 z M12,7.6 C13.4,4.6 16.2,2.8 17.4,4.2 C18.4,5.4 17.4,7.4 12,7.6 z", 10.0, Ink(hovered: false));
		TextBlock label = Ui.Text(Strings.Common.InviteFriends, 11.0, FontWeights.SemiBold, Ink(hovered: false), TextAlignment.Left, 1);
		label.VerticalAlignment = VerticalAlignment.Center;
		StackPanel stackPanel = Ui.H(5.0, gift, label);
		stackPanel.VerticalAlignment = VerticalAlignment.Center;
		stackPanel.Margin = new Thickness(10.0, 0.0, 10.0, 0.0);
		if (highlighted)
		{
			p.Background = Ui.Brush(Colors.Black);
			GelSurface gel = new GelSurface(GelAppearance.Mint, 100.0);
			p.Children.Add(gel);
			p.HoverChanged += delegate(bool h)
			{
				gel.Hovered = h;
			};
		}
		else
		{
			p.Background = Ui.Brush(FooterPillFill(hovered: false));
			p.HoverChanged += delegate(bool h)
			{
				p.Background = Ui.Brush(FooterPillFill(h));
				gift.Fill = Ui.Brush(Ink(h));
				label.Foreground = Ui.Brush(Ink(h));
			};
		}
		p.Children.Add(stackPanel);
		AutomationProperties.SetName(p, Strings.Common.InviteFriends);
		p.Click += delegate
		{
			NotchPreferences.HasClickedHomeReferralButton = true;
			ClickyAnalytics.NoteReferralPageEntryPoint("notch");
			(host.Services.Presenter as NotchPresenter)?.Tabs.ShowSettings(NotchSettingsSection.Referral);
		};
		return p;
		Color Ink(bool hovered)
		{
			if (!highlighted)
			{
				return DS.White(hovered ? 0.95 : 0.7);
			}
			return DS.Black(0.85);
		}
	}

	private FrameworkElement AppsPill()
	{
		IReadOnlyList<string> showcaseSampleIntegrationIds = NotchExtensions.ShowcaseSampleIntegrationIds;
		List<AppEntry> list = ((showcaseSampleIntegrationIds.Count == 0) ? ConnectedApps.Connected().ToList() : showcaseSampleIntegrationIds.Select((string id) => ConnectedApps.All().FirstOrDefault((AppEntry a) => a.Id == id)).OfType<AppEntry>().ToList());
		Pressable p = new Pressable
		{
			Height = 32.0,
			CornerRadius = new CornerRadius(100.0),
			Background = Ui.Brush(FooterPillFill(hovered: false)),
			Tag = "notch-apps"
		};
		StackPanel stackPanel = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Spacing = 4.0,
			VerticalAlignment = VerticalAlignment.Center,
			Margin = new Thickness(10.0, 0.0, 10.0, 0.0)
		};
		if (list.Count == 0)
		{
			TextBlock textBlock = Icons.Glyph("\ue71d", 10.0, DS.White(0.7));
			textBlock.FontWeight = FontWeights.SemiBold;
			stackPanel.Children.Add(textBlock);
		}
		else
		{
			foreach (AppEntry item in list.Take(3))
			{
				FrameworkElement frameworkElement = IntegrationLogos.Artwork(item.ToolkitSlug, item.DisplayName, 15.0, 9.0, item.LogoUrl);
				frameworkElement.Tag = "app:" + item.Id;
				stackPanel.Children.Add(frameworkElement);
			}
			if (list.Count > 3)
			{
				TextBlock textBlock2 = Ui.Text($"+{list.Count - 3}", 9.0, FontWeights.Bold, DS.White(0.6));
				textBlock2.VerticalAlignment = VerticalAlignment.Center;
				stackPanel.Children.Add(textBlock2);
			}
		}
		TextBlock appsLabel = Ui.Text(Strings.Notch.Apps, 11.0, FontWeights.SemiBold, DS.White(0.7), TextAlignment.Left, 1);
		appsLabel.VerticalAlignment = VerticalAlignment.Center;
		if (!list.Any((AppEntry a) => !a.IsLocal))
		{
			stackPanel.Children.Add(appsLabel);
		}
		TextBlock textBlock3 = Icons.Glyph("\ue710", 8.5, DS.White(0.6));
		textBlock3.FontWeight = FontWeights.Bold;
		stackPanel.Children.Add(textBlock3);
		p.Children.Add(stackPanel);
		p.HoverChanged += delegate(bool h)
		{
			p.Background = Ui.Brush(FooterPillFill(h));
			appsLabel.Foreground = Ui.Brush(DS.White(h ? 0.95 : 0.7));
		};
		p.Tip((list.Count == 0) ? Strings.Notch.ConnectApps : Strings.Notch.ConnectedApps);
		AutomationProperties.SetName(p, Strings.Notch.Apps);
		p.Click += delegate
		{
			NotchPeekSurface.PeekAction("open_integrations");
			(host.Services.Presenter as NotchPresenter)?.Tabs.ShowSettings(NotchSettingsSection.Integrations);
		};
		return p;
	}
}
