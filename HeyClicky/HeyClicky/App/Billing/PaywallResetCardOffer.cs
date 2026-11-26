using System;

namespace HeyClicky.App.Billing;

public sealed record PaywallResetCardOffer(string PriceDisplay, bool IsFree, Action Action);
