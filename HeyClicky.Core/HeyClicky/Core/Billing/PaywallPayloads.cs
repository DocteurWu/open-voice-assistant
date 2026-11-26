using System.Collections.Generic;
using System.Linq;
using HeyClicky.Contracts;
using HeyClicky.Core.Worker;

namespace HeyClicky.Core.Billing;

public static class PaywallPayloads
{
	public const string QuotaExceeded = "quota_exceeded";

	public const string PaymentProblem = "payment_problem";

	public static readonly string ProCreditsTagline = PlanCardCopy.For("pro", plansUseCredits: true, 0).Tagline;

	public static readonly string MaxCreditsTagline = PlanCardCopy.For("max", plansUseCredits: true, 0).Tagline;

	private static PaywallPlanOption Option(string key, int cap, bool recommended, bool yearlyAvailable, bool plansUseCredits, PlanPricing? pricing, PlanCardContext? planContext = null)
	{
		(string, string, string, string) tuple = ((key == "max") ? (Strings.Billing.HeyclickyMax, Strings.Billing.N100Mo, Strings.Billing.N80Mo, Strings.Billing.BilledAnnually960) : ((!(key == "mini")) ? (Strings.Billing.HeyclickyPro, Strings.Billing.N20Mo, Strings.Billing.N16Mo, Strings.Billing.BilledAnnually192) : ("HeyClicky Mini", Strings.Billing.N8Mo, null, null)));
		(string, string, string, string) tuple2 = tuple;
		string item = tuple2.Item1;
		string item2 = tuple2.Item2;
		string item3 = tuple2.Item3;
		string item4 = tuple2.Item4;
		PlanPrice planPrice = pricing?.PricesFor(key);
		bool flag = key != "mini" && (((object)planPrice != null) ? (planPrice.YearlyPriceDisplay != null) : ((object)pricing == null && yearlyAvailable));
		PlanCardCopy planCardCopy = (((object)planContext != null) ? PlanCardCopy.For(key, planContext with
		{
			PlansUseCredits = plansUseCredits,
			AgentsCap = cap
		}) : PlanCardCopy.For(key, plansUseCredits, cap));
		return new PaywallPlanOption(key, item, planPrice?.PriceDisplay ?? item2, cap, planCardCopy.Tagline, Strings.Billing.Get(item), recommended, (!flag) ? null : (planPrice?.YearlyPriceDisplay ?? item3), (!flag) ? null : (planPrice?.YearlyBilledSummary ?? item4), planCardCopy.Subtitle, planCardCopy.Subtitle, planCardCopy.FeaturesHeading, planCardCopy.Features);
	}

	public static PaywallPayload? ManualUpgrade(string currentTier, int? proAgentsCap, int? maxAgentsCap, bool proYearlyAvailable, bool maxYearlyAvailable, bool plansUseCredits = false, PlanPricing? pricing = null, PlanCardContext? planContext = null)
	{
		int num = proAgentsCap ?? 150;
		int num2 = maxAgentsCap ?? 1000;
		IReadOnlyList<PaywallPlanOption> options;
		string title;
		string body;
		switch (currentTier)
		{
		case "free":
			options = FreeUserOptions(num, num2, proYearlyAvailable, maxYearlyAvailable, plansUseCredits, pricing, planContext);
			title = Strings.Billing.UpgradeHeyclickyToKeep;
			body = Strings.Billing.MoreVoiceAgentsAnd;
			break;
		case "mini":
			options = new global::_003C_003Ez__ReadOnlyArray<PaywallPlanOption>(new PaywallPlanOption[2]
			{
				Option("pro", num, recommended: true, proYearlyAvailable, plansUseCredits, pricing, planContext),
				Option("max", num2, recommended: false, maxYearlyAvailable, plansUseCredits, pricing, planContext)
			});
			title = Strings.Billing.UpgradeToPro;
			body = Strings.Billing.N25xTheUsage;
			break;
		case "pro":
			options = new _003C_003Ez__ReadOnlySingleElementList<PaywallPlanOption>(Option("max", num2, recommended: true, maxYearlyAvailable, plansUseCredits, pricing, planContext));
			title = Strings.Billing.UpgradeToMax;
			body = Strings.Billing.N5xTheUsageOf;
			break;
		default:
			return null;
		}
		return Build("agents", title, body, "", "", 0, 0, null, options, pricing);
	}

