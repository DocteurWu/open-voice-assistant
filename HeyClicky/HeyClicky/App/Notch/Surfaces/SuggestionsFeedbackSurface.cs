using System;
using System.Numerics;
using HeyClicky.App.Design;
using HeyClicky.App.Proactive;
using HeyClicky.App.UI;
using HeyClicky.Contracts;
using HeyClicky.Core.Proactive;
using Microsoft.UI.Composition;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Shapes;

namespace HeyClicky.App.Notch.Surfaces;

public sealed class SuggestionsFeedbackSurface : NotchSurface
{
	private readonly Grid view;

	private readonly Grid stepHost = new Grid
	{
		Width = SuggestionsFeedbackLayout.ContentWidth,
		HorizontalAlignment = HorizontalAlignment.Center,
		VerticalAlignment = VerticalAlignment.Top
	};

	private readonly FrameworkElement close;

	private SuggestionsFeedbackStep shownStep;

	private SuggestionsFeedbackCard? card;

	private SuggestionsFeedbackRating? shownRating;

	public override FrameworkElement View => view;

	internal static SuggestionsFeedbackRating? CurrentRating => ProactiveCoordinator.Current?.FeedbackNotice?.Rating;

	public override bool HoldsKeyboard => card?.FieldHasFocus ?? false;

	private bool IsListening
	{
		get
		{
			if (shownStep == SuggestionsFeedbackStep.Tell)
			{
				return base.Host.Services.Companion.State == VoiceState.Listening;
			}
			return false;
		}
	}

	public SuggestionsFeedbackSurface(NotchLiveEvent.SuggestionsFeedback e)
	{
		shownStep = SuggestionsFeedbackWire.ParseStep(e.Step).GetValueOrDefault();
		stepHost.Margin = new Thickness(0.0, 38.0, 0.0, 0.0);
		close = DismissButton(delegate
		{
			ProactiveCoordinator.Current?.DismissSuggestionsFeedback();
		});
		close.HorizontalAlignment = HorizontalAlignment.Right;
		close.VerticalAlignment = VerticalAlignment.Center;
		Grid grid = new Grid
		{
			Height = 30.0,
			VerticalAlignment = VerticalAlignment.Top,
			Margin = new Thickness(0.0, -2.0, 12.0, 0.0),
			Children = { (UIElement)close }
		};
		view = CardParts.Stack(stepHost, grid);
	}

	private static Pressable DismissButton(Action onClick)
	{
		Pressable obj = new Pressable
		{
			Width = 20.0,
			Height = 20.0,
			Children = { (UIElement)new Ellipse
			{
				Width = 20.0,
				Height = 20.0,
				Fill = Ui.Brush(DS.White(0.1)),
				HorizontalAlignment = HorizontalAlignment.Center,
				VerticalAlignment = VerticalAlignment.Center
			} }
		};
		TextBlock textBlock = Icons.Glyph("\ue711", 8.5, DS.White(0.6));
		textBlock.FontWeight = FontWeights.Bold;
		obj.Children.Add(textBlock);
		obj.Click += onClick;
		obj.WithIconHover(20.0);
		return obj.Tip(Strings.Common.NotNow);
	}

	public override bool CanUpdate(NotchPresentation p)
	{
		if (p is NotchPresentation.LiveEvent liveEvent)
		{
			return liveEvent.Event is NotchLiveEvent.SuggestionsFeedback;
		}
		return false;
	}

	public override void Update(NotchPresentation p)
	{
		if (p is NotchPresentation.LiveEvent { Event: NotchLiveEvent.SuggestionsFeedback suggestionsFeedback })
		{
			SuggestionsFeedbackStep valueOrDefault = SuggestionsFeedbackWire.ParseStep(suggestionsFeedback.Step).GetValueOrDefault();
			SuggestionsFeedbackRating? suggestionsFeedbackRating = CurrentRating ?? shownRating;
			if (valueOrDefault != shownStep || suggestionsFeedbackRating != shownRating)
			{
				shownStep = valueOrDefault;
				ShowStep(animated: true);
			}
		}
	}

	protected override void OnAttached()
	{
		ShowStep(animated: false);
		base.Host.Services.Companion.StateChanged += OnVoiceStateChanged;
		ProactiveCoordinator current = ProactiveCoordinator.Current;
		if (current != null)
		{
			current.FeedbackChanged += OnFeedbackChanged;
		}
	}

