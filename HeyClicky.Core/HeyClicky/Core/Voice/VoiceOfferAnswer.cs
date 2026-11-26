using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace HeyClicky.Core.Voice;

public sealed record VoiceOfferAnswer(bool IsListed, string? Language)
{
	public static readonly VoiceOfferAnswer NotListed = new VoiceOfferAnswer(IsListed: false, null);

	public static VoiceOfferAnswer Parse(JsonObject? body)
	{
		if (!(body?["offer"] is JsonObject jsonObject))
		{
			return NotListed;
		}
		string text = ((jsonObject["language"] is JsonValue jsonValue && jsonValue.GetValueKind() == JsonValueKind.String) ? jsonValue.GetValue<string>() : null);
		return new VoiceOfferAnswer(IsListed: true, string.IsNullOrWhiteSpace(text) ? null : text);
	}

	[CompilerGenerated]
	private VoiceOfferAnswer(VoiceOfferAnswer original)
	{
		IsListed = original.IsListed;
		Language = original.Language;
	}
}
