using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;

namespace HeyClicky.Core.Worker;

public sealed record PlanUsageNudge(string? Level = null, string? ChipText = null, string? CtaLabel = null, string? CtaAction = null, PlanUsageNudgeHeadsUp? HeadsUp = null, string? ChatLine = null, string? WindowKey = null, string? Window = null, PlanUsageNudgePopOut? PopOut = null, PlanUsageNudgeTakeover? Takeover = null, string? OutLine = null, string? LastOneLine = null, PlanUsageNudgeShare? Share = null)
{
	[JsonIgnore]
	public bool HasChip
	{
		get
		{
			bool flag;
			switch (Level)
			{
			case "half":
			case "low":
			case "almost_out":
			case "out":
				flag = true;
				break;
			default:
				flag = false;
				break;
			}
			if (flag)
			{
				string chipText = ChipText;
				if (chipText != null)
				{
					return chipText.Length > 0;
				}
				return false;
			}
			return false;
		}
	}

	[JsonIgnore]
	public bool OpensEmail => CtaAction == "email";

	public const string HalfLevel = "half";

	public const string LowLevel = "low";

	public const string AlmostOutLevel = "almost_out";

	public const string OutLevel = "out";

	[CompilerGenerated]
	private PlanUsageNudge(PlanUsageNudge original)
	{
		Level = original.Level;
		ChipText = original.ChipText;
		CtaLabel = original.CtaLabel;
		CtaAction = original.CtaAction;
		HeadsUp = original.HeadsUp;
		ChatLine = original.ChatLine;
		WindowKey = original.WindowKey;
		Window = original.Window;
		PopOut = original.PopOut;
		Takeover = original.Takeover;
		OutLine = original.OutLine;
		LastOneLine = original.LastOneLine;
		Share = original.Share;
	}
}
