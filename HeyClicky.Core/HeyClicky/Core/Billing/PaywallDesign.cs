using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using HeyClicky.Contracts;
using HeyClicky.Core.Worker;

namespace HeyClicky.Core.Billing;

public static class PaywallDesign
{
	public static readonly string ChipOutlinePath = Normalized("M5 2.6C9 2.2 15 2.9 19 2.5C21 2.6 21.6 4 21.4 6C21.7 10 21.2 15 21.5 18.6C21.4 20.8 20 21.5 18 21.4C14 21.7 9 21.2 5.4 21.5C3.2 21.4 2.5 20 2.6 18C2.3 14 2.8 9 2.5 5.4C2.6 3.3 3.6 2.7 5 2.6Z");

	private static readonly double[] RowTilts = new double[8] { -3.0, 2.0, -1.0, 3.0, -2.0, 1.0, 0.0, -3.0 };

	private static readonly Regex Multiplier = new Regex("\\d+(\\.\\d+)?x", RegexOptions.CultureInvariant);

	private static readonly Dictionary<string, string> ShippedFaces = new Dictionary<string, string>(StringComparer.Ordinal)
	{
		["Lenny Rachitsky"] = "lenny",
		["Greg Brockman"] = "gdb",
		["Josh Pigford"] = "shpigford",
		["Aaron Epstein"] = "aaron",
		["William Wang"] = "wang"
	};

	private static readonly Dictionary<string, string> TweetUrls = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
	{
		["Lenny Rachitsky"] = "https://x.com/lennysan/status/2048867586964885516",
		["Greg Brockman"] = "https://x.com/gdb/status/2060955146952077653",
		["Josh Pigford"] = "https://x.com/Shpigford/status/2048709008836420092",
		["Aaron Epstein"] = "https://x.com/aaron_epstein/status/2066992416578785574",
		["William Wang"] = "https://x.com/iamwilliamwang/status/2041323236378775885"
	};

	public static PaywallCase CaseFor(PaywallPayload payload, PaywallSource source, string planPageTier, bool freeCountsPerDay)
	{
		PaywallCaseWords caseWords = payload.CaseWords;
		if ((object)caseWords != null)
		{
			return caseWords.Case;
		}
		if (payload.IsPaymentProblem)
		{
			return PaywallCase.PaymentProblem;
		}
		IReadOnlyList<PaywallPlanOption> readOnlyList = payload.PlanOptions ?? payload.Plans;
		if (readOnlyList != null && readOnlyList.Count == 0)
		{
			string text = payload.Credits?.ContactEmail;
			if (text == null || text.Length <= 0)
			{
				return PaywallCase.MaxedOut;
			}
			return PaywallCase.MaxOutOfUsage;
		}
		if (payload.UpgradeOptions.Count == 0)
		{
			return PaywallCase.OtherUpgrade;
		}
		if (source.ShowsPlansPage())
		{
			return PaywallCase.PlansPage;
		}
		switch (source)
		{
		case PaywallSource.IntegrationLimit:
			return PaywallCase.AppLimitFirst;
		case PaywallSource.CustomConnectorLimit:
			return PaywallCase.CustomConnector;
		default:
			if (source == PaywallSource.LimitHit && payload.Reason == "quota_exceeded" && payload.Surface != "dictation")
			{
				return planPageTier switch
				{
					"free" => freeCountsPerDay ? PaywallCase.FreeOutOfUsageDaily : PaywallCase.FreeOutOfUsageMonthly, 
					"mini" => PaywallCase.MiniOutOfUsage, 
					"pro" => PaywallCase.ProOutOfUsage, 
					_ => PaywallCase.OtherUpgrade, 
				};
			}
			return PaywallCase.OtherUpgrade;
		}
	}

