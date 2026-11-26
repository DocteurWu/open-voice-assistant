using System.Text.Json.Nodes;

namespace HeyClicky.Core.Billing;

public sealed record BillingChangePreview(string Plan, string Interval, string Name, string Direction, string DueTodayDisplay, long DueTodayMinor, string? CreditDisplay, string? PriceDisplay, string? NextBillAt, long ProrationDate)
{
	public bool ChargesToday => DueTodayMinor > 0;

	public static BillingChangePreview? From(JsonObject? json)
	{
		if (json != null)
		{
			string text = BillingJson.Str(json, "plan");
			if (text != null)
			{
				return new BillingChangePreview(text, BillingJson.Str(json, "interval") ?? "month", BillingJson.Str(json, "name") ?? "", BillingJson.Str(json, "direction") ?? "upgrade", BillingJson.Str(json, "due_today_display") ?? "", BillingJson.Long(json, "due_today_minor"), BillingJson.Str(json, "credit_display"), BillingJson.Str(json, "price_display"), BillingJson.Str(json, "next_bill_at"), BillingJson.Long(json, "proration_date"));
			}
		}
		return null;
	}
}
