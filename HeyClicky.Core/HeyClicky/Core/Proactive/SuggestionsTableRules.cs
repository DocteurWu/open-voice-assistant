using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using HeyClicky.Contracts;

namespace HeyClicky.Core.Proactive;

public static class SuggestionsTableRules
{
	public const int MaximumCards = 7;

	public static readonly TimeSpan PlanDelay = TimeSpan.FromSeconds(1L);

	public const double CrumpleDuration = 0.62;

	public const double TrashFlightDuration = 0.62;

	public const double HeaderOpenWidth = 560.0;

	public static readonly IReadOnlyList<SuggestionsTableJitter> Jitter = new global::_003C_003Ez__ReadOnlyArray<SuggestionsTableJitter>(new SuggestionsTableJitter[7]
	{
		new SuggestionsTableJitter(-14.0, 8.0, -5.0),
		new SuggestionsTableJitter(18.0, -10.0, 3.0),
		new SuggestionsTableJitter(-6.0, 14.0, 6.0),
		new SuggestionsTableJitter(12.0, 6.0, -3.0),
		new SuggestionsTableJitter(-20.0, -6.0, 4.0),
		new SuggestionsTableJitter(8.0, 12.0, -6.0),
		new SuggestionsTableJitter(4.0, -12.0, 2.0)
	});

	public static readonly IReadOnlyList<string> HoverPaperSounds = new global::_003C_003Ez__ReadOnlyArray<string>(new string[4] { "paper-place", "slide", "sticky-press", "photo-drop" });

	public static IReadOnlyList<string> GoodPickLines => new global::_003C_003Ez__ReadOnlyArray<string>(new string[4]
	{
		Strings.Suggestions.OohGoodPick,
		Strings.Suggestions.ThatOnesMyFavouriteToo,
		Strings.Suggestions.GreatChoice,
		Strings.Suggestions.NiceILikeThatOne
	});

	public static SuggestionsTableJitter JitterFor(int slot)
	{
		return Jitter[(slot % Jitter.Count + Jitter.Count) % Jitter.Count];
	}

	public static double OpenHeaderHeight(double hardwareNotchHeight)
	{
		return hardwareNotchHeight + 12.0 + 38.0 + 12.0;
	}

	public static (double X, double Y, double Width, double Height) CardsRegion(double width, double height, double hardwareNotchHeight)
	{
		return (X: 96.0, Y: 120.0 + hardwareNotchHeight, Width: width - 192.0, Height: height - 200.0 - hardwareNotchHeight);
	}

	public static (double X, double Y) NotchPoint(double width, double islandTop = 0.0, double islandHeight = 16.0)
	{
		return (X: width / 2.0, Y: islandTop + islandHeight / 2.0);
	}

	public static bool CountsAsWaiting(SuggestionsTablePhase phase)
	{
		if ((uint)phase <= 2u)
		{
			return true;
		}
		return false;
	}

	public static string HeaderTitle(int waiting)
	{
		if (waiting != 0)
		{
			return Strings.Notch.ThingsICanTakeOffYourPlate(waiting);
		}
		return Strings.Suggestions.ThatsEverything;
	}

	public static string HeaderHint(bool noCardsLeft, int kept)
	{
		if (noCardsLeft)
		{
			if (kept <= 0)
			{
				return Strings.Suggestions.BackTomorrowWithMore;
			}
			return Strings.Suggestions.WatchTheNotchImStarting;
		}
		return Strings.Suggestions.HoverOneForThePlan;
	}

	public static string FinishLine(int kept)
	{
		return Strings.Suggestions.AllSetImOn(kept);
	}

