using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using HeyClicky.Contracts;

namespace HeyClicky.Core.Proactive;

public static class SuggestionCardDrawing
{
	private sealed class Pen
	{
		private readonly SeededRandom random = new SeededRandom((ulong)(seed * 2654435761u + 7));

		private const double PenWidth = 1.8;

		private const double Wobble = 1.1;

		public readonly List<SuggestionCardPicture.Stroke> Strokes = new List<SuggestionCardPicture.Stroke>();

		public readonly List<SuggestionCardPicture.Wash> Washes = new List<SuggestionCardPicture.Wash>();

		public readonly List<SuggestionCardPicture.Words> Writing = new List<SuggestionCardPicture.Words>();

		public Pen(int seed)
		{
		}

		private List<(double X, double Y)> Jitter(IEnumerable<(double X, double Y)> points, double? amount = null)
		{
			double a = amount ?? 1.1;
			return points.Select(((double X, double Y) p) => (p.X + random.Uniform(0.0 - a, a), p.Y + random.Uniform(0.0 - a, a))).ToList();
		}

		private static List<(double X, double Y)> Subdivide(IReadOnlyList<(double X, double Y)> points, double step = 7.0)
		{
			if (points.Count == 0)
			{
				return new List<(double, double)>();
			}
			(double, double) item = points[0];
			List<(double, double)> list = new List<(double, double)> { item };
			foreach (var item2 in points.Skip(1))
			{
				double num = Math.Sqrt((item2.X - item.Item1) * (item2.X - item.Item1) + (item2.Y - item.Item2) * (item2.Y - item.Item2));
				int num2 = Math.Max(1, (int)(num / step));
				for (int i = 1; i <= num2; i++)
				{
					double num3 = (double)i / (double)num2;
					list.Add((item.Item1 + (item2.X - item.Item1) * num3, item.Item2 + (item2.Y - item.Item2) * num3));
				}
				item = item2;
			}
			return list;
		}

		public void Line(IReadOnlyList<(double X, double Y)> points, bool close = false, double? width = null, string? color = null, bool overdraw = true)
		{
			List<(double, double)> list = points.ToList();
			if (close && list.Count > 1)
			{
				list.Add(list[0]);
				list.Add(Jitter(new _003C_003Ez__ReadOnlySingleElementList<(double, double)>(list[1]), 1.2)[0]);
			}
			List<(double, double)> points2 = Subdivide(list);
			double num = width ?? 1.8;
			Strokes.Add(new SuggestionCardPicture.Stroke(Jitter(points2), num, color ?? "#2D5BE3", 1.0));
			if (overdraw)
			{
				Strokes.Add(new SuggestionCardPicture.Stroke(Jitter(points2, 1.54), num * 0.55, color ?? "#2D5BE3", 0.5));
			}
		}

		public void Rect(double x, double y, double w, double h, string? wash = null, double degrees = 0.0)
		{
			int num = 4;
			List<(double, double)> list = new List<(double, double)>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<(double, double)> span = CollectionsMarshal.AsSpan(list);
			int num2 = 0;
			span[num2] = (x, y);
			num2++;
			span[num2] = (x + w, y);
			num2++;
			span[num2] = (x + w, y + h);
			num2++;
			span[num2] = (x, y + h);
			List<(double, double)> list2 = list;
			if (degrees != 0.0)
			{
				double cx = x + w / 2.0;
				double cy = y + h / 2.0;
				double c = Math.Cos(degrees * Math.PI / 180.0);
				double s = Math.Sin(degrees * Math.PI / 180.0);
				list2 = list2.Select<(double, double), (double, double)>(((double X, double Y) p) => (cx + (p.X - cx) * c - (p.Y - cy) * s, cy + (p.X - cx) * s + (p.Y - cy) * c)).ToList();
			}
			if (wash != null)
			{
				Blob(list2, wash);
			}
			Line(list2, close: true);
		}

		public void Ellipse(double cx, double cy, double rx, double ry, string? wash = null)
		{
			double start = random.Uniform(0.0, Math.PI * 2.0);
			List<(double, double)> points = Enumerable.Range(0, 30).Select(delegate(int step)
			{
				double num = start + (double)(step * 2) * Math.PI / 28.0;
				return (cx + rx * Math.Cos(num), cy + ry * Math.Sin(num));
			}).ToList();
			if (wash != null)
			{
				Blob(points, wash);
			}
			Strokes.Add(new SuggestionCardPicture.Stroke(Jitter(points, 0.8800000000000001), 1.8, "#2D5BE3", 1.0));
		}

