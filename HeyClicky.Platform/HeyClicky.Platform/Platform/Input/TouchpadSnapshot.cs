namespace HeyClicky.Platform.Input;

public readonly record struct TouchpadSnapshot(bool Present, int Fingers, long Touch, double DownAt, double LiftedAt, long Landings = 0L, double LandedAt = 0.0, bool KnowsPositions = false, double PanX = 0.0, double PanY = 0.0, double MovedAt = 0.0)
{
	public bool IsTouching => Fingers > 0;

	public static readonly TouchpadSnapshot None;
}
