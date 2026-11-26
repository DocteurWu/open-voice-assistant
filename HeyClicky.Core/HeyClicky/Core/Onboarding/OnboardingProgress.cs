namespace HeyClicky.Core.Onboarding;

public sealed class OnboardingProgress
{
	// HeyClicky: a personal local build has no first-run flow to go through (no account, no team to tell
	// how you found it), so a fresh install starts as if it were already done.
	public bool PreSignInIntroDismissed { get; set; } = true;

	public bool HasAcknowledgedPermissionIntro { get; set; } = true;

	public bool HasCompletedOnboarding { get; set; } = true;

	public double? TutorialCompletedAtEpochSeconds { get; set; } = 1.0;

	public string? DiscoveryChannel { get; set; }

	public string? DiscoveryChannelOther { get; set; }

	public bool DiscoveryChannelSynced { get; set; }

	public string? SquadPackId { get; set; }
}
