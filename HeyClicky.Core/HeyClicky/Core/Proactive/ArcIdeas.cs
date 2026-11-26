using System;
using System.Collections.Generic;
using System.Linq;

namespace HeyClicky.Core.Proactive;

public static class ArcIdeas
{
	public const string Key = "ideas:today";

	public static bool IsKey(string? key)
	{
		return key == "ideas:today";
	}

	public static IReadOnlyList<ProactiveSuggestionCard> Visible(IReadOnlyList<ProactiveSuggestionCard> cards, IReadOnlySet<string> closedCardIds, DateTimeOffset now)
	{
		List<ProactiveSuggestionCard> list = cards.Where((ProactiveSuggestionCard c) => !c.IsExpired(now)).ToList();
		if (list.Count > 0 && list.All((ProactiveSuggestionCard c) => closedCardIds.Contains(c.Id.ToString("D"))))
		{
			return Array.Empty<ProactiveSuggestionCard>();
		}
		return list;
	}
}
