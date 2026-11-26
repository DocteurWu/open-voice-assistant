using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.Json;

namespace HeyClicky.Contracts;

public static class Loc
{
	private static IReadOnlyDictionary<string, string>? table;

	private static string? translationsFolder;

	[ThreadStatic]
	private static (string Language, IReadOnlyDictionary<string, string>? Messages)? spoken;

	private static readonly Dictionary<string, IReadOnlyDictionary<string, string>?> spokenTables = new Dictionary<string, IReadOnlyDictionary<string, string>>();

	public static string CurrentCode { get; private set; } = "en";

	public static CultureInfo Culture => CultureInfo.GetCultureInfo(CurrentCode);

	public static bool IsRightToLeft { get; private set; }

	public static Func<string?>? SpokenLanguageSource { get; set; }

	public static event Action? LanguageChanged;

	public static void Load(string code, bool isRightToLeft, string translationsDirectory)
	{
		translationsFolder = translationsDirectory;
		if (code == "en")
		{
			Use("en", isRightToLeft: false, null);
			return;
		}
		try
		{
			Use(code, isRightToLeft, ReadTable(Path.Combine(translationsDirectory, code + ".json")));
		}
		catch (Exception ex)
		{
			Log.Warn("Localization", "translations for " + code + " did not load: " + ex.Message);
			Use("en", isRightToLeft: false, null);
		}
	}

	public static IReadOnlyDictionary<string, string> ReadTable(string path)
	{
		return ParseTable(File.ReadAllText(path));
	}

	public static IReadOnlyDictionary<string, string> ParseTable(string json)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		using JsonDocument jsonDocument = JsonDocument.Parse(json);
		foreach (JsonProperty item in jsonDocument.RootElement.EnumerateObject())
		{
			JsonElement value;
			if (item.Value.ValueKind == JsonValueKind.String)
			{
				dictionary[item.Name] = item.Value.GetString();
			}
			else if (item.Value.ValueKind == JsonValueKind.Object && item.Value.TryGetProperty("windows", out value) && value.ValueKind == JsonValueKind.String)
			{
				dictionary[item.Name] = value.GetString();
			}
		}
		return dictionary;
	}

	public static void NotifyLanguageChanged()
	{
		Loc.LanguageChanged?.Invoke();
	}

	public static void Use(string code, bool isRightToLeft, IReadOnlyDictionary<string, string>? translations)
	{
		CurrentCode = code;
		IsRightToLeft = isRightToLeft;
		table = translations;
	}

	public static string Text(string id, string english, params (string Name, object? Value)[] values)
	{
		(string Language, IReadOnlyDictionary<string, string>? Messages) obj = spoken ?? (CurrentCode, table);
		string item = obj.Language;
		IReadOnlyDictionary<string, string> item2 = obj.Messages;
		string value;
		string pattern = ((item2 != null && item2.TryGetValue(id, out value)) ? value : english);
		Dictionary<string, object> dictionary = new Dictionary<string, object>(values.Length);
		for (int i = 0; i < values.Length; i++)
		{
			(string Name, object? Value) tuple = values[i];
			string item3 = tuple.Name;
			object item4 = tuple.Value;
			dictionary[item3] = item4;
		}
		return MessageFormat.Format(pattern, dictionary, item);
	}

	public static T Spoken<T>(Func<T> make)
	{
		string text = SpokenLanguageSource?.Invoke();
		if (text == null || text == CurrentCode)
		{
			return make();
		}
		IReadOnlyDictionary<string, string> value = null;
		if (text != "en")
		{
			lock (spokenTables)
			{
				if (!spokenTables.TryGetValue(text, out value))
				{
					try
					{
						value = ((translationsFolder == null) ? null : ReadTable(Path.Combine(translationsFolder, text + ".json")));
					}
					catch (Exception ex)
					{
						Log.Warn("Localization", "spoken translations for " + text + " did not load: " + ex.Message);
					}
					spokenTables[text] = value;
				}
			}
			if (value == null)
			{
				return make();
			}
		}
		(string, IReadOnlyDictionary<string, string>)? tuple = spoken;
		spoken = (text, value);
		try
		{
			return make();
		}
		finally
		{
			spoken = tuple;
		}
	}

	public static string Server(string english)
	{
		if (!Strings.ServerTextIds.TryGetValue(english, out var value))
		{
			return english;
		}
		return Text(value, english);
	}
}
