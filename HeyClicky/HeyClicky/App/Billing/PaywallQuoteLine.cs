using System;
using System.Collections.Generic;
using System.Numerics;
using HeyClicky.App.Design;
using HeyClicky.App.UI;
using HeyClicky.Core.Worker;
using Microsoft.UI.Composition;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.Foundation;

namespace HeyClicky.App.Billing;

public sealed class PaywallQuoteLine : Grid
{
	private readonly IReadOnlyList<PaywallQuote> quotes;

	private readonly PaywallPalette pal;

	private readonly Pressable link = new Pressable
	{
		Background = Ui.Transparent
	};

	private readonly Grid stage = new Grid();

	private FrameworkElement current;

	private int index;

	private bool hovered;

	private bool showingPost;

	private DispatcherQueueTimer? timer;

	public PaywallQuoteLine(PaywallPalette palette, IReadOnlyList<PaywallQuote> quotes)
	{
		pal = palette;
		this.quotes = ((quotes.Count > 0) ? quotes : PaywallQuote.Fallback);
		current = Line(this.quotes[0]);
		stage.Children.Add(current);
		link.Children.Add(stage);
		base.Children.Add(link);
		PaywallPaperParts.AttachPostCard(link, pal, () => this.quotes[index], delegate
		{
			showingPost = true;
		}, delegate
		{
			showingPost = false;
		});
		link.HoverChanged += delegate(bool isHovered)
		{
			hovered = isHovered;
		};
		Describe();
		base.Loaded += delegate
		{
			Start();
		};
		base.Unloaded += delegate
		{
			if ((object)timer != null)
			{
				TimerRoots.Release(timer);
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

	private void Describe()
	{
		AutomationProperties.SetName(link, quotes[index].Text + ", " + quotes[index].Name);
	}

	private FrameworkElement Line(PaywallQuote quote)
	{
		TextBlock textBlock = Ui.Text("“" + quote.Text + "”", 12.0, FontWeights.Medium, pal.Primary.WithAlpha(0.7), TextAlignment.Left, 1);
		textBlock.TextWrapping = TextWrapping.NoWrap;
		textBlock.TextTrimming = TextTrimming.CharacterEllipsis;
		TextBlock textBlock2 = Ui.Text(quote.Name, 12.0, FontWeights.Medium, pal.Primary.WithAlpha(0.45), TextAlignment.Left, 1);
		textBlock2.TextWrapping = TextWrapping.NoWrap;
		return new PaywallQuoteNameRow(textBlock, textBlock2)
		{
			VerticalAlignment = VerticalAlignment.Center
		};
	}

	private void Start()
	{
		if (quotes.Count < 2 || (object)timer != null || (object)base.DispatcherQueue == null)
		{
			return;
		}
		timer = base.DispatcherQueue.CreateTimer().Rooted();
		timer.Interval = TimeSpan.FromSeconds(4.5);
		timer.Tick += delegate
		{
			if (!hovered && !showingPost)
			{
				Advance();
			}
		};
		timer.Start();
	}

	private void Advance()
	{
		index = (index + 1) % quotes.Count;
		FrameworkElement outgoing = current;
		FrameworkElement frameworkElement = (current = Line(quotes[index]));
		stage.Children.Add(frameworkElement);
		Describe();
		if (Anim.Instant)
		{
			stage.Children.Remove(outgoing);
			return;
		}
		double num = (Anim.ReduceMotion ? 0.35 : 0.5);
		CubicBezierEasingFunction easing = Easing.EaseInOut(Ui.Compositor);
		frameworkElement.Opacity = 0.0;
		if (Anim.ReduceMotion)
		{
			Anim.ReducedMotionFade(frameworkElement, 1f, num);
			Anim.ReducedMotionFade(outgoing, 0f, num);
		}
		else
		{
			Anim.Opacity(frameworkElement, 1f, num, easing);
			Anim.Opacity(outgoing, 0f, num, easing);
			double num2 = Math.Max(14.0, base.ActualHeight);
			frameworkElement.Translation = new Vector3(0f, (float)num2, 0f);
			Anim.Translate(frameworkElement, Vector3.Zero, num, easing);
			Anim.Translate(outgoing, new Vector3(0f, (float)(0.0 - num2), 0f), num, easing);
		}
		DispatcherQueueTimer remove = base.DispatcherQueue.CreateTimer().Rooted();
		remove.Interval = TimeSpan.FromSeconds(num + 0.05);
		remove.IsRepeating = false;
		remove.Tick += delegate
		{
			TimerRoots.Release(remove);
			stage.Children.Remove(outgoing);
		};
		remove.Start();
	}
}
