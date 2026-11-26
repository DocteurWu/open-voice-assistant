using System;
using System.Threading.Tasks;
using HeyClicky.App.UI;
using HeyClicky.Contracts;
using HeyClicky.Core.Billing;
using HeyClicky.Core.Telemetry;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace HeyClicky.App.Billing;

public sealed class CreditResetCard : StackPanel
{
	private readonly CreditResetOffer offer;

	private readonly PaywallPalette pal;

	private readonly IPaywallCardHost host;

	private readonly GelButton resetButton;

	private readonly GelButton? maxButton;

	private FrameworkElement? errorRow;

	private bool isLaunching;

	private readonly bool isPreview;

	public CreditResetCard(CreditResetOffer offer, PaywallPalette palette, IPaywallCardHost host, Action? onUpgradeToMax, bool isPreview = false)
	{
		CreditResetCard creditResetCard = this;
		this.isPreview = isPreview;
		this.offer = offer;
		pal = palette;
		this.host = host;
		base.Orientation = Orientation.Vertical;
		base.Spacing = 18.0;
		base.Children.Add(PaywallSmallWindowParts.Header(pal, PaywallPaperGlyph.Reset, -2.0, Strings.Billing.ResetThisMonth, Strings.Billing.BackTo0RightAwayOnly, delegate
		{
			ClickyAnalytics.TrackCreditsAction("reset_card_dismissed", offer.Source);
			host.Close(PaywallCloseKind.Dismissed);
		}));
		base.Children.Add(PaywallSmallWindowParts.FactsBox(pal, new global::_003C_003Ez__ReadOnlyArray<PaywallSmallWindowParts.Fact>(new PaywallSmallWindowParts.Fact[2]
		{
			new PaywallSmallWindowParts.Fact(Strings.Common.Today, offer.TodayValue, IsBold: true),
			new PaywallSmallWindowParts.Fact(Strings.Billing.YourUsageResetsAnywayOn, offer.RenewsText)
		})));
		resetButton = PaywallSmallWindowParts.Button(offer.ButtonTitle, GelAppearance.PrimaryBlue);
		resetButton.Click += delegate
		{
			creditResetCard.OpenCheckoutAsync();
		};
		if (onUpgradeToMax != null)
		{
			maxButton = PaywallSmallWindowParts.Button(Strings.Billing.UpgradeToMax, GelAppearance.SecondaryWhite);
			maxButton.Click += delegate
			{
				if (!creditResetCard.isLaunching)
				{
					onUpgradeToMax();
				}
			};
			base.Children.Add(PaywallSmallWindowParts.ButtonRow(maxButton, resetButton));
		}
		else
		{
			base.Children.Add(PaywallSmallWindowParts.ButtonRow(resetButton));
		}
	}

	private async Task OpenCheckoutAsync()
	{
		if (!isLaunching && !isPreview)
		{
			isLaunching = true;
			resetButton.IsLoading = true;
			if ((object)maxButton != null)
			{
				maxButton.IsEnabledGel = false;
			}
			SetError(null);
			string text;
			try
			{
				text = await host.StartCreditResetFromCardAsync(offer.Source);
			}
			catch (Exception ex)
			{
				text = ex.Message;
			}
			isLaunching = false;
			resetButton.IsLoading = false;
			if ((object)maxButton != null)
			{
				maxButton.IsEnabledGel = true;
			}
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

	private void SetError(string? text)
	{
		if ((object)errorRow != null)
		{
			base.Children.Remove(errorRow);
			errorRow = null;
		}
		if (text != null)
		{
			errorRow = PaywallSmallWindowParts.ErrorRow(pal, text);
			base.Children.Add(errorRow);
		}
		host.ContentResized();
	}
}
