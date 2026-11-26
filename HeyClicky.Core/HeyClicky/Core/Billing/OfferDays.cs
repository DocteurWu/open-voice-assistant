using System;

namespace HeyClicky.Core.Billing;

internal static class OfferDays
{
	public static bool IsSameDay(DateTimeOffset a, DateTimeOffset b, TimeZoneInfo? zone)
	{
		if (zone == null)
		{
			zone = TimeZoneInfo.Local;
		}
		return TimeZoneInfo.ConvertTime(a, zone).Date == TimeZoneInfo.ConvertTime(b, zone).Date;
	}
}