	public static PaywallCaseWords WordsFor(PaywallCase paywallCase, PaywallPayload payload, bool freeCountsPerDay, CultureInfo? culture = null)
	{
		PaywallCaseWords caseWords = payload.CaseWords;
		if ((object)caseWords != null)
		{
			return caseWords;
		}
		string resetDate = ResetDateLabel(payload.ResetAt, culture ?? Loc.Culture);
		string line = ((payload.Body.Length > 0) ? Loc.Server(payload.Body) : null);
		string footnote = UsageFootnote(freeCountsPerDay);
		bool pageHasMini = payload.UpgradeOptions.Any((PaywallPlanOption option) => option.Key == "mini");
		switch (paywallCase)
		{
		case PaywallCase.PlansPage:
			return new PaywallCaseWords(paywallCase, Strings.Billing.ChooseYourFighter, Strings.Billing.CancelAnytime, footnote);
		case PaywallCase.FreeOutOfUsageDaily:
		case PaywallCase.MiniOutOfUsage:
		case PaywallCase.ProOutOfUsage:
		case PaywallCase.MaxOutOfUsage:
			return OutOfUsageWords(paywallCase, pageHasMini, resetDate);
		case PaywallCase.AppLimitFirst:
		case PaywallCase.AppLimitAgain:
			return AppLimitWords(null, Array.Empty<string>(), 2, (paywallCase != PaywallCase.AppLimitAgain) ? 1 : 2);
		case PaywallCase.CustomConnector:
			return CustomConnectorWords();
		case PaywallCase.PaymentProblem:
			return new PaywallCaseWords(paywallCase, Loc.Server(payload.Title), Strings.Billing.UpdateYourPaymentMethod, null);
		case PaywallCase.MaxedOut:
			return new PaywallCaseWords(paywallCase, Loc.Server(payload.Title), Strings.Billing.YoureOnOurBiggest, null);
		default:
			return new PaywallCaseWords(paywallCase, Loc.Server(payload.Title), line, footnote);
		}
	}

	public static PaywallCaseWords? OutOfUsageWords(PaywallCase paywallCase, bool pageHasMini, string? resetDate)
	{
		switch (paywallCase)
		{
		case PaywallCase.FreeOutOfUsageDaily:
			return pageHasMini ? new PaywallCaseWords(paywallCase, Strings.Billing.IAmOutOfPower, Strings.Billing.YourUsageResetsAtMidnightUpgrade, UsageFootnote(freeCountsPerDay: true)) : new PaywallCaseWords(paywallCase, Strings.Billing.ImOutOfJuiceForToday, Strings.Billing.YourUsageResetsAtMidnightPro, UsageFootnote(freeCountsPerDay: true));
		case PaywallCase.MiniOutOfUsage:
		{
			string imOutOfUsageForThisMonth = Strings.Billing.ImOutOfUsageForThisMonth;
			string line2;
			if (resetDate != null)
			{
				line2 = Strings.Billing.YourUsageResetsOnDateKeepGoing(resetDate);
			}
			else
			{
				line2 = Strings.Billing.YourUsageResetsNextMonthKeepGoing;
			}
			return new PaywallCaseWords(paywallCase, imOutOfUsageForThisMonth, line2, Strings.Billing.YouMoveToProMaxRightAway);
		}
		case PaywallCase.ProOutOfUsage:
		{
			string yourProUsageIsAt = Strings.Billing.YourProUsageIsAt100;
			string line3;
			if (resetDate != null)
			{
				line3 = Strings.Billing.YourUsageResetsOnDateKeepGoing(resetDate);
			}
			else
			{
				line3 = Strings.Billing.YourUsageResetsNextMonthKeepGoing;
			}
			return new PaywallCaseWords(paywallCase, yourProUsageIsAt, line3, Strings.Billing.YouMoveToMaxRightAway);
		}
		case PaywallCase.MaxOutOfUsage:
		{
			string wowYouRanOutOfMax = Strings.Billing.WowYouRanOutOfMax;
			string line;
			if (resetDate != null)
			{
				line = Strings.Billing.YouGotALotDoneDate(resetDate);
			}
			else
			{
				line = Strings.Billing.YouGotALotDoneNextMonth;
			}
			return new PaywallCaseWords(paywallCase, wowYouRanOutOfMax, line, null);
		}
		default:
			return null;
		}
	}