		public void Blob(IReadOnlyList<(double X, double Y)> points, string color)
		{
			double dx = random.Uniform(1.5, 3.0);
			double dy = random.Uniform(1.0, 2.5);
			List<(double, double)> points2 = Subdivide((from p in points.Append(points[0])
				select (p.X + dx, p.Y + dy)).ToList(), 9.0);
			Washes.Add(new SuggestionCardPicture.Wash(Jitter(points2, 1.6), color));
		}

		public void Text(double x, double y, string text, double size, string? color = null, double degrees = 0.0, bool centered = false)
		{
			if (text.Length != 0)
			{
				Writing.Add(new SuggestionCardPicture.Words(x, y, text, size, color ?? "#2D5BE3", degrees, centered));
			}
		}
	}

	private sealed class SeededRandom
	{
		private ulong state = ((seed == 0L) ? 11400714819323198485uL : seed);

		public SeededRandom(ulong seed)
		{
		}

		public double Next()
		{
			state ^= state << 13;
			state ^= state >> 7;
			state ^= state << 17;
			return (double)(state % 1000000) / 1000000.0;
		}

		public double Uniform(double low, double high)
		{
			return low + (high - low) * Next();
		}
	}

	public const double Width = 92.0;

	public const double Height = 74.0;

	public const double OverflowX = 10.0;

	public const double OverflowY = 8.0;

	public const string PenHex = "#2D5BE3";

	public const string DarkHex = "#1D1E22";

	private const string WhiteHex = "#FFFFFF";

	private const string PinkHex = "#FFC9C2";

	private const string GreenHex = "#1F8A4C";

	private const string RedHex = "#D84A44";

	public static Func<string, double, double>? TextWidthMeasurer { get; set; }

	public static SuggestionCardPicture Build(SuggestionCardSketch sketch)
	{
		Pen pen = new Pen(sketch.Seed);
		if (sketch.Custom.Count > 0)
		{
			DrawCustom(sketch.Custom, sketch.WashHex, pen);
		}
		else
		{
			DrawTemplate(sketch, sketch.WashHex, pen);
		}
		return new SuggestionCardPicture(pen.Strokes, pen.Washes, pen.Writing);
	}

	private static (double, double) P(double x, double y)
	{
		return (x, y);
	}

