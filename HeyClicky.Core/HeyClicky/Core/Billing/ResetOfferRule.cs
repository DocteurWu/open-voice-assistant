using System;
using System.Runtime.CompilerServices;

namespace HeyClicky.Core.Billing;

public sealed record ResetOfferRule
{
	public sealed record History(int UnpaidClosesThisMonth = 0, bool ClosedUnpaidInEarlierMonth = false, DateTimeOffset? LastCheckoutStartedAt = null, DateTimeOffset? LastOfferShownAt = null);

	public enum Decision
	{
		Due,
		NotPro,
		NoResetAvailable,
		NotEnoughCloses,
		CheckoutCooldown,
		ShownToday
	}

	public int MinUnpaidCloses { get; set; } = 2;

	public int CheckoutCooldownHours { get; set; } = 24;

	public static readonly ResetOfferRule Default = new ResetOfferRule();

	public static string WireName(Decision decision)
	{
		return decision switch
		{
			Decision.Due => "due", 
			Decision.NotPro => "not_pro", 
			Decision.NoResetAvailable => "no_reset_available", 
			Decision.NotEnoughCloses => "not_enough_closes", 
			Decision.CheckoutCooldown => "checkout_cooldown", 
			_ => "shown_today", 
		};
	}

	public Decision Decide(History history, DateTimeOffset now, TimeZoneInfo? zone = null)
	{
		int num = (history.ClosedUnpaidInEarlierMonth ? 1 : MinUnpaidCloses);
		if (history.UnpaidClosesThisMonth < num)
		{
			return Decision.NotEnoughCloses;
		}
		DateTimeOffset? lastCheckoutStartedAt = history.LastCheckoutStartedAt;
		if (lastCheckoutStartedAt.HasValue)
		{
			DateTimeOffset valueOrDefault = lastCheckoutStartedAt.GetValueOrDefault();
			if (now - valueOrDefault < TimeSpan.FromHours(CheckoutCooldownHours))
			{
				return Decision.CheckoutCooldown;
			}
		}
		lastCheckoutStartedAt = history.LastOfferShownAt;
		if (lastCheckoutStartedAt.HasValue)
		{
			DateTimeOffset valueOrDefault2 = lastCheckoutStartedAt.GetValueOrDefault();
			if (OfferDays.IsSameDay(valueOrDefault2, now, zone))
			{
				return Decision.ShownToday;
			}
		}
		return Decision.Due;
	}

	[CompilerGenerated]
	private ResetOfferRule(ResetOfferRule original)
	{
		MinUnpaidCloses = original.MinUnpaidCloses;
		CheckoutCooldownHours = original.CheckoutCooldownHours;
	}

	public ResetOfferRule()
	{
	}
}
