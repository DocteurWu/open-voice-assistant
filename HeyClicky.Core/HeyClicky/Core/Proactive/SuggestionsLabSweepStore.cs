using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;
using HeyClicky.Core.Auth;

namespace HeyClicky.Core.Proactive;

public sealed class SuggestionsLabSweepStore
{
	public const int MaximumSavedSweeps = 20;

	public string Directory { get; }

	public SuggestionsLabSweepStore(string? directory = null)
	{
		Directory = directory ?? AppPaths.Combine("SuggestionsLab");
	}

	public IReadOnlyList<SuggestionsLabSweep> Load(string? userId)
	{
		if (!System.IO.Directory.Exists(Directory))
		{
			return Array.Empty<SuggestionsLabSweep>();
		}
		List<SuggestionsLabSweep> list = new List<SuggestionsLabSweep>();
		foreach (string item in System.IO.Directory.EnumerateFiles(Directory, "*.json"))
		{
			SuggestionsLabSweep suggestionsLabSweep = Read(item);
			if ((object)suggestionsLabSweep != null && (userId == null || suggestionsLabSweep.UserId == userId))
			{
				list.Add(suggestionsLabSweep);
			}
		}
		return list.OrderByDescending((SuggestionsLabSweep s) => s.SavedAt).ToList();
	}

	public void Save(SuggestionsLabSweep sweep)
	{
		System.IO.Directory.CreateDirectory(Directory);
		AtomicFile.WriteAllBytes(Path.Combine(Directory, FileName(sweep)), JsonSerializer.SerializeToUtf8Bytes(sweep, SuggestionsLabJsonContext.Default.SuggestionsLabSweep));
		Prune();
	}

	public static string FileName(SuggestionsLabSweep sweep)
	{
		string text = sweep.SavedAt.UtcDateTime.ToString("yyyy-MM-dd'T'HH-mm-ss'Z'", CultureInfo.InvariantCulture);
		string text2 = new string(sweep.JobId.Where(delegate(char c)
		{
			bool flag = char.IsLetterOrDigit(c);
			if (!flag)
			{
				bool flag2 = ((c == '-' || c == '_') ? true : false);
				flag = flag2;
			}
			return flag;
		}).Take(8).ToArray());
		return text + "-" + ((text2.Length == 0) ? "sweep" : text2) + ".json";
	}

	private void Prune()
	{
		foreach (string item in System.IO.Directory.EnumerateFiles(Directory, "*.json").OrderByDescending<string, string>((string f) => Path.GetFileName(f), StringComparer.Ordinal).ToList()
			.Skip(20))
		{
			try
			{
				File.Delete(item);
			}
			catch (IOException)
			{
			}
			catch (UnauthorizedAccessException)
			{
			}
		}
	}

	public void Delete(Guid id)
	{
		if (!System.IO.Directory.Exists(Directory))
		{
			return;
		}
		foreach (string item in System.IO.Directory.EnumerateFiles(Directory, "*.json"))
		{
			SuggestionsLabSweep? suggestionsLabSweep = Read(item);
			if ((object)suggestionsLabSweep != null && suggestionsLabSweep.Id == id)
			{
				try
				{
					File.Delete(item);
				}
				catch (IOException)
				{
				}
				catch (UnauthorizedAccessException)
				{
				}
			}
		}
	}

	private static SuggestionsLabSweep? Read(string path)
	{
		try
		{
			return JsonSerializer.Deserialize(AtomicFile.ReadJson(path).Span, SuggestionsLabJsonContext.Default.SuggestionsLabSweep);
		}
		catch (Exception ex) when (((ex is JsonException || ex is IOException || ex is UnauthorizedAccessException || ex is NotSupportedException) ? 1 : 0) != 0)
		{
			return null;
		}
	}

	public static string Minutes(double seconds)
	{
		int num = (int)Math.Round(seconds, MidpointRounding.AwayFromZero);
		if (num < 60)
		{
			return $"{num}s";
		}
		return $"{num / 60}m {num % 60}s";
	}

	public static string DateLine(DateTimeOffset date, DateTimeOffset now, CultureInfo? culture = null)
	{
		if (culture == null)
		{
			culture = CultureInfo.CurrentCulture;
		}
		DateTimeOffset dateTimeOffset = date.ToLocalTime();
		string text = dateTimeOffset.ToString("t", culture);
		if (dateTimeOffset.Date == now.ToLocalTime().Date)
		{
			return "today at " + text;
		}
		return dateTimeOffset.ToString("MMM d, yyyy", culture) + " at " + text;
	}

	public static string Subtitle(SuggestionsLabSweep sweep)
	{
		List<string> list = new List<string> { $"{sweep.Cards.Count} card{((sweep.Cards.Count == 1) ? "" : "s")}" };
		double? durationSeconds = sweep.DurationSeconds;
		if (durationSeconds.HasValue)
		{
			double valueOrDefault = durationSeconds.GetValueOrDefault();
			list.Add("took " + Minutes(valueOrDefault));
		}
		string morningHeadline = sweep.MorningHeadline;
		if (morningHeadline != null)
		{
			list.Add("“" + morningHeadline + "”");
		}
		string text = string.Join(", ", from c in sweep.Cards.Take(3)
			select c.Title);
		return string.Join(" · ", list) + ((text.Length == 0) ? "" : ("\n" + text));
	}

	public static IReadOnlyList<ProactiveSuggestionCard> FreshCards(SuggestionsLabSweep sweep, DateTimeOffset now)
	{
		return sweep.Cards.Select((ProactiveSuggestionCard card) => card with
		{
			Id = Guid.NewGuid(),
			CheckReason = ProactiveCheckReason.Debug,
			ServerSuggestionId = null,
			CreatedAt = now,
			ViewedAt = null,
			GlancedAt = null
		}).ToList();
	}
}
