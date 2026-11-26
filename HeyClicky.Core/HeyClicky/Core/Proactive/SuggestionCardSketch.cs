using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using HeyClicky.Contracts;

namespace HeyClicky.Core.Proactive;

public sealed record SuggestionCardSketch(SuggestionCardSketch.Kinds Kind, IReadOnlyList<string> Words, int Seed)
{
	public enum Kinds
	{
		Sheets,
		Tag,
		Binoculars,
		Slide,
		Screen,
		Button,
		Calendar,
		Envelope,
		House,
		Play,
		Cards,
		Receipt,
		Magnifier,
		Chart,
		People,
		Checklist,
		Gift,
		Pin,
		Bubbles,
		Cancel
	}

	public IReadOnlyList<SuggestionCardDrawnShape> Custom { get; set; } = Array.Empty<SuggestionCardDrawnShape>();

	public string WashHex => Washes[Seed % Washes.Length];

	private static readonly string[] Washes = new string[7] { "#D7E5FF", "#FEEEC7", "#D3F0DC", "#E3DEFF", "#FFDDC9", "#FFC7E1", "#EEE3CF" };

	public string Word(int index)
	{
		if (index >= Words.Count)
		{
			return "";
		}
		return Words[index];
	}

	public static int SeedFor(string title)
	{
		int num = 0;
		foreach (Rune item in title.EnumerateRunes())
		{
			num = (num + item.Value) % 100003;
		}
		return num;
	}

	public static SuggestionCardSketch ForCard(ProactiveSuggestionCard card)
	{
		int seed = SeedFor(card.Title);
		string sketch = card.Sketch;
		SuggestionCardSketch suggestionCardSketch = ((sketch != null) ? Parse(sketch, seed) : null) ?? Inferred(card, seed);
		string drawing = card.Drawing;
		if (drawing != null)
		{
			List<SuggestionCardDrawnShape> list = (from shape in SuggestionCardDrawnShape.Parse(drawing)
				where shape.IsDrawable
				select shape).ToList();
			if (list.Count >= 2)
			{
				suggestionCardSketch = suggestionCardSketch with
				{
					Custom = list
				};
			}
		}
		return suggestionCardSketch;
	}

	public static SuggestionCardSketch? Parse(string text, int seed)
	{
		string[] array = text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
		if (array.Length == 0 || !TryKind(array[0], out var kind))
		{
			return null;
		}
		return new SuggestionCardSketch(kind, array.Skip(1).Take(2).ToList(), seed);
	}

	private static bool TryKind(string word, out Kinds kind)
	{
		Kinds[] values = Enum.GetValues<Kinds>();
		for (int i = 0; i < values.Length; i++)
		{
			Kinds kinds = values[i];
			if (string.Equals(kinds.ToString(), word, StringComparison.OrdinalIgnoreCase))
			{
				kind = kinds;
				return true;
			}
		}
		kind = Kinds.Sheets;
		return false;
	}

