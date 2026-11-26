using System.Runtime.CompilerServices;

namespace HeyClicky.Core.Billing;

public sealed record BillingPageIntent(BillingPageIntentKind Kind, string? Plan = null, string? Interval = null)
{
	public static readonly BillingPageIntent Overview = new BillingPageIntent(BillingPageIntentKind.Overview);

	public static readonly BillingPageIntent Cancel = new BillingPageIntent(BillingPageIntentKind.Cancel);

	public static BillingPageIntent Change(string plan, string interval)
	{
		return new BillingPageIntent(BillingPageIntentKind.Change, plan, interval);
	}

	[CompilerGenerated]
	private BillingPageIntent(BillingPageIntent original)
	{
		Kind = original.Kind;
		Plan = original.Plan;
		Interval = original.Interval;
	}
}
