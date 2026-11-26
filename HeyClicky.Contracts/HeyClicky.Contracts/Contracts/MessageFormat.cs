using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace HeyClicky.Contracts;

public static class MessageFormat
{
	public static string Format(string pattern, IReadOnlyDictionary<string, object?> values, string language)
	{
		int i = 0;
		return Message(pattern, ref i, values, language, nested: false, null);
	}

	public static string Words(object? value)
	{
		object obj;
		if (!(value is IFormattable formattable))
		{
			obj = value?.ToString();
			if (obj == null)
			{
				return "";
			}
		}
		else
		{
			obj = formattable.ToString(null, CultureInfo.CurrentCulture);
		}
		return (string)obj;
	}

	private static long? Number(object? value)
	{
		if (!(value is int num))
		{
			if (!(value is long value2))
			{
				if (!(value is short num2))
				{
					if (!(value is byte b))
					{
						if (!(value is uint num3))
						{
							if (!(value is ulong value3))
							{
								if (value is string s && long.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
								{
									return result;
								}
								return null;
							}
							return (long)value3;
						}
						return num3;
					}
					return b;
				}
				return num2;
			}
			return value2;
		}
		return num;
	}

	private static string Message(string c, ref int i, IReadOnlyDictionary<string, object?> values, string language, bool nested, string? pound)
	{
		StringBuilder stringBuilder = new StringBuilder();
		while (i < c.Length)
		{
			char c2 = c[i];
			if (c2 == '\'')
			{
				if (i + 1 < c.Length && c[i + 1] == '\'')
				{
					stringBuilder.Append('\'');
					i += 2;
				}
				else if (i + 1 < c.Length && (c[i + 1] == '{' || c[i + 1] == '}' || (pound != null && c[i + 1] == '#')))
				{
					i++;
					while (i < c.Length)
					{
						if (c[i] == '\'')
						{
							if (i + 1 >= c.Length || c[i + 1] != '\'')
							{
								i++;
								break;
							}
							stringBuilder.Append('\'');
							i += 2;
						}
						else
						{
							stringBuilder.Append(c[i]);
							i++;
						}
					}
				}
				else
				{
					stringBuilder.Append(c2);
					i++;
				}
			}
			else
			{
				if (c2 == '}' && nested)
				{
					return stringBuilder.ToString();
				}
				if (c2 == '#' && pound != null)
				{
					stringBuilder.Append(pound);
					i++;
				}
				else if (c2 == '{')
				{
					i++;
					stringBuilder.Append(Argument(c, ref i, values, language));
				}
				else
				{
					stringBuilder.Append(c2);
					i++;
				}
			}
		}
		return stringBuilder.ToString();
	}

	private static void SkipSpace(string c, ref int i)
	{
		while (i < c.Length && char.IsWhiteSpace(c[i]))
		{
			i++;
		}
	}

	private static string Word(string c, ref int i)
	{
		SkipSpace(c, ref i);
		int num = i;
		while (i < c.Length && !char.IsWhiteSpace(c[i]) && c[i] != ',' && c[i] != '}' && c[i] != '{')
		{
			i++;
		}
		int num2 = num;
		string result = c.Substring(num2, i - num2);
		SkipSpace(c, ref i);
		return result;
	}

	private static string Argument(string c, ref int i, IReadOnlyDictionary<string, object?> values, string language)
	{
		string text = Word(c, ref i);
		object value;
		bool flag = values.TryGetValue(text, out value);
		if (i < c.Length && c[i] == '}')
		{
			i++;
			if (!flag)
			{
				return "{" + text + "}";
			}
			return Words(value);
		}
		if (i >= c.Length || c[i] != ',')
		{
			if (!flag)
			{
				return "";
			}
			return Words(value);
		}
		i++;
		string text2 = Word(c, ref i);
		if (i < c.Length && c[i] == ',')
		{
			i++;
		}
		if (text2 != "plural" && text2 != "select")
		{
			int num = 1;
			while (i < c.Length && num > 0)
			{
				if (c[i] == '{')
				{
					num++;
				}
				else if (c[i] == '}')
				{
					num--;
				}
				i++;
			}
			return Words(value);
		}
		long? num2 = Number(value);
		string pound = ((!(text2 == "plural")) ? null : (num2?.ToString(CultureInfo.InvariantCulture) ?? Words(value)));
		List<(string Selector, string Text)> cases = new List<(string, string)>();
		while (i < c.Length)
		{
			SkipSpace(c, ref i);
			if (i < c.Length && c[i] == '}')
			{
				i++;
				break;
			}
			string text3 = Word(c, ref i);
			if (!text3.StartsWith("offset:", StringComparison.Ordinal))
			{
				if (i >= c.Length || c[i] != '{')
				{
					break;
				}
				i++;
				string item = Message(c, ref i, values, language, nested: true, pound);
				if (i < c.Length && c[i] == '}')
				{
					i++;
				}
				cases.Add((text3, item));
			}
		}
		if (text2 == "plural" && num2.HasValue)
		{
			long valueOrDefault = num2.GetValueOrDefault();
			return Pick("=" + valueOrDefault.ToString(CultureInfo.InvariantCulture)) ?? Pick(PluralRules.Category(valueOrDefault, language)) ?? Pick("other") ?? "";
		}
		return Pick(Words(value)) ?? Pick("other") ?? "";
		string? Pick(string selector)
		{
			return cases.FirstOrDefault<(string, string)>(((string Selector, string Text) x) => x.Selector == selector).Item2;
		}
	}
}
