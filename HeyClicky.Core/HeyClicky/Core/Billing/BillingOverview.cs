using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Nodes;
using HeyClicky.Contracts;

namespace HeyClicky.Core.Billing;

public sealed record BillingOverview(string? Email, BillingPlanInfo Plan, IReadOnlyList<BillingChangeOption> ChangeOptions, BillingPaymentMethod? PaymentMethod, BillingInfo? BillingInfo, IReadOnlyList<BillingInvoice> Invoices)
{
	public bool HasPersonalPlan => Plan.Status != null;

	public static BillingOverview? From(JsonObject? json)
	{
		if (!(json?["plan"] is JsonObject jsonObject))
		{
			return null;
		}
		object obj;
		if (jsonObject["discount"] is JsonObject o)
		{
			string text = BillingJson.Str(o, "label");
			if (text != null)
			{
				obj = new BillingDiscount(text, BillingJson.Str(o, "ends_at"));
				goto IL_0053;
			}
		}
		obj = null;
		goto IL_0053;
		IL_01b7:
		object obj2;
		BillingPaymentMethod paymentMethod = (BillingPaymentMethod)obj2;
		BillingInfo billingInfo = null;
		if (json["billing_info"] is JsonObject jsonObject2)
		{
			BillingAddress address = ((jsonObject2["address"] is JsonObject o2) ? new BillingAddress(BillingJson.Str(o2, "line1") ?? "", BillingJson.Str(o2, "line2") ?? "", BillingJson.Str(o2, "city") ?? "", BillingJson.Str(o2, "state") ?? "", BillingJson.Str(o2, "postal_code") ?? "", BillingJson.Str(o2, "country") ?? "") : null);
			List<string> taxIds = (from t in BillingJson.Objects(jsonObject2, "tax_ids")
				select BillingJson.Str(t, "value")).OfType<string>().ToList();
			billingInfo = new BillingInfo(BillingJson.Str(jsonObject2, "name"), BillingJson.Str(jsonObject2, "email"), address, taxIds);
		}
		List<BillingInvoice> invoices = (from v in BillingJson.Objects(json, "invoices")
			select new BillingInvoice(BillingJson.Str(v, "id") ?? "", BillingJson.Str(v, "date"), BillingJson.Str(v, "number"), BillingJson.Str(v, "status") ?? "", BillingJson.Str(v, "amount_display") ?? "", BillingJson.Str(v, "url"), BillingJson.Str(v, "pdf_url"), BillingJson.Str(v, "refund_status"), BillingJson.Str(v, "refunded_display")) into v
			where v.Id.Length > 0
			select v).ToList();
		BillingPlanInfo plan;
		List<BillingChangeOption> changeOptions;
		return new BillingOverview(BillingJson.Str(json, "email"), plan, changeOptions, paymentMethod, billingInfo, invoices);
		IL_0053:
		BillingDiscount discount = (BillingDiscount)obj;
		plan = new BillingPlanInfo(BillingJson.Str(jsonObject, "tier") ?? "free", BillingJson.Str(jsonObject, "name") ?? Strings.Common.Free, BillingJson.Str(jsonObject, "source"), BillingJson.Str(jsonObject, "team_name"), BillingJson.Str(jsonObject, "interval"), BillingJson.Str(jsonObject, "status"), BillingJson.Str(jsonObject, "price_display"), BillingJson.Bool(jsonObject, "cancelling"), BillingJson.Str(jsonObject, "ends_at"), BillingJson.Str(jsonObject, "renews_at"), BillingJson.Str(jsonObject, "next_bill_display"), discount, BillingJson.Bool(jsonObject, "needs_payment"), BillingJson.Str(jsonObject, "pay_url"), BillingJson.Str(jsonObject, "paused_from"), BillingJson.Str(jsonObject, "paused_until"));
		changeOptions = (from o4 in BillingJson.Objects(json, "change_options")
			select new BillingChangeOption(BillingJson.Str(o4, "plan") ?? "", BillingJson.Str(o4, "interval") ?? "month", BillingJson.Str(o4, "name") ?? "", BillingJson.Str(o4, "price_display") ?? "", BillingJson.Bool(o4, "current")) into billingChangeOption
			where billingChangeOption.Plan.Length > 0 && billingChangeOption.PriceDisplay.Length > 0
			select billingChangeOption).ToList();
		if (json["payment_method"] is JsonObject o3)
		{
			string text2 = BillingJson.Str(o3, "label");
			if (text2 != null)
			{
				obj2 = new BillingPaymentMethod(text2, BillingJson.Str(o3, "detail"), BillingJson.Str(o3, "expires"));
				goto IL_01b7;
			}
		}
		obj2 = null;
		goto IL_01b7;
	}
}
