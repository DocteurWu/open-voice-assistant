using System;
using System.Collections.Generic;
using System.Linq;
using HeyClicky.Agents.Backend;
using HeyClicky.App.Services;
using HeyClicky.Core.Billing;
using HeyClicky.Core.Worker;

namespace HeyClicky.App.Billing;

public static class IntegrationUpgradePaywall
{
	public static bool ConnectNeedsUpgrade(BillingUi? billing, AgentIntegration integration, AgentIntegrationCatalog? catalog)
	{
		return IntegrationLimits.ConnectNeedsUpgrade(integration.IsLocalIntegration, integration.ActiveAccounts.Count > 0, catalog?.ConnectedCloudAppCount ?? 0, billing?.State.Plan);
	}

	public static bool ConnectNeedsUpgrade(BillingUi? billing, string toolkitSlug)
	{
		AgentIntegrationCatalog catalog = ConnectedApps.Catalog;
		AgentIntegration agentIntegration = catalog?.Integrations.FirstOrDefault((AgentIntegration candidate) => candidate.Id.Equals(toolkitSlug, StringComparison.OrdinalIgnoreCase) || candidate.Toolkits.Any((AgentIntegrationToolkit toolkit) => toolkit.Slug.Equals(toolkitSlug, StringComparison.OrdinalIgnoreCase)));
		bool isLocalIntegration = agentIntegration?.IsLocalIntegration ?? false;
		int hasActiveAccount;
		if ((object)agentIntegration != null)
		{
			IReadOnlyList<AgentIntegrationAccount> activeAccounts = agentIntegration.ActiveAccounts;
			if (activeAccounts != null)
			{
				hasActiveAccount = ((activeAccounts.Count > 0) ? 1 : 0);
				goto IL_0056;
			}
		}
		hasActiveAccount = 0;
		goto IL_0056;
		IL_0056:
		return IntegrationLimits.ConnectNeedsUpgrade(isLocalIntegration, (byte)hasActiveAccount != 0, catalog?.ConnectedCloudAppCount ?? 0, billing?.State.Plan);
	}

	public static bool CustomConnectorsNeedUpgrade(BillingUi? billing)
	{
		return IntegrationLimits.CustomConnectorsNeedUpgrade(billing?.State.Plan);
	}

	public static bool PresentAppLimit(BillingUi? billing, string? appId = null)
	{
		if (billing == null)
		{
			return false;
		}
		PlanSnapshot? plan = billing.State.Plan;
		AgentIntegrationCatalog catalog = ConnectedApps.Catalog;
		object obj;
		if (appId != null && appId.Length > 0)
		{
			string id = appId;
			obj = catalog?.Integrations.FirstOrDefault((AgentIntegration candidate) => candidate.Id.Equals(id, StringComparison.OrdinalIgnoreCase) || candidate.Toolkits.Any((AgentIntegrationToolkit toolkit) => toolkit.Slug.Equals(id, StringComparison.OrdinalIgnoreCase)));
		}
		else
		{
			obj = null;
		}
		AgentIntegration agentIntegration = (AgentIntegration)obj;
		List<AgentIntegration> source = catalog?.Integrations.Where((AgentIntegration candidate) => !candidate.IsLocalIntegration && candidate.ActiveAccounts.Count > 0).ToList() ?? new List<AgentIntegration>();
		int distinctAppsBlocked = 1;
		string authenticatedUserId = billing.State.AuthenticatedUserId;
		if (authenticatedUserId != null)
		{
			distinctAppsBlocked = UsageOfferHistory.Shared.NoteAppBlockedOnFree(authenticatedUserId, agentIntegration?.Id ?? appId ?? "");
		}
		int num = plan?.ConnectedAppsLimit ?? 2;
		PaywallPayload payload = IntegrationLimits.AppLimitPaywall(plan, num, agentIntegration?.DisplayName, source.Select((AgentIntegration candidate) => candidate.DisplayName).ToList(), distinctAppsBlocked);
		FeatureLimitCard.Offer offer = new FeatureLimitCard.Offer(IsCustomConnector: false, num, agentIntegration, source.Take(2).ToList(), PaywallSource.IntegrationLimit);
		return billing.ShowFeatureLimitCard(offer, payload);
	}

	public static bool PresentCustomConnector(BillingUi? billing)
	{
		return billing?.ShowFeatureLimitCard(new FeatureLimitCard.Offer(IsCustomConnector: true, 0, null, Array.Empty<AgentIntegration>(), PaywallSource.CustomConnectorLimit), IntegrationLimits.CustomConnectorPaywall(billing.State.Plan)) ?? false;
	}
}
