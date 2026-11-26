using System.Collections.Generic;

namespace HeyClicky.Core.Billing;

public sealed record BillingCancelReasonOffer(string Kind, string Title, string Body, string CtaLabel, int? PercentOff, int? Months, string? PriceDisplay, string? RegularPriceDisplay, IReadOnlyList<int>? MonthsOptions, string? Plan, string? Interval, string? Email);
