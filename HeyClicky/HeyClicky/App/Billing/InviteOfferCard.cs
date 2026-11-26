using System;
using System.Linq;
using HeyClicky.App.Design;
using HeyClicky.App.UI;
using HeyClicky.Contracts;
using HeyClicky.Core.Billing;
using HeyClicky.Core.Telemetry;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Windows.ApplicationModel.DataTransfer;
using Windows.UI;

namespace HeyClicky.App.Billing;

public sealed class InviteOfferCard : StackPanel
{
	private readonly InviteOfferCardModel offer;

	private readonly PaywallPalette pal;

	private readonly Action onClose;

	private readonly Action onOpenInvites;

	private readonly Action onCopied;

	private readonly GelButton copyButton;

	private bool isLinkCopied;

	public bool IsLinkCopied => isLinkCopied;

	public InviteOfferCard(InviteOfferCardModel offer, PaywallPalette palette, Action onClose, Action onOpenInvites, Action onCopied)
	{
		this.offer = offer;
		pal = palette;
		this.onClose = onClose;
		this.onOpenInvites = onOpenInvites;
		this.onCopied = onCopied;
		base.Orientation = Orientation.Vertical;
		base.Spacing = 18.0;
		base.Children.Add(Header());
		Grid grid = new Grid
		{
			ColumnSpacing = 12.0
		};
		grid.ColumnDefinitions.Add(new ColumnDefinition());
		grid.ColumnDefinitions.Add(new ColumnDefinition());
		FrameworkElement item = PlanCard(pal, PaywallPaperGlyph.Gift, -3.0, Strings.Common.YouGet, Strings.Billing.N1MonthOfPro, Strings.Billing.ForEachFriendWho, Strings.Billing.FreeProTag);
		FrameworkElement frameworkElement = PlanCard(pal, PaywallPaperGlyph.Tag, 2.0, Strings.Billing.YourFriendGets, offer.FriendDiscountText, offer.FriendDiscountDetail);
		Grid.SetColumn(frameworkElement, 1);
		grid.Children.Add(item);
		grid.Children.Add(frameworkElement);
		base.Children.Add(grid);
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 12.0
		};
		TextBlock textBlock = Ui.Text(offer.DisplayLink, 14.0, FontWeights.SemiBold, pal.Primary, TextAlignment.Left, 1);
		textBlock.TextTrimming = TextTrimming.CharacterEllipsis;
		textBlock.IsTextSelectionEnabled = true;
		textBlock.VerticalAlignment = VerticalAlignment.Center;
		stackPanel.Children.Add(new Border
		{
			Child = textBlock,
			MinHeight = 44.0,
			Padding = new Thickness(16.0, 0.0, 16.0, 0.0),
			CornerRadius = new CornerRadius(22.0),
			Background = Ui.Brush(pal.PaywallCardSurface),
			BorderBrush = Ui.Brush(pal.PaywallCardBorder),
			BorderThickness = new Thickness(1.0)
		}.Capsule());
		copyButton = new GelButton(Strings.Billing.CopyInviteLink, GelAppearance.PrimaryBlue, GelButton.Sizing.Normal, 100.0, "\ue71b", 14.5, 46.0)
		{
			HorizontalAlignment = HorizontalAlignment.Stretch
		};
		copyButton.Click += CopyLink;
		stackPanel.Children.Add(copyButton);
		Pressable pressable = new Pressable
		{
			HorizontalAlignment = HorizontalAlignment.Center,
			Background = Ui.Transparent
		};
		TextBlock item2 = Ui.Text(Strings.Billing.SeeYourInvites, 12.0, FontWeights.Medium, pal.Accent);
		pressable.Children.Add(item2);
		pressable.Click += delegate
		{
			ClickyAnalytics.TrackInviteOffer("open_invites", "window");
			onOpenInvites();
		};
		AutomationProperties.SetName(pressable, Strings.Billing.SeeYourInvites);
		stackPanel.Children.Add(pressable);
		base.Children.Add(stackPanel);
		base.Children.Add(Ui.Text(InviteRewards.InviteWindowFootnote(offer.RewardLimit, offer.EarnedCount), 11.5, FontWeights.Medium, pal.Secondary, TextAlignment.Left, 0, wrap: true).LineSpacing(2.0));
	}

	private FrameworkElement Header()
	{
		Grid grid = new Grid();
		FrameworkElement frameworkElement = PaywallPaperParts.PaperChip(PaywallPaperGlyph.Gift, 40.0, -3.0, 2.6);
		frameworkElement.HorizontalAlignment = HorizontalAlignment.Left;
		frameworkElement.VerticalAlignment = VerticalAlignment.Top;
		grid.Children.Add(frameworkElement);
		GelIconButton gelIconButton = new GelIconButton("\ue711", GelAppearance.SecondaryOutline, 9.0, 24.0, Strings.Common.Close)
		{
			HorizontalAlignment = HorizontalAlignment.Right,
			VerticalAlignment = VerticalAlignment.Top
		};
		if (!pal.IsDark)
		{
			TextBlock textBlock = gelIconButton.Children.OfType<TextBlock>().FirstOrDefault();
			if ((object)textBlock != null)
			{
				textBlock.Foreground = Ui.Brush(DS.Black(0.55));
			}
		}
		gelIconButton.Click += delegate
		{
			ClickyAnalytics.TrackInviteOffer("dismissed", "window");
			onClose();
		};
		gelIconButton.Tip(Strings.Common.Close);
		grid.Children.Add(gelIconButton);
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 6.0
		};
		stackPanel.Children.Add(Ui.Text(Strings.Billing.GetAMonthOf, 20.0, FontWeights.Bold, pal.Primary, TextAlignment.Left, 0, wrap: true));
		stackPanel.Children.Add(Ui.Text(Strings.Billing.NotReadyToPay, 13.0, FontWeights.Normal, pal.Secondary, TextAlignment.Left, 0, wrap: true).LineSpacing(2.0));
		return new StackPanel
		{
			Spacing = 18.0,
			Children = 
			{
				(UIElement)grid,
				(UIElement)stackPanel
			}
		};
	}

	public static FrameworkElement PlanCard(PaywallPalette pal, PaywallPaperGlyph glyph, double tilt, string label, string figure, string detail, string? tag = null, Border? pageCard = null, (Color Primary, Color Secondary)? ink = null)
	{
		Color color = ink?.Primary ?? pal.Primary;
		Color color2 = ink?.Secondary ?? pal.Secondary;
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 8.0
		};
		FrameworkElement frameworkElement = PaywallPaperParts.PaperChip(glyph, 22.0, tilt);
		frameworkElement.VerticalAlignment = VerticalAlignment.Center;
		TextBlock textBlock = Ui.Text(label, 12.0, FontWeights.SemiBold, color);
		textBlock.VerticalAlignment = VerticalAlignment.Center;
		stackPanel.Children.Add(Ui.H(9.0, frameworkElement, textBlock));
		TextBlock textBlock2 = Ui.Text(figure, 26.0, FontWeights.ExtraBold, color);
		textBlock2.CharacterSpacing = PaywallV3Parts.Kerning(-0.3, 26.0);
		stackPanel.Children.Add(Ui.Shrink(textBlock2, HorizontalAlignment.Left, 0.6));
		stackPanel.Children.Add(Ui.Text(detail, 11.5, FontWeights.Medium, color2, TextAlignment.Left, 0, wrap: true).LineSpacing(1.5));
		Border border;
		if ((object)pageCard != null)
		{
			border = pageCard;
			border.Child = stackPanel;
			border.Padding = new Thickness(18.0 - border.BorderThickness.Left);
		}
		else
		{
			border = new Border
			{
				Child = stackPanel,
				Padding = new Thickness(17.0),
				CornerRadius = new CornerRadius(16.0),
				Background = Ui.Brush(pal.PaywallCardSurface),
				BorderBrush = Ui.Brush(pal.PaywallCardBorder),
				BorderThickness = new Thickness(1.0)
			};
		}
		border.VerticalAlignment = VerticalAlignment.Stretch;
		AutomationProperties.SetName(border, $"{label}, {figure}, {detail}");
		if (tag == null)
		{
			return border;
		}
		Grid obj = new Grid
		{
			VerticalAlignment = VerticalAlignment.Stretch,
			Children = { (UIElement)border }
		};
		FrameworkElement frameworkElement2 = PaywallPaperParts.FreeProTag();
		frameworkElement2.Margin = new Thickness(0.0, -13.0, 14.0, 0.0);
		obj.Children.Add(frameworkElement2);
		return obj;
	}

	private void CopyLink()
	{
		DataPackage dataPackage = new DataPackage();
		dataPackage.SetText(offer.ShareUrl);
		Clipboard.SetContent(dataPackage);
		ClickyAnalytics.TrackReferralShareCopied("link", "invite_window");
		ClickyAnalytics.TrackInviteOffer("copied", "window");
		onCopied();
		if (!isLinkCopied)
		{
			isLinkCopied = true;
			copyButton.Title = Strings.Common.Copied;
			copyButton.IconGlyph = "\ue73e";
		}
	}
}
