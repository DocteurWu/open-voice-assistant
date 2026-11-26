using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using HeyClicky.Contracts;

namespace HeyClicky.Core.Billing;

public sealed record PlanCardCopy(string Subtitle, string Tagline, string FeaturesHeading, IReadOnlyList<string> Features)
{
	public static string[] MiniFeatureLines => new string[4]
	{
		Strings.Billing.DrawingsWhenYouNeedOne,
		Strings.Billing.AgentsForQuickResearch,
		Strings.Billing.GmailDocsCalendarAndApps("100+"),
		Strings.Billing.DrivesYourComputerForQuickJobs
	};

	private static string[] PaidFeatureLines => new string[7]
	{
		Strings.Billing.DrawingsWheneverYouAsk,
		Strings.Billing.GmailDocsCalendarAndApps("100+"),
		Strings.Billing.AgentsThatResearchWrite,
		Strings.Billing.WalkthroughsAllTheWay,
		Strings.Billing.RealPhotosAnd3d,
		Strings.Billing.HeyclickyDrivesYourMac,
		Strings.Billing.UnlimitedDictation
	};

	public const string ConnectableAppsLabel = "100+";

	public static string ForThisComputer(string line)
	{
		return line.Replace("your Mac", "your PC", StringComparison.Ordinal);
	}

	public static PlanCardCopy For(string plan, bool plansUseCredits, int agentsCap, string maxMultiplierLabel = "5x", double miniShareOfPro = 0.4)
	{
		return For(plan, new PlanCardContext(plansUseCredits, agentsCap, maxMultiplierLabel, miniShareOfPro));
	}

