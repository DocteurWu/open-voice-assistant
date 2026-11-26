using System;

namespace HeyClicky.Contracts;

public static class PluralRules
{
	public static string Category(long number, string language)
	{
		long num = Math.Abs(number);
		long num2 = num % 10;
		long num3 = num % 100;
		switch (language.Split('-')[0])
		{
		case "ja":
		case "ko":
		case "zh":
		case "id":
			return "other";
		case "fr":
		case "pt":
		case "hi":
			if (num > 1)
			{
				return "other";
			}
			return "one";
		case "ru":
			if (num2 == 1 && num3 != 11)
			{
				return "one";
			}
			if (num2 >= 2 && num2 <= 4 && (num3 < 12 || num3 > 14))
			{
				return "few";
			}
			return "many";
		case "pl":
			if (num == 1)
			{
				return "one";
			}
			if (num2 >= 2 && num2 <= 4 && (num3 < 12 || num3 > 14))
			{
				return "few";
			}
			return "many";
		case "ar":
			switch (num)
			{
			case 0L:
				return "zero";
			case 1L:
				return "one";
			case 2L:
				return "two";
			default:
				if (num3 >= 3 && num3 <= 10)
				{
					return "few";
				}
				if (num3 >= 11 && num3 <= 99)
				{
					return "many";
				}
				return "other";
			}
		case "he":
			return num switch
			{
				1L => "one", 
				2L => "two", 
				_ => "other", 
			};
		default:
			if (num != 1)
			{
				return "other";
			}
			return "one";
		}
	}
}
