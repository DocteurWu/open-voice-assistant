using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Numerics;
using HeyClicky.Agents;
using HeyClicky.App.Design;
using HeyClicky.App.Proactive;
using HeyClicky.App.UI;
using HeyClicky.Contracts;
using HeyClicky.Core.Browser;
using HeyClicky.Core.Proactive;
using Microsoft.UI;
using Microsoft.UI.Composition;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Shapes;

namespace HeyClicky.App.Dock;

public static class ArcIdeasWindow
{
	private const string ClosedCardIdsKey = "clicky.arcIdeas.closedCardIDs.v1";

	public const double IndexCardWidth = 252.0;

	public const double IndexCardHeight = 150.0;

	public const double StackHangsOff = 22.0;

	private static readonly ArcPaper Paper = new ArcPaper(PaperStock.Butter);

	public static bool HoldsTheTourJobs => ProactiveCoordinator.Current?.IsEnabled ?? false;

	public static IReadOnlyList<ProactiveSuggestionCard> Cards()
	{
		ProactiveCoordinator current = ProactiveCoordinator.Current;
		if (current == null || !current.IsEnabled)
		{
			return Array.Empty<ProactiveSuggestionCard>();
		}
		HashSet<string> closedCardIds = (AgentDefaults.Get<List<string>>("clicky.arcIdeas.closedCardIDs.v1") ?? new List<string>()).ToHashSet();
		IReadOnlyList<ProactiveSuggestionCard> readOnlyList = current.VisibleCards;
		DateTimeOffset? dateTimeOffset = current.Host.OnboardingCardsSince();
		if (dateTimeOffset.HasValue)
		{
			DateTimeOffset since = dateTimeOffset.GetValueOrDefault();
			readOnlyList = readOnlyList.Where((ProactiveSuggestionCard c) => c.CreatedAt >= since).ToList();
		}
		else if (current.Host.IsOnboardingWithoutStart())
		{
			return Array.Empty<ProactiveSuggestionCard>();
		}
		return ArcIdeas.Visible(readOnlyList, closedCardIds, DateTimeOffset.Now);
	}

	public static ArcCardContent Content()
	{
		IReadOnlyList<ProactiveSuggestionCard> readOnlyList = Cards();
		return new ArcCardContent
		{
			RailKey = "ideas:today",
			Title = Strings.Suggestions.TodaysIdeas,
			State = ArcCardState.Suggested,
			Paper = Paper,
			Summary = SuggestionCardWords.CountLine(readOnlyList.Count)
		};
	}

	public static string StateTitle()
	{
		return Strings.Suggestions.NWaiting(Cards().Count);
	}

	public static void Close()
	{
		List<string> list = ProactiveCoordinator.Current?.VisibleCards.Select((ProactiveSuggestionCard c) => c.Id.ToString("D")).ToList() ?? new List<string>();
		AgentDefaults.Set("clicky.arcIdeas.closedCardIDs.v1", list);
		Log.Info("ArcIdeas", $"today's ideas put away ({list.Count} card(s))");
		ProactiveCoordinator.Current?.AskForSuggestionsFeedbackIfDue("ideas_window");
	}

	public static void OpenTable()
	{
		ProactiveCoordinator current = ProactiveCoordinator.Current;
		if (current != null)
		{
			(double, double)? tuple = SuggestionsTable.NotchSizeUnderPointerNow();
			current.Host.CorePresenter?.DismissNotchAgentPeek();
			(double, double)? growingFrom = tuple;
			current.OpenSuggestionsFromMorningNotch(null, growingFrom);
		}
	}

