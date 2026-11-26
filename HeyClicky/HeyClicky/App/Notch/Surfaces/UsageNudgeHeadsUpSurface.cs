using System;
using HeyClicky.App.Billing;
using HeyClicky.App.Design;
using HeyClicky.App.Home;
using HeyClicky.App.Notch.Peek;
using HeyClicky.App.Services;
using HeyClicky.App.UI;
using HeyClicky.Contracts;
using HeyClicky.Core.Billing;
using Microsoft.UI;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Documents;
using Windows.UI;

namespace HeyClicky.App.Notch.Surfaces;

public sealed class UsageNudgeHeadsUpSurface : NotchSurface
{
	private readonly Grid view;

	public override FrameworkElement View => view;

	public UsageNudgeHeadsUpSurface(NotchLiveEvent.UsageNudgeHeadsUp e)
	{
		UsageNudgeHeadsUpSurface usageNudgeHeadsUpSurface = this;
		FrameworkElement frameworkElement = (UsageNudgeLayout.IsQuietHeadsUp(e) ? QuietHeadsUp(e) : ((e.Kind == "pop_out") ? PopOut(e) : CenteredColumn(e)));
		frameworkElement.Width = UsageNudgeLayout.ContentWidth(e);
		frameworkElement.HorizontalAlignment = HorizontalAlignment.Center;
		frameworkElement.VerticalAlignment = VerticalAlignment.Top;
		frameworkElement.Margin = new Thickness(0.0, 30.0 + UsageNudgeLayout.TopGap(e), 0.0, 0.0);
		RingCloseButton ringCloseButton = new RingCloseButton(showRing: false)
		{
			HorizontalAlignment = HorizontalAlignment.Right,
			VerticalAlignment = VerticalAlignment.Center
		};
		ringCloseButton.Click += delegate
		{
			AppServices appServices = usageNudgeHeadsUpSurface.Host?.Services;
			if (appServices != null)
			{
				UsageNudgeActions.Dismiss(appServices, e);
			}
		};
		ringCloseButton.Tip(e.SecondaryLabel ?? Strings.Common.Close);
		Grid grid = new Grid
		{
			Height = 30.0,
			VerticalAlignment = VerticalAlignment.Top,
			Margin = new Thickness(0.0, -2.0, 12.0, 0.0),
			Children = { (UIElement)ringCloseButton }
		};
		view = CardParts.Stack(frameworkElement, grid);
	}

