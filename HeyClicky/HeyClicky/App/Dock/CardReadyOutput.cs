using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using HeyClicky.Agents.Jobs;
using HeyClicky.Contracts;

namespace HeyClicky.App.Dock;

public sealed record CardReadyOutput(CardReadyOutput.Kinds Kind, string? Entry, int Count, string Title, string Detail, string ButtonTitle, string? ButtonSymbol, string Symbol, uint IconBackgroundRgb, string? ThreadId)
{
	public enum Kinds
	{
		File,
		Link,
		Several,
		NothingToOpen
	}

	public bool OpensFullReplyOnly => CardEntry == null;

	public string? CardEntry
	{
		get
		{
			Kinds kind = Kind;
			if ((uint)kind > 1u)
			{
				return null;
			}
			return Entry;
		}
	}

	public static CardReadyOutput Make(IReadOnlyList<string> entries, string? summary, string? threadId, Func<IReadOnlyList<string>, IReadOnlyList<string>> mainEntries, Func<string, string> resolve, Func<string, (string KindLabel, string Symbol, uint Tint)> kind)
	{
		HashSet<string> seen = new HashSet<string>();
		IReadOnlyList<string> readOnlyList = mainEntries(entries.Where((string e) => e.Length > 0 && seen.Add(e)).ToList());
		string text = summary?.Trim();
		string text2 = ((text != null && text.Length > 0) ? text : null);
		if (readOnlyList.Count == 1)
		{
			string text3 = readOnlyList[0];
			if (IsWebLink(text3))
			{
				ClickyLinkName.Name name = ClickyLinkName.For(text3);
				object obj;
				if ((object)name != null)
				{
					ClickyLinkName.Name name2 = name;
					string thing = name2.Thing;
					obj = ((thing != null) ? Strings.Agents.YourIsReady(thing) : Strings.Agents.YourSiteLinkIs(name2.Site));
				}
				else
				{
					obj = Strings.Agents.YourLinkIsReady;
				}
				string title = (string)obj;
				string text4;
				if ((object)name != null)
				{
					ClickyLinkName.Name name3 = name;
					text4 = Strings.Common.OpenLastPathComponent(name3.Thing ?? name3.Site);
				}
				else
				{
					text4 = Strings.Common.OpenLink;
				}
				string buttonTitle = text4;
				return new CardReadyOutput(Kinds.Link, text3, 1, title, text2 ?? Strings.Agents.OpenItToSee, buttonTitle, "arrow.up.right", "link", 3900150u, threadId);
			}
			string text5 = resolve(text3);
			(string, string, uint) tuple = kind(text5);
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(text5.TrimEnd('\\', '/'));
			return new CardReadyOutput(Kinds.File, text3, 1, Strings.Common.IsReady((fileNameWithoutExtension.Length == 0) ? Strings.Agents.YourFile : fileNameWithoutExtension), text2 ?? ReadyToOpenLine(tuple.Item2), OpenTitle(tuple.Item2), null, tuple.Item2, tuple.Item3, threadId);
		}
		if (readOnlyList.Count > 1)
		{
			return new CardReadyOutput(Kinds.Several, null, readOnlyList.Count, Strings.Agents.FilesAreReady(readOnlyList.Count), text2 ?? Strings.Agents.OpenItToSeeEverythingIt, Strings.Common.Open, null, "doc.on.doc.fill", 2269291u, threadId);
		}
		return new CardReadyOutput(Kinds.NothingToOpen, null, 0, Strings.Common.Done, text2 ?? Strings.Agents.ItFinishedOpenIt, Strings.Common.Open, null, "checkmark", 2269291u, threadId);
	}

	public static string CardButtonTitle(CardReadyOutput output)
	{
		if (output.Kind != Kinds.Link || output.Entry == null)
		{
			return output.ButtonTitle;
		}
		string text = ClickyLinkName.For(output.Entry)?.Thing;
		if (text == null)
		{
			return Strings.Common.OpenLink;
		}
		string text2 = text.ToLowerInvariant();
		if (text2 == "pull request")
		{
			return Strings.Agents.OpenPr;
		}
		return Strings.Common.OpenLastPathComponent(text2.Split(' ', StringSplitOptions.RemoveEmptyEntries).LastOrDefault() ?? text2);
	}

	public static bool IsWebLink(string entry)
	{
		if (!entry.StartsWith("http://", StringComparison.OrdinalIgnoreCase))
		{
			return entry.StartsWith("https://", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	private static string OpenTitle(string symbol)
	{
		switch (symbol)
		{
		case "doc.richtext.fill":
			return Strings.Agents.OpenPdf;
		case "globe":
			return Strings.Agents.OpenPage;
		case "tablecells.fill":
			return Strings.Agents.OpenSheet;
		case "doc.text.fill":
		case "text.alignleft":
		case "doc.plaintext.fill":
			return Strings.Agents.OpenDoc;
		case "rectangle.on.rectangle.fill":
			return Strings.Agents.OpenSlides;
		case "photo.fill":
			return Strings.Agents.OpenImage;
		case "film.fill":
			return Strings.Agents.PlayVideo;
		case "waveform":
			return Strings.Agents.PlayAudio;
		case "folder.fill":
			return Strings.Agents.OpenFolder;
		default:
			return Strings.Common.Open;
		}
	}

	private static string ReadyToOpenLine(string symbol)
	{
		switch (symbol)
		{
		case "doc.richtext.fill":
			return Strings.Agents.YourPdfIsReady;
		case "globe":
			return Strings.Agents.YourPageIsReady;
		case "tablecells.fill":
			return Strings.Agents.YourSheetIsReady;
		case "doc.text.fill":
		case "text.alignleft":
		case "doc.plaintext.fill":
			return Strings.Agents.YourDocIsReady;
		case "rectangle.on.rectangle.fill":
			return Strings.Agents.YourSlidesAreReady;
		case "photo.fill":
			return Strings.Agents.YourImageIsReady;
		case "film.fill":
			return Strings.Agents.YourVideoIsReady;
		case "waveform":
			return Strings.Agents.YourAudioIsReady;
		case "folder.fill":
			return Strings.Agents.YourFolderIsReady;
		default:
			return Strings.Agents.YourFileIsReady;
		}
	}
}
