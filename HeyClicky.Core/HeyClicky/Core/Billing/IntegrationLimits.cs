using System;
using System.Collections.Generic;
using HeyClicky.Contracts;
using HeyClicky.Core.Worker;

namespace HeyClicky.Core.Billing;

public static class IntegrationLimits
{
	public const string FreeAppLimitReachedErrorCode = "free_app_limit_reached";

	public const int FallbackFreeAppLimit = 2;

	public static string ConnectNeedsUpgradeLine => Strings.Integrations.UpgradeToProTo;

	public static string CustomConnectorNeedsUpgradeLine => Strings.Integrations.CustomConnectorsComeWith;

	private static PlanSnapshot? SnapshotToGate(PlanSnapshot? snapshot)
	{
		if ((object)snapshot == null || (snapshot.IsFailOpenFallback ?? false) || 1 == 0)
		{
			return null;
		}
		return snapshot;
	}

	public static bool ConnectNeedsUpgrade(bool isLocalIntegration, bool hasActiveAccount, int connectedCloudAppCount, PlanSnapshot? snapshot)
	{
		if (isLocalIntegration || hasActiveAccount)
		{
			return false;
		}
		int? num = SnapshotToGate(snapshot)?.ConnectedAppsLimit;
		if (num.HasValue)
		{
			int valueOrDefault = num.GetValueOrDefault();
			return connectedCloudAppCount >= valueOrDefault;
		}
		return false;
	}

	public static bool CustomConnectorsNeedUpgrade(PlanSnapshot? snapshot)
	{
		PlanSnapshot? planSnapshot = SnapshotToGate(snapshot);
		if ((object)planSnapshot == null)
		{
			return false;
		}
		return planSnapshot.CustomConnectorsAllowed == false;
	}

	public static bool IsFreeAppLimitReached(string? errorCode)
	{
		return errorCode == "free_app_limit_reached";
	}

	public static PaywallPayload AppLimitPaywall(PlanSnapshot? snapshot, int connectedAppsLimit, string? appName = null, IReadOnlyList<string>? connectedAppNames = null, int distinctAppsBlocked = 1)
	{
		PaywallCaseWords paywallCaseWords = PaywallDesign.AppLimitWords(appName, connectedAppNames ?? Array.Empty<string>(), connectedAppsLimit, distinctAppsBlocked);
		string title = paywallCaseWords.Title;
		string? body = paywallCaseWords.Line ?? "";
		return PaywallPayloads.UpgradeFor(snapshot, title, body)with
		{
			CaseWords = paywallCaseWords
		};
	}

	public static PaywallPayload CustomConnectorPaywall(PlanSnapshot? snapshot)
	{
		PaywallCaseWords paywallCaseWords = PaywallDesign.CustomConnectorWords();
		string title = paywallCaseWords.Title;
		string? body = paywallCaseWords.Line ?? "";
		return PaywallPayloads.UpgradeFor(snapshot, title, body)with
		{
			CaseWords = paywallCaseWords
		};
	}
}