	public static PaywallCaseWords? OutOfUsageWords(string tier, string? resetAt, CultureInfo? culture = null)
	{
		PaywallCase? paywallCase = tier switch
		{
			"free" => PaywallCase.FreeOutOfUsageDaily, 
			"mini" => PaywallCase.MiniOutOfUsage, 
			"pro" => PaywallCase.ProOutOfUsage, 
			"max" => PaywallCase.MaxOutOfUsage, 
			_ => null, 
		};
		if (paywallCase.HasValue)
		{
			PaywallCase valueOrDefault = paywallCase.GetValueOrDefault();
			return OutOfUsageWords(valueOrDefault, pageHasMini: false, ResetDateLabel(resetAt, culture ?? Loc.Culture));
		}
		return null;
	}

	public static string UsageFootnote(bool freeCountsPerDay)
	{
		return Strings.Billing.UsageLimitsApply(freeCountsPerDay ? Strings.Billing.FreeResetsDailyPaid : Strings.Billing.ResetsMonthly);
	}

	public static PaywallCaseWords AppLimitWords(string? appName, IReadOnlyList<string> connectedAppNames, int limit, int distinctAppsBlocked)
	{
		List<string> list = (from name in connectedAppNames
			where name.Trim().Length > 0
			select name.Trim()).ToList();
		string text = ((list.Count > 0) ? NaturalList(list) : null);
		string footnote = ((text == null) ? null : Strings.Integrations.AppsKeepWorkingOnFree(list.Count, text));
		if (distinctAppsBlocked >= 2)
		{
			return new PaywallCaseWords(PaywallCase.AppLimitAgain, Strings.Integrations.YouTriedToConnectMoreApps(distinctAppsBlocked), Strings.Integrations.FreeFitsAndYoursAreFull(limit, "100+"), footnote);
		}
		string text2;
		if (appName != null && appName.Length > 0)
		{
			text2 = Strings.Integrations.ConnectAppWithPro(appName.Trim());
		}
		else
		{
			text2 = Strings.Integrations.ConnectMoreAppsWithPro;
		}
		string title = text2;
		string line = ((text != null) ? Strings.Integrations.FreeConnectsAppsYouveGot(limit, text) : Strings.Integrations.FreeConnectsAppsPro(limit));
		return new PaywallCaseWords(PaywallCase.AppLimitFirst, title, line, footnote);
	}

	public static PaywallCaseWords CustomConnectorWords()
	{
		return new PaywallCaseWords(PaywallCase.CustomConnector, Strings.Integrations.AddYourOwnConnectorsWithPro, Strings.Integrations.BringAnyMcpServer, Strings.Integrations.AppsYouAlreadyConnected);
	}

	public static string NaturalList(IReadOnlyList<string> names)
	{
		switch (names.Count)
		{
		case 0:
			return "";
		case 1:
			return names[0];
		default:
			return Strings.Common.And(string.Join(", ", names.Take(names.Count - 1)), names[names.Count - 1]);
		}
	}

	public static string? ResetDateLabel(string? resetAt, CultureInfo culture)
	{
		DateTimeOffset? dateTimeOffset = CreditsUsageText.ParseDate(resetAt);
		if (dateTimeOffset.HasValue)
		{
			DateTimeOffset valueOrDefault = dateTimeOffset.GetValueOrDefault();
			string monthDayPattern = culture.DateTimeFormat.MonthDayPattern;
			monthDayPattern = (monthDayPattern.Contains("MMMM", StringComparison.Ordinal) ? monthDayPattern.Replace("MMMM", "MMM", StringComparison.Ordinal) : monthDayPattern);
			return valueOrDefault.ToLocalTime().ToString(monthDayPattern, culture);
		}
		return null;
	}

	public static bool ShowsFullLists(PaywallCase paywallCase)
	{
		return paywallCase == PaywallCase.PlansPage;
	}

	private static double MultipleFromLabel(string label, double fallback)
	{
		if (!double.TryParse(label.TrimEnd('x', 'X'), NumberStyles.Float, CultureInfo.InvariantCulture, out var result) || !(result > 0.0))
		{
			return fallback;
		}
		return result;
	}