	private static void DrawTemplate(SuggestionCardSketch sketch, string wash, Pen pen)
	{
		string text = sketch.Word(0);
		string text2 = sketch.Word(1);
		switch (sketch.Kind)
		{
		case SuggestionCardSketch.Kinds.Sheets:
		{
			int result;
			bool flag = ((!int.TryParse(text2, out result)) ? 1 : result) > 1;
			if (flag)
			{
				pen.Rect(36.0, 8.0, 40.0, 50.0, "#FFFFFF", 7.0);
				pen.Line(new global::_003C_003Ez__ReadOnlyArray<(double, double)>(new(double, double)[2]
				{
					P(46.0, 22.0),
					P(68.0, 25.0)
				}));
				pen.Line(new global::_003C_003Ez__ReadOnlyArray<(double, double)>(new(double, double)[2]
				{
					P(45.0, 30.0),
					P(64.0, 32.0)
				}));
			}
			pen.Rect(14.0, 14.0, 40.0, 50.0, wash, -5.0);
			pen.Text(19.0, 31.0, text, 15.0, null, -5.0);
			pen.Line(new global::_003C_003Ez__ReadOnlyArray<(double, double)>(new(double, double)[2]
			{
				P(20.0, 40.0),
				P(46.0, 38.0)
			}));
			pen.Line(new global::_003C_003Ez__ReadOnlyArray<(double, double)>(new(double, double)[2]
			{
				P(21.0, 48.0),
				P(42.0, 46.0)
			}));
			if (flag)
			{
				pen.Ellipse(72.0, 60.0, 10.0, 9.0);
				pen.Text(72.0, (text2.Length > 1) ? 65 : 66, text2, (text2.Length > 1) ? 12 : 16, null, 0.0, centered: true);
			}
			break;
		}
		case SuggestionCardSketch.Kinds.Tag:
		{
			(double, double)[] points4 = new(double, double)[5]
			{
				P(12.0, 22.0),
				P(54.0, 18.0),
				P(74.0, 36.0),
				P(56.0, 56.0),
				P(14.0, 58.0)
			};
			pen.Blob(points4, wash);
			pen.Line(points4, close: true);
			pen.Ellipse(59.0, 37.0, 3.2, 3.2);
			pen.Line(new global::_003C_003Ez__ReadOnlyArray<(double, double)>(new(double, double)[3]
			{
				P(62.0, 35.0),
				P(78.0, 14.0),
				P(86.0, 10.0)
			}), close: false, null, null, overdraw: false);
			pen.Text(18.0, 45.0, text, (text.Length > 4) ? 16 : 19, "#1D1E22");
			pen.Text(66.0, 72.0, text2, 12.0);
			break;
		}
		case SuggestionCardSketch.Kinds.Binoculars:
			pen.Rect(20.0, 10.0, 14.0, 12.0, null, -3.0);
			pen.Rect(54.0, 10.0, 14.0, 12.0, null, 3.0);
			pen.Rect(36.0, 22.0, 16.0, 10.0);
			pen.Ellipse(26.0, 44.0, 17.0, 17.0, wash);
			pen.Ellipse(62.0, 44.0, 17.0, 17.0, wash);
			pen.Ellipse(26.0, 44.0, 8.0, 8.0);
			pen.Ellipse(62.0, 44.0, 8.0, 8.0);
			pen.Text(84.0, 20.0, text, 17.0, null, 10.0);
			break;
		case SuggestionCardSketch.Kinds.Slide:
			pen.Rect(10.0, 12.0, 72.0, 46.0, wash);
			pen.Line(new global::_003C_003Ez__ReadOnlyArray<(double, double)>(new(double, double)[2]
			{
				P(46.0, 58.0),
				P(46.0, 68.0)
			}), close: false, null, null, overdraw: false);
			pen.Line(new global::_003C_003Ez__ReadOnlyArray<(double, double)>(new(double, double)[2]
			{
				P(34.0, 70.0),
				P(58.0, 70.0)
			}), close: false, null, null, overdraw: false);
			pen.Line(new global::_003C_003Ez__ReadOnlyArray<(double, double)>(new(double, double)[2]
			{
				P(22.0, 46.0),
				P(22.0, 38.0)
			}), close: false, 4.0, null, overdraw: false);
			pen.Line(new global::_003C_003Ez__ReadOnlyArray<(double, double)>(new(double, double)[2]
			{
				P(34.0, 46.0),
				P(34.0, 32.0)
			}), close: false, 4.0, null, overdraw: false);
			pen.Line(new global::_003C_003Ez__ReadOnlyArray<(double, double)>(new(double, double)[2]
			{
				P(46.0, 46.0),
				P(46.0, 22.0)
			}), close: false, 4.0, null, overdraw: false);
			pen.Text(56.0, 34.0, text, 13.0, null, -8.0);
			break;
		case SuggestionCardSketch.Kinds.Screen:
			pen.Blob(new global::_003C_003Ez__ReadOnlyArray<(double, double)>(new(double, double)[4]
			{
				P(14.0, 16.0),
				P(78.0, 16.0),
				P(78.0, 28.0),
				P(14.0, 28.0)
			}), wash);
			pen.Rect(14.0, 16.0, 64.0, 44.0, "#FFFFFF");
			pen.Line(new global::_003C_003Ez__ReadOnlyArray<(double, double)>(new(double, double)[2]
			{
				P(14.0, 28.0),
				P(78.0, 28.0)
			}));
			pen.Text(46.0, 25.0, text, 9.0, null, 0.0, centered: true);
			pen.Text(46.0, 50.0, text2, (text2.Length > 5) ? 15 : 19, "#1D1E22", 0.0, centered: true);
			break;
		case SuggestionCardSketch.Kinds.Button:
			pen.Rect(10.0, 22.0, 58.0, 22.0, wash);
			pen.Text(39.0, 38.0, text, 14.0, "#1D1E22", 0.0, centered: true);
			pen.Line(new global::_003C_003Ez__ReadOnlyArray<(double, double)>(new(double, double)[8]
			{
				P(60.0, 40.0),
				P(60.0, 60.0),
				P(65.0, 55.0),
				P(70.0, 64.0),
				P(73.0, 62.0),
				P(68.0, 53.0),
				P(75.0, 53.0),
				P(60.0, 40.0)
			}), close: false, null, null, overdraw: false);
			pen.Text(70.0, 18.0, (text2.Length == 0 || text2.StartsWith("x", StringComparison.OrdinalIgnoreCase)) ? text2 : ("x" + text2), 12.0, null, 8.0);
			break;
		case SuggestionCardSketch.Kinds.Calendar:
			pen.Rect(20.0, 12.0, 50.0, 52.0, "#FFFFFF");
			pen.Blob(new global::_003C_003Ez__ReadOnlyArray<(double, double)>(new(double, double)[4]
			{
				P(20.0, 12.0),
				P(70.0, 12.0),
				P(70.0, 26.0),
				P(20.0, 26.0)
			}), "#FFC9C2");
			pen.Line(new global::_003C_003Ez__ReadOnlyArray<(double, double)>(new(double, double)[2]
			{
				P(20.0, 26.0),
				P(70.0, 26.0)
			}));
			pen.Text(45.0, 23.0, text, 10.0, null, 0.0, centered: true);
			pen.Text(45.0, 50.0, text2, (text2.Length <= 5) ? 16 : 13, "#1D1E22", 0.0, centered: true);
			pen.Line(new global::_003C_003Ez__ReadOnlyArray<(double, double)>(new(double, double)[3]
			{
				P(62.0, 58.0),
				P(68.0, 66.0),
				P(84.0, 46.0)
			}), close: false, 2.4, "#1F8A4C", overdraw: false);
			break;
		case SuggestionCardSketch.Kinds.Envelope:
			pen.Rect(32.0, 8.0, 48.0, 32.0, "#FFFFFF", 7.0);
			pen.Rect(12.0, 22.0, 54.0, 36.0, wash, -3.0);
			pen.Line(new global::_003C_003Ez__ReadOnlyArray<(double, double)>(new(double, double)[3]
			{
				P(13.0, 24.0),
				P(39.0, 44.0),
				P(65.0, 21.0)
			}));
			if (text.Length > 0)
			{
				pen.Ellipse(76.0, 14.0, 10.0, 9.0, "#FFFFFF");
				pen.Text(76.0, (text.Length > 1) ? 19 : 20, text, (text.Length > 1) ? 12 : 16, null, 0.0, centered: true);
			}
			break;
		case SuggestionCardSketch.Kinds.House:
			pen.Rect(24.0, 32.0, 44.0, 28.0, wash);
			pen.Line(new global::_003C_003Ez__ReadOnlyArray<(double, double)>(new(double, double)[3]
			{
				P(17.0, 35.0),
				P(46.0, 11.0),
				P(75.0, 35.0)
			}));
			pen.Rect(40.0, 44.0, 12.0, 16.0);
			pen.Text(84.0, 16.0, text, 13.0, null, 10.0, centered: true);
			break;
		case SuggestionCardSketch.Kinds.Play:
		{
			pen.Rect(10.0, 12.0, 68.0, 46.0, wash);
			(double, double)[] points3 = new(double, double)[3]
			{
				P(36.0, 24.0),
				P(36.0, 46.0),
				P(55.0, 35.0)
			};
			pen.Blob(points3, "#FFFFFF");
			pen.Line(points3, close: true, null, null, overdraw: false);
			pen.Line(new global::_003C_003Ez__ReadOnlyArray<(double, double)>(new(double, double)[2]
			{
				P(10.0, 67.0),
				P(78.0, 67.0)
			}), close: false, 1.3, null, overdraw: false);
			pen.Ellipse(30.0, 67.0, 3.0, 3.0);
			pen.Text(84.0, 12.0, text, 13.0, null, 10.0, centered: true);
			break;
		}
		case SuggestionCardSketch.Kinds.Cards:
			pen.Rect(32.0, 8.0, 48.0, 32.0, "#FFFFFF", 8.0);
			pen.Rect(12.0, 20.0, 52.0, 36.0, wash, -4.0);
			pen.Text(38.0, 44.0, (text.Length == 0) ? "Q" : text, 17.0, "#1D1E22", -4.0, centered: true);
			if (text2.Length > 0)
			{
				pen.Ellipse(74.0, 60.0, 11.0, 9.0);
				pen.Text(74.0, (text2.Length > 2) ? 64 : 66, text2, (text2.Length > 2) ? 11 : 14, null, 0.0, centered: true);
			}
			break;
		case SuggestionCardSketch.Kinds.Receipt:
		{
			(double, double)[] points = new(double, double)[11]
			{
				P(22.0, 6.0),
				P(64.0, 6.0),
				P(64.0, 58.0),
				P(59.0, 64.0),
				P(54.0, 58.0),
				P(49.0, 64.0),
				P(44.0, 58.0),
				P(39.0, 64.0),
				P(34.0, 58.0),
				P(29.0, 64.0),
				P(22.0, 58.0)
			};
			pen.Blob(points, "#FFFFFF");
			pen.Line(points, close: true);
			pen.Blob(new global::_003C_003Ez__ReadOnlyArray<(double, double)>(new(double, double)[4]
			{
				P(26.0, 14.0),
				P(60.0, 14.0),
				P(60.0, 30.0),
				P(26.0, 30.0)
			}), wash);
			pen.Text(43.0, 27.0, text, 12.5, "#1D1E22", 0.0, centered: true);
			pen.Line(new global::_003C_003Ez__ReadOnlyArray<(double, double)>(new(double, double)[2]
			{
				P(28.0, 40.0),
				P(58.0, 40.0)
			}));
			pen.Line(new global::_003C_003Ez__ReadOnlyArray<(double, double)>(new(double, double)[2]
			{
				P(28.0, 48.0),
				P(50.0, 48.0)
			}));
			pen.Text(80.0, 26.0, text2, 13.0, null, 10.0, centered: true);
			break;
		}
		case SuggestionCardSketch.Kinds.Magnifier:
			pen.Ellipse(36.0, 32.0, 22.0, 22.0, wash);
			pen.Line(new global::_003C_003Ez__ReadOnlyArray<(double, double)>(new(double, double)[2]
			{
				P(52.0, 48.0),
				P(72.0, 68.0)
			}), close: false, 4.4, null, overdraw: false);
			pen.Text(36.0, 38.0, text, (text.Length > 4) ? 13 : 16, "#1D1E22", 0.0, centered: true);
			break;
		case SuggestionCardSketch.Kinds.Chart:
			pen.Line(new global::_003C_003Ez__ReadOnlyArray<(double, double)>(new(double, double)[3]
			{
				P(12.0, 6.0),
				P(12.0, 62.0),
				P(86.0, 62.0)
			}), close: false, null, null, overdraw: false);
			if (text.Equals("down", StringComparison.OrdinalIgnoreCase))
			{
				(double, double)[] array2 = new(double, double)[5]
				{
					P(18.0, 16.0),
					P(32.0, 26.0),
					P(44.0, 22.0),
					P(58.0, 40.0),
					P(74.0, 52.0)
				};
				Pen pen2 = pen;
				(double, double)[] array3 = array2;
				int num2 = 0;
				(double, double)[] array4 = new(double, double)[2 + array3.Length];
				(double, double)[] array5 = array3;
				foreach ((double, double) tuple in array5)
				{
					array4[num2] = tuple;
					num2++;
				}
				array4[num2] = P(74.0, 61.0);
				num2++;
				array4[num2] = P(18.0, 61.0);
				pen2.Blob(new global::_003C_003Ez__ReadOnlyArray<(double, double)>(array4), wash);
				pen.Line(array2, close: false, 2.2, null, overdraw: false);
				pen.Line(new global::_003C_003Ez__ReadOnlyArray<(double, double)>(new(double, double)[3]
				{
					P(66.0, 53.0),
					P(75.0, 53.0),
					P(74.0, 44.0)
				}), close: false, 2.2, null, overdraw: false);
				pen.Text(70.0, 22.0, text2, 13.0, null, 8.0, centered: true);
			}
			else
			{
				(double, double)[] array6 = new(double, double)[5]
				{
					P(18.0, 52.0),
					P(32.0, 42.0),
					P(44.0, 47.0),
					P(58.0, 30.0),
					P(74.0, 16.0)
				};
				Pen pen2 = pen;
				(double, double)[] array3 = array6;
				int num2 = 0;
				(double, double)[] array4 = new(double, double)[2 + array3.Length];
				(double, double)[] array5 = array3;
				foreach ((double, double) tuple in array5)
				{
					array4[num2] = tuple;
					num2++;
				}
				array4[num2] = P(74.0, 61.0);
				num2++;
				array4[num2] = P(18.0, 61.0);
				pen2.Blob(new global::_003C_003Ez__ReadOnlyArray<(double, double)>(array4), wash);
				pen.Line(array6, close: false, 2.2, null, overdraw: false);
				pen.Line(new global::_003C_003Ez__ReadOnlyArray<(double, double)>(new(double, double)[3]
				{
					P(66.0, 15.0),
					P(75.0, 15.0),
					P(74.0, 24.0)
				}), close: false, 2.2, null, overdraw: false);
				pen.Text(36.0, 24.0, text2, 13.0, null, -6.0, centered: true);
			}
			break;
		case SuggestionCardSketch.Kinds.People:
		{
			(double, double, double, bool)[] array8 = new(double, double, double, bool)[3]
			{
				(24.0, 27.0, 8.0, false),
				(68.0, 27.0, 8.0, false),
				(46.0, 23.0, 9.0, true)
			};
			for (int num2 = 0; num2 < array8.Length; num2++)
			{
				var (num4, num5, num6, flag2) = array8[num2];
				pen.Ellipse(num4, num5, num6, num6, flag2 ? wash : "#FFFFFF");
				pen.Line(new global::_003C_003Ez__ReadOnlyArray<(double, double)>(new(double, double)[6]
				{
					P(num4 - 12.0, 58.0),
					P(num4 - 11.0, 47.0),
					P(num4 - 5.0, num5 + num6 + 5.0),
					P(num4 + 5.0, num5 + num6 + 5.0),
					P(num4 + 11.0, 47.0),
					P(num4 + 12.0, 58.0)
				}));
			}
			if (text.Length > 0)
			{
				pen.Ellipse(82.0, 12.0, 11.0, 9.0, "#FFFFFF");
				pen.Text(82.0, 18.0, text, (text.Length > 2) ? 12 : 15, null, 0.0, centered: true);
			}
			break;
		}
		case SuggestionCardSketch.Kinds.Checklist:
		{
			pen.Rect(16.0, 6.0, 52.0, 62.0, "#FFFFFF", -3.0);
			double[] array7 = new double[3] { 20.0, 35.0, 50.0 };
			for (int k = 0; k < array7.Length; k++)
			{
				double num3 = array7[k];
				pen.Rect(22.0, num3 - 5.0, 9.0, 9.0, (k < 2) ? wash : null);
				pen.Line(new global::_003C_003Ez__ReadOnlyArray<(double, double)>(new(double, double)[2]
				{
					P(36.0, num3),
					P(60.0, num3 - 1.0)
				}));
				if (k < 2)
				{
					pen.Line(new global::_003C_003Ez__ReadOnlyArray<(double, double)>(new(double, double)[3]
					{
						P(23.0, num3 - 1.0),
						P(26.5, num3 + 3.0),
						P(33.0, num3 - 7.0)
					}), close: false, 2.0, null, overdraw: false);
				}
			}
			pen.Text(81.0, 66.0, text, 15.0, null, 8.0, centered: true);
			break;
		}
		case SuggestionCardSketch.Kinds.Gift:
			pen.Rect(20.0, 30.0, 48.0, 32.0, wash);
			pen.Rect(16.0, 22.0, 56.0, 10.0, "#FFFFFF");
			pen.Line(new global::_003C_003Ez__ReadOnlyArray<(double, double)>(new(double, double)[2]
			{
				P(44.0, 22.0),
				P(44.0, 62.0)
			}), close: false, null, null, overdraw: false);
			pen.Ellipse(38.0, 16.0, 6.0, 5.0);
			pen.Ellipse(50.0, 16.0, 6.0, 5.0);
			pen.Text(84.0, 24.0, text, (text.Length > 3) ? 14 : 18, "#1D1E22", 10.0, centered: true);
			break;
		case SuggestionCardSketch.Kinds.Pin:
		{
			(double, double)[] points2 = new(double, double)[7]
			{
				P(32.0, 48.0),
				P(21.0, 32.0),
				P(20.0, 22.0),
				P(26.0, 12.0),
				P(38.0, 12.0),
				P(44.0, 22.0),
				P(43.0, 32.0)
			};
			pen.Blob(points2, wash);
			pen.Line(points2, close: true);
			pen.Ellipse(32.0, 23.0, 5.5, 5.5);
			pen.Ellipse(32.0, 56.0, 13.0, 3.0);
			pen.Line(new global::_003C_003Ez__ReadOnlyArray<(double, double)>(new(double, double)[3]
			{
				P(46.0, 54.0),
				P(58.0, 50.0),
				P(68.0, 42.0)
			}), close: false, 1.3, null, overdraw: false);
			pen.Rect(66.0, 26.0, 18.0, 14.0, "#FFFFFF");
			pen.Line(new global::_003C_003Ez__ReadOnlyArray<(double, double)>(new(double, double)[3]
			{
				P(66.0, 26.0),
				P(75.0, 19.0),
				P(84.0, 26.0)
			}), close: false, null, null, overdraw: false);
			pen.Text(66.0, 70.0, text, 13.0, null, 0.0, centered: true);
			break;
		}
		case SuggestionCardSketch.Kinds.Bubbles:
			pen.Rect(8.0, 8.0, 50.0, 28.0, wash);
			pen.Line(new global::_003C_003Ez__ReadOnlyArray<(double, double)>(new(double, double)[3]
			{
				P(18.0, 36.0),
				P(15.0, 46.0),
				P(28.0, 36.0)
			}), close: false, null, null, overdraw: false);
			pen.Line(new global::_003C_003Ez__ReadOnlyArray<(double, double)>(new(double, double)[2]
			{
				P(16.0, 18.0),
				P(48.0, 18.0)
			}));
			pen.Line(new global::_003C_003Ez__ReadOnlyArray<(double, double)>(new(double, double)[2]
			{
				P(16.0, 27.0),
				P(40.0, 27.0)
			}));
			pen.Rect(36.0, 30.0, 50.0, 28.0, "#FFFFFF");
			pen.Line(new global::_003C_003Ez__ReadOnlyArray<(double, double)>(new(double, double)[3]
			{
				P(76.0, 58.0),
				P(80.0, 67.0),
				P(68.0, 58.0)
			}), close: false, null, null, overdraw: false);
			pen.Text(61.0, 50.0, text, 16.0, "#1D1E22", 0.0, centered: true);
			break;
		case SuggestionCardSketch.Kinds.Cancel:
		{
			double[] array = new double[3] { 8.0, 26.0, 44.0 };
			for (int i = 0; i < array.Length; i++)
			{
				double num = array[i];
				pen.Rect(10.0, num, 48.0, 13.0, (i == 0) ? wash : "#FFFFFF");
				pen.Line(new global::_003C_003Ez__ReadOnlyArray<(double, double)>(new(double, double)[2]
				{
					P(6.0, num + 8.0),
					P(62.0, num + 5.0)
				}), close: false, 2.1, null, overdraw: false);
			}
			pen.Text(78.0, 34.0, text, (text.Length > 4) ? 14 : 17, "#1D1E22", -6.0, centered: true);
			if (text.Length > 0)
			{
				pen.Text(78.0, 50.0, Strings.Suggestions.SketchBack, 12.0, null, -6.0, centered: true);
			}
			break;
		}
		}
	}

