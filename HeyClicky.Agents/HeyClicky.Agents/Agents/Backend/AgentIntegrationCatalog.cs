using System.Collections.Generic;
using System.Linq;

namespace HeyClicky.Agents.Backend;

public sealed record AgentIntegrationCatalog(bool ComposioConfigured, IReadOnlyList<AgentIntegration> Integrations)
{
	public int ConnectedCloudAppCount => Integrations.Count((AgentIntegration integration) => !integration.IsLocalIntegration && integration.ActiveAccounts.Count > 0);
}
