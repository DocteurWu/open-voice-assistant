using System;

namespace HeyClicky.Core.Proactive;

public readonly record struct SuggestionsTableBallFlight(double X, double Y, double Spin, double Scale)
{
	public static SuggestionsTableBallFlight At(double t, double across, double down, double centerY)
	{
		t = Math.Clamp(t, 0.0, 1.0);
		double num = Math.Min(down, 0.0) - Math.Min(120.0, Math.Max(30.0, centerY - 150.0));
		double x = across * SuggestionsTableTiming.EaseInOut(t);
		double y = ((t <= 0.4) ? (num * SuggestionsTableTiming.EaseOut(t / 0.4)) : (num + (down + 34.0 - num) * SuggestionsTableTiming.EaseIn((t - 0.4) / 0.6)));
		double spin = (double)((across >= 0.0) ? 420 : (-420)) * t;
		double scale = ((t <= 0.65) ? 1.0 : (1.0 - 0.18 * ((t - 0.65) / 0.35)));
		return new SuggestionsTableBallFlight(x, y, spin, scale);
	}
}