	public static IReadOnlyList<string> HelloLines(int hour)
	{
		string[] array = new string[4]
		{
			Strings.Suggestions.PickOneIllDoTheRest,
			Strings.Suggestions.AnyOfTheseAndItsOff,
			Strings.Suggestions.GoOnPickAFavourite,
			Strings.Suggestions.TheseOnesGotMeExcited
		};
		string[] array2 = new string[4]
		{
			Strings.Suggestions.FreshThisMorningJustFor,
			Strings.Suggestions.IMadeTheseWhileYou,
			Strings.Suggestions.CoffeeFirstThenPickOne,
			Strings.Suggestions.YourMorningALittleLighter
		};
		if (hour >= 12)
		{
			return array;
		}
		string[] array3 = array2;
		string[] array4 = array;
		int num = 0;
		string[] array5 = new string[array3.Length + array4.Length];
		ReadOnlySpan<string> readOnlySpan = new ReadOnlySpan<string>(array3);
		readOnlySpan.CopyTo(new Span<string>(array5).Slice(num, readOnlySpan.Length));
		num += readOnlySpan.Length;
		ReadOnlySpan<string> readOnlySpan2 = new ReadOnlySpan<string>(array4);
		readOnlySpan2.CopyTo(new Span<string>(array5).Slice(num, readOnlySpan2.Length));
		num += readOnlySpan2.Length;
		return array5;
	}

	public static float HoverPaperGain(string sound)
	{
		if (!(sound == "photo-drop"))
		{
			return 0.13f;
		}
		return 0.09f;
	}

	public static double Rotation(SuggestionsTablePhase phase, int slot, bool isHovered, (double X, double Y)? drag, double? slipSide, bool reduceMotion)
	{
		double degrees = JitterFor(slot).Degrees;
		if (drag.HasValue)
		{
			return Math.Clamp(degrees * 0.4 + drag.GetValueOrDefault().X * 0.035, -14.0, 14.0);
		}
		if (isHovered && slipSide.HasValue)
		{
			double valueOrDefault = slipSide.GetValueOrDefault();
			return (0.0 - valueOrDefault) * 2.0;
		}
		switch (phase)
		{
		case SuggestionsTablePhase.InNotch:
		case SuggestionsTablePhase.FlyingIn:
			return reduceMotion ? degrees : ((double)((slot % 2 == 0) ? (-40) : 40));
		case SuggestionsTablePhase.Adjusting:
		case SuggestionsTablePhase.StampedOnIt:
			return 0.0;
		case SuggestionsTablePhase.Tossed:
			return degrees * 5.0 + (double)((slot % 2 == 0) ? (-40) : 40);
		default:
			return isHovered ? (degrees * 0.25) : degrees;
		}
	}

	public static double Scale(SuggestionsTablePhase phase, bool isHovered, bool isDragged, bool isFocused, bool reduceMotion)
	{
		if (isDragged)
		{
			return 1.07;
		}
		switch (phase)
		{
		case SuggestionsTablePhase.InNotch:
		case SuggestionsTablePhase.FlyingIn:
			return reduceMotion ? 1.0 : 0.14;
		case SuggestionsTablePhase.Adjusting:
			return 1.06;
		case SuggestionsTablePhase.StampedOnIt:
			return 1.05;
		case SuggestionsTablePhase.StampedNah:
		case SuggestionsTablePhase.Crumpling:
		case SuggestionsTablePhase.Binned:
			return 0.97;
		case SuggestionsTablePhase.Tossed:
			return 0.8;
		default:
			return (isFocused ? 1.12 : 1.0) * (isHovered ? 1.03 : 1.0);
		}
	}

	public static (double X, double Y) PhaseOffset(SuggestionsTablePhase phase, (double X, double Y) center, (double X, double Y) notchPoint, (double X, double Y)? tossDirection, bool isHovered, bool reduceMotion)
	{
		switch (phase)
		{
		case SuggestionsTablePhase.InNotch:
		case SuggestionsTablePhase.FlyingIn:
			return reduceMotion ? (X: 0.0, Y: 0.0) : (X: notchPoint.X - center.X, Y: notchPoint.Y - center.Y);
		case SuggestionsTablePhase.Tossed:
			return tossDirection ?? (0.0, 900.0);
		case SuggestionsTablePhase.Adjusting:
			return (X: 0.0, Y: -12.0);
		default:
		{
			(int, int) tuple = (isHovered ? (0, -6) : (0, 0));
			return (X: tuple.Item1, Y: tuple.Item2);
		}
		}
	}