	public static PaywallCardFeatures FeaturesFor(PaywallCase paywallCase, PaywallPlanOption plan, PlanCardCopy copy, bool maxAlone, string maxMultiplierLabel, string? currentTier = null)
	{
		IReadOnlyList<string> features = plan.Features;
		IReadOnlyList<string> readOnlyList = ((features != null && features.Count > 0) ? features : copy.Features);
		string heading = plan.FeaturesHeading ?? copy.FeaturesHeading;
		if (ShowsFullLists(paywallCase) || readOnlyList.Count == 0)
		{
			return new PaywallCardFeatures(heading, readOnlyList);
		}
		string text = readOnlyList[0];
		switch (plan.Key)
		{
		case "mini":
		{
			string text3 = text;
			string[] miniFeatureLines = PlanCardCopy.MiniFeatureLines;
			int num = 0;
			string[] array = new string[1 + miniFeatureLines.Length];
			array[num] = text3;
			num++;
			ReadOnlySpan<string> readOnlySpan = new ReadOnlySpan<string>(miniFeatureLines);
			readOnlySpan.CopyTo(new Span<string>(array).Slice(num, readOnlySpan.Length));
			num += readOnlySpan.Length;
			return new PaywallCardFeatures(heading, new global::_003C_003Ez__ReadOnlyArray<string>(array));
		}
		case "max":
			if (paywallCase == PaywallCase.MiniOutOfUsage)
			{
				text = Strings.Billing.TimesMoreUsageThanMini(PlanCardCopy.TimesLabel(2.5 * MultipleFromLabel(maxMultiplierLabel, 5.0)));
			}
			else if (currentTier == "pro" || maxAlone || paywallCase == PaywallCase.ProOutOfUsage)
			{
				text = Strings.Billing.TimesMoreUsageThanPro(maxMultiplierLabel);
			}
			return new PaywallCardFeatures(heading, new global::_003C_003Ez__ReadOnlyArray<string>(new string[5]
			{
				text,
				Strings.Billing.MoreOfEverythingInPro,
				Strings.Billing.TalkAndDrawWithout,
				Strings.Billing.BigProjectsDayAfter,
				Strings.Billing.EmailUsForMore
			}));
		case "pro":
		{
			string text2 = Strings.Billing.GmailDocsCalendarAndApps("100+");
			switch (paywallCase)
			{
			case PaywallCase.MiniOutOfUsage:
				return new PaywallCardFeatures(Strings.Billing.EverythingInMiniPlus, new global::_003C_003Ez__ReadOnlyArray<string>(new string[5]
				{
					Strings.Billing.TimesMoreUsageThanMini("2.5x"),
					Strings.Billing.DrawingsWheneverYouAsk,
					Strings.Billing.AgentsThatResearchWrite,
					Strings.Billing.WalkthroughsAllTheWay,
					Strings.Billing.HeyclickyDrivesYourMac
				}));
			case PaywallCase.AppLimitFirst:
			case PaywallCase.AppLimitAgain:
				return new PaywallCardFeatures(heading, new global::_003C_003Ez__ReadOnlyArray<string>(new string[5]
				{
					text,
					text2,
					Strings.Billing.YourOwnConnectorsMcp,
					Strings.Billing.AgentsThatResearchWrite,
					Strings.Billing.HeyclickyDrivesYourMac
				}));
			case PaywallCase.CustomConnector:
				return new PaywallCardFeatures(heading, new global::_003C_003Ez__ReadOnlyArray<string>(new string[5]
				{
					text,
					Strings.Billing.YourOwnConnectorsMcp,
					text2,
					Strings.Billing.AgentsThatResearchWrite,
					Strings.Billing.HeyclickyDrivesYourMac
				}));
			default:
				return new PaywallCardFeatures(heading, new global::_003C_003Ez__ReadOnlyArray<string>(new string[5]
				{
					text,
					Strings.Billing.DrawingsWheneverYouAsk,
					Strings.Billing.AgentsThatResearchWrite,
					text2,
					Strings.Billing.HeyclickyDrivesYourMac
				}));
			}
		}
		default:
			return new PaywallCardFeatures(heading, readOnlyList);
		}
	}

