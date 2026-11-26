using System;
using HeyClicky.App.Design;
using HeyClicky.App.UI;
using Microsoft.UI.Xaml.Media;

namespace HeyClicky.App.Proactive;

internal sealed class FrameRun
{
	private readonly double seconds;

	private readonly Action<double> frame;

	private readonly Action? done;

	private double startedAt;

	private bool running;

	private FrameRun(double seconds, Action<double> frame, Action? done)
	{
		this.seconds = seconds;
		this.frame = frame;
		this.done = done;
	}

	public static FrameRun Start(double seconds, Action<double> frame, Action? done = null)
	{
		FrameRun frameRun = new FrameRun(seconds, frame, done);
		if (Anim.Instant || seconds <= 0.0)
		{
			frame(1.0);
			done?.Invoke();
			return frameRun;
		}
		frameRun.startedAt = SpringCurve.Now;
		frameRun.running = true;
		frame(0.0);
		CompositionTarget.Rendering += frameRun.OnFrame;
		return frameRun;
	}

	private void OnFrame(object? sender, object e)
	{
		double num = Math.Min(1.0, (SpringCurve.Now - startedAt) / seconds);
		frame(num);
		if (num >= 1.0)
		{
			Stop();
			done?.Invoke();
		}
	}

	public void Stop()
	{
		if (running)
		{
			running = false;
			CompositionTarget.Rendering -= OnFrame;
		}
	}
}
