using System;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using HeyClicky.Core.Billing;

namespace HeyClicky.Core.Worker;

public sealed record PlanCredits(string? Mode = null, double? UsedPercent = null, string? ResetsAt = null, bool? ResetAvailable = null, string? ResetPriceDisplay = null, string? ContactEmail = null, string? ScheduledStart = null, bool? CanSwitchNow = null, bool? PlansUseCredits = null, PlanUsageNudge? Nudge = null, string? Window = null, PlanReferralReward? ReferralReward = null, int? FreeResetsAvailable = null, InviteOfferRule? InviteOffer = null, ResetOfferRule? ResetOffer = null, string? FreeWindow = null, double? ProMultipleOfFree = null, double? MiniMultipleOfFree = null, double? MaxMultiplier = null)
{
	[JsonIgnore]
	public bool IsCredits => Mode == "credits";

	[JsonIgnore]
	public bool IsFree => Mode == "free";

	[JsonIgnore]
	public bool IsLegacy => Mode == "legacy";

	[JsonIgnore]
	public bool ShowsPercent
	{
		get
		{
			if (IsCredits || IsFree)
			{
				return UsedPercent.HasValue;
			}
			return false;
		}
	}

	[JsonIgnore]
	public double ClampedPercent
	{
		get
		{
			double? usedPercent = UsedPercent;
			double value;
			if (usedPercent.HasValue)
			{
				double valueOrDefault = usedPercent.GetValueOrDefault();
				if (!double.IsNaN(valueOrDefault))
				{
					value = valueOrDefault;
					goto IL_002c;
				}
			}
			value = 0.0;
			goto IL_002c;
			IL_002c:
			return Math.Clamp(value, 0.0, 100.0);
		}
	}

	[JsonIgnore]
	public bool IsSpent => ClampedPercent >= 100.0;

	[JsonIgnore]
	public bool IsDaily => Window == "day";

	[JsonIgnore]
	public bool FreeCountsPerDay => FreeWindow == "day";

	[JsonIgnore]
	public int FreeResets => Math.Max(0, FreeResetsAvailable.GetValueOrDefault());

	public const string CreditsMode = "credits";

	public const string FreeMode = "free";

	public const string LegacyMode = "legacy";

	[CompilerGenerated]
	private PlanCredits(PlanCredits original)
	{
		Mode = original.Mode;
		UsedPercent = original.UsedPercent;
		ResetsAt = original.ResetsAt;
		ResetAvailable = original.ResetAvailable;
		ResetPriceDisplay = original.ResetPriceDisplay;
		ContactEmail = original.ContactEmail;
		ScheduledStart = original.ScheduledStart;
		CanSwitchNow = original.CanSwitchNow;
		PlansUseCredits = original.PlansUseCredits;
		Nudge = original.Nudge;
		Window = original.Window;
		ReferralReward = original.ReferralReward;
		FreeResetsAvailable = original.FreeResetsAvailable;
		InviteOffer = original.InviteOffer;
		ResetOffer = original.ResetOffer;
		FreeWindow = original.FreeWindow;
		ProMultipleOfFree = original.ProMultipleOfFree;
		MiniMultipleOfFree = original.MiniMultipleOfFree;
		MaxMultiplier = original.MaxMultiplier;
	}
}
