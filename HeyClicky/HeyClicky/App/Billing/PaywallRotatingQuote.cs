using System;
using System.Collections.Generic;
using System.Numerics;
using HeyClicky.App.Design;
using HeyClicky.App.UI;
using HeyClicky.Core.Worker;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Documents;
using Microsoft.UI.Xaml.Media;
using Windows.Foundation;

namespace HeyClicky.App.Billing;

public sealed class PaywallRotatingQuote : Grid
{
	private sealed class DispatcherQueueTimerRef(DispatcherQueueTimer timer)
	{
		public DispatcherQueueTimer Timer { get; } = timer;
	}

	private readonly IReadOnlyList<PaywallQuote> quotes;

	private readonly PaywallPalette pal;

	private readonly Grid stage = new Grid();

	private TextBlock current;

	private int index;

	private bool hovered;

	private DispatcherQueueTimerRef? timer;

	public PaywallRotatingQuote(PaywallPalette palette, IReadOnlyList<PaywallQuote> quotes)
	{
		pal = palette;
		this.quotes = ((quotes.Count > 0) ? quotes : PaywallQuote.Fallback);
		foreach (PaywallQuote quote in this.quotes)
		{
			TextBlock textBlock = Line(quote);
			textBlock.Opacity = 0.0;
			textBlock.IsHitTestVisible = false;
			base.Children.Add(textBlock);
		}
		current = Line(this.quotes[0]);
		stage.Children.Add(current);
		base.Children.Add(stage);
		stage.Clip = null;
		base.Background = Ui.Transparent;
		base.PointerEntered += delegate
		{
			hovered = true;
		};
		base.PointerExited += delegate
		{
			hovered = false;
		};
		AutomationProperties.SetName(this, this.quotes[0].Text + ", " + this.quotes[0].Name);
		base.Loaded += delegate
		{
			Start();
		};
		base.Unloaded += delegate
		{
			if (timer != null)
			{
				TimerRoots.Release(timer.Timer);
			}
			timer = null;
		};
		base.SizeChanged += delegate(object _, SizeChangedEventArgs e)
		{
			base.Clip = new RectangleGeometry
			{
				Rect = new Rect(0.0, 0.0, e.NewSize.Width, e.NewSize.Height)
			};
		};
	}

	private TextBlock Line(PaywallQuote quote)
	{
		TextBlock textBlock = Ui.Text("", 12.0, FontWeights.Medium, pal.Primary.WithAlpha(0.7), TextAlignment.Left, 2, wrap: true);
		textBlock.Inlines.Add(new Run
		{
			Text = "“" + quote.Text + "” "
		});
		textBlock.Inlines.Add(new Run
		{
			Text = quote.Name,
			Foreground = Ui.Brush(pal.Primary.WithAlpha(0.45))
		});
		textBlock.VerticalAlignment = VerticalAlignment.Center;
		return textBlock;
	}

	private void Start()
	{
		if (quotes.Count < 2 || timer != null || (object)base.DispatcherQueue == null)
		{
			return;
		}
		DispatcherQueueTimer dispatcherQueueTimer = base.DispatcherQueue.CreateTimer().Rooted();
		dispatcherQueueTimer.Interval = TimeSpan.FromSeconds(4.5);
		dispatcherQueueTimer.Tick += delegate
		{
			if (!hovered)
			{
				Advance();
			}
		};
		timer = new DispatcherQueueTimerRef(dispatcherQueueTimer);
		dispatcherQueueTimer.Start();
	}

	private void Advance()
	{
		index = (index + 1) % quotes.Count;
		TextBlock outgoing = current;
		TextBlock textBlock = (current = Line(quotes[index]));
		stage.Children.Add(textBlock);
		AutomationProperties.SetName(this, quotes[index].Text + ", " + quotes[index].Name);
		if (Anim.Instant)
		{
			stage.Children.Remove(outgoing);
			return;
		}
		double num = (Anim.ReduceMotion ? 0.35 : 0.5);
		textBlock.Opacity = 0.0;
		Anim.Opacity(textBlock, 1f, num);
		Anim.Opacity(outgoing, 0f, num);
		if (!Anim.ReduceMotion)
		{
			double num2 = Math.Max(14.0, base.ActualHeight);
			textBlock.Translation = new Vector3(0f, (float)num2, 0f);
			Anim.Translate(textBlock, Vector3.Zero, num);
			Anim.Translate(outgoing, new Vector3(0f, (float)(0.0 - num2), 0f), num);
		}
		DispatcherQueueTimer dispatcherQueueTimer = base.DispatcherQueue.CreateTimer().Rooted();
		dispatcherQueueTimer.Interval = TimeSpan.FromSeconds(num + 0.05);
		dispatcherQueueTimer.IsRepeating = false;
		dispatcherQueueTimer.Tick += delegate
		{
			stage.Children.Remove(outgoing);
		};
		dispatcherQueueTimer.Start();
	}
}