	private static void DrawCustom(IReadOnlyList<SuggestionCardDrawnShape> shapes, string wash, Pen pen)
	{
		foreach (SuggestionCardDrawnShape shape in shapes)
		{
			List<double> numbers = shape.Numbers;
			switch (shape.Kind)
			{
			case SuggestionCardDrawnShape.Kinds.Box:
				if (numbers.Count >= 4)
				{
					pen.Rect(numbers[0], numbers[1], numbers[2], numbers[3], Fill(shape.Fill), shape.Tilt);
				}
				break;
			case SuggestionCardDrawnShape.Kinds.Circle:
				if (numbers.Count >= 3)
				{
					pen.Ellipse(numbers[0], numbers[1], numbers[2], (numbers.Count >= 4) ? numbers[3] : numbers[2], Fill(shape.Fill));
				}
				break;
			case SuggestionCardDrawnShape.Kinds.Line:
				if (numbers.Count >= 4)
				{
					pen.Line(shape.Points, close: false, shape.IsThick ? new double?(3.6) : ((double?)null), Ink(shape.Ink), overdraw: false);
				}
				break;
			case SuggestionCardDrawnShape.Kinds.Shape:
				if (numbers.Count >= 6)
				{
					pen.Blob(shape.Points, Fill(shape.Fill) ?? wash);
					IReadOnlyList<(double X, double Y)> points = shape.Points;
					string color = Ink(shape.Ink);
					pen.Line(points, close: true, null, color);
				}
				break;
			case SuggestionCardDrawnShape.Kinds.Arrow:
				if (numbers.Count >= 4)
				{
					(double, double) tuple3 = (numbers[0], numbers[1]);
					(double, double) to = (numbers[2], numbers[3]);
					global::_003C_003Ez__ReadOnlyArray<(double, double)> points2 = new global::_003C_003Ez__ReadOnlyArray<(double, double)>(new(double, double)[2] { tuple3, to });
					string color = Ink(shape.Ink);
					pen.Line(points2, close: false, null, color, overdraw: false);
					double angle = Math.Atan2(to.Item2 - tuple3.Item2, to.Item1 - tuple3.Item1);
					global::_003C_003Ez__ReadOnlyArray<(double, double)> points3 = new global::_003C_003Ez__ReadOnlyArray<(double, double)>(new(double, double)[3]
					{
						Head(0.5),
						to,
						Head(-0.5)
					});
					color = Ink(shape.Ink);
					pen.Line(points3, close: false, null, color, overdraw: false);
				}
				break;
			case SuggestionCardDrawnShape.Kinds.Text:
			{
				if (numbers.Count < 2 || shape.Words.Length <= 0)
				{
					break;
				}
				double num = Math.Min(22.0, Math.Max(11.0, shape.Size ?? 14.0));
				double num2 = numbers[0];
				double num3 = numbers[1];
				bool flag = shape.IsCentered;
				(double, double, double, double)? tuple = Holder(num2, num3, flag, shapes);
				if (tuple.HasValue)
				{
					(double, double, double, double) valueOrDefault = tuple.GetValueOrDefault();
					(double, double, double, double) tuple2 = valueOrDefault;
					double item = tuple2.Item1;
					double item2 = tuple2.Item2;
					double item3 = tuple2.Item3;
					double item4 = tuple2.Item4;
					double num4 = item + 4.0;
					double num5 = item + item3 - 4.0;
					double num6 = item2 + 2.0;
					double num7 = item2 + item4 - 2.0;
					double num8 = TextWidth(shape.Words, num);
					if (num8 > num5 - num4)
					{
						num = Math.Max(9.0, num * (num5 - num4) / num8);
						num8 = TextWidth(shape.Words, num);
					}
					if (num * 0.95 > num7 - num6)
					{
						num = Math.Max(9.0, (num7 - num6) / 0.95);
						num8 = TextWidth(shape.Words, num);
					}
					double num9 = Math.Min(Math.Max(flag ? (num2 - num8 / 2.0) : num2, num4), Math.Max(num4, num5 - num8));
					if (num3 - num * 0.78 < num6 || num3 + num * 0.17 > num7)
					{
						num3 = (num6 + num7) / 2.0 + num * 0.3;
					}
					num2 = num9 + num8 / 2.0;
					flag = true;
				}
				pen.Text(num2, num3, shape.Words, num, (shape.Ink == "dark") ? "#1D1E22" : Ink(shape.Ink), shape.Tilt, flag);
				break;
			}
			}
		}
		string? Fill(string? name)
		{
			return name switch
			{
				"wash" => wash, 
				"white" => "#FFFFFF", 
				"pink" => "#FFC9C2", 
				_ => null, 
			};
		}
		static string? Ink(string? name)
		{
			return name switch
			{
				"green" => "#1F8A4C", 
				"red" => "#D84A44", 
				"dark" => "#1D1E22", 
				_ => null, 
			};
		}
	}

