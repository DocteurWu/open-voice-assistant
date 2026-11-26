using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace HeyClicky.Core.Billing;

public sealed record BillingAddress(string Line1, string Line2, string City, string State, string PostalCode, string Country)
{
	public IReadOnlyList<string> Lines
	{
		get
		{
			string text = string.Join(" ", new string[2] { State, PostalCode }.Where((string p) => p.Length > 0));
			string text2 = string.Join(", ", new string[2] { City, text }.Where((string p) => p.Length > 0));
			return new string[4] { Line1, Line2, text2, Country }.Where((string p) => p.Length > 0).ToList();
		}
	}

	public static readonly BillingAddress Empty = new BillingAddress("", "", "", "", "", "");

	[CompilerGenerated]
	private BillingAddress(BillingAddress original)
	{
		Line1 = original.Line1;
		Line2 = original.Line2;
		City = original.City;
		State = original.State;
		PostalCode = original.PostalCode;
		Country = original.Country;
	}
}
