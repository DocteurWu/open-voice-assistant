using System;

namespace HeyClicky.Core.Billing;

public static class PaywallTileIcons
{
	public static PaywallTileIcon ForFeature(string text)
	{
		string lowered = text.ToLowerInvariant();
		if (Has("where to click"))
		{
			return PaywallTileIcon.Cursor;
		}
		if (Has("3d") || Has("photo"))
		{
			return PaywallTileIcon.Photo;
		}
		if (Has("draw") || Has("pointing"))
		{
			return PaywallTileIcon.Pencil;
		}
		if (Has("routine"))
		{
			return PaywallTileIcon.Clock;
		}
		if (Has("agent jobs"))
		{
			return PaywallTileIcon.Chat;
		}
		if (Has("big projects") || Has("many agents"))
		{
			return PaywallTileIcon.Grid;
		}
		if (Has("agent"))
		{
			return PaywallTileIcon.Sparkle;
		}
		if (Has("walkthrough") || Has("step-by-step"))
		{
			return PaywallTileIcon.List;
		}
		if (Has("drive") || Has("long job"))
		{
			return PaywallTileIcon.Mouse;
		}
		if (Has("dictation"))
		{
			return PaywallTileIcon.Mic;
		}
		if (Has("gmail") || Has("docs") || Has("email"))
		{
			return PaywallTileIcon.Mail;
		}
		if (Has("connector"))
		{
			return PaywallTileIcon.Plug;
		}
		if (Has("connect") && Has("apps"))
		{
			return PaywallTileIcon.Apps;
		}
		if (Has("usage") || Has("a day") || Has("daily limit"))
		{
			return PaywallTileIcon.Gauge;
		}
		if (Has("voice") || Has("screen"))
		{
			return PaywallTileIcon.Chat;
		}
		return PaywallTileIcon.Sparkle;
		bool Has(string part)
		{
			return lowered.Contains(part, StringComparison.Ordinal);
		}
	}

	public static (uint Fill, uint Ink) Colors(PaywallTileIcon icon)
	{
		switch (icon)
		{
		case PaywallTileIcon.Chat:
		case PaywallTileIcon.Cursor:
		case PaywallTileIcon.Gauge:
			return (Fill: 14149119u, Ink: 3104691u);
		case PaywallTileIcon.Search:
		case PaywallTileIcon.Grid:
		case PaywallTileIcon.List:
		case PaywallTileIcon.Mic:
			return (Fill: 14021343u, Ink: 2062917u);
		case PaywallTileIcon.Mail:
		case PaywallTileIcon.Pencil:
		case PaywallTileIcon.Mouse:
			return (Fill: 16769236u, Ink: 11817259u);
		case PaywallTileIcon.Clock:
		case PaywallTileIcon.Photo:
			return (Fill: 16707271u, Ink: 9069842u);
		case PaywallTileIcon.Sparkle:
		case PaywallTileIcon.Cube:
			return (Fill: 15129855u, Ink: 5980080u);
		case PaywallTileIcon.Apps:
			return (Fill: 14085882u, Ink: 1993356u);
		case PaywallTileIcon.Plug:
			return (Fill: 16572654u, Ink: 10697326u);
		default:
			return (Fill: 15129855u, Ink: 5980080u);
		}
	}
}
