using HeyClicky.Contracts;

namespace HeyClicky.Core.Voice;

public abstract record RealtimeProviderUnavailableReason
{
	public sealed record RegionUnsupported(string ProviderName, string? LocationName) : RealtimeProviderUnavailableReason();

	public sealed record NetworkBlocksProvider(string ProviderName) : RealtimeProviderUnavailableReason();

	public string UserFacingMessage
	{
		get
		{
			if (!(this is RegionUnsupported regionUnsupported))
			{
				if (this is NetworkBlocksProvider networkBlocksProvider)
				{
					return Strings.Voice.ICantReachFrom(networkBlocksProvider.ProviderName);
				}
				return "";
			}
			return Strings.Voice.HeyclickysVoiceRunsOn(regionUnsupported.ProviderName, regionUnsupported.ProviderName, regionUnsupported.LocationName ?? Strings.Voice.YourRegion);
		}
	}

	public string AnalyticsKey
	{
		get
		{
			if (!(this is RegionUnsupported))
			{
				return "provider_blocked_by_network";
			}
			return "provider_region_unsupported";
		}
	}
}
