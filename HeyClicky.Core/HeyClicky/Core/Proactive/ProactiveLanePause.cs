namespace HeyClicky.Core.Proactive;

public static class ProactiveLanePause
{
	public const bool IsPausedForRelease = false;

	public static bool IsLaneEnabled(bool storedPreference, bool isPaused = false)
	{
		return !isPaused && storedPreference;
	}
}
