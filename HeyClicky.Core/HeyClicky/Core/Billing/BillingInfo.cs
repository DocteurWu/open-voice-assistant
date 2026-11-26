using System.Collections.Generic;
using HeyClicky.Contracts;

namespace HeyClicky.Core.Billing;

public sealed record BillingInfo(string? Name, string? Email, BillingAddress? Address, IReadOnlyList<string> TaxIds)
{
	public string PrimaryLine
	{
		get
		{
			string? text;
			if (string.IsNullOrEmpty(Name))
			{
				text = Email;
				if (text == null)
				{
					return Strings.Billing.NoBillingDetailsYet;
				}
			}
			else
			{
				text = Name;
			}
			return text;
		}
	}

	public string SummaryLine
	{
		get
		{
			List<string> list = new List<string>();
			BillingAddress address = Address;
			if ((object)address != null)
			{
				string text = string.Join(", ", address.Lines);
				if (text != null && text.Length > 0)
				{
					list.Add(text);
				}
			}
			if (!string.IsNullOrEmpty(Name))
			{
				string email = Email;
				if (email != null)
				{
					list.Add(email);
				}
			}
			if (TaxIds.Count > 0)
			{
				list.Add(Strings.Billing.TaxId2 + string.Join(", ", TaxIds));
			}
			if (list.Count != 0)
			{
				return string.Join(" · ", list);
			}
			return Strings.Billing.AddYourNameAnd;
		}
	}
}
