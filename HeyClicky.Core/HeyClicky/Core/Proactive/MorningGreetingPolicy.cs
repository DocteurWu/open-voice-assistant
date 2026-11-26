using System;
using HeyClicky.Contracts;

namespace HeyClicky.Core.Proactive;

public static class MorningGreetingPolicy
{
	public const int WindowStartHour = 7;

	public const int WindowEndHour = 12;

	public static readonly TimeSpan PollInterval = TimeSpan.FromSeconds(15L);

	public static readonly TimeSpan ArmDelay = TimeSpan.FromSeconds(10L);

	public static readonly TimeSpan ActiveRecency = TimeSpan.FromSeconds(30L);

	public static readonly TimeSpan PostStreamHold = TimeSpan.FromSeconds(5L);

	public static readonly string[] Kaomoji = new string[17]
	{
		"＼(^_^ )", "( ^_^)／", "(^o^)", "(^\u203f^)", "(・∀・)", "(\uffe3▽\uffe3)", "( \u02d8▽\u02d8)", "(=^･^=)", "(^_^)v", "＼(^o^)／",
		"( \u00b4▽`)", "(⌒\u203f⌒)", "(\uff3e▽\uff3e)", "(・ω・)ノ", "(^-^)ノ", "( \u02d9▿\u02d9 )", "☀(^_^)☀"
	};

	public static readonly string[] Messages = new string[18]
	{
		Strings.App.GoodMorningBeautifulTodays,
		Strings.App.MorningDrinkAGlass,
		Strings.App.GoodMorningHopeYou,
		Strings.App.YoGoodMorningGlad,
		Strings.App.MorningNoRushToday,
		Strings.App.MorningOneThingAt,
		Strings.App.GoodMorningImAround,
		Strings.App.MorningGoGrabSome,
		Strings.App.MorningFreshDayClean,
		Strings.App.MorningBreakfastFirstGreatness,
		Strings.App.YoYouMadeIt,
		Strings.App.MorningTheSunsUp,
		Strings.App.HeyThereYouAre,
		Strings.App.GoodMorningTodaysTo,
		Strings.App.YoMorningHappyTo,
		Strings.App.MorningWhateverTodayBrings,
		Strings.App.GoodMorningItsA,
		Strings.App.MorningSmallWinsToday
	};

	public static bool IsWithinWindow(DateTime local)
	{
		if (local.Hour >= 7)
		{
			return local.Hour < 12;
		}
		return false;
	}

	public static string DayKey(DateTime local)
	{
		return $"{local.Year}-{local.Month}-{local.Day}";
	}

	public static string Pick(Random random)
	{
		return Kaomoji[random.Next(Kaomoji.Length)] + " " + Messages[random.Next(Messages.Length)];
	}

	public static TimeSpan UntilNextCheck(DateTime nowLocal, bool greetedToday)
	{
		if (!greetedToday && IsWithinWindow(nowLocal))
		{
			return PollInterval;
		}
		DateTime dateTime = nowLocal.Date.AddHours(7.0);
		TimeSpan timeSpan = ((nowLocal < dateTime) ? dateTime : dateTime.AddDays(1.0)) - nowLocal;
		if (!(timeSpan < PollInterval))
		{
			return timeSpan;
		}
		return PollInterval;
	}
}