	public static SuggestionCardSketch Inferred(ProactiveSuggestionCard card, int seed)
	{
		string title = card.Title;
		string text = FirstMatch("(?<![$£€\\d])\\d{1,3}(?![\\d%])", title) ?? "";
		string text2 = FirstMatch("[$£€]\\d[\\d,.]*", title) ?? "";
		string[] skipped = new string[8] { "a", "an", "the", "your", "my", "every", "all", "one" };
		string text3 = (from w in (card.Gets ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries)
			select w.ToLowerInvariant()).FirstOrDefault((string w) => !skipped.Contains(w) && w.Length >= 2);
		string text4 = ((text3 != null && text3.Length <= 6) ? text3 : "");
		string text5 = title.ToLowerInvariant();
		if ((object)card.Routine != null && (text5.Contains("watch") || text5.Contains("every")))
		{
			return new SuggestionCardSketch(Kinds.Binoculars, new _003C_003Ez__ReadOnlySingleElementList<string>(text), seed);
		}
		(Kinds, string[]) tuple;
		switch (card.ResultKind)
		{
		case "receipt":
			tuple = (Kinds.Receipt, new string[2] { text2, "" });
			break;
		case "chart":
			tuple = (Kinds.Chart, new string[2]
			{
				Strings.Suggestions.SketchUp,
				FirstMatch("[+-]?\\d+%", title) ?? text
			});
			break;
		case "sheet":
		case "list":
			tuple = (Kinds.Checklist, new string[1] { text });
			break;
		case "email":
			tuple = (Kinds.Envelope, new string[1] { text });
			break;
		case "message":
			tuple = (Kinds.Bubbles, new string[1] { text });
			break;
		case "page":
			tuple = (Kinds.Screen, new string[2]
			{
				Strings.Suggestions.SketchNew,
				text4
			});
			break;
		case "document":
		case "pdf":
			tuple = (Kinds.Sheets, new string[2] { "", "" });
			break;
		default:
		{
			if (text2.Length > 0)
			{
				tuple = (Kinds.Tag, new string[2] { text2, "" });
				break;
			}
			if ((object)card.Routine != null)
			{
				tuple = (Kinds.Binoculars, new string[1] { text });
				break;
			}
			(Kinds, string[])? tuple2 = PictureFromTitleWords(text5, text);
			if (tuple2.HasValue)
			{
				(Kinds, string[]) valueOrDefault = tuple2.GetValueOrDefault();
				tuple = valueOrDefault;
			}
			else
			{
				tuple = (Kinds.Sheets, new string[2] { "", "" });
			}
			break;
		}
		}
		var (kind, words) = tuple;
		return new SuggestionCardSketch(kind, words, seed);
	}

	private static (Kinds, string[])? PictureFromTitleWords(string title, string count)
	{
		(string[], Kinds, string[])[] array = new(string[], Kinds, string[])[14]
		{
			(new string[5] { "interview", "quiz", "practice", "flashcard", "rehearse" }, Kinds.Cards, new string[2] { "Q", count }),
			(new string[4] { "video", "youtube", "episode", "podcast" }, Kinds.Play, new string[1] { "" }),
			(new string[4] { "pitch", "deck", "slides", "presentation" }, Kinds.Slide, new string[1] { "" }),
			(new string[5] { "website", "landing page", "web page", "site", "portfolio" }, Kinds.Screen, new string[2]
			{
				Strings.Suggestions.SketchNew,
				""
			}),
			(new string[5] { "email", "inbox", "newsletter", "reply", "replies" }, Kinds.Envelope, new string[1] { count }),
			(new string[6] { "call", "meeting", "book ", "booking", "schedule", "calendar" }, Kinds.Calendar, new string[2] { "", "" }),
			(new string[5] { "trip", "travel", "flight", "visit", "itinerary" }, Kinds.Pin, new string[1] { "" }),
			(new string[4] { "gift", "birthday", "party", "wedding" }, Kinds.Gift, new string[1] { "" }),
			(new string[4] { "apartment", "house", "home ", "rent" }, Kinds.House, new string[1] { "" }),
			(new string[6] { "track", "watch", "every morning", "every day", "daily", "openings" }, Kinds.Binoculars, new string[1] { count }),
			(new string[7] { "leads", "people", "recruiter", "hiring manager", "customers", "investors", "contacts" }, Kinds.People, new string[1] { count }),
			(new string[8] { "postings", "jobs", "roles", "sheet", "spreadsheet", "list", "steps", "plan" }, Kinds.Checklist, new string[1] { count }),
			(new string[4] { "price", "deal", "cheapest", "save money" }, Kinds.Tag, new string[2] { "", "" }),
			(new string[8] { "find", "read", "research", "gaps", "what ", "why ", "ideas", "compare" }, Kinds.Magnifier, new string[1] { "" })
		};
		for (int i = 0; i < array.Length; i++)
		{
			(string[], Kinds, string[]) tuple = array[i];
			if (tuple.Item1.Any(title.Contains))
			{
				return (tuple.Item2, tuple.Item3);
			}
		}
		return null;
	}

	private static string? FirstMatch(string pattern, string text)
	{
		Match match = Regex.Match(text, pattern);
		if (!match.Success)
		{
			return null;
		}
		return match.Value;
	}

	[CompilerGenerated]
	private SuggestionCardSketch(SuggestionCardSketch original)
	{
		Kind = original.Kind;
		Words = original.Words;
		Seed = original.Seed;
		Custom = original.Custom;
	}
}
