using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using HeyClicky.App.Design;
using HeyClicky.App.Dock;
using HeyClicky.App.Proactive;
using HeyClicky.App.UI;
using HeyClicky.Contracts;
using HeyClicky.Core.Proactive;
using HeyClicky.Platform.Input;
using Microsoft.UI.Composition;
using Microsoft.UI.Input;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;

namespace HeyClicky.App.Notch.Surfaces;

public sealed class MorningDeckRolodex : Grid
{
	public const double CardWidth = 260.0;

	public const double CardHeight = 140.0;

	public const double DeckWidth = 590.0;

	public const double ButtonWidth = 150.0;

	private readonly MorningDeckPanel panel;

	private readonly Grid deck = new Grid
	{
		Width = 590.0,
		Height = 172.0,
		HorizontalAlignment = HorizontalAlignment.Center,
		VerticalAlignment = VerticalAlignment.Top
	};

	private readonly Grid content = new Grid();

	private readonly StackPanel buttons;

	private readonly GelButton seeAll;

	private readonly List<MorningDeckCardView> views = new List<MorningDeckCardView>();

	private readonly DeckScrollGestures swipes = new DeckScrollGestures();

	private bool isOpeningTable;

	public IReadOnlyList<Guid> CardIds => views.Select((MorningDeckCardView v) => v.Card.Id).ToList();

	public MorningDeckRolodex(MorningDeckPanel panel, IReadOnlyList<ProactiveSuggestionCard> cards)
	{
		this.panel = panel;
		base.Width = 700.0;
		base.Height = 252.0;
		base.Background = Ui.Transparent;
		deck.Margin = new Thickness(0.0, 14.0, 0.0, 0.0);
		deck.Background = Ui.Transparent;
		deck.PointerWheelChanged += OnWheel;
		GelButton gelButton = new GelButton(Strings.Common.NotNow, GelAppearance.SecondaryOutline, GelButton.Sizing.Large, 100.0)
		{
			Width = 150.0
		};
		gelButton.Click += delegate
		{
			ProactiveCoordinator.Current?.DismissMorningNoticeFromExplicitClose();
		};
		AutomationProperties.SetHelpText(gelButton, Strings.Notch.ClosesThisCardTodaysIdeasStay);
		Border backing = new Border
		{
			Background = Ui.Brush(DS.Black(1.0)),
			IsHitTestVisible = false
		};
		backing.SizeChanged += delegate(object _, SizeChangedEventArgs e)
		{
			backing.CornerRadius = new CornerRadius(e.NewSize.Height / 2.0);
		};
		Grid item = new Grid
		{
			Width = 150.0,
			VerticalAlignment = VerticalAlignment.Center,
			Children = 
			{
				(UIElement)backing,
				(UIElement)gelButton
			}
		};
		seeAll = new GelButton(MorningDeck.SeeAllTitle(cards.Count), GelAppearance.PrimaryBlue, GelButton.Sizing.Large, 100.0, "\ue8a1")
		{
			Width = 150.0
		};
		seeAll.Click += delegate
		{
			ProactiveCoordinator.Current?.OpenSuggestionsFromMorningNotch();
		};
		AutomationProperties.SetHelpText(seeAll, Strings.Notch.SpreadsTodaysIdeasOutSoYou);
		buttons = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Spacing = 10.0,
			Height = 40.0,
			HorizontalAlignment = HorizontalAlignment.Center,
			VerticalAlignment = VerticalAlignment.Top,
			Margin = new Thickness(0.0, 196.0, 0.0, 0.0),
			Children = 
			{
				(UIElement)item,
				(UIElement)seeAll
			}
		};
		gelButton.VerticalAlignment = (seeAll.VerticalAlignment = VerticalAlignment.Center);
		buttons.Opacity = 0.0;
		buttons.Translation = new Vector3(0f, -6f, 0f);
		content.Children.Add(deck);
		content.Children.Add(buttons);
		base.Children.Add(content);
		SetCards(cards);
		if (!Anim.Instant && !Anim.ReduceMotion)
		{
			content.Translation = new Vector3(0f, -264f, 0f);
		}
	}

	public void SetCards(IReadOnlyList<ProactiveSuggestionCard> cards)
	{
		deck.Children.Clear();
		views.Clear();
		for (int i = 0; i < cards.Count; i++)
		{
			MorningDeckCardView item = new MorningDeckCardView(cards[i], i, this);
			views.Add(item);
			deck.Children.Add(item);
		}
		seeAll.Title = MorningDeck.SeeAllTitle(cards.Count);
		TurnTo(panel.Clock.FrontIndex, null, animated: false);
	}

	public void HangOut()
	{
		if (Anim.Instant)
		{
			content.Translation = Vector3.Zero;
			buttons.Opacity = 1.0;
			buttons.Translation = Vector3.Zero;
			return;
		}
		if (Anim.ReduceMotion)
		{
			content.Translation = Vector3.Zero;
			CubicBezierEasingFunction ease = Easing.EaseOut(Ui.Compositor);
			MorningDeckMotion.To(buttons, "Opacity", 1f, 0.22, ease);
			MorningDeckMotion.To(buttons, "Translation", Vector3.Zero, 0.22, ease);
			return;
		}
		Once.After(0.22, delegate
		{
			if (!panel.IsTucked)
			{
				Anim.TranslationSpring(content, Vector3.Zero, new SwiftSpring(0.5, 0.78));
				panel.PlayDeckOutSound();
			}
		}, base.DispatcherQueue);
		Once.After(0.48, delegate
		{
			if (!panel.IsTucked)
			{
				CubicBezierEasingFunction easing = Easing.EaseOut(Ui.Compositor);
				Anim.Opacity(buttons, 1f, 0.22, easing);
				Anim.Translate(buttons, Vector3.Zero, 0.22, easing);
			}
		}, base.DispatcherQueue);
	}

	public void Tuck()
	{
		base.IsHitTestVisible = false;
		Compositor compositor = Ui.Compositor;
		Anim.Opacity(buttons, 0f, 0.08, Easing.EaseOut(compositor));
		Anim.Translate(buttons, new Vector3(0f, -6f, 0f), 0.08, Easing.EaseOut(compositor));
		Anim.Translate(content, new Vector3(0f, -264f, 0f), 0.2, Easing.EaseIn(compositor));
	}

	public void TurnTo(int frontIndex, SwiftSpring? spring, bool animated = true)
	{
		foreach (MorningDeckCardView view in views)
		{
			view.Place(MorningDeck.PlacementOf(view.Index, frontIndex, views.Count), spring, view.Index == frontIndex, animated);
		}
	}

	private void OnWheel(object sender, PointerRoutedEventArgs e)
	{
		PointerPoint currentPoint = e.GetCurrentPoint(deck);
		if (currentPoint.Properties.IsHorizontalMouseWheel)
		{
			int mouseWheelDelta = currentPoint.Properties.MouseWheelDelta;
			int num = swipes.Feed(PointerEvaluationDriver.Now, -mouseWheelDelta, PrecisionTouchpad.Snapshot);
			e.Handled = true;
			if (num != 0)
			{
				panel.Step(num);
			}
		}
	}

	internal new void Tapped(MorningDeckCardView view)
	{
		if (isOpeningTable)
		{
			return;
		}
		if (view.Index != panel.Clock.FrontIndex)
		{
			panel.BringToFront(view.Index);
			return;
		}
		isOpeningTable = true;
		ProactiveCoordinator.Current?.OpenSuggestionsFromMorningNotch(view.Card.Id);
		Once.After(0.5, delegate
		{
			isOpeningTable = false;
		}, base.DispatcherQueue);
	}
}
