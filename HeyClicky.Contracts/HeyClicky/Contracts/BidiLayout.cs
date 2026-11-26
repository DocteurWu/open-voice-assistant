using System;
using System.Collections.Generic;

namespace HeyClicky.Contracts;

public static class BidiLayout
{
	public static bool IsRightToLeftCharacter(int codepoint)
	{
		if (codepoint >= 67584)
		{
			if (codepoint >= 124928)
			{
				if (codepoint <= 126975)
				{
					goto IL_0058;
				}
			}
			else if (codepoint <= 69631)
			{
				goto IL_0058;
			}
		}
		else if (codepoint >= 64285)
		{
			if (codepoint >= 65136)
			{
				if (codepoint <= 65279)
				{
					goto IL_0058;
				}
			}
			else if (codepoint <= 65023)
			{
				goto IL_0058;
			}
		}
		else if (codepoint >= 1424 && codepoint <= 2303)
		{
			goto IL_0058;
		}
		return false;
		IL_0058:
		return true;
	}

	public static bool ContainsRightToLeft(string text)
	{
		for (int i = 0; i < text.Length; i++)
		{
			if (IsRightToLeftCharacter((char.IsHighSurrogate(text[i]) && i + 1 < text.Length && char.IsLowSurrogate(text[i + 1])) ? char.ConvertToUtf32(text[i], text[++i]) : text[i]))
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsRightToLeftParagraph(string text)
	{
		for (int i = 0; i < text.Length; i++)
		{
			int num = ((char.IsHighSurrogate(text[i]) && i + 1 < text.Length && char.IsLowSurrogate(text[i + 1])) ? char.ConvertToUtf32(text[i], text[++i]) : text[i]);
			if (num == 8207 || IsRightToLeftCharacter(num))
			{
				return true;
			}
			if (num <= 65535 && char.IsLetter((char)num))
			{
				return false;
			}
			if (num > 65535 && char.IsLetter(char.ConvertFromUtf32(num), 0))
			{
				return false;
			}
		}
		return false;
	}

	public static int[] VisualOrder(IReadOnlyList<int> levels)
	{
		int[] array = new int[levels.Count];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = i;
		}
		if (array.Length == 0)
		{
			return array;
		}
		int num = 0;
		int num2 = int.MaxValue;
		foreach (int level in levels)
		{
			num = Math.Max(num, level);
			if ((level & 1) == 1)
			{
				num2 = Math.Min(num2, level);
			}
		}
		for (int num3 = num; num3 >= num2; num3--)
		{
			int num4 = 0;
			while (num4 < array.Length)
			{
				if (levels[array[num4]] < num3)
				{
					num4++;
					continue;
				}
				int j;
				for (j = num4; j + 1 < array.Length && levels[array[j + 1]] >= num3; j++)
				{
				}
				Array.Reverse(array, num4, j - num4 + 1);
				num4 = j + 1;
			}
		}
		return array;
	}
}
