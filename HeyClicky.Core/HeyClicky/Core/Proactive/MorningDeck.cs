using System;
using System.Collections.Generic;
using System.Linq;
using HeyClicky.Contracts;

namespace HeyClicky.Core.Proactive;

public static class MorningDeck
{
	public readonly record struct Placement(double X, double Y, double Degrees, double Scale, double Opacity, double Brightness, int Z);

	public const int MaximumCards = 7;

	public static readonly TimeSpan SecondsPerCard = TimeSpan.FromSeconds(2.8);

	public static IReadOnlyList<ProactiveSuggestionCard> Cards(MorningSuggestionsNotice? notice, IReadOnlyList<ProactiveSuggestionCard> queued, IReadOnlyList<ProactiveSuggestionCard> visible, DateTimeOffset now)
	{
		List<ProactiveSuggestionCard> list = (((object)notice == null) ? new List<ProactiveSuggestionCard>() : queued.Where((ProactiveSuggestionCard c) => notice.CardIds.Contains(c.Id) && !c.IsExpired(now)).ToList());
		return ((list.Count == 0) ? visible.Where((ProactiveSuggestionCard c) => !c.IsExpired(now)).ToList() : list).Take(7).ToList();
	}

	public static string HeaderLine(int count)
	{
		return Strings.Notch.ThingsICanTakeOffYourPlate(count);
	}

	public static string Weekday(DateTime local)
	{
		return local.ToString("dddd", Loc.Culture).ToUpperInvariant();
	}

	public static string SeeAllTitle(int count)
	{
		return Strings.Notch.SeeAllIdeas(count);
	}

	public static Placement PlacementOf(int index, int frontIndex, int count)
	{
		if (count <= 0)
		{
			return new Placement(0.0, 0.0, 0.0, 1.0, 1.0, 0.0, 3);
		}
		int num = ((index - frontIndex) % count + count) % count;
		switch (num)
		{
		case 0:
			return new Placement(0.0, 0.0, 0.0, 1.0, 1.0, 0.0, 3);
		case 1:
			return new Placement(150.0, 12.0, 10.0, 0.78, 1.0, -0.12, 2);
		default:
			if (num == count - 1)
			{
				return new Placement(-150.0, 12.0, -10.0, 0.78, 1.0, -0.12, 2);
			}
			if (num == 2)
			{
				return new Placement(176.0, 20.0, 14.0, 0.68, 0.0, 0.0, 1);
			}
			return new Placement(-176.0, 20.0, -14.0, 0.68, 0.0, 0.0, 1);
		}
	}

	public static int Stepped(int frontIndex, int delta, int count)
	{
		if (count > 1)
		{
			return ((frontIndex + delta) % count + count) % count;
		}
		return frontIndex;
	}
}
