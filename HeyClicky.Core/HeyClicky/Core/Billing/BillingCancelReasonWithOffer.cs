namespace HeyClicky.Core.Billing;

public sealed record BillingCancelReasonWithOffer(string Value, string Label, BillingCancelReasonOffer? Offer);