	private static (double X, double Y, double W, double H)? Holder(double x, double y, bool centered, IReadOnlyList<SuggestionCardDrawnShape> shapes)
	{
		(double, double, double, double)? result = null;
		double num = x + (double)((!centered) ? 4 : 0);
		double num2 = y - 3.0;
		foreach (SuggestionCardDrawnShape shape in shapes)
		{
			List<double> numbers = shape.Numbers;
			(double, double, double, double) value;
			if (shape.Kind == SuggestionCardDrawnShape.Kinds.Box && numbers.Count >= 4)
			{
				value = (numbers[0], numbers[1], numbers[2], numbers[3]);
			}
			else
			{
				if (shape.Kind != SuggestionCardDrawnShape.Kinds.Circle || numbers.Count < 3)
				{
					continue;
				}
				double num3 = numbers[2] * 0.82;
				double num4 = ((numbers.Count >= 4) ? numbers[3] : numbers[2]) * 0.82;
				value = (numbers[0] - num3, numbers[1] - num4, num3 * 2.0, num4 * 2.0);
			}
			if (!(value.Item3 < 14.0) && !(value.Item4 < 10.0) && !(num < value.Item1) && !(num >= value.Item1 + value.Item3) && !(num2 < value.Item2) && !(num2 >= value.Item2 + value.Item4) && (!result.HasValue || value.Item3 * value.Item4 < result.Value.Item3 * result.Value.Item4))
			{
				result = value;
			}
		}
		return result;
	}

	private static double TextWidth(string text, double size)
	{
		return TextWidthMeasurer?.Invoke(text, size) ?? EstimatedTextWidth(text, size);
	}

	public static double EstimatedTextWidth(string text, double size)
	{
		return text.Sum(delegate(char c)
		{
			bool flag;
			switch (c)
			{
			case '!':
			case '\'':
			case ',':
			case '.':
			case '1':
			case 'i':
			case 'l':
				flag = true;
				break;
			default:
				flag = false;
				break;
			}
			return (!flag) ? ((c != ' ') ? ((!char.IsUpper(c)) ? 0.46 : 0.56) : 0.3) : 0.24;
		}) * size;
	}
}
