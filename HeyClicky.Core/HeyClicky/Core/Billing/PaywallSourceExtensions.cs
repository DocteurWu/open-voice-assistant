namespace HeyClicky.Core.Billing;

public static class PaywallSourceExtensions
{
	public static bool OffersFreeOption(this PaywallSource source)
	{
		if ((uint)(source - 1) <= 1u)
		{
			return true;
		}
		return false;
	}

	public static bool ShowsFreeOption(this PaywallSource source)
	{
		return source.OffersFreeOption();
	}

	public static bool ShowsPlansPage(this PaywallSource source)
	{
		if (!source.OffersFreeOption())
		{
			return source == PaywallSource.ReferralPage;
		}
		return true;
	}

	public static string WireName(this PaywallSource source)
	{
		return source switch
		{
			PaywallSource.OnboardingCompleted => "onboarding_completed", 
			PaywallSource.DeveloperOnboardingPreview => "developer_onboarding_preview", 
			PaywallSource.NotchUpgradeButton => "notch_upgrade_button", 
			PaywallSource.SettingsUpgradeButton => "settings_upgrade_button", 
			PaywallSource.NotchPeekUpgradeButton => "notch_peek_upgrade_button", 
			PaywallSource.NotchUsageCardUpgradeButton => "notch_usage_card_upgrade_button", 
			PaywallSource.WindowUsageCardUpgradeButton => "window_usage_card_upgrade_button", 
			PaywallSource.UsageNudgeHeadsUp => "usage_nudge_heads_up", 
			PaywallSource.UsageNudgeChatLine => "usage_nudge_chat_line", 
			PaywallSource.HomeUpgradeButton => "home_upgrade_button", 
			PaywallSource.ReferralPage => "referral_page", 
			PaywallSource.CreditResetCard => "credit_reset_card", 
			PaywallSource.IntegrationLimit => "integration_limit", 
			PaywallSource.CustomConnectorLimit => "custom_connector_limit", 
			_ => "limit_hit", 
		};
	}
}
