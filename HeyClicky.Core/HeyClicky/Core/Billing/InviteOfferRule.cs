using System;
using System.Runtime.CompilerServices;

namespace HeyClicky.Core.Billing;

public sealed record InviteOfferRule
{
	public sealed record History(int UnpaidCloses = 0, DateTimeOffset? LastCheckoutStartedAt = null, DateTimeOffset? LastOfferShownAt = null, int IgnoredOffersInARow = 0);

	public enum Decision
	{
		Due,
		NotFree,
		UnknownSignup,
		TooNew,
		NotEnoughCloses,
		CheckoutCooldown,
		WeeklyBackoff
	}

	public int MinAccountAgeHours { get; set; } = 48;

	public int MinUnpaidCloses { get; set; } = 3;

	public int AnyCloseAfterDays { get; set; } = 7;

	public int CheckoutCooldownDays { get; set; } = 3;

	public int WeeklyAfterIgnoredOffers { get; set; } = 3;

	public static readonly InviteOfferRule Default = new InviteOfferRule();

	public static string WireName(Decision decision)
	{
		return decision switch
		{
			Decision.Due => "due", 
			Decision.NotFree => "not_free", 
			Decision.UnknownSignup => "unknown_signup", 
			Decision.TooNew => "too_new", 
			Decision.NotEnoughCloses => "not_enough_closes", 
			Decision.CheckoutCooldown => "checkout_cooldown", 
			_ => "weekly_backoff", 
		};
	}

	public Decision Decide(DateTimeOffset? signupDate, History history, DateTimeOffset now, TimeZoneInfo? zone = null)
	{
		if (signupDate.HasValue)
		{
			DateTimeOffset valueOrDefault = signupDate.GetValueOrDefault();
			TimeSpan timeSpan = now - valueOrDefault;
			if (timeSpan < TimeSpan.FromHours(MinAccountAgeHours))
			{
				return Decision.TooNew;
			}
			int num = ((timeSpan >= TimeSpan.FromDays(AnyCloseAfterDays)) ? 1 : MinUnpaidCloses);
			if (history.UnpaidCloses < num)
			{
				return Decision.NotEnoughCloses;
			}
			DateTimeOffset? lastCheckoutStartedAt = history.LastCheckoutStartedAt;
			if (lastCheckoutStartedAt.HasValue)
			{
				DateTimeOffset valueOrDefault2 = lastCheckoutStartedAt.GetValueOrDefault();
				if (now - valueOrDefault2 < TimeSpan.FromDays(CheckoutCooldownDays))
				{
					return Decision.CheckoutCooldown;
				}
			}
			lastCheckoutStartedAt = history.LastOfferShownAt;
			if (lastCheckoutStartedAt.HasValue)
			{
				DateTimeOffset valueOrDefault3 = lastCheckoutStartedAt.GetValueOrDefault();
				if (history.IgnoredOffersInARow >= WeeklyAfterIgnoredOffers && now - valueOrDefault3 < TimeSpan.FromDays(7))
				{
					return Decision.WeeklyBackoff;
				}
			}
			return Decision.Due;
		}
		return Decision.UnknownSignup;
	}

	[CompilerGenerated]
	private InviteOfferRule(InviteOfferRule original)
	{
		MinAccountAgeHours = original.MinAccountAgeHours;
		MinUnpaidCloses = original.MinUnpaidCloses;
		AnyCloseAfterDays = original.AnyCloseAfterDays;
		CheckoutCooldownDays = original.CheckoutCooldownDays;
		WeeklyAfterIgnoredOffers = original.WeeklyAfterIgnoredOffers;
	}

	public InviteOfferRule()
	{
	}
}
