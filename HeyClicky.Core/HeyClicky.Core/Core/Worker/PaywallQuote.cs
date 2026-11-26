using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json.Nodes;
using HeyClicky.Contracts;

namespace HeyClicky.Core.Worker;

public sealed record PaywallQuote(string Text, string Name, string? Url = null, string? PhotoUrl = null, string? Handle = null, bool? Face = null)
{
	public static readonly IReadOnlyList<PaywallQuote> Fallback = new global::_003C_003Ez__ReadOnlyArray<PaywallQuote>(new PaywallQuote[8]
	{
		new PaywallQuote(Strings.App.MyNewFavoriteOnboarding, "Lenny Rachitsky"),
		new PaywallQuote(Strings.App.GptRealtime2Unlocks, "Greg Brockman"),
		new PaywallQuote(Strings.App.DearLordBabyJesus, "Josh Pigford"),
		new PaywallQuote(Strings.App.CoolIdeaBeenScreenshotting, "William Wang"),
		new PaywallQuote(Strings.Common.BlackMagic, "joshua"),
		new PaywallQuote(Strings.App.IWillTellMy, "Belabbas Anis"),
		new PaywallQuote(Strings.App.WildNewHeyclickyDemo, "Aaron Epstein"),
		new PaywallQuote(Strings.App.LiterallyLearningDavinciResolve, "Putri Karunia")
	});

	public static IReadOnlyList<PaywallQuote> ListFrom(JsonArray? fromWorker)
	{
		List<PaywallQuote> list = (from q in (fromWorker ?? new JsonArray()).OfType<JsonObject>().Select(delegate(JsonObject q)
			{
				string text = Str(q["text"])?.Trim() ?? "";
				string name = Str(q["name"])?.Trim() ?? "";
				string text2 = Str(q["url"])?.Trim();
				string url = ((text2 != null && text2.Length > 0) ? text2 : null);
				string text3 = Str(q["photo_url"])?.Trim();
				string photoUrl = ((text3 != null && text3.Length > 0) ? text3 : null);
				string text4 = Str(q["handle"])?.Trim();
				bool value;
				return new PaywallQuote(text, name, url, photoUrl, (text4 != null && text4.Length > 0) ? text4 : null, (q["face"] is JsonValue jsonValue && jsonValue.TryGetValue<bool>(out value)) ? new bool?(value) : ((bool?)null));
			})
			where q.Text.Length > 0 && q.Name.Length > 0
			select q).ToList();
		if (list.Count <= 0)
		{
			return Fallback;
		}
		return list;
	}

	private static string? Str(JsonNode? n)
	{
		if (!(n is JsonValue jsonValue) || !jsonValue.TryGetValue<string>(out string value))
		{
			return null;
		}
		return value;
	}

	[CompilerGenerated]
	private PaywallQuote(PaywallQuote original)
	{
		Text = original.Text;
		Name = original.Name;
		Url = original.Url;
		PhotoUrl = original.PhotoUrl;
		Handle = original.Handle;
		Face = original.Face;
	}
}
