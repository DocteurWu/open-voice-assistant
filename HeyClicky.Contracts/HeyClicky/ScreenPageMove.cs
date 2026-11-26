namespace HeyClicky;

public readonly record struct ScreenPageMove(string AreaId, double X, double Y, double StartX, double StartY, RectD RegionPx, bool IsLost, bool IsGone = false);