	public static PaywallPaperGlyph GlyphFor(string line, bool isUsageLine)
	{
		if (isUsageLine)
		{
			return PaywallPaperGlyph.Gauge;
		}
		string lowered = line.ToLowerInvariant();
		if (Has("where to click"))
		{
			return PaywallPaperGlyph.Cursor;
		}
		if (Has("3d") || Has("photo"))
		{
			return PaywallPaperGlyph.Photo;
		}
		if (Has("draw") && Has("without counting"))
		{
			return PaywallPaperGlyph.Chat;
		}
		if (Has("draw"))
		{
			return PaywallPaperGlyph.Pencil;
		}
		if (Has("routine"))
		{
			return PaywallPaperGlyph.Clock;
		}
		if (Has("big projects"))
		{
			return PaywallPaperGlyph.Folder;
		}
		if (Has("many agents") || Has("more of everything"))
		{
			return PaywallPaperGlyph.Layers;
		}
		if (Has("agent"))
		{
			return PaywallPaperGlyph.Sparkle;
		}
		if (Has("walkthrough"))
		{
			return PaywallPaperGlyph.List;
		}
		if (Has("drive"))
		{
			return PaywallPaperGlyph.Mouse;
		}
		if (Has("dictation"))
		{
			return PaywallPaperGlyph.Mic;
		}
		if (Has("connector") || Has("mcp"))
		{
			return PaywallPaperGlyph.Plug;
		}
		if (Has("email us"))
		{
			return PaywallPaperGlyph.Mail;
		}
		if (Has("gmail") || Has("docs"))
		{
			return PaywallPaperGlyph.Mail;
		}
		if (Has("connect") && Has("app"))
		{
			return PaywallPaperGlyph.Apps;
		}
		if (Has("usage") || Has("a day") || Has("limit"))
		{
			return PaywallPaperGlyph.Gauge;
		}
		if (Has("voice") || Has("screen") || Has("answers"))
		{
			return PaywallPaperGlyph.Chat;
		}
		return PaywallPaperGlyph.Sparkle;
		bool Has(string part)
		{
			return lowered.Contains(part, StringComparison.Ordinal);
		}
	}

