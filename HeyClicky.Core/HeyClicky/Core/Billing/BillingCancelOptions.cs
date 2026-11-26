using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Nodes;

namespace HeyClicky.Core.Billing;

public sealed record BillingCancelOptions(IReadOnlyList<BillingCancelReason> Reasons, string? EndsAt, string PlanName, BillingCancelOffer? Offer, IReadOnlyList<BillingCancelReasonWithOffer>? CancelReasons = null)
{
	public IReadOnlyList<BillingCancelReasonWithOffer> ReasonsWithOffers => CancelReasons ?? Reasons.Select((BillingCancelReason r) => new BillingCancelReasonWithOffer(r.Value, r.Label, null)).ToList();

	public static BillingCancelOptions? From(JsonObject? json)
	{
		if (json == null)
		{
			return null;
		}
		return new BillingCancelOptions((from r in BillingJson.Objects(json, "reasons")
			select new BillingCancelReason(BillingJson.Str(r, "value") ?? "", BillingJson.Str(r, "label") ?? "") into r
			where r.Value.Length > 0
			select r).ToList(), Offer: (json["offer"] is JsonObject o) ? new BillingCancelOffer((int)BillingJson.Long(o, "percent_off"), (int)BillingJson.Long(o, "months"), BillingJson.Str(o, "price_display"), BillingJson.Str(o, "regular_price_display")) : null, CancelReasons: (json["cancel_reasons"] is JsonArray) ? (from r in BillingJson.Objects(json, "cancel_reasons").Select(delegate(JsonObject r)
			{
				string? value = BillingJson.Str(r, "value") ?? "";
				string? label = BillingJson.Str(r, "label") ?? "";
				object offer;
				if (r["offer"] is JsonObject o2)
				{
					string text = BillingJson.Str(o2, "kind");
					if (text != null)
					{
						offer = ReasonOffer(o2, text);
						goto IL_0055;
					}
				}
				offer = null;
				goto IL_0055;
				IL_0055:
				return new BillingCancelReasonWithOffer(value, label, (BillingCancelReasonOffer?)offer);
			})
			where r.Value.Length > 0
			select r).ToList() : null, EndsAt: BillingJson.Str(json, "ends_at"), PlanName: BillingJson.Str(json, "plan_name") ?? "");
	}

	private static BillingCancelReasonOffer ReasonOffer(JsonObject o, string kind)
	{
		int value;
		double value2;
		List<int> monthsOptions = ((o["months_options"] is JsonArray source) ? (from v in source.OfType<JsonValue>()
			select (!v.TryGetValue<int>(out value)) ? (v.TryGetValue<double>(out value2) ? ((int)value2) : 0) : value into m
			where m > 0
			select m).ToList() : null);
		return new BillingCancelReasonOffer(kind, BillingJson.Str(o, "title") ?? "", BillingJson.Str(o, "body") ?? "", BillingJson.Str(o, "cta_label") ?? "", Int("percent_off"), Int("months"), BillingJson.Str(o, "price_display"), BillingJson.Str(o, "regular_price_display"), monthsOptions, BillingJson.Str(o, "plan"), BillingJson.Str(o, "interval"), BillingJson.Str(o, "email"));
		int? Int(string key)
		{
			if (!(o[key] is JsonValue))
			{
				return null;
			}
			return (int)BillingJson.Long(o, key);
		}
	}
}
