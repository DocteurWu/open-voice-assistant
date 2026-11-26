using System.Runtime.CompilerServices;

namespace HeyClicky.Core.Worker;

public sealed record PlanReferralReward(string? FriendName = null, string? GrantedAt = null, string? Kind = null, string? ProUntil = null, string? FriendAvatarUrl = null)
{
	public const string ProMonthKind = "pro_month";

	public const string FreeResetKind = "free_reset";

	[CompilerGenerated]
	private PlanReferralReward(PlanReferralReward original)
	{
		FriendName = original.FriendName;
		GrantedAt = original.GrantedAt;
		Kind = original.Kind;
		ProUntil = original.ProUntil;
		FriendAvatarUrl = original.FriendAvatarUrl;
	}
}
