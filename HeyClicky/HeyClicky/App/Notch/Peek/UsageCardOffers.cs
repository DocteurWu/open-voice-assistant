using HeyClicky.App.UI;
using HeyClicky.Contracts;
using HeyClicky.Core.Billing;
using HeyClicky.Core.Worker;

namespace HeyClicky.App.Notch.Peek;

public sealed record UsageCardOffers(string? UpgradeTitle, string? ResetTitle, PlanUsageNudge? Nudge)
{
	public static UsageCardOffers For(BillingStateService? billing, BillingUsageRing? usage)
	{
		bool flag = HeaderPills.HidesPromotionalButtons();
		string text2;
		if (billing != null && (object)billing.ManualUpgradePayload != null && !billing.IsTeamManagedPlan && (object)usage != null && !flag)
		{
			string text;
			switch (billing.CurrentTier)
			{
			case "free":
				text = Strings.Common.Upgrade;
				break;
			case "pro":
				if (usage.Level != UsageLevel.Plenty)
				{
					text = Strings.Billing.UpgradeToMax;
					break;
				}
				goto default;
			case "mini":
				if (usage.Level != UsageLevel.Plenty)
				{
					text = Strings.Billing.UpgradeToPro;
					break;
				}
				goto default;
			default:
				text = null;
				break;
			}
			text2 = text;
		}
		else
		{
			text2 = null;
		}
		string upgradeTitle = text2;
		string resetTitle = null;
		object obj;
		if (billing != null && !billing.IsTeamManagedPlan && (object)usage != null && !flag)
		{
			PlanUsageNudge planUsageNudge = billing.Credits?.Nudge;
			if ((object)planUsageNudge != null && planUsageNudge.HasChip)
			{
				obj = planUsageNudge;
				goto IL_00cb;
			}
		}
		obj = null;
		goto IL_00cb;
		IL_00cb:
		PlanUsageNudge planUsageNudge2 = (PlanUsageNudge)obj;
		string text3 = planUsageNudge2?.CtaLabel;
		if (text3 != null && text3.Length > 0 && !flag)
		{
			upgradeTitle = text3;
		}
		return new UsageCardOffers(upgradeTitle, resetTitle, planUsageNudge2);
	}
}
