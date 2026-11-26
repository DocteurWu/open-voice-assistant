using System;
using HeyClicky.App.Design;
using HeyClicky.App.UI;
using Microsoft.UI.Xaml.Media;

namespace HeyClicky.App.Proactive;

internal sealed class FrameValue
{
	private readonly Action<double> apply;

	private double from;

	private double to;

	private double velocity;

	private double startedAt;

	private TableMotion motion;

	private bool running;

	public double Target => to;

	public double Current => ValueAt(SpringCurve.Now);

	public FrameValue(double initial, Action<double> apply)
	{
		from = (to = initial);
		this.apply = apply;
	}

	public void Set(double target, TableMotion how, bool force = false)
	{
		if (!force && Math.Abs(target - to) < 0.01 && (running || Math.Abs(Current - target) < 0.01))
		{
			return;
		}
		double now = SpringCurve.Now;
		double num = ValueAt(now);
		velocity = VelocityAt(now);
		from = num;
		to = target;
		motion = how;
		startedAt = now;
		if (Anim.Instant || how.IsNone || Anim.ReduceMotion)
		{
			from = to;
			velocity = 0.0;
			Stop();
			apply(to);
			return;
		}
		if (!running)
		{
			running = true;
			CompositionTarget.Rendering += OnFrame;
		}
		apply(num);
	}

	private double ValueAt(double now)
	{
		double num = now - startedAt - motion.Delay;
		if (num <= 0.0 || motion.IsNone)
		{
			if (!(num <= 0.0) || motion.IsNone)
			{
				return to;
			}
			return from;
		}
		SwiftSpring? spring = motion.Spring;
		if (spring.HasValue)
		{
			SwiftSpring valueOrDefault = spring.GetValueOrDefault();
			if (num >= SpringCurve.SettleSeconds(valueOrDefault, from - to, velocity, 0.01))
			{
				return to;
			}
			var (num2, num3, _, _) = SpringCurve.Basis(valueOrDefault, num);
			return to + (from - to) * num2 + velocity * num3;
		}
		return from + (to - from) * motion.Curve.Ease(Math.Min(1.0, num / motion.Seconds));
	}

	private double VelocityAt(double now)
	{
		if (running)
		{
			SwiftSpring? spring = motion.Spring;
			if (spring.HasValue)
			{
				SwiftSpring valueOrDefault = spring.GetValueOrDefault();
				double num = now - startedAt - motion.Delay;
				if (num <= 0.0)
				{
					return 0.0;
				}
				(double A, double B, double DA, double DB) tuple = SpringCurve.Basis(valueOrDefault, num);
				double item = tuple.DA;
				double item2 = tuple.DB;
				return (from - to) * item + velocity * item2;
			}
		}
		return 0.0;
	}

	private void OnFrame(object? sender, object e)
	{
		double now = SpringCurve.Now;
		double num = ValueAt(now);
		apply(num);
		if (now - startedAt >= motion.Duration + 0.05 && Math.Abs(num - to) < 0.01)
		{
			Stop();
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
