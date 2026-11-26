namespace HeyClicky.Core.Worker;

public sealed record CreditResetRequest(string? PurchaseSource = null, bool? UseFreeReset = null);
