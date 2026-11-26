namespace HeyClicky.Core.Billing;

public sealed record BillingCancelOffer(int PercentOff, int Months, string? PriceDisplay, string? RegularPriceDisplay);