	public static bool IsHidden(SuggestionsTablePhase phase, bool isHeaderOpen, bool isPuttingAway, bool reduceMotion)
	{
		if (phase != SuggestionsTablePhase.Tossed && !(phase == SuggestionsTablePhase.FlyingIn && reduceMotion))
		{
			if (phase == SuggestionsTablePhase.InNotch)
			{
				return !isHeaderOpen || isPuttingAway;
			}
			return false;
		}
		return true;
	}

	public static double ZIndex(SuggestionsTablePhase phase, bool isDragged, bool isHovered, bool isFocused)
	{
		if (phase == SuggestionsTablePhase.Binned || isDragged)
		{
			return 5.0;
		}
		bool flag = (uint)(phase - 2) <= 2u;
		return flag ? 3.0 : (isHovered ? 2.0 : (isFocused ? 1.5 : 1.0));
	}

	public static (double X, double Y) DefaultTossDirection(int slot)
	{
		return (X: (slot % 2 == 0) ? (-320) : 320, Y: 900.0);
	}

	public static (SuggestionsTableDragOutcome Outcome, (double X, double Y)? Throw) DragEnded((double X, double Y) translation, (double X, double Y) predicted, double droppedAtY)
	{
		double num = predicted.X - translation.X;
		double num2 = predicted.Y - translation.Y;
		double num3 = Math.Sqrt(num * num + num2 * num2);
		if (droppedAtY < 90.0)
		{
			return (Outcome: SuggestionsTableDragOutcome.DoIt, Throw: null);
		}
		if (num3 > 520.0)
		{
			double num4 = Math.Max(num3, 1.0);
			return (Outcome: SuggestionsTableDragOutcome.Nah, Throw: (num / num4 * 1100.0, num2 / num4 * 1100.0));
		}
		return (Outcome: SuggestionsTableDragOutcome.Stay, Throw: null);
	}

	public static (double Dx, double Dy) KeepOnScreen((double X, double Y, double Width, double Height) frame, double screenWidth, double screenHeight)
	{
		double item = 0.0;
		double item2 = 0.0;
		if (frame.X < 16.0)
		{
			item = 16.0 - frame.X;
		}
		else if (frame.X + frame.Width > screenWidth - 16.0)
		{
			item = screenWidth - 16.0 - (frame.X + frame.Width);
		}
		if (frame.Y < 80.0)
		{
			item2 = 80.0 - frame.Y;
		}
		else if (frame.Y + frame.Height > screenHeight - 16.0)
		{
			item2 = screenHeight - 16.0 - (frame.Y + frame.Height);
		}
		return (Dx: item, Dy: item2);
	}

	public static (double X, double Y) PredictedEnd((double X, double Y) translation, (double X, double Y) velocityPerSecond)
	{
		return (X: translation.X + velocityPerSecond.X * 0.499, Y: translation.Y + velocityPerSecond.Y * 0.499);
	}

	public static IReadOnlyList<string> PlanSteps(ProactiveSuggestionCard card)
	{
		IReadOnlyList<string> plan = card.Plan;
		if (plan != null && plan.Count > 0)
		{
			return plan;
		}
		List<string> list = (from p in (card.Outcome ?? "").Split(" · ")
			select p.Trim() into p
			where p.Length > 0
			select p).ToList();
		if (list.Count < 2)
		{
			return new List<string>();
		}
		return list;
	}

	public static string PlanResult(ProactiveSuggestionCard card)
	{
		string result = card.Result;
		if (result != null && result.Length > 0)
		{
			return result;
		}
		string text = (card.Outcome ?? "").Split(" · ").FirstOrDefault()?.Trim();
		if (text != null && text.Length > 0)
		{
			return text;
		}
		return Strings.Suggestions.DoneForYou;
	}

