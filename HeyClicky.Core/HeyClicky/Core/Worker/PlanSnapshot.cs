using System.Text.Json.Serialization;

namespace HeyClicky.Core.Worker;

public sealed record PlanSnapshot(string Plan, PlanUsage Usage, string BillingEnforcement, string? Tier = null, string? TierSource = null, string? TeamName = null, PlanSubscription? Subscription = null, int? UnlimitedAgentsCap = null, int? ProAgentsCap = null, int? MaxAgentsCap = null, bool? ProYearlyAvailable = null, bool? MaxYearlyAvailable = null, bool? IsFailOpenFallback = null, PlanCredits? Credits = null, string? PlanTier = null, PlanPricing? Pricing = null, bool? HasBillingHistory = null, int? FreeConnectedAppsLimit = null, int? ConnectedAppsLimit = null, bool? CustomConnectorsAllowed = null)
{
	[JsonIgnore]
	public string EffectiveTier
	{
		get
		{
			bool flag;
			switch (PlanTier)
			{
			case "free":
			case "mini":
			case "pro":
			case "max":
				flag = true;
				break;
			default:
				flag = false;
				break;
			}
			string? text;
			if (!flag)
			{
				text = Tier;
				if (text == null)
				{
					if (!(Plan == "unlimited"))
					{
						return "free";
					}
					return "pro";
				}
			}
			else
			{
				text = PlanTier;
			}
			return text;
		}
	}

	[JsonIgnore]
	public bool IsFreeUserOverMessageCap
	{
		get
		{
			if (EffectiveTier == "free" && BillingEnforcement == "on" && Usage.Messages.Cap > 0)
			{
				return Usage.Messages.Used >= Usage.Messages.Cap;
			}
			return false;
		}
	}
}
