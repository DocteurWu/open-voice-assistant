using System.Collections.Generic;
using System.Globalization;
using HeyClicky.Contracts;

namespace HeyClicky.Core.Billing;

public static class BillingNewPlan
{
	public static string KeptBody => Strings.Billing.TalkAndAgentsNow("hi@heyclicky.com");

	public static string OriginalPlanLine(int? agentsCap)
	{
		object agents;
		if (agentsCap.HasValue)
		{
			int valueOrDefault = agentsCap.GetValueOrDefault();
			if (valueOrDefault > 0)
			{
				agents = Strings.Billing.AndAgentMessagesA(valueOrDefault.ToString("N0", CultureInfo.InvariantCulture));
				goto IL_0032;
			}
		}
		agents = "";
		goto IL_0032;
		IL_0032:
		return Strings.Billing.UnlimitedTalkYoursTo(agents);
	}

	public static IReadOnlyList<(string Label, string Now, string New)> ComparisonRows(int? agentsCap, string? priceDisplay)
	{
		string text;
		if (agentsCap.HasValue)
		{
			int valueOrDefault = agentsCap.GetValueOrDefault();
			if (valueOrDefault > 0)
			{
				text = Strings.Billing.AgentMessagesAMonth(valueOrDefault.ToString("N0", CultureInfo.InvariantCulture));
				goto IL_0032;
			}
		}
		text = Strings.Billing.ASetNumberEach;
		goto IL_0032;
		IL_0032:
		string item = text;
		return new global::_003C_003Ez__ReadOnlyArray<(string, string, string)>(new(string, string, string)[4]
		{
			(Strings.Billing.Talk, Strings.Common.Unlimited, Strings.Billing.FromOneMonthlyAllowance),
			(Strings.Common.Agents, item, Strings.Billing.FromTheSameAllowance),
			(Strings.Common.Dictation, Strings.Common.Unlimited, Strings.Common.Unlimited),
			(Strings.Billing.Price, priceDisplay ?? Strings.Billing.Unchanged, Strings.Billing.SamePriceSameBilling)
		});
	}

	public static IReadOnlyList<string> Notes(bool isMax)
	{
		return new global::_003C_003Ez__ReadOnlyArray<string>(new string[3]
		{
			Strings.Billing.UseTheAllowanceHowever,
			isMax ? Strings.Billing.IfYouEverRun : Strings.Billing.IfYouRunOut,
			Strings.Billing.NotForYouEmail("hi@heyclicky.com")
		});
	}

	public static string KeptTitle(string planName)
	{
		return Strings.Billing.YoureOnTheNew(planName);
	}
}