	public static (FrameworkElement Body, Action<bool> Fan) Body(bool fanned)
	{
		IReadOnlyList<ProactiveSuggestionCard> readOnlyList = Cards();
		Grid grid = new Grid();
		FrameworkElement frameworkElement = Summary(readOnlyList);
		frameworkElement.Width = 192.0;
		frameworkElement.HorizontalAlignment = HorizontalAlignment.Left;
		frameworkElement.VerticalAlignment = VerticalAlignment.Center;
		frameworkElement.Margin = new Thickness(24.0, 0.0, 0.0, 0.0);
		grid.Children.Add(frameworkElement);
		(FrameworkElement Stack, Action<bool> Fan) tuple = Stack(readOnlyList, fanned);
		FrameworkElement item = tuple.Stack;
		Action<bool> item2 = tuple.Fan;
		item.HorizontalAlignment = HorizontalAlignment.Right;
		item.VerticalAlignment = VerticalAlignment.Center;
		item.Translation = new Vector3(22f, 0f, 0f);
		grid.Children.Add(item);
		Ui.ClipRounded(grid, 0.0);
		AutomationProperties.SetName(grid, Strings.Suggestions.TodaysIdeasNWaiting(readOnlyList.Count));
		AutomationProperties.SetHelpText(grid, Strings.Suggestions.PoursTodaysSuggestionCards);
		return (Body: grid, Fan: item2);
	}

	private static FrameworkElement Summary(IReadOnlyList<ProactiveSuggestionCard> cards)
	{
		TextBlock textBlock = Ui.Text(Strings.Notch.ThingsICanTakeOffYourPlate(cards.Count), 22.0, FontWeights.Bold, Paper.Ink, TextAlignment.Left, 0, wrap: true);
		textBlock.FontFamily = DS.Fonts.Display;
		TextBlock textBlock2 = Ui.Text(Strings.Suggestions.PickWhatITakeOn, 13.0, FontWeights.Medium, DS.WithAlpha(Paper.Ink, 0.58), TextAlignment.Left, 0, wrap: true);
		textBlock2.Margin = new Thickness(0.0, 6.0, 0.0, 0.0);
		FrameworkElement frameworkElement = AppMarks(cards);
		frameworkElement.Margin = new Thickness(0.0, 14.0, 0.0, 0.0);
		return new StackPanel
		{
			Children = 
			{
				(UIElement)textBlock,
				(UIElement)textBlock2,
				(UIElement)frameworkElement
			}
		};
	}