	public override void Detached()
	{
		base.Host.Services.Companion.StateChanged -= OnVoiceStateChanged;
		ProactiveCoordinator current = ProactiveCoordinator.Current;
		if (current != null)
		{
			current.FeedbackChanged -= OnFeedbackChanged;
		}
		card?.Detach();
	}

	private void OnFeedbackChanged()
	{
		SuggestionsFeedbackRating? suggestionsFeedbackRating = ProactiveCoordinator.Current?.FeedbackNotice?.Rating;
		if (suggestionsFeedbackRating.HasValue)
		{
			SuggestionsFeedbackRating valueOrDefault = suggestionsFeedbackRating.GetValueOrDefault();
			shownRating = valueOrDefault;
		}
	}

	private void OnVoiceStateChanged(object? sender, EventArgs e)
	{
		view.DispatcherQueue.TryEnqueue(delegate
		{
			card?.SetListening(IsListening);
		});
	}

	private void ShowStep(bool animated)
	{
		shownRating = CurrentRating ?? shownRating;
		close.Visibility = ((shownStep == SuggestionsFeedbackStep.Thanks) ? Visibility.Collapsed : Visibility.Visible);
		SuggestionsFeedbackCard suggestionsFeedbackCard = card;
		suggestionsFeedbackCard?.Detach();
		card = SuggestionsFeedbackCard.Step(shownStep, shownRating, base.Host.Services.Settings.PushToTalkDisplay.ToLowerInvariant(), new SuggestionsFeedbackCard.Actions(delegate(SuggestionsFeedbackRating rating)
		{
			ProactiveCoordinator.Current?.RateSuggestions(rating);
		}, (string text) => ProactiveCoordinator.Current?.SubmitSuggestionsFeedbackComment(text, spoken: false) ?? false, base.Host));
		card.SetListening(IsListening, animated: false);
		stepHost.Children.Add(card);
		bool flag = animated && (object)suggestionsFeedbackCard != null && !Anim.Instant;
		bool flag2 = flag && !Anim.ReduceMotion;
		Compositor compositor = Ui.Compositor;
		if ((object)suggestionsFeedbackCard != null)
		{
			if (!flag)
			{
				stepHost.Children.Remove(suggestionsFeedbackCard);
			}
			else
			{
				suggestionsFeedbackCard.IsHitTestVisible = false;
				if (flag2)
				{
					Anim.Opacity(suggestionsFeedbackCard, 0f, 0.12, Easing.EaseOut(compositor));
				}
				else
				{
					SpringScalarNaturalMotionAnimation springScalarNaturalMotionAnimation = NotchSprings.Open.Scalar(compositor, 0f);
					springScalarNaturalMotionAnimation.Target = "Opacity";
					suggestionsFeedbackCard.StartAnimation(springScalarNaturalMotionAnimation);
				}
				SuggestionsFeedbackCard leaving = suggestionsFeedbackCard;
				DispatcherQueueTimer removalTimer = view.DispatcherQueue.CreateTimer().Rooted();
				removalTimer.Interval = TimeSpan.FromSeconds(flag2 ? 0.16 : 0.5);
				removalTimer.IsRepeating = false;
				removalTimer.Tick += delegate
				{
					removalTimer.Stop();
					stepHost.Children.Remove(leaving);
				};
				removalTimer.Start();
			}
		}
		if (flag2)
		{
			card.Opacity = 0.0;
			card.Translation = new Vector3(0f, 8f, 0f);
			SpringScalarNaturalMotionAnimation springScalarNaturalMotionAnimation2 = NotchSprings.Open.Scalar(compositor, 1f);
			springScalarNaturalMotionAnimation2.DelayTime = TimeSpan.FromSeconds(0.08);
			springScalarNaturalMotionAnimation2.Target = "Opacity";
			card.StartAnimation(springScalarNaturalMotionAnimation2);
			SpringVector3NaturalMotionAnimation springVector3NaturalMotionAnimation = NotchSprings.Open.Vector3(compositor, Vector3.Zero);
			springVector3NaturalMotionAnimation.DelayTime = TimeSpan.FromSeconds(0.08);
			springVector3NaturalMotionAnimation.Target = "Translation";
			card.StartAnimation(springVector3NaturalMotionAnimation);
		}
		else if (flag)
		{
			card.Opacity = 0.0;
			SpringScalarNaturalMotionAnimation springScalarNaturalMotionAnimation3 = NotchSprings.Open.Scalar(compositor, 1f);
			springScalarNaturalMotionAnimation3.Target = "Opacity";
			card.StartAnimation(springScalarNaturalMotionAnimation3);
		}
	}
}
