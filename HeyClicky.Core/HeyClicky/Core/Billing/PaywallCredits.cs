namespace HeyClicky.Core.Billing;

public sealed record PaywallCredits(double? UsedPercent = null, PaywallCreditReset? Reset = null, string? ContactEmail = null);
