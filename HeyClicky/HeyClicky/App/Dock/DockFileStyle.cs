using System.IO;
using HeyClicky.App.Design;
using HeyClicky.Contracts;
using Windows.UI;

namespace HeyClicky.App.Dock;

internal readonly record struct DockFileStyle(string Glyph, Color Tint, string Kind, string Id)
{
	public static DockFileStyle For(string entry)
	{
		if (DockFiles.IsWebLink(entry))
		{
			return new DockFileStyle("\ue71b", DS.Hex(3900150u), Strings.Common.Link, "Link");
		}
		string text = Path.GetExtension(entry).TrimStart('.').ToLowerInvariant();
		if (text != null)
		{
			switch (text.Length)
			{
			case 3:
				switch (text[0])
				{
				case 'p':
					break;
				case 'j':
					goto IL_0245;
				case 'g':
					goto IL_026a;
				case 'b':
					goto IL_027f;
				case 's':
					goto IL_02a4;
				case 'c':
					goto IL_02b9;
				case 't':
					goto IL_02ee;
				case 'x':
					goto IL_0333;
				case 'd':
					goto IL_0358;
				case 'r':
					goto IL_037d;
				case 'o':
					goto IL_0392;
				case 'h':
					goto IL_03a7;
				case 'k':
					goto IL_03cc;
				case 'm':
					goto IL_03e1;
				case 'w':
					goto IL_0436;
				case 'a':
					goto IL_044b;
				case 'y':
					goto IL_0460;
				case 'z':
					goto IL_0475;
				default:
					goto end_IL_0051;
				}
				switch (text)
				{
				case "pdf":
					return new DockFileStyle("\ue8a5", DS.Hex(15680580u), Strings.Common.Pdf, "PDF");
				case "png":
					break;
				case "ppt":
					goto IL_0832;
				case "ps1":
					goto IL_08e6;
				default:
					goto end_IL_0051;
				}
				goto IL_0724;
			case 4:
				switch (text[2])
				{
				case 'e':
					break;
				case 'f':
					goto IL_049f;
				case 'i':
					goto IL_04b4;
				case 'b':
					goto IL_04c9;
				case 's':
					goto IL_04ee;
				case 'c':
					goto IL_0513;
				case 'm':
					goto IL_0528;
				case 't':
					goto IL_055d;
				case 'a':
					goto IL_0572;
				case 'o':
					goto IL_0587;
				case 'v':
					goto IL_059c;
				default:
					goto end_IL_0051;
				}
				if (!(text == "jpeg"))
				{
					break;
				}
				goto IL_0724;
			case 5:
			{
				char c = text[0];
				if (c != 'p')
				{
					if (c != 's' || !(text == "swift"))
					{
						break;
					}
					goto IL_08e6;
				}
				if (!(text == "pages"))
				{
					break;
				}
				goto IL_077e;
			}
			case 2:
				switch (text[0])
				{
				case 'm':
					break;
				case 't':
					goto IL_0605;
				case 'j':
					goto IL_061a;
				case 'p':
					goto IL_062f;
				case 'r':
					goto IL_0644;
				case 'g':
					goto IL_0669;
				case 'k':
					goto IL_068e;
				case 's':
					goto IL_06a3;
				case 'c':
					goto IL_06b8;
				case '7':
					goto IL_06cd;
				default:
					goto end_IL_0051;
				}
				if (!(text == "md"))
				{
					break;
				}
				goto IL_07ab;
			case 1:
			{
				char c = text[0];
				if (c != 'c' && c != 'h')
				{
					break;
				}
				goto IL_08e6;
			}
			case 7:
				if (!(text == "numbers"))
				{
					break;
				}
				goto IL_0751;
			case 8:
				if (!(text == "markdown"))
				{
					break;
				}
				goto IL_07ab;
			case 0:
				{
					return new DockFileStyle("\ue8b7", DS.Hex(959977u), Strings.Common.Folder, "Folder");
				}
				IL_08e6:
				return new DockFileStyle("\ue943", DS.Hex(11032055u), Strings.Common.Code, "Code");
				IL_06cd:
				if (!(text == "7z"))
				{
					break;
				}
				goto IL_0910;
				IL_06b8:
				if (!(text == "cs"))
				{
					break;
				}
				goto IL_08e6;
				IL_06a3:
				if (!(text == "sh"))
				{
					break;
				}
				goto IL_08e6;
				IL_068e:
				if (!(text == "kt"))
				{
					break;
				}
				goto IL_08e6;
				IL_0669:
				if (text == "go")
				{
					goto IL_08e6;
				}
				if (!(text == "gz"))
				{
					break;
				}
				goto IL_0910;
				IL_02ee:
				switch (text)
				{
				case "tsv":
					break;
				case "txt":
					return new DockFileStyle("\ue8a5", DS.Hex(6583435u), Strings.Common.Text, "Text");
				case "tsx":
					goto IL_08e6;
				case "tar":
					goto IL_0910;
				default:
					goto end_IL_0051;
				}
				goto IL_0751;
				IL_0644:
				if (!(text == "rb") && !(text == "rs"))
				{
					break;
				}
				goto IL_08e6;
				IL_02b9:
				switch (text)
				{
				case "csv":
					break;
				case "cpp":
				case "css":
					goto IL_08e6;
				default:
					goto end_IL_0051;
				}
				goto IL_0751;
				IL_062f:
				if (!(text == "py"))
				{
					break;
				}
				goto IL_08e6;
				IL_061a:
				if (!(text == "js"))
				{
					break;
				}
				goto IL_08e6;
				IL_0605:
				if (!(text == "ts"))
				{
					break;
				}
				goto IL_08e6;
				IL_08b9:
				return new DockFileStyle("\ue943", DS.Hex(15381256u), Strings.Common.Data, "Data");
				IL_07ab:
				return new DockFileStyle("\ue8e4", DS.Hex(6514417u), Strings.Common.Markdown, "Markdown");
				IL_0751:
				return new DockFileStyle("\ue80a", DS.Hex(2278750u), Strings.Common.Spreadsheet, "Spreadsheet");
				IL_027f:
				if (text == "bmp")
				{
					goto IL_0724;
				}
				if (!(text == "bz2"))
				{
					break;
				}
				goto IL_0910;
				IL_02a4:
				if (!(text == "svg"))
				{
					break;
				}
				goto IL_0724;
				IL_059c:
				if (!(text == "java"))
				{
					break;
				}
				goto IL_08e6;
				IL_0587:
				if (!(text == "json"))
				{
					break;
				}
				goto IL_08b9;
				IL_0572:
				if (!(text == "flac"))
				{
					break;
				}
				goto IL_088c;
				IL_055d:
				if (!(text == "pptx"))
				{
					break;
				}
				goto IL_0832;
				IL_0528:
				switch (text)
				{
				case "html":
					break;
				case "yaml":
				case "toml":
					goto IL_08b9;
				default:
					goto end_IL_0051;
				}
				goto IL_0805;
				IL_0513:
				if (!(text == "docx"))
				{
					break;
				}
				goto IL_077e;
				IL_04ee:
				if (text == "xlsx")
				{
					goto IL_0751;
				}
				if (!(text == "scss"))
				{
					break;
				}
				goto IL_08e6;
				IL_0910:
				return new DockFileStyle("\uf012", DS.Hex(7893356u), Strings.Common.Archive, "Archive");
				IL_04c9:
				if (text == "webp")
				{
					goto IL_0724;
				}
				if (!(text == "webm"))
				{
					break;
				}
				goto IL_085f;
				IL_026a:
				if (!(text == "gif"))
				{
					break;
				}
				goto IL_0724;
				IL_04b4:
				if (!(text == "heic"))
				{
					break;
				}
				goto IL_0724;
				IL_049f:
				if (!(text == "tiff"))
				{
					break;
				}
				goto IL_0724;
				IL_0832:
				return new DockFileStyle("\ue8a1", DS.Hex(16096779u), Strings.Common.Slides, "Slides");
				IL_0475:
				if (!(text == "zip"))
				{
					break;
				}
				goto IL_0910;
				IL_0460:
				if (!(text == "yml"))
				{
					break;
				}
				goto IL_08b9;
				IL_044b:
				if (!(text == "aac"))
				{
					break;
				}
				goto IL_088c;
				IL_0436:
				if (!(text == "wav"))
				{
					break;
				}
				goto IL_088c;
				IL_03e1:
				switch (text)
				{
				case "mp4":
				case "mov":
				case "m4v":
					break;
				case "mp3":
				case "m4a":
					goto IL_088c;
				default:
					goto end_IL_0051;
				}
				goto IL_085f;
				IL_088c:
				return new DockFileStyle("\ue8d6", DS.Hex(1357990u), Strings.Common.Audio, "Audio");
				IL_085f:
				return new DockFileStyle("\ue8b2", DS.Hex(9133302u), Strings.Common.Video, "Video");
				IL_03cc:
				if (!(text == "key"))
				{
					break;
				}
				goto IL_0832;
				IL_03a7:
				if (text == "htm")
				{
					goto IL_0805;
				}
				if (!(text == "hpp"))
				{
					break;
				}
				goto IL_08e6;
				IL_0724:
				return new DockFileStyle("\ueb9f", DS.Hex(15485081u), Strings.Common.Image, "Image");
				IL_0805:
				return new DockFileStyle("\ue774", DS.Hex(16347926u), Strings.Common.WebPage, "Web page");
				IL_0392:
				if (!(text == "odt"))
				{
					break;
				}
				goto IL_077e;
				IL_037d:
				if (!(text == "rtf"))
				{
					break;
				}
				goto IL_077e;
				IL_0358:
				if (text == "doc")
				{
					goto IL_077e;
				}
				if (!(text == "dmg"))
				{
					break;
				}
				goto IL_0910;
				IL_0245:
				if (text == "jpg")
				{
					goto IL_0724;
				}
				if (!(text == "jsx"))
				{
					break;
				}
				goto IL_08e6;
				IL_077e:
				return new DockFileStyle("\ue8a5", DS.Hex(2450411u), Strings.Common.Document, "Document");
				IL_0333:
				if (text == "xls")
				{
					goto IL_0751;
				}
				if (!(text == "xml"))
				{
					break;
				}
				goto IL_08b9;
				end_IL_0051:
				break;
			}
		}
		return new DockFileStyle("\ue8a5", DS.Hex(9741240u), text.ToUpperInvariant(), text.ToUpperInvariant());
	}
}
