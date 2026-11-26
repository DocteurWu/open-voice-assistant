using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;

namespace HeyClicky.Core.Proactive;

public sealed record SuggestionCardDrawnShape(SuggestionCardDrawnShape.Kinds Kind)
{
	public enum Kinds
	{
		Box,
		Circle,
		Line,
		Shape,
		Arrow,
		Text
	}

	public List<double> Numbers { get; set; } = new List<double>();

	public string Words { get; set; } = "";

	public string? Fill { get; set; }

	public string? Ink { get; set; }

	public double Tilt { get; set; }

	public double? Size { get; set; }

	public bool IsCentered { get; set; }

	public bool IsThick { get; set; }

	public IReadOnlyList<(double X, double Y)> Points => (from i in Enumerable.Range(0, Numbers.Count / 2)
		select (Numbers[2 * i], Numbers[2 * i + 1])).ToList();

	public bool IsDrawable
	{
		get
		{
			switch (Kind)
			{
			case Kinds.Box:
			case Kinds.Line:
			case Kinds.Arrow:
				return Numbers.Count >= 4;
			case Kinds.Circle:
				return Numbers.Count >= 3;
			case Kinds.Shape:
				return Numbers.Count >= 6;
			case Kinds.Text:
				return Numbers.Count >= 2 && Words.Length > 0;
			default:
				return false;
			}
		}
	}

	public const int MaximumShapes = 14;

	public static IReadOnlyList<SuggestionCardDrawnShape> Parse(string text)
	{
		List<SuggestionCardDrawnShape> list = new List<SuggestionCardDrawnShape>();
		foreach (string item in text.Split(';', StringSplitOptions.RemoveEmptyEntries).Take(14))
		{
			List<string> list2 = new List<string>();
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = false;
			string text2 = item;
			foreach (char c in text2)
			{
				if ((c == '"' || c == '“' || c == '”') ? true : false)
				{
					if (flag)
					{
						list2.Add("\"" + stringBuilder);
						stringBuilder.Clear();
					}
					flag = !flag;
				}
				else if (char.IsWhiteSpace(c) && !flag)
				{
					if (stringBuilder.Length > 0)
					{
						list2.Add(stringBuilder.ToString());
						stringBuilder.Clear();
					}
				}
				else
				{
					stringBuilder.Append(c);
				}
			}
			if (stringBuilder.Length > 0)
			{
				list2.Add(flag ? ("\"" + stringBuilder) : stringBuilder.ToString());
			}
			if (list2.Count == 0 || !TryKind(list2[0], out var kind))
			{
				continue;
			}
			List<double> list3 = new List<double>();
			string text3 = "";
			string fill = null;
			string ink = null;
			double tilt = 0.0;
			double? size = null;
			bool isCentered = false;
			bool isThick = false;
			for (int j = 1; j < list2.Count; j++)
			{
				string text4 = list2[j];
				string text5 = text4.ToLowerInvariant();
				if (text4.StartsWith('"'))
				{
					text2 = text4;
					string text6 = text2.Substring(1, text2.Length - 1);
					text3 = ((text6.Length > 16) ? new string(text6.EnumerateRunes().Take(16).SelectMany((Rune r) => r.ToString())
						.ToArray()) : text6);
					continue;
				}
				if (double.TryParse(text4, NumberStyles.Float, CultureInfo.InvariantCulture, out var result) && double.IsFinite(result) && (text3.Length == 0 || kind != Kinds.Text || list3.Count < 2))
				{
					list3.Add(Math.Min(120.0, Math.Max(-20.0, result)));
					continue;
				}
				bool flag2;
				switch (text5)
				{
				case "wash":
				case "white":
				case "pink":
					flag2 = true;
					break;
				default:
					flag2 = false;
					break;
				}
				if (flag2)
				{
					fill = text5;
					continue;
				}
				switch (text5)
				{
				case "green":
				case "red":
				case "dark":
				case "blue":
					flag2 = true;
					break;
				default:
					flag2 = false;
					break;
				}
				if (flag2)
				{
					ink = text5;
					continue;
				}
				if ((text5 == "center" || text5 == "centered") ? true : false)
				{
					isCentered = true;
					continue;
				}
				if ((text5 == "thick" || text5 == "bold") ? true : false)
				{
					isThick = true;
					continue;
				}
				flag2 = ((text5 == "tilt" || text5 == "size") ? true : false);
				if (flag2 && j + 1 < list2.Count && double.TryParse(list2[j + 1], NumberStyles.Float, CultureInfo.InvariantCulture, out var result2) && double.IsFinite(result2))
				{
					if (text5 == "tilt")
					{
						tilt = Math.Min(30.0, Math.Max(-30.0, result2));
					}
					else
					{
						size = result2;
					}
					j++;
				}
			}
			if (kind == Kinds.Text && list3.Count > 2)
			{
				list3 = list3.Take(2).ToList();
			}
			list.Add(new SuggestionCardDrawnShape(kind)
			{
				Numbers = list3,
				Words = text3,
				Fill = fill,
				Ink = ink,
				Tilt = tilt,
				Size = size,
				IsCentered = isCentered,
				IsThick = isThick
			});
		}
		return list;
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
		kind = Kinds.Box;
		return false;
	}

	[CompilerGenerated]
	private SuggestionCardDrawnShape(SuggestionCardDrawnShape original)
	{
		Kind = original.Kind;
		Numbers = original.Numbers;
		Words = original.Words;
		Fill = original.Fill;
		Ink = original.Ink;
		Tilt = original.Tilt;
		Size = original.Size;
		IsCentered = original.IsCentered;
		IsThick = original.IsThick;
	}
}
