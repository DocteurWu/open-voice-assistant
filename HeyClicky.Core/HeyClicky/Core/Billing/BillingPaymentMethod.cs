using System.Collections.Generic;
using HeyClicky.Contracts;

namespace HeyClicky.Core.Billing;

public sealed record BillingPaymentMethod(string Label, string? Detail, string? Expires)
{
	public string TitleLine
	{
		get
		{
			string detail = Detail;
			if (detail == null)
			{
				return Label;
			}
			return Label + "  " + detail;
		}
	}

	public static IReadOnlyList<string> ActionTitles => new global::_003C_003Ez__ReadOnlyArray<string>(new string[3]
	{
		Strings.Billing.Update,
		Strings.Common.Add,
		Strings.Common.Edit
	});
}
