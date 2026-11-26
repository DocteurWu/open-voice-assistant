using System;
using System.Collections.Generic;
using System.Linq;
using HeyClicky.Contracts;

namespace HeyClicky.Core.Ink;

public sealed record ClickyInkQuietReading
{
	public string? CheckedLine { get; }

	public long Runs { get; }

	public ClickyInkQuietReading(ClickyInkDocument.Block block)
	{
		string text = (block["checked"] ?? block["sources"])?.TrimWs();
		string text2 = (block["at"] ?? block["when"])?.TrimWs();
		List<string> list = new List<string>();
		if (!string.IsNullOrEmpty(text))
		{
			string text3 = (text.Characters().All(InkText.IsNumber) ? Strings.Notes.Sources(text) : text);
			list.Add(string.IsNullOrEmpty(text2) ? Strings.Common.Checked(text3) : Strings.Notes.CheckedAt(text3, text2));
		}
		else if (!string.IsNullOrEmpty(text2))
		{
			list.Add(Strings.Common.Checked(text2));
		}
		string text4 = block["since"];
		if (text4 != null && text4.Length > 0)
		{
			list.Add(Strings.Notes.NothingNewSince(text4));
		}
		CheckedLine = ((list.Count == 0) ? null : string.Join(" · ", list));
		Runs = Math.Max(1L, InkText.InkClamping(ClickyInkNumber.Parse(block["runs"] ?? block["streak"])?.Value ?? 1.0));
	}
}