	public static string PlanResultWhere(ProactiveSuggestionCard card)
	{
		string resultWhere = card.ResultWhere;
		if (resultWhere != null && resultWhere.Length > 0)
		{
			return resultWhere;
		}
		if ((object)card.Routine != null)
		{
			return Strings.Suggestions.InYourChatEachRun;
		}
		return Strings.Suggestions.InYourChatWhenItsDone;
	}

	public static string PlanRoutineLine(ProactiveRoutine routine)
	{
		int clampedIntervalMinutes = routine.ClampedIntervalMinutes;
		if (clampedIntervalMinutes % 1440 != 0)
		{
			if (clampedIntervalMinutes % 60 != 0)
			{
				return Strings.Suggestions.AgainEveryMinutesOnItsOwn(clampedIntervalMinutes);
			}
			return Strings.Suggestions.AgainEveryHoursOnItsOwn(clampedIntervalMinutes / 60);
		}
		return Strings.Suggestions.AgainEveryDaysOnItsOwn(clampedIntervalMinutes / 1440);
	}

	public static string PlanAccessibilityLabel(ProactiveSuggestionCard card)
	{
		return Strings.Suggestions.ThePlanStepsYoullGet(string.Join(", ", PlanSteps(card)), PlanResult(card), PlanResultWhere(card));
	}

	public static SuggestionsTablePlanSlipPlacement PlaceSlip(Guid id, (double X, double Y) center, IReadOnlyList<(Guid Id, double X, double Y)> others, double cardWidth, double cardHeight, double slipWidth, double screenWidth)
	{
		double num = slipWidth - 22.0 + 18.0;
		List<(Guid Id, double X, double Y)> source = others.Where(((Guid Id, double X, double Y) o) => o.Id != id && Math.Abs(o.Y - center.Y) < cardHeight * 0.8).ToList();
		List<(Guid, double, double)> list = source.Where(((Guid Id, double X, double Y) o) => o.X > center.X).ToList();
		List<(Guid, double, double)> list2 = source.Where(((Guid Id, double X, double Y) o) => o.X < center.X).ToList();
		bool flag = screenWidth - (center.X + cardWidth / 2.0) - 12.0 >= num;
		bool flag2 = center.X - cardWidth / 2.0 - 12.0 >= num;
		double num2 = ((list.Count == 0 && flag) ? 1 : ((list2.Count == 0 && flag2) ? (-1) : ((center.X < screenWidth / 2.0) ? 1 : (-1))));
		Dictionary<Guid, double> dictionary = new Dictionary<Guid, double>();
		List<(Guid, double, double)> list3 = ((num2 > 0.0) ? list : list2);
		if (list3.Count > 0)
		{
			double num3 = Math.Abs(list3.MinBy<(Guid, double, double), double>(((Guid Id, double X, double Y) m) => Math.Abs(m.X - center.X)).Item2 - center.X) - cardWidth;
			double num4 = num - num3;
			if (num4 > 0.0)
			{
				(Guid, double, double) tuple = list3.MaxBy<(Guid, double, double), double>(((Guid Id, double X, double Y) m) => Math.Abs(m.X - center.X));
				double num5 = ((num2 > 0.0) ? (tuple.Item2 + cardWidth / 2.0 + num4) : (tuple.Item2 - cardWidth / 2.0 - num4));
				double num6 = 16.0 + cardHeight / 2.0 * Math.Sin(Math.PI / 30.0);
				double num7 = ((num2 > 0.0) ? (num5 - (screenWidth - num6)) : (num6 - num5));
				if (num7 > 0.0)
				{
					num4 -= num7;
				}
				foreach (var item in list3)
				{
					dictionary[item.Item1] = num2 * Math.Max(num4, 0.0);
				}
			}
		}
		return new SuggestionsTablePlanSlipPlacement(id, num2, dictionary);
	}

	public static ProactiveResolution? RecentDecision(IReadOnlyList<ProactiveHistoryEntry> history, string title, DateTimeOffset now)
	{
		return history.FirstOrDefault((ProactiveHistoryEntry e) => e.Title == title && e.DecidedAt > now - TimeSpan.FromSeconds(30L))?.Resolution;
	}

