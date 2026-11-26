using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.Json;

namespace HeyClicky.Core.Voice;

public sealed class AnswerPillsRest
{
	public const int ClosesBeforeRest = 3;

	public const int IgnoresBeforeRest = 8;

	public const int LongestRestDays = 7;

	public const int UntappedRowsBeforeSnooze = 8;

	public static readonly TimeSpan UntappedRowsWindow = TimeSpan.FromMinutes(30L);

	public static readonly TimeSpan SnoozeLength = TimeSpan.FromHours(1);

	public int ClosedStreak { get; set; }

	public int IgnoredStreak { get; set; }

	public int RestCount { get; set; }

	public DateTimeOffset? RestingUntil { get; set; }

	public List<DateTimeOffset> UntappedRowTimes { get; set; } = new List<DateTimeOffset>();

	public DateTimeOffset? SnoozedUntil { get; set; }

	public bool PausedByUser { get; set; }

	public bool ResumedAfterPause { get; set; }

	public bool? AlwaysShowsPills { get; set; }

	public bool RestsWhenIgnored { get; set; }

	public bool IsResting(DateTimeOffset now)
	{
		DateTimeOffset? restingUntil = RestingUntil;
		if (restingUntil.HasValue)
		{
			DateTimeOffset valueOrDefault = restingUntil.GetValueOrDefault();
			return now < valueOrDefault;
		}
		return false;
	}

	public bool IsSnoozed(DateTimeOffset now)
	{
		DateTimeOffset? snoozedUntil = SnoozedUntil;
		if (snoozedUntil.HasValue)
		{
			DateTimeOffset valueOrDefault = snoozedUntil.GetValueOrDefault();
			return now < valueOrDefault;
		}
		return false;
	}

	public bool NoteRowWentUntapped(DateTimeOffset now)
	{
		if (IsSnoozed(now))
		{
			return false;
		}
		UntappedRowTimes.RemoveAll((DateTimeOffset time) => now - time > UntappedRowsWindow);
		UntappedRowTimes.Add(now);
		if (UntappedRowTimes.Count < 8)
		{
			return false;
		}
		SnoozedUntil = now + SnoozeLength;
		UntappedRowTimes.Clear();
		return true;
	}

	public string? SnoozeNote(DateTimeOffset now)
	{
		if (IsSnoozed(now))
		{
			DateTimeOffset? snoozedUntil = SnoozedUntil;
			if (snoozedUntil.HasValue)
			{
				string text = snoozedUntil.GetValueOrDefault().LocalDateTime.ToString("h:mm tt", CultureInfo.InvariantCulture);
				return "[Pills] They saw your last eight rows of pills within half an hour and tapped none, so pills are snoozed until " + text + ": write no askNext() and no {ask} buttons this turn.";
			}
		}
		return null;
	}

	public void NoteTapped()
	{
		ClosedStreak = 0;
		IgnoredStreak = 0;
		RestCount = 0;
		RestingUntil = null;
		UntappedRowTimes.Clear();
		SnoozedUntil = null;
	}

	public void NoteClosed(DateTimeOffset now)
	{
		ClosedStreak++;
		IgnoredStreak = 0;
		if (ClosedStreak >= 3)
		{
			StartRest(now);
		}
	}

	public void NoteIgnored(DateTimeOffset now)
	{
		IgnoredStreak++;
		if (IgnoredStreak >= 8)
		{
			StartRest(now);
		}
	}

	private void StartRest(DateTimeOffset now)
	{
		int num = Math.Min(7, 1 << Math.Min(RestCount, 3));
		RestingUntil = now.AddDays(num);
		RestCount++;
		ClosedStreak = 0;
		IgnoredStreak = 0;
	}

	public string? LiveStateNote(DateTimeOffset now)
	{
		if (IsResting(now))
		{
			DateTimeOffset? restingUntil = RestingUntil;
			if (restingUntil.HasValue)
			{
				DateTimeOffset valueOrDefault = restingUntil.GetValueOrDefault();
				string text = ((valueOrDefault.LocalDateTime.Date == now.LocalDateTime.Date) ? "later today" : valueOrDefault.LocalDateTime.ToString("dddd", CultureInfo.InvariantCulture));
				return "[Pills] They kept clearing your askNext() pills, so those rest until " + text + ": write no askNext() and no {ask} buttons this turn.";
			}
		}
		if (ClosedStreak > 0)
		{
			return "[Pills] They cleared your last " + ((ClosedStreak == 1) ? "row" : $"{ClosedStreak} rows") + " of askNext() pills without tapping one. Offer pills only when one question is clearly worth it, and at most two.";
		}
		if (IgnoredStreak >= 3)
		{
			return $"[Pills] They haven't tapped your last {IgnoredStreak} rows of askNext() pills. Offer fewer, only when a question is clearly worth it.";
		}
		return null;
	}

	public static AnswerPillsRest Load(string path)
	{
		try
		{
			return File.Exists(path) ? (JsonSerializer.Deserialize<AnswerPillsRest>(File.ReadAllText(path)) ?? new AnswerPillsRest()) : new AnswerPillsRest();
		}
		catch
		{
			return new AnswerPillsRest();
		}
	}

	public void Save(string path)
	{
		try
		{
			Directory.CreateDirectory(Path.GetDirectoryName(path));
			File.WriteAllText(path, JsonSerializer.Serialize(this));
		}
		catch (Exception ex)
		{
			Log.Warn("AnswerPills", "couldn't save the pills' rest: " + ex.Message);
		}
	}

	public static IReadOnlyList<(string Text, string Ask, bool Job)> ParsePayload(string payload)
	{
		List<(string, string, bool)> list = new List<(string, string, bool)>();
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(payload);
			if (jsonDocument.RootElement.ValueKind != JsonValueKind.Array)
			{
				return list;
			}
			foreach (JsonElement item2 in jsonDocument.RootElement.EnumerateArray())
			{
				if (item2.ValueKind != JsonValueKind.Object)
				{
					continue;
				}
				JsonElement value;
				string text = ((!item2.TryGetProperty("text", out value) || value.ValueKind != JsonValueKind.String) ? "" : (value.GetString()?.Trim() ?? ""));
				if (text.Length != 0)
				{
					JsonElement value2;
					string text2 = ((!item2.TryGetProperty("ask", out value2) || value2.ValueKind != JsonValueKind.String) ? "" : (value2.GetString()?.Trim() ?? ""));
					JsonElement value3;
					bool item = item2.TryGetProperty("job", out value3) && value3.ValueKind == JsonValueKind.True;
					list.Add((text, (text2.Length == 0) ? text : text2, item));
					if (list.Count == 3)
					{
						break;
					}
				}
			}
		}
		catch (JsonException)
		{
		}
		return list;
	}
}
