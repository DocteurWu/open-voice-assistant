namespace HeyClicky.Core.Billing;

public sealed record BillingPlanInfo(string Tier, string Name, string? Source, string? TeamName, string? Interval, string? Status, string? PriceDisplay, bool Cancelling, string? EndsAt, string? RenewsAt, string? NextBillDisplay, BillingDiscount? Discount, bool NeedsPayment, string? PayUrl, string? PausedFrom = null, string? PausedUntil = null)
{
	public bool IsPaused
	{
		get
		{
			if (PausedFrom == null)
			{
				return PausedUntil != null;
			}
			return true;
		}
	}
}