	private static FrameworkElement AppMarks(IReadOnlyList<ProactiveSuggestionCard> cards)
	{
		StackPanel stackPanel = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Spacing = 6.0
		};
		List<string> list = new List<string>();
		foreach (ProactiveSuggestionCard card in cards)
		{
			AgentIntegrationInfo integration = Integration(card);
			string item = AppKey(card, integration);
			if (!list.Contains(item))
			{
				list.Add(item);
				if (list.Count > 6)
				{
					break;
				}
				FrameworkElement frameworkElement = AppLogo(card, integration, 16.0, 10.0) ?? ChromeIcon.Make(16.0) ?? ArcSymbols.Make("globe", 11.0, DS.Hex(5987163u));
				double width = (frameworkElement.Height = 16.0);
				frameworkElement.Width = width;
				frameworkElement.HorizontalAlignment = HorizontalAlignment.Center;
				frameworkElement.VerticalAlignment = VerticalAlignment.Center;
				stackPanel.Children.Add(new Grid
				{
					Width = 26.0,
					Height = 26.0,
					Children = 
					{
						(UIElement)new Ellipse
						{
							Fill = Ui.Brush(Colors.White),
							Stroke = Ui.Brush(DS.Black(0.08)),
							StrokeThickness = 1.0
						},
						(UIElement)frameworkElement
					}
				});
			}
		}
		return stackPanel;
	}

	private static AgentIntegrationInfo? Integration(ProactiveSuggestionCard card)
	{
		string wanted = card.IntegrationName?.Trim().ToLowerInvariant();
		if (!string.IsNullOrEmpty(wanted))
		{
			IReadOnlyList<AgentIntegrationInfo> readOnlyList = ProactiveCoordinator.Current?.Integrations;
			if (readOnlyList != null)
			{
				return readOnlyList.FirstOrDefault((AgentIntegrationInfo integration) => integration.DisplayName.ToLowerInvariant() == wanted) ?? readOnlyList.FirstOrDefault((AgentIntegrationInfo integration) => integration.Id.ToLowerInvariant() == wanted);
			}
		}
		return null;
	}

	private static FrameworkElement? AppLogo(ProactiveSuggestionCard card, AgentIntegrationInfo? integration, double size, double fallbackIconSize)
	{
		if ((object)integration != null)
		{
			return IntegrationLogos.Artwork(integration.PrimaryToolkitSlug, integration.DisplayName, size, fallbackIconSize, integration.LogoUrl);
		}
		if (!HasBundledLogo(card))
		{
			return null;
		}
		return IntegrationLogos.Artwork(card.IntegrationName, card.IntegrationName, size, fallbackIconSize);
	}

	private static bool HasBundledLogo(ProactiveSuggestionCard card)
	{
		if (!string.IsNullOrWhiteSpace(card.IntegrationName))
		{
			return IntegrationLogos.AssetFor(card.IntegrationName) != null;
		}
		return false;
	}

	private static string? AppKey(ProactiveSuggestionCard card, AgentIntegrationInfo? integration)
	{
		object obj = integration?.Id;
		if (obj == null)
		{
			if (!HasBundledLogo(card))
			{
				return null;
			}
			obj = card.IntegrationName.Trim().ToLowerInvariant();
		}
		return (string?)obj;
	}

	private static (FrameworkElement Stack, Action<bool> Fan) Stack(IReadOnlyList<ProactiveSuggestionCard> cards, bool fanned)
	{
		Grid grid = new Grid
		{
			Width = 282.0,
			Height = 174.0
		};
		List<(FrameworkElement Card, Func<bool, (float Degrees, Vector3 Offset)> Pose)> layers = new List<(FrameworkElement, Func<bool, (float, Vector3)>)>();
		if (cards.Count > 2)
		{
			layers.Add((IndexCard(cards[2], showsText: false), (bool f) => ((float Degrees, Vector3 Offset))(Degrees: f ? 8 : 5, Offset: new Vector3(f ? 10 : 6, f ? (-8) : (-6), 0f))));
		}
		if (cards.Count > 1)
		{
			layers.Add((IndexCard(cards[1], showsText: false), (bool f) => ((float Degrees, Vector3 Offset))(Degrees: f ? (-6) : (-4), Offset: new Vector3(f ? (-10) : (-6), f ? (-4) : (-3), 0f))));
		}
		if (cards.Count > 0)
		{
			layers.Add((IndexCard(cards[0], showsText: true), (bool f) => ((float Degrees, Vector3 Offset))(Degrees: f ? (-1) : 0, Offset: new Vector3(0f, f ? 4 : 6, 0f))));
		}
		foreach (var item5 in layers)
		{
			FrameworkElement item = item5.Card;
			Func<bool, (float Degrees, Vector3 Offset)> item2 = item5.Pose;
			item.HorizontalAlignment = HorizontalAlignment.Center;
			item.VerticalAlignment = VerticalAlignment.Center;
			item.CenterPoint = new Vector3(126f, 150f, 0f);
			(float, Vector3) tuple = item2(fanned && !Anim.ReduceMotion);
			float item3 = tuple.Item1;
			Vector3 item4 = tuple.Item2;
			item.Rotation = item3;
			item.Translation = item4;
			grid.Children.Add(item);
		}
		return (Stack: grid, Fan: Fan);
		void Fan(bool on)
		{
			SwiftSpring spring = new SwiftSpring(0.34, 0.78);
			foreach (var item6 in layers)
			{
				var (frameworkElement, _) = item6;
				var (num, vector) = item6.Pose(on && !Anim.ReduceMotion);
				if (Anim.ReduceMotion || Anim.Instant)
				{
					frameworkElement.Rotation = num;
					frameworkElement.Translation = vector;
				}
				else
				{
					SpringScalarNaturalMotionAnimation springScalarNaturalMotionAnimation = spring.Scalar(Ui.Compositor, num);
					springScalarNaturalMotionAnimation.Target = "Rotation";
					frameworkElement.StartAnimation(springScalarNaturalMotionAnimation);
					Anim.TranslationSpring(frameworkElement, vector, spring);
				}
			}
		}
	}

	private static FrameworkElement IndexCard(ProactiveSuggestionCard card, bool showsText)
	{
		Grid grid = new Grid
		{
			Width = 252.0,
			Height = 150.0,
			Background = Ui.Brush(DS.Hex(16250871u)),
			CornerRadius = new CornerRadius(11.0)
		};
		grid.RowDefinitions.Add(new RowDefinition
		{
			Height = new GridLength(27.0)
		});
		grid.RowDefinitions.Add(new RowDefinition
		{
			Height = new GridLength(1.0, GridUnitType.Star)
		});
		StackPanel stackPanel = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Spacing = 6.0,
			Padding = new Thickness(12.0, 0.0, 12.0, 0.0),
			VerticalAlignment = VerticalAlignment.Center
		};
		if (showsText)
		{
			bool num = string.IsNullOrWhiteSpace(card.IntegrationName);
			FrameworkElement frameworkElement = AppLogo(card, Integration(card), 13.0, 8.0) ?? ChromeIcon.Make(13.0) ?? ArcSymbols.Make("globe", 9.0, DS.Hex(5987163u));
			double width = (frameworkElement.Height = 13.0);
			frameworkElement.Width = width;
			frameworkElement.VerticalAlignment = VerticalAlignment.Center;
			stackPanel.Children.Add(frameworkElement);
			object obj;
			if (num)
			{
				string text = ClickyBrowserBridge.Shared?.SetupBrowserName;
				obj = ((text != null && text.Length > 0 && (object)ChromeIcon.Make(1.0) != null) ? text : Strings.Notch.OnTheWeb);
			}
			else
			{
				obj = card.IntegrationName;
			}
			TextBlock textBlock = Ui.Text(((string)obj).ToUpper(CultureInfo.CurrentCulture), 9.5, FontWeights.Bold, DS.Hex(5987163u), TextAlignment.Left, 1);
			textBlock.CharacterSpacing = 63;
			textBlock.VerticalAlignment = VerticalAlignment.Center;
			stackPanel.Children.Add(textBlock);
		}
		grid.Children.Add(new Grid
		{
			Background = Ui.Brush(DS.Hex(14869218u)),
			Children = { (UIElement)stackPanel }
		});
		if (showsText)
		{
			TextBlock textBlock2 = Ui.Text(card.Title, 15.5, FontWeights.SemiBold, DS.Hex(1908258u), TextAlignment.Left, 0, wrap: true);
			textBlock2.FontFamily = DS.Fonts.Display;
			textBlock2.LineHeight = 20.375;
			ShrinkToFit shrinkToFit = new ShrinkToFit(textBlock2, 0.8)
			{
				Margin = new Thickness(14.0, 11.0, 14.0, 10.0),
				VerticalAlignment = VerticalAlignment.Stretch
			};
			Grid.SetRow(shrinkToFit, 1);
			grid.Children.Add(shrinkToFit);
		}
		Border border = new Border
		{
			CornerRadius = new CornerRadius(11.0),
			BorderBrush = Ui.Brush(DS.Black(0.1)),
			BorderThickness = new Thickness(1.0),
			IsHitTestVisible = false
		};
		Grid.SetRowSpan(border, 2);
		grid.Children.Add(border);
		Ui.ClipRounded(grid, 11.0);
		return new Grid
		{
			Width = 252.0,
			Height = 150.0,
			Children = 
			{
				(UIElement)new ShadowLayer(11.0, DS.Black(0.18), 8.0, 4.0),
				(UIElement)grid
			}
		};
	}

	public static FrameworkElement Footer(Action open)
	{
		int count = Cards().Count;
		GelButton seeAll = ArcButtons.Gel(MorningDeck.SeeAllTitle(count), "rectangle.stack.fill", GelAppearance.PrimaryBlue, 38.0, 15.0, GelButton.Sizing.Normal, open);
		return new Grid
		{
			Padding = new Thickness(16.0, 9.0, 16.0, 9.0),
			Children = { (UIElement)seeAll }
		}.Also(delegate
		{
			seeAll.HorizontalAlignment = HorizontalAlignment.Center;
		});
	}

	private static T Also<T>(this T value, Action<T> act)
	{
		act(value);
		return value;
	}
}