	public static (string Path, PaywallPaperStock Stock) Glyph(PaywallPaperGlyph glyph)
	{
		return glyph switch
		{
			PaywallPaperGlyph.Gauge => (Path: Normalized("M4 16a8 8 0 1 1 16 0M12 16l4-5"), Stock: PaywallPaperStock.Sky), 
			PaywallPaperGlyph.Cursor => (Path: Normalized("M5 3l14 7-6 2-2 6z"), Stock: PaywallPaperStock.Sky), 
			PaywallPaperGlyph.Chat => (Path: Normalized("M4 5h16v11H9l-5 4z"), Stock: PaywallPaperStock.Periwinkle), 
			PaywallPaperGlyph.Sparkle => (Path: Normalized("M12 3l2 7 7 2-7 2-2 7-2-7-7-2 7-2z"), Stock: PaywallPaperStock.Periwinkle), 
			PaywallPaperGlyph.Pencil => (Path: Normalized("M4 20l4-1 11-11-3-3L5 16z"), Stock: PaywallPaperStock.Peach), 
			PaywallPaperGlyph.Apps => (Path: Normalized("M4 4h6v6H4zM14 4h6v6h-6zM4 14h6v6H4zM14 14h6v6h-6z"), Stock: PaywallPaperStock.Mint), 
			PaywallPaperGlyph.List => (Path: Normalized("M9 6h11M9 12h11M9 18h11M4.5 6h.01M4.5 12h.01M4.5 18h.01"), Stock: PaywallPaperStock.Mint), 
			PaywallPaperGlyph.Photo => (Path: Normalized("M3 5h18v14H3zM3 16l5-5 5 5 3-3 5 5"), Stock: PaywallPaperStock.Butter), 
			PaywallPaperGlyph.Mouse => (Path: Normalized("M7 9a5 5 0 0 1 10 0v6a5 5 0 0 1-10 0zM12 4v5"), Stock: PaywallPaperStock.Peach), 
			PaywallPaperGlyph.Mic => (Path: Normalized("M9 4a3 3 0 0 1 6 0v6a3 3 0 0 1-6 0zM5 10a7 7 0 0 0 14 0M12 17v3"), Stock: PaywallPaperStock.Mint), 
			PaywallPaperGlyph.Clock => (Path: Normalized("M12 3a9 9 0 1 1 0 18a9 9 0 1 1 0-18zM12 7v5l3 2"), Stock: PaywallPaperStock.Butter), 
			PaywallPaperGlyph.Layers => (Path: Normalized("M12 3l9 5-9 5-9-5zM3 13l9 5 9-5"), Stock: PaywallPaperStock.Periwinkle), 
			PaywallPaperGlyph.Mail => (Path: Normalized("M3 5h18v14H3zM3 6l9 7 9-7"), Stock: PaywallPaperStock.Blush), 
			PaywallPaperGlyph.Folder => (Path: Normalized("M3 6h6l2 2h10v11H3z"), Stock: PaywallPaperStock.Kraft), 
			PaywallPaperGlyph.Plug => (Path: Normalized("M8 3v5M16 3v5M6 8h12v4a6 6 0 0 1-12 0zM12 18v3"), Stock: PaywallPaperStock.Blush), 
			PaywallPaperGlyph.Gift => (Path: Normalized("M4 10h16v10H4zM3 7h18v3H3zM12 7v13M12 7c-1.5-3-5-3-5-1s3 1 5 1c2 0 5 1 5-1s-3.5-2-5 1"), Stock: PaywallPaperStock.Blush), 
			PaywallPaperGlyph.Tag => (Path: Normalized("M3 12V4h8l10 10-8 8zM7.5 8h.01"), Stock: PaywallPaperStock.Sky), 
			PaywallPaperGlyph.Reset => (Path: Normalized("M4 12a8 8 0 1 0 2.3-5.7M4 4v5h5"), Stock: PaywallPaperStock.Butter), 
			PaywallPaperGlyph.Card => (Path: Normalized("M3 6h18v12H3zM3 10h18M7 15h4"), Stock: PaywallPaperStock.Blush), 
			PaywallPaperGlyph.Up => (Path: Normalized("M12 19V5M6 11l6-6 6 6"), Stock: PaywallPaperStock.Mint), 
			PaywallPaperGlyph.Person => (Path: Normalized("M12 4a4 4 0 1 1 0 8a4 4 0 1 1 0-8zM4.5 20.5c1-3.6 4-5.5 7.5-5.5s6.5 1.9 7.5 5.5"), Stock: PaywallPaperStock.Sky), 
			PaywallPaperGlyph.Globe => (Path: Normalized("M12 3a9 9 0 1 1 0 18a9 9 0 1 1 0-18zM3 12h18M12 3c3.2 3.2 3.2 14.8 0 18M12 3c-3.2 3.2-3.2 14.8 0 18"), Stock: PaywallPaperStock.Mint), 
			PaywallPaperGlyph.Wave => (Path: Normalized("M4 10v4M8 7v10M12 4v16M16 7v10M20 10v4"), Stock: PaywallPaperStock.Periwinkle), 
			PaywallPaperGlyph.Gear => (Path: Normalized("M12 8.5a3.5 3.5 0 1 1 0 7a3.5 3.5 0 1 1 0-7zM12 3v3M12 18v3M3 12h3M18 12h3M5.6 5.6l2.1 2.1M16.3 16.3l2.1 2.1M5.6 18.4l2.1-2.1M16.3 7.7l2.1-2.1"), Stock: PaywallPaperStock.Kraft), 
			PaywallPaperGlyph.Keys => (Path: Normalized("M3 6h18v12H3zM7 10h.01M11 10h.01M15 10h.01M8 14h8"), Stock: PaywallPaperStock.Butter), 
			PaywallPaperGlyph.Wrench => (Path: Normalized("M15 3a5 5 0 0 0-4.6 6.9l-6.9 6.9a1.8 1.8 0 0 0 2.5 2.5l6.9-6.9A5 5 0 0 0 20.8 8l-3 3-2.8-.8-.8-2.8 3-3A5 5 0 0 0 15 3z"), Stock: PaywallPaperStock.Kraft), 
			_ => (Path: Normalized("M12 3l2.6 5.6 6 .7-4.5 4.1 1.2 6-5.3-3-5.3 3 1.2-6L3.4 9.3l6-.7z"), Stock: PaywallPaperStock.Butter), 
		};
	}

