using System;
using System.Linq;
using HeyClicky.Contracts;

namespace HeyClicky.Core.Proactive;

public static class SuggestionCardWords
{
	public static string? GetsLine(ProactiveSuggestionCard card)
	{
		object obj = card.Gets;
		if (obj == null)
		{
			string result = card.Result;
			obj = ((result != null && result.Length <= 26) ? result : null);
		}
		string text = ((string)obj)?.Trim();
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		if (text.Split(' ')[0].Count(char.IsUpper) <= 1)
		{
			string text2 = text.Substring(0, 1).ToLowerInvariant();
			string text3 = text;
			text = text2 + text3.Substring(1, text3.Length - 1);
		}
		return text;
	}

	public static string? TimeLabel(ProactiveSuggestionCard card)
	{
		ProactiveRoutine routine = card.Routine;
		if ((object)routine != null)
		{
			int clampedIntervalMinutes = routine.ClampedIntervalMinutes;
			if (clampedIntervalMinutes % 1440 != 0)
			{
				if (clampedIntervalMinutes % 60 != 0)
				{
					return Strings.Suggestions.CardTimeEveryMinutes(clampedIntervalMinutes);
				}
				return Strings.Suggestions.CardTimeEveryHours(clampedIntervalMinutes / 60);
			}
			return Strings.Suggestions.CardTimeEveryDays(clampedIntervalMinutes / 1440);
		}
		int? minutes = card.Minutes;
		if (minutes.HasValue)
		{
			int valueOrDefault = minutes.GetValueOrDefault();
			if (valueOrDefault < 55)
			{
				return Strings.Suggestions.CardTimeMinutes(valueOrDefault);
			}
			return Strings.Suggestions.CardTimeOneHour;
		}
		return null;
	}

	public static (string Lead, string Remainder) SubtitleParts(string text)
	{
		int num = text.IndexOf(". ", StringComparison.Ordinal);
		if (num >= 0)
		{
			string item = text.Substring(0, num) + ".";
			int num2 = num + 2;
			return (Lead: item, Remainder: text.Substring(num2, text.Length - num2));
		}
		return (Lead: text, Remainder: "");
	}

	public static string CountLine(int count)
	{
		return Strings.Notch.ThingsICanTakeOffYourPlate(count);
	}
}
