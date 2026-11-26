using System;
using System.Linq;
using System.Text.RegularExpressions;

namespace HeyClicky;

public static class InsertedTextMatch
{
	public static (int Start, int Length)? Range(string earlierText, string fieldText, int? caret = null)
	{
		string[] array = earlierText.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
		if (array.Length == 0 || fieldText.Length == 0)
		{
			return null;
		}
		string text = string.Join("\\s+", array.Select((string word) => Regex.Replace(Regex.Replace(Regex.Escape(word), "['‘’]", "['‘’]"), "[\"“”]", "[\"“”]")));
		if (IsWordCharacter(array[0][0]))
		{
			text = "(?<![\\p{L}\\p{N}_])" + text;
		}
		string obj = array[^1];
		if (IsWordCharacter(obj[obj.Length - 1]))
		{
			text += "(?![\\p{L}\\p{N}_])";
		}
		try
		{
			MatchCollection matchCollection = Regex.Matches(fieldText, text, RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1L));
			if (matchCollection.Count == 0)
			{
				return null;
			}
			int at;
			if (caret.HasValue)
			{
				at = caret.GetValueOrDefault();
				if (matchCollection.Count != 1)
				{
					Match match = matchCollection[matchCollection.Count - 1];
					for (int num = matchCollection.Count - 2; num >= 0; num--)
					{
						if (Distance(matchCollection[num]) < Distance(match))
						{
							match = matchCollection[num];
						}
					}
					return (match.Index, match.Length);
				}
			}
			return (matchCollection[matchCollection.Count - 1].Index, matchCollection[matchCollection.Count - 1].Length);
			int Distance(Match match2)
			{
				int num2 = match2.Index + match2.Length;
				if (at >= match2.Index && at <= num2)
				{
					return 0;
				}
				return Math.Min(Math.Abs(at - match2.Index), Math.Abs(at - num2));
			}
		}
		catch (RegexMatchTimeoutException)
		{
			return null;
		}
		catch (ArgumentException)
		{
			return null;
		}
	}

	private static bool IsWordCharacter(char character)
	{
		if (!char.IsLetterOrDigit(character))
		{
			return character == '_';
		}
		return true;
	}

	public static bool IsWholeField(string earlierText, string fieldText)
	{
		(int, int)? tuple = Range(earlierText, fieldText);
		if (tuple.HasValue)
		{
			(int, int) valueOrDefault = tuple.GetValueOrDefault();
			return IsWholeField(valueOrDefault, fieldText);
		}
		return false;
	}

	public static bool IsWholeField((int Start, int Length) range, string fieldText)
	{
		if (range.Start < 0 || range.Length < 0 || range.Start + range.Length > fieldText.Length)
		{
			return false;
		}
		string text = fieldText.Substring(0, range.Start);
		int num = range.Start + range.Length;
		return string.IsNullOrWhiteSpace(text + fieldText.Substring(num, fieldText.Length - num));
	}

	public static bool ShowsReplacement(string fieldText, string earlierText, string newText, string? fieldTextBefore = null)
	{
		if (fieldTextBefore != null)
		{
			int num = Occurrences(earlierText, newText);
			int num2 = Occurrences(newText, earlierText);
			if (Occurrences(newText, fieldText) >= Occurrences(newText, fieldTextBefore) - num2 + 1)
			{
				return Occurrences(earlierText, fieldText) <= Occurrences(earlierText, fieldTextBefore) - 1 + num;
			}
			return false;
		}
		if (!Range(newText, fieldText).HasValue)
		{
			return false;
		}
		if (Range(earlierText, newText).HasValue)
		{
			return Occurrences(earlierText, fieldText) <= Occurrences(earlierText, newText);
		}
		return !Range(earlierText, fieldText).HasValue;
	}

	private static int Occurrences(string text, string fieldText)
	{
		int num = 0;
		string text2 = fieldText;
		while (true)
		{
			(int, int)? tuple = Range(text, text2);
			if (!tuple.HasValue)
			{
				break;
			}
			(int, int) valueOrDefault = tuple.GetValueOrDefault();
			num++;
			text2 = text2.Substring(0, valueOrDefault.Item1);
		}
		return num;
	}
}
