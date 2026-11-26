using System;
using HeyClicky.App.Billing;
using HeyClicky.Core.Worker;

namespace HeyClicky.App.Settings;

public static class PlanFixtures
{
	public static readonly string[] Names = new string[12]
	{
		"Free", "Free at cap", "Pro", "Pro past due", "Pro cancelling", "Max", "Free (credits)", "Pro on credits", "Pro on credits, 80% used", "Pro on credits, spent",
		"Max on credits, spent", "Pro, plan changing"
	};

	public static string? Current { get; private set; }

	public static PlanSnapshot Make(string name)
	{
		string text = DateTimeOffset.UtcNow.AddDays(12.0).AddHours(3.0).ToString("O");
		string currentPeriodEnd = DateTimeOffset.UtcNow.AddDays(20.0).ToString("O");
		switch (name)
		{
		case "Free":
			return new PlanSnapshot("free", new PlanUsage(new PlanUsageBucket(7, 25), new PlanUsageBucket(3, 10), null, text), "on", "free");
		case "Free at cap":
			return new PlanSnapshot("free", new PlanUsage(new PlanUsageBucket(25, 25), new PlanUsageBucket(10, 10), null, text), "on", "free");
		case "Pro past due":
			return new PlanSnapshot("unlimited", new PlanUsage(new PlanUsageBucket(40, 0), new PlanUsageBucket(20, 150), null, text), "on", "pro", null, null, new PlanSubscription("past_due", CancelAtPeriodEnd: false, null, null, null, null, "month"));
		case "Pro cancelling":
		{
			PlanUsage usage9 = new PlanUsage(new PlanUsageBucket(40, 0), new PlanUsageBucket(20, 150), null, text);
			PlanSubscription subscription8 = new PlanSubscription("active", CancelAtPeriodEnd: true, null, currentPeriodEnd, null, null, "month");
			bool? proYearlyAvailable = true;
			return new PlanSnapshot("unlimited", usage9, "on", "pro", null, null, subscription8, null, null, null, proYearlyAvailable);
		}
		case "Free (credits)":
		{
			PlanUsage usage8 = new PlanUsage(new PlanUsageBucket(7, 25), new PlanUsageBucket(3, 10), null, text);
			double? usedPercent5 = 28.0;
			bool? proYearlyAvailable = true;
			PlanCredits credits = new PlanCredits("free", usedPercent5, text, null, null, null, null, null, proYearlyAvailable);
			return new PlanSnapshot("free", usage8, "on", "free", null, null, null, null, null, null, null, null, null, credits);
		}
		case "Pro on credits":
		{
			PlanUsage usage7 = new PlanUsage(new PlanUsageBucket(34, 100), new PlanUsageBucket(34, 100), null, text);
			PlanSubscription subscription7 = new PlanSubscription("active", CancelAtPeriodEnd: false, null, null, null, null, "month");
			bool? proYearlyAvailable = true;
			double? usedPercent4 = 34.2;
			bool? resetAvailable4 = true;
			bool? plansUseCredits = true;
			PlanCredits credits = new PlanCredits("credits", usedPercent4, text, resetAvailable4, "$10", null, null, null, plansUseCredits);
			return new PlanSnapshot("unlimited", usage7, "on", "pro", null, null, subscription7, null, null, null, proYearlyAvailable, null, null, credits);
		}
		case "Pro on credits, 80% used":
		{
			PlanUsage usage6 = new PlanUsage(new PlanUsageBucket(80, 100), new PlanUsageBucket(80, 100), null, text);
			PlanSubscription subscription6 = new PlanSubscription("active", CancelAtPeriodEnd: false, null, null, null, null, "month");
			bool? proYearlyAvailable = true;
			double? usedPercent3 = 80.0;
			bool? resetAvailable3 = true;
			bool? plansUseCredits = true;
			PlanCredits credits = new PlanCredits("credits", usedPercent3, text, resetAvailable3, "$10", null, null, null, plansUseCredits);
			return new PlanSnapshot("unlimited", usage6, "on", "pro", null, null, subscription6, null, null, null, proYearlyAvailable, null, null, credits);
		}
		case "Pro on credits, spent":
		{
			PlanUsage usage5 = new PlanUsage(new PlanUsageBucket(100, 100), new PlanUsageBucket(100, 100), null, text);
			PlanSubscription subscription5 = new PlanSubscription("active", CancelAtPeriodEnd: false, null, null, null, null, "month");
			double? usedPercent2 = 100.0;
			bool? resetAvailable2 = true;
			bool? proYearlyAvailable = true;
			PlanCredits credits = new PlanCredits("credits", usedPercent2, text, resetAvailable2, "$10", null, null, null, proYearlyAvailable);
			return new PlanSnapshot("unlimited", usage5, "on", "pro", null, null, subscription5, null, null, null, null, null, null, credits);
		}
		case "Max on credits, spent":
		{
			PlanUsage usage4 = new PlanUsage(new PlanUsageBucket(100, 100), new PlanUsageBucket(100, 100), null, text);
			PlanSubscription subscription4 = new PlanSubscription("active", CancelAtPeriodEnd: false, null, null, null, null, "month");
			double? usedPercent = 100.0;
			bool? resetAvailable = false;
			bool? proYearlyAvailable = true;
			PlanCredits credits = new PlanCredits("credits", usedPercent, text, resetAvailable, null, "hi@heyclicky.com", null, null, proYearlyAvailable);
			return new PlanSnapshot("unlimited", usage4, "on", "max", null, null, subscription4, null, null, null, null, null, null, credits);
		}
		case "Pro, plan changing":
		{
			PlanUsage usage3 = new PlanUsage(new PlanUsageBucket(40, 0), new PlanUsageBucket(20, 150), null, text);
			PlanSubscription subscription3 = new PlanSubscription("active", CancelAtPeriodEnd: false, null, null, null, null, "month");
			PlanCredits credits = new PlanCredits("legacy", 0.0, text, false, null, null, DateTimeOffset.UtcNow.AddDays(30.0).ToString("O"), true, true);
			return new PlanSnapshot("unlimited", usage3, "on", "pro", null, null, subscription3, null, null, null, null, null, null, credits);
		}
		case "Max":
		{
			PlanUsage usage2 = new PlanUsage(new PlanUsageBucket(40, 0), new PlanUsageBucket(120, 1000), null, text);
			PlanSubscription subscription2 = new PlanSubscription("active", CancelAtPeriodEnd: false, null, null, null, null, "month");
			bool? proYearlyAvailable = true;
			return new PlanSnapshot("unlimited", usage2, "on", "max", null, null, subscription2, null, null, null, null, proYearlyAvailable);
		}
		default:
		{
			PlanUsage usage = new PlanUsage(new PlanUsageBucket(40, 0), new PlanUsageBucket(20, 150), null, text);
			PlanSubscription subscription = new PlanSubscription("active", CancelAtPeriodEnd: false, null, null, null, null, "month");
			bool? proYearlyAvailable = true;
			return new PlanSnapshot("unlimited", usage, "on", "pro", null, null, subscription, null, null, null, proYearlyAvailable);
		}
		}
	}

	public static void Apply(BillingUi? billing, string? name)
	{
		Current = name;
		Log.Info("plan", "force plan state: " + (name ?? "live"));
		billing?.RefreshAsync();
	}
}
