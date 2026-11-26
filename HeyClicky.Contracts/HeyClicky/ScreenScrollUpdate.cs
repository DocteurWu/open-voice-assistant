namespace HeyClicky;

public readonly record struct ScreenScrollUpdate(string AreaId, double X, double Y, double StartX, double StartY, double VelocityX, double VelocityY, long FrameTicks, RectD RegionPx, bool IsLost, bool IsGone = false);
