namespace HeyClicky.Core.Billing;

public enum PaywallCase
{
	PlansPage,
	FreeOutOfUsageDaily,
	FreeOutOfUsageMonthly,
	MiniOutOfUsage,
	ProOutOfUsage,
	MaxOutOfUsage,
	MaxedOut,
	AppLimitFirst,
	AppLimitAgain,
	CustomConnector,
	OtherUpgrade,
	PaymentProblem
}
