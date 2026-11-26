using System;
using System.Collections.Generic;
using System.Linq;

namespace HeyClicky;

public sealed class InsertedTextMemory
{
	private const int Remembered = 4;

	private readonly List<(string Text, string? App)> texts = new List<(string, string)>();

	public void NoteInserted(string text, string? app = null)
	{
		string trimmed = text.Trim();
		if (trimmed.Length == 0)
		{
			return;
		}
		lock (texts)
		{
			texts.RemoveAll(((string Text, string? App) entry) => entry.Text == trimmed && SameApp(entry.App, app));
			texts.Add((trimmed, app));
			if (texts.Count > 4)
			{
				texts.RemoveRange(0, texts.Count - 4);
			}
		}
	}

	public void NoteReplaced(string earlierText, string newText, string? app = null)
	{
		lock (texts)
		{
			texts.RemoveAll(((string Text, string? App) entry) => entry.Text == earlierText && SameApp(entry.App, app));
		}
		NoteInserted(newText, app);
	}

	public IReadOnlyList<string> Recent(string? app = null)
	{
		lock (texts)
		{
			return (from entry in texts.AsEnumerable().Reverse()
				where app == null || entry.App == null || SameApp(entry.App, app)
				select entry.Text).ToList();
		}
	}

	private static bool SameApp(string? first, string? second)
	{
		return string.Equals(first, second, StringComparison.OrdinalIgnoreCase);
	}
}
