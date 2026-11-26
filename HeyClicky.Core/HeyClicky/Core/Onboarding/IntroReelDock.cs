namespace HeyClicky.Core.Onboarding;

public static class IntroReelDock
{
	public const double ShowsDockFromSeconds = 67.0;

	public const double ShowsDockUntilSeconds = 104.0;

	public const double NotchPopsAtSeconds = 72.0;

	public static bool ShowsDock(double videoSeconds)
	{
		if (videoSeconds >= 67.0)
		{
			return videoSeconds < 104.0;
		}
		return false;
	}
}
