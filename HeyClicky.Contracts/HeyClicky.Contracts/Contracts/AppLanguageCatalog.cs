using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace HeyClicky.Contracts;

public static class AppLanguageCatalog
{
	private sealed record Catalog(IReadOnlyList<AppLanguage> Languages, IReadOnlyDictionary<string, string[]> Countries);

	private static Catalog catalog = new Catalog(new AppLanguage[1]
	{
		new AppLanguage("en", "English", "English", Rtl: false, null)
	}, new Dictionary<string, string[]>());

	public static IReadOnlyList<AppLanguage> Languages => catalog.Languages;

	public static AppLanguage? Language(string? code)
	{
		return catalog.Languages.FirstOrDefault((AppLanguage l) => l.Code == code);
	}

	public static string? CodeForVoice(string? voiceCode)
	{
		if (voiceCode != null)
		{
			return catalog.Languages.FirstOrDefault((AppLanguage l) => l.Voice == voiceCode)?.Code;
		}
		return null;
	}

	public static void Load(string languagesJsonPath)
	{
		try
		{
			catalog = Parse(File.ReadAllText(languagesJsonPath));
		}
		catch (Exception ex)
		{
			Log.Warn("Localization", "languages.json did not load: " + ex.Message);
		}
	}

	public static void LoadJson(string json)
	{
		catalog = Parse(json);
	}

	private static Catalog Parse(string json)
	{
		using JsonDocument jsonDocument = JsonDocument.Parse(json);
		List<AppLanguage> list = new List<AppLanguage>();
		foreach (JsonElement item in jsonDocument.RootElement.GetProperty("languages").EnumerateArray())
		{
			list.Add(new AppLanguage(item.GetProperty("code").GetString(), item.GetProperty("native").GetString(), item.GetProperty("english").GetString(), item.GetProperty("rtl").GetBoolean(), (item.GetProperty("voice").ValueKind == JsonValueKind.String) ? item.GetProperty("voice").GetString() : null));
		}
		Dictionary<string, string[]> dictionary = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);
		foreach (JsonProperty item2 in jsonDocument.RootElement.GetProperty("countries").EnumerateObject())
		{
			dictionary[item2.Name] = (from c in item2.Value.EnumerateArray()
				select c.GetString()).ToArray();
		}
		return new Catalog(list, dictionary);
	}

	public static string? CodeForSystemTag(string tag)
	{
		string[] array = tag.Replace('_', '-').Split('-', StringSplitOptions.RemoveEmptyEntries);
		if (array.Length == 0)
		{
			return null;
		}
		string text = array[0].ToLowerInvariant();
		switch (text)
		{
		case "zh":
			if (array.Skip(1).Any(delegate(string p)
			{
				switch (p.ToLowerInvariant())
				{
				case "hant":
				case "tw":
				case "hk":
				case "mo":
					return true;
				default:
					return false;
				}
			}) || !Supported("zh-Hans"))
			{
				return null;
			}
			return "zh-Hans";
		case "pt":
			if (!Supported("pt-BR"))
			{
				return null;
			}
			return "pt-BR";
		case "iw":
			if (!Supported("he"))
			{
				return null;
			}
			return "he";
		default:
			if (!Supported(text))
			{
				return null;
			}
			return text;
		}
		static bool Supported(string code)
		{
			return catalog.Languages.Any((AppLanguage l) => l.Code == code);
		}
	}

	public static IReadOnlyList<string> SuggestedCodes(IEnumerable<string> systemTags, string? region)
	{
		List<string> list = systemTags.Select(CodeForSystemTag).OfType<string>().ToList();
		string[] value;
		object obj = ((region != null && catalog.Countries.TryGetValue(region, out value)) ? ((object)value) : ((object)Array.Empty<string>()));
		List<string> ordered = new List<string>();
		if (list.Count > 0 && list[0] != "en")
		{
			Add(list[0]);
		}
		string[] array = (string[])obj;
		for (int i = 0; i < array.Length; i++)
		{
			Add(array[i]);
		}
		foreach (string item in list)
		{
			Add(item);
		}
		Add("en");
		return ordered.Take(4).ToList();
		void Add(string code)
		{
			if (!ordered.Contains(code) && (object)Language(code) != null)
			{
				ordered.Add(code);
			}
		}
	}

	public static string DefaultVoiceId(string languageCode)
	{
		if (!(languageCode == "en"))
		{
			return "gemini:Leda";
		}
		return "marin";
	}
}
