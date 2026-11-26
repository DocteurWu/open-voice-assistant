namespace HeyClicky.Core.Billing;

public sealed record BillingChangeOption(string Plan, string Interval, string Name, string PriceDisplay, bool Current);
