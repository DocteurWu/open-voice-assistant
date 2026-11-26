using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace HeyClicky.Core.Proactive;

public static class SuggestionsFeedbackStore
{
	public const int MaximumEntries = 14;

	public static readonly TimeSpan WireWindow = TimeSpan.FromDays(14);

	public const int MaximumWireEntries = 5;

	public const int MaximumCommentCharacters = 500;

	public static IReadOnlyList<SuggestionsFeedbackEntry> Entries(SuggestionsFeedbackState state)
	{
		return state.Entries.OrderByDescending((SuggestionsFeedbackEntry e) => e.RatedAt).ToList();
	}

	public static bool NoteBatchesOnHand(SuggestionsFeedbackState state, IEnumerable<ProactiveSuggestionCard> cards)
	{
		List<DateTimeOffset> list = (from c in cards
			where c.CheckReason != ProactiveCheckReason.Conversation
			select c.CreatedAt).ToList();
		if (list.Count == 0)
		{
			return false;
		}
		long num = list.Max().ToUnixTimeSeconds();
		if (num <= state.LatestBatch)
		{
			return false;
		}
		state.LatestBatch = num;
		return true;
	}

	public static bool IsDue(SuggestionsFeedbackState state, string localDay)
	{
		if (state.AskedDay == localDay)
		{
			return false;
		}
		if (state.LatestBatch <= 0)
		{
			return true;
		}
		return state.AskedBatch != state.LatestBatch;
	}

	public static void NoteAsked(SuggestionsFeedbackState state, string localDay)
	{
		state.AskedDay = localDay;
		if (state.LatestBatch > 0)
		{
			state.AskedBatch = state.LatestBatch;
		}
	}

	public static void Record(SuggestionsFeedbackState state, SuggestionsFeedbackRating rating, string localDay, DateTimeOffset now)
	{
		List<SuggestionsFeedbackEntry> list = (from e in Entries(state)
			where e.LocalDay != localDay
			select e).ToList();
		list.Insert(0, new SuggestionsFeedbackEntry(localDay, rating, null, now));
		Persist(state, list);
	}

	public static bool RecordComment(SuggestionsFeedbackState state, string comment, string localDay)
	{
		string text = comment.Trim();
		if (text.Length == 0)
		{
			return false;
		}
		List<SuggestionsFeedbackEntry> list = Entries(state).ToList();
		int num = list.FindIndex((SuggestionsFeedbackEntry e) => e.LocalDay == localDay);
		if (num < 0)
		{
			return false;
		}
		StringInfo stringInfo = new StringInfo(text);
		list[num] = list[num]with
		{
			Comment = ((stringInfo.LengthInTextElements > 500) ? stringInfo.SubstringByTextElements(0, 500) : text)
		};
		Persist(state, list);
		return true;
	}

	public static IReadOnlyList<SuggestionsFeedbackEntry> WireEntries(SuggestionsFeedbackState state, DateTimeOffset now)
	{
		DateTimeOffset oldestAllowed = now - WireWindow;
		return (from e in Entries(state)
			where e.RatedAt > oldestAllowed
			select e).Take(5).ToList();
	}

	private static void Persist(SuggestionsFeedbackState state, List<SuggestionsFeedbackEntry> entries)
	{
		state.Entries = entries.Take(14).ToList();
	}
}
