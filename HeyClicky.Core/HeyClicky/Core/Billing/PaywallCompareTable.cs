using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using HeyClicky.Contracts;

namespace HeyClicky.Core.Billing;

public sealed record PaywallCompareTable(IReadOnlyList<(string Name, string Price)> Columns, IReadOnlyList<(string Title, IReadOnlyList<(string Feature, string[] Cells)> Rows)> Sections, string FreeEmphasis)
{
	public static bool IsQuiet(string cell)
	{
		if (!(cell == Strings.Common.No))
		{
			return cell == Strings.Billing.AlwaysFree;
		}
		return true;
	}

	public bool IsFreeEmphasis(int column, string cell)
	{
		if (column == 0)
		{
			return cell == FreeEmphasis;
		}
		return false;
	}

	public static PaywallCompareTable Build(PaywallPlanOption? pro, PaywallPlanOption? max, bool showsYearly, bool freeCountsPerDay, int? freeConnectedAppsLimit, bool supportsYearly, string? resetPriceDisplay = null, PaywallPlanOption? mini = null, Func<PaywallPlanOption, string>? usageLine = null)
	{
		bool showsMini = (object)mini != null;
		string text = (freeCountsPerDay ? Strings.Billing.AFewTimesA : Strings.Billing.AFewTimesAMonth);
		string text2 = (freeCountsPerDay ? Strings.Billing.WithinYourDailyUsage : Strings.Billing.WithinYourMonthlyUsage);
		object obj;
		if (freeConnectedAppsLimit.HasValue)
		{
			int valueOrDefault = freeConnectedAppsLimit.GetValueOrDefault();
			obj = ((valueOrDefault == 1) ? Strings.Common.N1App : Strings.Billing.UpToApps(valueOrDefault));
		}
		else
		{
			obj = Strings.Billing.Limited;
		}
		string text3 = (string)obj;
		string text4 = Strings.Common.Apps("100+");
		string text5 = (supportsYearly ? Strings.Billing.MonthlyOrYearly : Strings.Billing.Monthly);
		string text6;
		if (resetPriceDisplay != null && resetPriceDisplay.Length > 0)
		{
			text6 = Strings.Billing.MoveToMaxOrAReset(resetPriceDisplay);
		}
		else
		{
			text6 = Strings.Billing.MoveToMaxOr;
		}
		string text7 = text6;
		List<(string, IReadOnlyList<(string, string[])>)> list = new List<(string, IReadOnlyList<(string, string[])>)>();
		list.Add((Strings.Billing.UsageAndBilling, new List<(string, string[])>
		{
			(Strings.Billing.HowMuchYouCan, new string[4]
			{
				freeCountsPerDay ? Strings.Billing.LimitedEveryDay : Strings.Billing.LimitedEveryMonth,
				Usage(mini, "mini"),
				Usage(pro, "pro"),
				Usage(max, "max")
			}),
			(Strings.Billing.WhenYouRunOut, new string[4]
			{
				freeCountsPerDay ? Strings.Billing.BackAtMidnight : Strings.Billing.BackNextMonth,
				Strings.Billing.MoveToPro,
				text7,
				Strings.Common.EmailUs
			}),
			(Strings.Common.Billing, new string[4]
			{
				Strings.Billing.AlwaysFree,
				Strings.Billing.Monthly,
				text5,
				text5
			})
		}));
		list.Add((Strings.Billing.OnYourScreen, new List<(string, string[])>
		{
			(Strings.Billing.VoiceAnswersAboutYour, new string[4]
			{
				Strings.Common.Yes,
				Strings.Common.Yes,
				Strings.Common.Yes,
				Strings.Common.Yes
			}),
			(Strings.Billing.PointsToExactlyWhere, new string[4]
			{
				Strings.Common.Yes,
				Strings.Common.Yes,
				Strings.Common.Yes,
				Strings.Common.Yes
			}),
			(Strings.Billing.DrawnExplanationsOnYour, new string[4]
			{
				text,
				Strings.Billing.WhenYouNeedOne,
				Strings.Billing.WheneverYouAsk,
				Strings.Billing.WheneverYouAsk
			}),
			(Strings.Billing.StepByStepWalkthroughs, new string[4]
			{
				text,
				Strings.Billing.EverydayTasks,
				Strings.Billing.AllTheWayTo,
				Strings.Billing.AllTheWayTo
			}),
			(Strings.Billing.RealPhotosAnd3d, new string[4]
			{
				text,
				Strings.Common.Yes,
				Strings.Common.Yes,
				Strings.Common.Yes
			}),
			(Strings.Billing.EveryDrawingKeptIn, new string[4]
			{
				Strings.Common.Yes,
				Strings.Common.Yes,
				Strings.Common.Yes,
				Strings.Common.Yes
			})
		}));
		list.Add((Strings.Billing.DoesItForYou, new List<(string, string[])>
		{
			(Strings.Billing.HeyclickyDrivesYourMac, new string[4]
			{
				text,
				Strings.Billing.QuickJobs,
				Strings.Common.Yes,
				Strings.Common.Yes
			}),
			(Strings.Billing.AgentsThatResearchWrite, new string[4]
			{
				text,
				Strings.Billing.QuickOnes,
				Strings.Common.Yes,
				Strings.Common.Yes
			}),
			(Strings.Billing.RoutinesOnASchedule, new string[4]
			{
				text2,
				Strings.Common.Yes,
				Strings.Common.Yes,
				Strings.Common.Yes
			}),
			(Strings.Billing.DictationInAnyApp, new string[4]
			{
				Strings.Billing.LimitedEachMonth,
				Strings.Common.Unlimited,
				Strings.Common.Unlimited,
				Strings.Common.Unlimited
			})
		}));
		list.Add((Strings.Billing.YourApps, new List<(string, string[])>
		{
			(Strings.Billing.GmailDocsCalendarAnd, new string[4] { text3, text4, text4, text4 }),
			(Strings.Billing.CustomConnectorsMcp, new string[4]
			{
				Strings.Common.No,
				Strings.Common.Unlimited,
				Strings.Common.Unlimited,
				Strings.Common.Unlimited
			})
		}));
		List<(string, IReadOnlyList<(string, string[])>)> sections = list.Select(((string, IReadOnlyList<(string, string[])>) section) => ((string, IReadOnlyList<(string, string[])>))(section.Item1, section.Item2.Select(delegate((string, string[]) row)
		{
			var (item, _) = row;
			string[] item2;
			if (!showsMini)
			{
				string text8 = row.Item2[0];
				string[] subArray = row.Item2[2..];
				int num2 = 0;
				string[] array = new string[1 + subArray.Length];
				array[num2] = text8;
				num2++;
				ReadOnlySpan<string> readOnlySpan = new ReadOnlySpan<string>(subArray);
				readOnlySpan.CopyTo(new Span<string>(array).Slice(num2, readOnlySpan.Length));
				num2 += readOnlySpan.Length;
				item2 = array;
			}
			else
			{
				item2 = row.Item2;
			}
			return (item, item2);
		}).ToList())).ToList();
		int num = 1;
		List<(string, string)> list2 = new List<(string, string)>(num);
		CollectionsMarshal.SetCount(list2, num);
		Span<(string, string)> span = CollectionsMarshal.AsSpan(list2);
		int index = 0;
		span[index] = (Strings.Common.Free, "$0");
		List<(string, string)> list3 = list2;
		if (showsMini)
		{
			list3.Add(Header(mini, "Mini"));
		}
		list3.Add(Header(pro, "Pro"));
		list3.Add(Header(max, "Max"));
		return new PaywallCompareTable(list3, sections, text);
		(string, string) Header(PaywallPlanOption? plan, string name)
		{
			if ((object)plan == null)
			{
				return (name, "");
			}
			if (showsYearly && plan.SupportsYearly)
			{
				string yearlyPriceDisplay = plan.YearlyPriceDisplay;
				if (yearlyPriceDisplay != null)
				{
					return (name, Strings.Billing.MoYearly(Amount(yearlyPriceDisplay)));
				}
			}
			return (name, Strings.Billing.Mo(Amount(plan.PriceDisplay)));
		}
		string Usage(PaywallPlanOption? plan, string key)
		{
			object obj2;
			if ((object)plan != null)
			{
				if (usageLine == null)
				{
					IReadOnlyList<string> features = plan.Features;
					obj2 = ((features != null && features.Count > 0) ? features[0] : plan.Tagline);
				}
				else
				{
					obj2 = usageLine(plan);
				}
			}
			else
			{
				obj2 = null;
			}
			string text8 = (string)obj2;
			if (text8 == null || text8.Length <= 0)
			{
				return PlanCardCopy.For(key, new PlanCardContext(PlansUseCredits: true, 0, "5x", 0.4, freeCountsPerDay)).Tagline;
			}
			return text8;
		}
	}

	public static string Amount(string priceDisplay)
	{
		int num = priceDisplay.IndexOf('/');
		return ((num < 0) ? priceDisplay : priceDisplay.Substring(0, num)).Trim();
	}
}
