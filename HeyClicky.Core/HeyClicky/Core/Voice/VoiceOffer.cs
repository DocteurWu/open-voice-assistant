using System.Collections.Generic;
using System.Linq;

namespace HeyClicky.Core.Voice;

public static class VoiceOffer
{
	public static readonly IReadOnlyList<string> VoiceIds = new global::_003C_003Ez__ReadOnlyArray<string>(new string[5] { "gemini:Leda", "gemini:Puck", "gemini:Aoede", "gemini:Fenrir", "gemini:Autonoe" });

	public static IReadOnlyList<ExpressiveVoice> OfferedVoices => VoiceIds.Select(VoiceCatalog.Expressive).OfType<ExpressiveVoice>().ToList();

	public static bool ShouldOffer(bool isListed, string currentVoiceId, bool hasShown)
	{
		if (isListed && !hasShown)
		{
			return !VoiceCatalog.IsGemini(currentVoiceId);
		}
		return false;
	}

	public static string? SampleLanguage(string? listedLanguage, IReadOnlyList<string> pickedLanguages)
	{
		return listedLanguage ?? pickedLanguages.FirstOrDefault();
	}

	public static string PreviewLanguage(IReadOnlyList<string> pickedLanguages, string? serverLanguage)
	{
		return pickedLanguages.FirstOrDefault() ?? serverLanguage ?? "hi";
	}
}
