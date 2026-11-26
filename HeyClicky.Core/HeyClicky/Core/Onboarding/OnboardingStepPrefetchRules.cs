using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace HeyClicky.Core.Onboarding;

public static class OnboardingStepPrefetchRules
{
	public sealed record SayHiName(string FirstName, string FullName);

	public const string DrawStepWords = "Show me how you'd help me";

	public const double SameScreenChangedPixelTolerance = 0.03;

	private static readonly HashSet<string> DrawStepVocabulary = new HashSet<string>
	{
		"show", "me", "how", "you", "youd", "would", "could", "can", "will", "help",
		"us", "what", "do", "i", "hey", "hi", "clicky", "heyclicky", "please", "okay",
		"ok", "so", "um", "uh", "hmm", "well", "just", "now", "go", "ahead",
		"alright", "all", "right", "yeah", "yes", "sure", "then", "the", "to", "it"
	};

	public const int DrawStepAllowedOtherWords = 2;

	private static readonly HashSet<string> SayHiVocabulary = new HashSet<string>
	{
		"hi", "hey", "hello", "heya", "hiya", "howdy", "yo", "sup", "greetings", "there",
		"clicky", "heyclicky", "my", "name", "names", "is", "im", "i", "am", "its",
		"it", "this", "here", "call", "me", "you", "can", "nice", "to", "meet",
		"good", "morning", "afternoon", "evening", "how", "are", "doing", "whats", "up", "okay",
		"ok", "so", "um", "uh", "hmm", "well", "and", "oh", "the", "a",
		"just"
	};

	public const int SayHiAllowedOtherWords = 1;

	public const int SayHiNearNameMinimumLetters = 4;

	private static readonly HashSet<string> IntroductionOpeners = new HashSet<string>
	{
		"hi", "hey", "hello", "heya", "hiya", "howdy", "yo", "sup", "greetings", "there",
		"clicky", "heyclicky", "um", "uh", "hmm", "so", "well", "oh", "okay", "ok",
		"good", "morning", "afternoon", "evening"
	};

	private static readonly HashSet<string> IntroductionClosers = new HashSet<string>(SayHiVocabulary) { "today", "buddy", "friend", "thanks", "thank" };

	private static readonly (string[] Words, bool NameMustBeCapitalized)[] IntroductionPhrases = new(string[], bool)[8]
	{
		(new string[3] { "my", "name", "is" }, false),
		(new string[2] { "my", "names" }, false),
		(new string[1] { "names" }, false),
		(new string[2] { "call", "me" }, false),
		(new string[2] { "i", "am" }, true),
		(new string[1] { "im" }, true),
		(new string[1] { "its" }, true),
		(new string[2] { "this", "is" }, true)
	};

	public static bool WordsAskForTheDrawStep(string words)
	{
		List<string> list = FoldedTokens(words);
		if (!list.Contains("show") && !list.Contains("help"))
		{
			return false;
		}
		return list.Count((string token) => !DrawStepVocabulary.Contains(token)) <= 2;
	}

	internal static List<string> Tokens(string words)
	{
		return SplitIntoWords(words.ToLowerInvariant());
	}

	internal static List<string> CasedTokens(string words)
	{
		return SplitIntoWords(words);
	}

	private static List<string> SplitIntoWords(string text)
	{
		string text2 = text.Replace("'", "").Replace("’", "");
		List<string> list = new List<string>();
		StringBuilder stringBuilder = new StringBuilder();
		string text3 = text2;
		foreach (char c in text3)
		{
			if (char.IsLetter(c) || IsCombiningMark(c))
			{
				stringBuilder.Append(c);
				continue;
			}
			if (stringBuilder.Length > 0)
			{
				list.Add(stringBuilder.ToString());
			}
			stringBuilder.Clear();
		}
		if (stringBuilder.Length > 0)
		{
			list.Add(stringBuilder.ToString());
		}
		return list;
	}

	private static bool IsCombiningMark(char character)
	{
		UnicodeCategory unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(character);
		if ((uint)(unicodeCategory - 5) <= 2u)
		{
			return true;
		}
		return false;
	}

