using System;
using HeyClicky.Contracts;

namespace HeyClicky.Core.Ink;

public sealed record ClickyInkRoutineControl(string Id, string Title, int IntervalMinutes, bool IsPaused, bool IsPausedAfterFailures, bool IsRunning, DateTimeOffset NextRunAt, int RunCount)
{
	public static string NextRunWords(DateTimeOffset date, DateTimeOffset? now = null)
	{
		DateTimeOffset dateTimeOffset = date.ToLocalTime();
		DateTime date2 = (now ?? DateTimeOffset.Now).ToLocalTime().Date;
		string text = dateTimeOffset.ToString("t", Loc.Culture);
		if (dateTimeOffset.Date == date2)
		{
			return Strings.Common.TodayTime(text);
		}
		if (dateTimeOffset.Date == date2.AddDays(1.0))
		{
			return Strings.Common.Tomorrow(text);
		}
		return dateTimeOffset.ToString("ddd", Loc.Culture) + " " + text;
	}

	public static string CadenceWords(int minutes)
	{
		if (minutes != 10080)
		{
			return CadenceLabel(minutes);
		}
		return Strings.Common.EveryWeek;
	}

	public static string CadenceLabel(int minutes)
	{
		if (minutes % 1440 == 0)
		{
			return Strings.Common.EveryDays(minutes / 1440);
		}
		if (minutes % 60 == 0)
		{
			return Strings.Common.EveryHours(minutes / 60);
		}
		return Strings.Common.EveryMin(minutes);
	}
}
