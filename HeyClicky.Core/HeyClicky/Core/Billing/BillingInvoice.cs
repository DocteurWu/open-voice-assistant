using System;
using System.Runtime.CompilerServices;
using HeyClicky.Contracts;

namespace HeyClicky.Core.Billing;

public sealed record BillingInvoice(string Id, string? Date, string? Number, string Status, string AmountDisplay, string? Url, string? PdfUrl, string? RefundStatus = null, string? RefundedDisplay = null)
{
	public string StatusText
	{
		get
		{
			string refundStatus = RefundStatus;
			if (!(refundStatus == "refunded"))
			{
				if (refundStatus == "partially_refunded")
				{
					string refundedDisplay = RefundedDisplay;
					return (refundedDisplay != null) ? Strings.Billing.RefundedRefunded(refundedDisplay) : Strings.Billing.PartlyRefunded;
				}
				string status = Status;
				string result;
				switch (status)
				{
				default:
					if (status.Length != 0)
					{
						goto case null;
					}
					result = "";
					break;
				case "paid":
					result = Strings.Billing.Paid2;
					break;
				case "open":
					result = Strings.Billing.Due2;
					break;
				case "uncollectible":
					result = Strings.Billing.Unpaid;
					break;
				case null:
				{
					ReadOnlySpan<char> readOnlySpan = new ReadOnlySpan<char>(char.ToUpperInvariant(status[0]));
					string text = status;
					result = string.Concat(readOnlySpan, text.Substring(1, text.Length - 1));
					break;
				}
				}
				return result;
			}
			return Strings.Billing.Refunded;
		}
	}

	public bool IsRefunded
	{
		get
		{
			string refundStatus = RefundStatus;
			if (refundStatus == "refunded" || refundStatus == "partially_refunded")
			{
				return true;
			}
			return false;
		}
	}

	public bool ShowsStatus
	{
		get
		{
			if (!(Status != "paid"))
			{
				return RefundStatus != null;
			}
			return true;
		}
	}

	public bool HasPdf => PdfUrl != null;

	public const int CollapsedCount = 4;

	[CompilerGenerated]
	private BillingInvoice(BillingInvoice original)
	{
		Id = original.Id;
		Date = original.Date;
		Number = original.Number;
		Status = original.Status;
		AmountDisplay = original.AmountDisplay;
		Url = original.Url;
		PdfUrl = original.PdfUrl;
		RefundStatus = original.RefundStatus;
		RefundedDisplay = original.RefundedDisplay;
	}
}