	public static (uint Wash, uint Deep) StockColors(PaywallPaperStock stock)
	{
		return stock switch
		{
			PaywallPaperStock.Sky => (Wash: 14149119u, Deep: 1784460u), 
			PaywallPaperStock.Butter => (Wash: 16707271u, Deep: 5913088u), 
			PaywallPaperStock.Mint => (Wash: 13889756u, Deep: 1923635u), 
			PaywallPaperStock.Periwinkle => (Wash: 14933759u, Deep: 2832784u), 
			PaywallPaperStock.Peach => (Wash: 16768457u, Deep: 9059087u), 
			PaywallPaperStock.Blush => (Wash: 16762849u, Deep: 8003381u), 
			_ => (Wash: 15655887u, Deep: 5913878u), 
		};
	}

	public static double TiltFor(int rowIndex)
	{
		return RowTilts[(rowIndex % RowTilts.Length + RowTilts.Length) % RowTilts.Length];
	}

	public static double GlyphStrokeWidth(double chipSize)
	{
		if (!(chipSize > 30.0))
		{
			return 3.4;
		}
		return 2.6;
	}

	public static IReadOnlyList<(double X, double Y)> PenUnderlinePoints(int seed, double width, double height)
	{
		return (from step in Enumerable.Range(0, 7)
			select (1.5 + (width - 5.0) * (double)step / 6.0, height / 2.0 + Wobble(step) + (double)step / 6.0 * 0.8)).ToList();
		double Wobble(int step)
		{
			double num = Math.Sin((double)(seed * 31 + step * 17) * 12.9898) * 43758.5453;
			return (num - Math.Floor(num)) * 2.2 - 1.1;
		}
	}

	public static IReadOnlyList<((double X, double Y) Control, (double X, double Y) End)> PenUnderlineSegments(IReadOnlyList<(double X, double Y)> points)
	{
		List<((double, double), (double, double))> list = new List<((double, double), (double, double))>();
		for (int i = 1; i < points.Count; i++)
		{
			(double, double) item = ((i + 1 < points.Count) ? ((points[i].X + points[i + 1].X) / 2.0, (points[i].Y + points[i + 1].Y) / 2.0) : points[i]);
			list.Add((points[i], item));
		}
		return list;
	}

	public static IReadOnlyList<(string Text, bool Bold)> SplitMultiplier(string line)
	{
		Match match = Multiplier.Match(line);
		if (!match.Success)
		{
			return new _003C_003Ez__ReadOnlySingleElementList<(string, bool)>((line, false));
		}
		List<(string, bool)> list = new List<(string, bool)>();
		if (match.Index > 0)
		{
			list.Add((line.Substring(0, match.Index), false));
		}
		list.Add((match.Value, true));
		if (match.Index + match.Length < line.Length)
		{
			int num = match.Index + match.Length;
			list.Add((line.Substring(num, line.Length - num), false));
		}
		return list;
	}