	public static SayHiName? SayHiNameFor(string? accountDisplayName, string? pcAccountName)
	{
		if (!string.IsNullOrWhiteSpace(accountDisplayName))
		{
			string text = accountDisplayName.Trim();
			return new SayHiName(text.Split(' ')[0], text);
		}
		if (string.IsNullOrWhiteSpace(pcAccountName))
		{
			return null;
		}
		string text2 = char.ToUpperInvariant(pcAccountName[0]) + pcAccountName.Substring(1, pcAccountName.Length - 1);
		return new SayHiName(text2, text2);
	}

	public static string SayHiWords(string firstName)
	{
		return "My name is " + firstName;
	}

	public static string? SayHiNameToken(string firstName)
	{
		return FoldedTokens(firstName).FirstOrDefault();
	}

	public static bool WordsSayHi(string words, string firstName, string fullName)
	{
		string name = SayHiNameToken(firstName);
		if (name == null)
		{
			return false;
		}
		List<string> source = FoldedTokens(words);
		if (source.Any(IsTheirName))
		{
			HashSet<string> allowed = new HashSet<string>(SayHiVocabulary);
			allowed.UnionWith(FoldedTokens(fullName));
			return source.Count((string token) => !allowed.Contains(token) && !IsTheirName(token)) <= 1;
		}
		return IsSelfIntroduction(words);
		bool IsTheirName(string token)
		{
			if (!(token == name))
			{
				if (name.Length >= 4)
				{
					return IsWithinOneEdit(token, name);
				}
				return false;
			}
			return true;
		}
	}

	internal static bool IsSelfIntroduction(string words)
	{
		List<string> list = CasedTokens(words);
		List<string> list2 = list.Select((string token) => FoldedTokens(token).FirstOrDefault() ?? "").ToList();
		int num;
		for (num = 0; num < list2.Count && IntroductionOpeners.Contains(list2[num]); num++)
		{
		}
		int num2 = list2.Count;
		while (num2 > num && IntroductionClosers.Contains(list2[num2 - 1]))
		{
			num2--;
		}
		(string[], bool)[] introductionPhrases = IntroductionPhrases;
		for (int num3 = 0; num3 < introductionPhrases.Length; num3++)
		{
			(string[], bool) tuple = introductionPhrases[num3];
			string[] item = tuple.Item1;
			bool item2 = tuple.Item2;
			int num4 = num + item.Length;
			if (num4 > num2 || !list2.Skip(num).Take(item.Length).SequenceEqual(item))
			{
				continue;
			}
			int num5 = num2 - num4;
			if ((num5 < 1 || num5 > 3) ? true : false)
			{
				return false;
			}
			if (item2)
			{
				char c = list[num4][0];
				if (char.ToUpperInvariant(c) != char.ToLowerInvariant(c) && !char.IsUpper(c))
				{
					return false;
				}
			}
			return true;
		}
		return false;
	}

	internal static List<string> FoldedTokens(string words)
	{
		string text;
		try
		{
			text = words.ToLowerInvariant().Normalize(NormalizationForm.FormD);
		}
		catch (ArgumentException)
		{
			text = words.ToLowerInvariant();
		}
		StringBuilder stringBuilder = new StringBuilder(text.Length);
		string text2 = text;
		foreach (char c in text2)
		{
			if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
			{
				stringBuilder.Append(c);
			}
		}
		return Tokens(stringBuilder.ToString());
	}

	internal static bool IsWithinOneEdit(string first, string second)
	{
		if (first == second)
		{
			return true;
		}
		if (Math.Abs(first.Length - second.Length) > 1)
		{
			return false;
		}
		string text = ((first.Length <= second.Length) ? first : second);
		string text2 = (((object)text == first) ? second : first);
		int num = 0;
		int num2 = 0;
		bool flag = false;
		while (num < text.Length && num2 < text2.Length)
		{
			if (text[num] == text2[num2])
			{
				num++;
				num2++;
				continue;
			}
			if (flag)
			{
				return false;
			}
			flag = true;
			if (text.Length == text2.Length)
			{
				num++;
			}
			num2++;
		}
		return true;
	}
}