	public static PlanCardCopy For(string plan, PlanCardContext context)
	{
		string often = (context.FreeCountsPerDay ? Strings.Billing.AFewTimesADay : Strings.Billing.AFewTimesAMonth2);
		string text6;
		string text4;
		string text;
		string text3;
		string text5;
		string helpWithTheEveryday;
		string everythingInFreePlus;
		string text8;
		string likeAFriendWho;
		string everythingInFreePlus2;
		string text7;
		string[] array;
		string[] miniFeatureLines;
		ReadOnlySpan<string> readOnlySpan;
		int num;
		switch (plan)
		{
		case "free":
		{
			string text2 = (context.FreeCountsPerDay ? Strings.Billing.LimitedUsageEveryDay : Strings.Billing.LimitedUsageEveryMonth);
			List<string> list = new List<string>
			{
				text2,
				Strings.Billing.ShowsYouWhereTo,
				Strings.Billing.AnswersAboutYourScreen,
				Strings.Billing.AgentsOften(often),
				Strings.Billing.DrawingsOften(often)
			};
			int? freeConnectedAppsCap = context.FreeConnectedAppsCap;
			if (freeConnectedAppsCap.HasValue)
			{
				int valueOrDefault2 = freeConnectedAppsCap.GetValueOrDefault();
				list.Add(FreeAppsLine(valueOrDefault2));
			}
			return new PlanCardCopy(Strings.Billing.SeeWhatHeyclickyCan, text2, "", list);
		}
		case "mini":
		{
			double? proMultipleOfFree = context.MiniMultipleOfFree;
			if (proMultipleOfFree.HasValue)
			{
				double valueOrDefault5 = proMultipleOfFree.GetValueOrDefault();
				if (valueOrDefault5 > 0.0)
				{
					text6 = UsageAgainstFreeLine(valueOrDefault5);
					goto IL_010e;
				}
			}
			text6 = Strings.Billing.OfProsUsageEvery(ShareLabel(context.MiniShareOfPro));
			goto IL_010e;
		}
		case "max":
		{
			double? proMultipleOfFree = context.ProMultipleOfFree;
			if (proMultipleOfFree.HasValue)
			{
				double valueOrDefault3 = proMultipleOfFree.GetValueOrDefault();
				if (valueOrDefault3 > 0.0)
				{
					proMultipleOfFree = context.MaxMultiplier;
					if (proMultipleOfFree.HasValue)
					{
						double valueOrDefault4 = proMultipleOfFree.GetValueOrDefault();
						text4 = UsageAgainstFreeLine(valueOrDefault3 * valueOrDefault4);
						goto IL_01e0;
					}
				}
			}
			text4 = Strings.Billing.TimesMoreUsageThanPro(context.MaxMultiplierLabel);
			goto IL_01e0;
		}
		default:
			{
				double? proMultipleOfFree = context.ProMultipleOfFree;
				if (proMultipleOfFree.HasValue)
				{
					double valueOrDefault = proMultipleOfFree.GetValueOrDefault();
					if (valueOrDefault > 0.0)
					{
						text = UsageAgainstFreeLine(valueOrDefault);
						goto IL_0259;
					}
				}
				text = Strings.Billing.MoreUsageThanFree;
				goto IL_0259;
			}
			IL_01e0:
			text3 = text4;
			return new PlanCardCopy(Strings.Billing.ForPeopleWith47, text3, Strings.Billing.EverythingInProPlus, new global::_003C_003Ez__ReadOnlyArray<string>(new string[5]
			{
				text3,
				Strings.Billing.MoreOfEverythingInPro,
				Strings.Billing.TalkAndDrawWithout,
				Strings.Billing.BigProjectsDayAfter,
				Strings.Billing.EmailUsForMore
			}));
			IL_010e:
			text5 = text6;
			helpWithTheEveryday = Strings.Billing.HelpWithTheEveryday;
			everythingInFreePlus = Strings.Billing.EverythingInFreePlus;
			text7 = text5;
			miniFeatureLines = MiniFeatureLines;
			num = 0;
			array = new string[1 + miniFeatureLines.Length];
			array[num] = text7;
			num++;
			readOnlySpan = new ReadOnlySpan<string>(miniFeatureLines);
			readOnlySpan.CopyTo(new Span<string>(array).Slice(num, readOnlySpan.Length));
			num += readOnlySpan.Length;
			return new PlanCardCopy(helpWithTheEveryday, text5, everythingInFreePlus, new global::_003C_003Ez__ReadOnlyArray<string>(array));
			IL_0259:
			text8 = text;
			likeAFriendWho = Strings.Billing.LikeAFriendWho;
			everythingInFreePlus2 = Strings.Billing.EverythingInFreePlus;
			text7 = text8;
			array = PaidFeatureLines;
			num = 0;
			miniFeatureLines = new string[1 + array.Length];
			miniFeatureLines[num] = text7;
			num++;
			readOnlySpan = new ReadOnlySpan<string>(array);
			readOnlySpan.CopyTo(new Span<string>(miniFeatureLines).Slice(num, readOnlySpan.Length));
			num += readOnlySpan.Length;
			return new PlanCardCopy(likeAFriendWho, text8, everythingInFreePlus2, new global::_003C_003Ez__ReadOnlyArray<string>(miniFeatureLines));
		}
	}

	private static string UsageAgainstFreeLine(double multiple)
	{
		return Strings.Billing.TimesMoreUsageThanFree(TimesLabel(multiple));
	}

	public static string FreeAppsLine(int cap)
	{
		return Strings.Billing.ConnectUpToOf(cap);
	}

	public static string TimesLabel(double multiple)
	{
		double num = Math.Round(multiple * 10.0, MidpointRounding.AwayFromZero) / 10.0;
		if (num != Math.Round(num))
		{
			return num.ToString("0.0", CultureInfo.InvariantCulture) + "x";
		}
		return ((long)num).ToString(CultureInfo.InvariantCulture) + "x";
	}

	private static string ShareLabel(double share)
	{
		if (!(Math.Abs(share - 0.5) < 0.001))
		{
			return $"{(int)Math.Round(Math.Clamp(share, 0.0, 1.0) * 100.0)}%";
		}
		return Strings.Billing.Half;
	}

	[CompilerGenerated]
	private PlanCardCopy(PlanCardCopy original)
	{
		Subtitle = original.Subtitle;
		Tagline = original.Tagline;
		FeaturesHeading = original.FeaturesHeading;
		Features = original.Features;
	}
}
