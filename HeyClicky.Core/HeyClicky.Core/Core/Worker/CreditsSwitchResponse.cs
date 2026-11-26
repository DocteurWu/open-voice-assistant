namespace HeyClicky.Core.Worker;

public sealed record CreditsSwitchResponse(bool Switched, bool? Already = null);