	private FrameworkElement PopOut(NotchLiveEvent.UsageNudgeHeadsUp e)
	{
		Color tint = UsageNudgeLayout.ToneTint(e.Tone);
		FrameworkElement item = UsageRing(e.UsedPercent.GetValueOrDefault(), tint);
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 4.0,
			VerticalAlignment = VerticalAlignment.Center
		};
		stackPanel.Children.Add(Ui.Text(e.Title, 15.0, FontWeights.SemiBold, DS.Colors.TextPrimary, TextAlignment.Left, 0, wrap: true));
		if (e.Body.Length > 0)
		{
			stackPanel.Children.Add(Ui.Text(e.Body, 12.0, FontWeights.Medium, DS.Colors.TextSecondary, TextAlignment.Left, 0, wrap: true));
		}
		FrameworkElement frameworkElement = LeftAndResetLine(e, tint);
		if ((object)frameworkElement != null)
		{
			stackPanel.Children.Add(frameworkElement);
		}
		Grid grid = new Grid
		{
			ColumnSpacing = 14.0
		};
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, GridUnitType.Star)
		});
		Grid.SetColumn(stackPanel, 1);
		grid.Children.Add(item);
		grid.Children.Add(stackPanel);
		StackPanel stackPanel2 = new StackPanel
		{
			Spacing = 14.0,
			Children = { (UIElement)grid }
		};
		FrameworkElement frameworkElement2 = ButtonRow(e, GelAppearance.PrimaryBlue, 32.0, 16.0, 12.5);
		if ((object)frameworkElement2 != null)
		{
			stackPanel2.Children.Add(frameworkElement2);
		}
		return stackPanel2;
	}

	private FrameworkElement QuietHeadsUp(NotchLiveEvent.UsageNudgeHeadsUp e)
	{
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 10.0
		};
		stackPanel.Children.Add(Ui.Text(e.Title, 13.5, FontWeights.SemiBold, DS.Colors.TextPrimary, TextAlignment.Left, 0, wrap: true));
		if (e.Body.Length > 0)
		{
			stackPanel.Children.Add(Ui.Text(e.Body, 11.5, FontWeights.Medium, DS.Colors.TextSecondary, TextAlignment.Left, 0, wrap: true));
		}
		FrameworkElement frameworkElement = ButtonRow(e, GelAppearance.SecondaryWhite, 28.0, 12.0, 11.5);
		if ((object)frameworkElement != null)
		{
			stackPanel.Children.Add(frameworkElement);
		}
		return stackPanel;
	}

	private FrameworkElement CenteredColumn(NotchLiveEvent.UsageNudgeHeadsUp e)
	{
		StackPanel stackPanel = new StackPanel();
		if (e.Kind == "share")
		{
			FrameworkElement frameworkElement = PaywallV3Parts.GiftChip(36.0);
			frameworkElement.HorizontalAlignment = HorizontalAlignment.Center;
			frameworkElement.Margin = new Thickness(0.0, 0.0, 0.0, 10.0);
			stackPanel.Children.Add(frameworkElement);
		}
		else if (e.Kind == "friend_joined")
		{
			string friendName = e.FriendName;
			string initial = ((friendName != null && friendName.Length > 0) ? friendName.Substring(0, 1) : "?").ToUpperInvariant();
			Grid grid = HomeParts.AccountAvatar(44.0, initial, e.FriendAvatarUrl);
			grid.HorizontalAlignment = HorizontalAlignment.Center;
			grid.Margin = new Thickness(0.0, 0.0, 0.0, 10.0);
			stackPanel.Children.Add(grid);
		}
		TextBlock item = Ui.Text(e.Title, 15.0, FontWeights.SemiBold, DS.Colors.TextPrimary, TextAlignment.Center, 0, wrap: true);
		TextBlock textBlock = Ui.Text(e.Body, 12.0, FontWeights.Medium, DS.Colors.TextSecondary, TextAlignment.Center, 0, wrap: true);
		textBlock.Margin = new Thickness(0.0, 4.0, 0.0, 0.0);
		stackPanel.Children.Add(item);
		stackPanel.Children.Add(textBlock);
		if (e.Kind == "share")
		{
			FrameworkElement frameworkElement2 = ShareLinkField(e.ShareUrl);
			frameworkElement2.Margin = new Thickness(0.0, 12.0, 0.0, 0.0);
			stackPanel.Children.Add(frameworkElement2);
		}
		string ctaLabel = e.CtaLabel;
		if (ctaLabel != null && ctaLabel.Length > 0)
		{
			StackPanel stackPanel2 = new StackPanel
			{
				Orientation = Orientation.Horizontal,
				Spacing = 10.0,
				HorizontalAlignment = HorizontalAlignment.Center,
				Margin = new Thickness(0.0, 14.0, 0.0, 0.0)
			};
			GelActionButton gelActionButton = new GelActionButton(ctaLabel, e.IsLinkCopied ? "\ue73e" : ((e.CtaAction == "copy_link") ? "\ue71b" : null), GelAppearance.PrimaryBlue, 34.0, 20.0, 140.0, 13.0);
			if (e.CtaAction == "copy_link" && e.ShareUrl == null && !e.IsLinkCopied)
			{
				gelActionButton.IsEnabledGel = false;
			}
			gelActionButton.Click += delegate
			{
				AppServices appServices = base.Host?.Services;
				if (appServices != null)
				{
					UsageNudgeActions.PerformPrimary(appServices, e);
				}
			};
			stackPanel2.Children.Add(gelActionButton);
			string secondaryLabel = e.SecondaryLabel;
			if (secondaryLabel != null && secondaryLabel.Length > 0)
			{
				GelActionButton gelActionButton2 = new GelActionButton(secondaryLabel, null, GelAppearance.SecondaryOutline, 34.0, 18.0, 100.0, 13.0);
				gelActionButton2.Click += delegate
				{
					AppServices appServices = base.Host?.Services;
					if (appServices != null)
					{
						UsageNudgeActions.Dismiss(appServices, e);
					}
				};
				stackPanel2.Children.Add(gelActionButton2);
			}
			stackPanel.Children.Add(stackPanel2);
		}
		return stackPanel;
	}

	private FrameworkElement? ButtonRow(NotchLiveEvent.UsageNudgeHeadsUp e, GelAppearance appearance, double height, double horizontalPadding, double fontSize)
	{
		if (!UsageNudgeLayout.HasButtonRow(e))
		{
			return null;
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
		string ctaLabel = e.CtaLabel;
		if (ctaLabel != null && ctaLabel.Length > 0)
		{
			GelActionButton gelActionButton = new GelActionButton(ctaLabel, null, appearance, height, horizontalPadding, 0.0, fontSize)
			{
				HorizontalAlignment = HorizontalAlignment.Left
			};
			gelActionButton.Click += delegate
			{
				AppServices appServices = base.Host?.Services;
				if (appServices != null)
				{
					UsageNudgeActions.PerformPrimary(appServices, e);
				}
			};
			grid.Children.Add(gelActionButton);
		}
		string secondaryLabel = e.SecondaryLabel;
		if (secondaryLabel != null && secondaryLabel.Length > 0)
		{
			Pressable pressable = QuietTextButton(secondaryLabel, delegate
			{
				AppServices appServices = base.Host?.Services;
				if (appServices != null)
				{
					UsageNudgeActions.Dismiss(appServices, e);
				}
			});
			Grid.SetColumn(pressable, 2);
			grid.Children.Add(pressable);
		}
		return grid;
	}

	private static Pressable QuietTextButton(string label, Action onClick)
	{
		TextBlock text = Ui.Text(label, 12.5, FontWeights.SemiBold, DS.White(0.55), TextAlignment.Left, 1);
		text.VerticalAlignment = VerticalAlignment.Center;
		Pressable pressable = new Pressable();
		pressable.Padding = new Thickness(8.0, 4.0, 8.0, 4.0);
		pressable.VerticalAlignment = VerticalAlignment.Center;
		pressable.Background = Ui.Transparent;
		pressable.CornerRadius = new CornerRadius(100.0);
		pressable.Children.Add(text);
		pressable.HoverChanged += delegate(bool hovered)
		{
			text.Foreground = Ui.Brush(DS.White(hovered ? 0.85 : 0.55));
		};
		pressable.Click += onClick;
		AutomationProperties.SetName(pressable, label);
		return pressable;
	}

	private static FrameworkElement UsageRing(double usedPercent, Color tint)
	{
		Grid grid = NotchUsagePill.Ring(Math.Clamp(usedPercent / 100.0, 0.0, 1.0), DS.White(0.14), tint, 60.0, 6.0);
		TextBlock textBlock = Ui.Text(UsageNudgeLayout.WholePercentText(usedPercent), 14.0, FontWeights.ExtraBold, Colors.White);
		textBlock.HorizontalAlignment = HorizontalAlignment.Center;
		textBlock.VerticalAlignment = VerticalAlignment.Center;
		grid.Children.Add(textBlock);
		grid.VerticalAlignment = VerticalAlignment.Center;
		return grid;
	}

	private static FrameworkElement? LeftAndResetLine(NotchLiveEvent.UsageNudgeHeadsUp e, Color tint)
	{
		string leftText = e.LeftText;
		bool flag = leftText != null && leftText.Length > 0;
		leftText = e.ResetText;
		bool flag2 = leftText != null && leftText.Length > 0;
		if (!flag && !flag2)
		{
			return null;
		}
		StackPanel stackPanel = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Spacing = 5.0,
			Margin = new Thickness(0.0, 2.0, 0.0, 0.0)
		};
		if (flag)
		{
			stackPanel.Children.Add(Ui.Text(e.LeftText, 10.5, FontWeights.SemiBold, tint, TextAlignment.Left, 1));
		}
		if (flag && flag2)
		{
			stackPanel.Children.Add(Ui.Text("·", 10.5, FontWeights.SemiBold, DS.White(0.35)));
		}
		if (flag2)
		{
			stackPanel.Children.Add(Ui.Text(e.ResetText, 10.5, FontWeights.SemiBold, DS.White(0.5), TextAlignment.Left, 1));
		}
		return stackPanel;
	}

	private static FrameworkElement ShareLinkField(string? shareUrl)
	{
		TextBlock textBlock = Ui.Text("", 13.0, FontWeights.Medium, DS.White(0.45), TextAlignment.Left, 1);
		textBlock.VerticalAlignment = VerticalAlignment.Center;
		if (shareUrl == null)
		{
			textBlock.Text = Strings.Notch.GettingYourLink;
		}
		else
		{
			string text = InviteOfferCardModel.DisplayLinkOf(shareUrl);
			int num = text.LastIndexOf('@');
			string text2 = ((num >= 0) ? text.Substring(0, num + 1) : "");
			string text3;
			if (num < 0)
			{
				text3 = text;
			}
			else
			{
				string text4 = text;
				int num2 = num + 1;
				text3 = text4.Substring(num2, text4.Length - num2);
			}
			string text5 = text3;
			if (text2.Length > 0)
			{
				textBlock.Inlines.Add(new Run
				{
					Text = text2
				});
			}
			textBlock.Inlines.Add(new Run
			{
				Text = text5,
				Foreground = Ui.Brush(Colors.White)
			});
		}
		return new Border
		{
			Height = 38.0,
			Padding = new Thickness(12.0, 0.0, 12.0, 0.0),
			CornerRadius = new CornerRadius(12.0),
			Background = Ui.Brush(DS.White(0.08)),
			Child = textBlock
		};
	}
}