	public static string Normalized(string svgPath)
	{
		StringBuilder output = new StringBuilder(svgPath.Length + 16);
		int i = 0;
		while (i < svgPath.Length)
		{
			char c = svgPath[i];
			if (char.IsLetter(c))
			{
				Separate();
				output.Append(c);
				i++;
			}
			else if (char.IsDigit(c) || c == '.' || c == '-' || c == '+')
			{
				int num = i;
				if ((c == '+' || c == '-') ? true : false)
				{
					i++;
				}
				for (bool flag = false; i < svgPath.Length && (char.IsDigit(svgPath[i]) || (svgPath[i] == '.' && !flag)); i++)
				{
					if (svgPath[i] == '.')
					{
						flag = true;
					}
				}
				int num2 = num;
				string text = svgPath.Substring(num2, i - num2);
				if (text.StartsWith('.'))
				{
					text = "0" + text;
				}
				else if (text.StartsWith("-.", StringComparison.Ordinal))
				{
					string text2 = text;
					text = "-0" + text2.Substring(1, text2.Length - 1);
				}
				else if (text.StartsWith("+.", StringComparison.Ordinal))
				{
					string text2 = text;
					text = "0" + text2.Substring(1, text2.Length - 1);
				}
				else if (text.StartsWith('+'))
				{
					string text2 = text;
					text = text2.Substring(1, text2.Length - 1);
				}
				Separate();
				output.Append(text);
			}
			else
			{
				i++;
			}
		}
		return output.ToString();
		void Separate()
		{
			if (output.Length > 0)
			{
				StringBuilder stringBuilder = output;
				if (stringBuilder[stringBuilder.Length - 1] != ' ')
				{
					output.Append(' ');
				}
			}
		}
	}

	public static string CompareCell(string cell)
	{
		if (!(cell == Strings.Common.Yes))
		{
			if (!(cell == Strings.Common.No))
			{
				return cell;
			}
			return "—";
		}
		return "✓";
	}

	public static string? QuoteUrl(PaywallQuote quote)
	{
		string url = quote.Url;
		if (url == null || url.Length <= 0 || !IsHttpsUrl(url))
		{
			return TweetUrlFor(quote.Name);
		}
		return url;
	}

	public static string? QuoteHandle(PaywallQuote quote)
	{
		string text = quote.Handle?.Trim();
		if (text != null && text.Length > 0)
		{
			if (!text.StartsWith('@'))
			{
				return "@" + text;
			}
			return text;
		}
		if (!IsXPost(quote) || !Uri.TryCreate(QuoteUrl(quote), UriKind.Absolute, out Uri result))
		{
			return null;
		}
		string text2 = result.AbsolutePath.Split('/', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault();
		if (text2 == null || text2.Length <= 0 || !(text2 != "i"))
		{
			return null;
		}
		return "@" + text2;
	}

	public static bool IsXPost(PaywallQuote quote)
	{
		string text = QuoteUrl(quote);
		if (text == null || !Uri.TryCreate(text, UriKind.Absolute, out Uri result))
		{
			return false;
		}
		string text2 = result.Host.ToLowerInvariant();
		bool flag = ((text2 == "x.com" || text2 == "twitter.com") ? true : false);
		if (!flag && !text2.EndsWith(".x.com"))
		{
			return text2.EndsWith(".twitter.com");
		}
		return true;
	}

	public static string? QuotePhotoUrl(PaywallQuote quote)
	{
		string photoUrl = quote.PhotoUrl;
		if (photoUrl == null || photoUrl.Length <= 0 || !Uri.TryCreate(photoUrl, UriKind.Absolute, out Uri result) || !(result.Scheme == Uri.UriSchemeHttps))
		{
			return null;
		}
		return photoUrl;
	}

	public static string? FaceFor(string name)
	{
		if (!ShippedFaces.TryGetValue(name, out string value))
		{
			return null;
		}
		return value;
	}

	public static IReadOnlyList<PaywallQuote> FacesIn(IReadOnlyList<PaywallQuote> quotes)
	{
		return quotes.Where((PaywallQuote q) => q.Face != false && (QuotePhotoUrl(q) != null || FaceFor(q.Name) != null)).Take(5).ToList();
	}

	public static string? TweetUrlFor(string name)
	{
		if (!TweetUrls.TryGetValue(name.Trim(), out string value))
		{
			return null;
		}
		return value;
	}

	private static bool IsHttpsUrl(string url)
	{
		if (Uri.TryCreate(url, UriKind.Absolute, out Uri result))
		{
			return result.Scheme == Uri.UriSchemeHttps;
		}
		return false;
	}
}
