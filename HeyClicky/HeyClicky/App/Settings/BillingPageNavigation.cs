using System.Text.Json.Nodes;
using HeyClicky.Core.Billing;
using HeyClicky.Core.Telemetry;

namespace HeyClicky.App.Settings;

public static class BillingPageNavigation
{
	private static BillingPageIntent? pending;

	public static BillingPageIntent? Pending
	{
		get
		{
			return pending;
		}
		set
		{
			pending = value;
			if ((object)value != null)
			{
				TrackOpened(value, fromSettings: false);
			}
		}
	}

	public static void RequestFromSettings(BillingPageIntent intent)
	{
		pending = intent;
		TrackOpened(intent, fromSettings: true);
	}

	private static void TrackOpened(BillingPageIntent intent, bool fromSettings)
	{
		string text = intent.Kind switch
		{
			BillingPageIntentKind.Cancel => "cancel", 
			BillingPageIntentKind.Change => "change", 
			_ => "overview", 
		};
		ClickyAnalytics.TrackProductEvent("setting_changed", null, null, new JsonObject
		{
			["setting"] = "billing_page_opened",
			["value"] = text,
			["surface"] = (fromSettings ? "settings" : "elsewhere")
		});
	}
}