	public static string SocialCount(int count, CultureInfo? culture = null)
	{
		return count.ToString("N0", culture ?? CultureInfo.CurrentCulture);
	}

	public static string WalkthroughFact(IReadOnlyList<ProactiveSuggestionCard> cards)
	{
		string text = "[App] Their suggestion cards are spread on the screen like index cards on a desk. You'll talk them through it out loud, and as you mention a card you draw a box around it. Write four short spoken lines, warm and plain, like a friend, no dashes:\nstep(1): say(\"…\") one line, under 18 words, that opens: how many things you can take off their plate today.\nstep(2): say(\"N: …\") the card you'd start with, N its number below, under 20 words, why it matters to them.\nstep(3): say(\"N: …\") a second, different card, the same way.\nstep(4): say(\"…\") one line, under 14 words: they can do it, adjust it or toss it, and hover a card for your plan.\nAnswer with ONE ```js block: for each step, step(n) then exactly one say(\"…\"); nothing drawn, no tool calls.\n\nThe cards:";
		for (int i = 0; i < cards.Count; i++)
		{
			ProactiveSuggestionCard proactiveSuggestionCard = cards[i];
			text += $"\n{i + 1}. {proactiveSuggestionCard.Title}: {proactiveSuggestionCard.Description}";
			string result = proactiveSuggestionCard.Result;
			if (result != null)
			{
				text = text + " (you'll get: " + result + ")";
			}
			ProactiveRoutine routine = proactiveSuggestionCard.Routine;
			if ((object)routine != null)
			{
				text = text + " (" + routine.CadenceLabel.ToLowerInvariant() + ")";
			}
		}
		return text;
	}

	public static SuggestionsTableFavouritePick? ParsePick(string line, int cardCount)
	{
		int num = line.IndexOf(':');
		if (num < 0)
		{
			return null;
		}
		if (!int.TryParse(line.Substring(0, num).Trim().Trim('#'), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var result) || result < 1 || result > cardCount)
		{
			return null;
		}
		int num2 = num + 1;
		string text = line.Substring(num2, line.Length - num2).Trim();
		if (text.Length == 0 || text.Length > 120)
		{
			return null;
		}
		return new SuggestionsTableFavouritePick(result - 1, text);
	}

	public static IReadOnlyList<SuggestionsTableFavouritePick> FallbackPicks(IReadOnlyList<ProactiveSuggestionCard> cards)
	{
		return (from i in Enumerable.Range(0, cards.Count)
			orderby (cards[i].FinishesOnItsOwn != true) ? 1 : 0, i
			select i).Take(2).ToList().Select((int index, int position) => new SuggestionsTableFavouritePick(index, (position == 0) ? "This one's my favourite. I can finish the whole thing on my own." : "And this one. Say do it and it's off your plate."))
			.ToList();
	}

	public static IReadOnlyList<SuggestionsTableTourBeat> Beats(IReadOnlyDictionary<int, string>? written, IReadOnlyList<ProactiveSuggestionCard> cards)
	{
		List<SuggestionsTableTourBeat> list = new List<SuggestionsTableTourBeat>();
		for (int i = 1; i <= 4; i++)
		{
			if (written != null && written.TryGetValue(i, out string value))
			{
				string text = value.Trim();
				if (text != null && text.Length > 0)
				{
					SuggestionsTableFavouritePick suggestionsTableFavouritePick = ParsePick(text, cards.Count);
					list.Add(((object)suggestionsTableFavouritePick != null) ? new SuggestionsTableTourBeat(suggestionsTableFavouritePick.CardIndex, suggestionsTableFavouritePick.Why) : new SuggestionsTableTourBeat(null, text));
				}
			}
		}
		if (list.Count == 0)
		{
			list.Add(new SuggestionsTableTourBeat(null, $"I found {cards.Count} things I can take off your plate today."));
			list.AddRange(from p in FallbackPicks(cards)
				select new SuggestionsTableTourBeat(p.CardIndex, p.Why));
		}
		return list;
	}
}
