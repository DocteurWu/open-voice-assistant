using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;

namespace HeyClicky.Core.Worker;

public sealed record CheckoutCompleteLink(string? CheckoutSessionId, bool IsCanceled, bool IsPortal, string? Kind = null)
{
	[JsonIgnore]
	public bool IsCreditReset => Kind == "credit_reset";

	public const string CreditResetKind = "credit_reset";

	[CompilerGenerated]
	private CheckoutCompleteLink(CheckoutCompleteLink original)
	{
		CheckoutSessionId = original.CheckoutSessionId;
		IsCanceled = original.IsCanceled;
		IsPortal = original.IsPortal;
		Kind = original.Kind;
	}
}