	public static PaywallPayload LocalMessagesLimit(int currentUsage, int limit, string? resetAt, int? proAgentsCap, int? maxAgentsCap, bool proYearlyAvailable, bool maxYearlyAvailable, bool plansUseCredits = false, PlanPricing? pricing = null, bool isDailyLimit = false, PlanCardContext? planContext = null)
	{
		int pro = proAgentsCap ?? 150;
		int max = maxAgentsCap ?? 1000;
		IReadOnlyList<PaywallPlanOption> readOnlyList = FreeUserOptions(pro, max, proYearlyAvailable, maxYearlyAvailable, plansUseCredits, pricing, planContext);
		string priceDisplay = readOnlyList.First((PaywallPlanOption o) => o.Key == "pro").PriceDisplay;
		string body;
		string title;
		if (!isDailyLimit)
		{
			string iAmOutOf = Strings.Billing.IAmOutOf;
			string getMoreVoiceAgents = Strings.Billing.GetMoreVoiceAgents;
			body = getMoreVoiceAgents;
			title = iAmOutOf;
		}
		else
		{
			string youveUsedTodaysCredits = Strings.Billing.YouveUsedTodaysCredits;
			string getMoreVoiceAgents = Strings.Billing.TheyComeBackAt;
			body = getMoreVoiceAgents;
			title = youveUsedTodaysCredits;
		}
		return Build("messages", title, body, Strings.Billing.GetHeyclickyProFor(priceDisplay), priceDisplay, currentUsage, limit, resetAt, readOnlyList, pricing);
	}

	private static IReadOnlyList<PaywallPlanOption> FreeUserOptions(int pro, int max, bool proYearly, bool maxYearly, bool plansUseCredits, PlanPricing? pricing, PlanCardContext? planContext = null)
	{
		List<PaywallPlanOption> list = new List<PaywallPlanOption>();
		if ((object)pricing != null)
		{
			bool? miniAvailable = pricing.MiniAvailable;
			if (miniAvailable.HasValue && miniAvailable == true && pricing.PricesFor("mini")?.PriceDisplay != null)
			{
				list.Add(Option("mini", pro, recommended: false, yearlyAvailable: false, plansUseCredits, pricing, planContext));
			}
		}
		list.Add(Option("pro", pro, recommended: true, proYearly, plansUseCredits, pricing, planContext));
		list.Add(Option("max", max, recommended: false, maxYearly, plansUseCredits, pricing, planContext));
		return list;
	}

	private static PaywallPayload Build(string surface, string title, string body, string cta, string price, int used, int limit, string? resetAt, IReadOnlyList<PaywallPlanOption> options, PlanPricing? pricing)
	{
		return new PaywallPayload("quota_exceeded", surface, title, body, cta, price, used, limit, resetAt, options.Where((PaywallPlanOption o) => o.Key != "mini").ToList(), (!options.Any((PaywallPlanOption o) => o.SupportsYearly)) ? null : (pricing?.YearlySavingsLabel ?? Strings.Billing.Save20), null, null, options);
	}

	public static PaywallPayload PlansPage(PlanSnapshot? snapshot)
	{
		bool plansUseCredits = (object)snapshot != null && snapshot.Credits?.PlansUseCredits == true;
		IReadOnlyList<PaywallPlanOption> readOnlyList = FreeUserOptions(snapshot?.ProAgentsCap ?? 150, snapshot?.MaxAgentsCap ?? 1000, snapshot?.ProYearlyAvailable == true, snapshot?.MaxYearlyAvailable == true, plansUseCredits, snapshot?.Pricing, PlanCardContext.From(snapshot, plansUseCredits));
		bool flag = readOnlyList.Any((PaywallPlanOption option) => option.SupportsYearly);
		return new PaywallPayload("quota_exceeded", "agents", Strings.Billing.PickThePlanThat, "", "", "", 0, 0, null, readOnlyList.Where((PaywallPlanOption option) => option.Key != "mini").ToList(), (!flag) ? null : (snapshot?.Pricing?.YearlySavingsLabel ?? Strings.Billing.Save20), flag ? "year" : "month", null, readOnlyList);
	}

	public static PaywallPayload UpgradeFor(PlanSnapshot? snapshot, string title, string body)
	{
		bool plansUseCredits = (object)snapshot != null && snapshot.Credits?.PlansUseCredits == true;
		IReadOnlyList<PaywallPlanOption> readOnlyList = FreeUserOptions(snapshot?.ProAgentsCap ?? 150, snapshot?.MaxAgentsCap ?? 1000, snapshot?.ProYearlyAvailable == true, snapshot?.MaxYearlyAvailable == true, plansUseCredits, snapshot?.Pricing, PlanCardContext.From(snapshot, plansUseCredits));
		return new PaywallPayload("quota_exceeded", "agents", title, body, "", "", 0, 0, null, readOnlyList.Where((PaywallPlanOption option) => option.Key != "mini").ToList(), null, "month", null, readOnlyList);
	}
}
