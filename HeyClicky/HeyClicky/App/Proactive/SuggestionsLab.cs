using HeyClicky.App.Settings;

namespace HeyClicky.App.Proactive;

public static class SuggestionsLab
{
	private const string YesStartsJobKey = "suggestions_lab_yes_starts_job";

	private const string CardsThatDoItForYouKey = "suggestions_lab_autonomous_cards";

	private const string OpensWhenSweepLandsKey = "suggestions_lab_open_on_land";

	private const string TalksThroughCardsKey = "suggestions_lab_talks_through_cards";

	private static string? researchToReuse;

	public static bool YesStartsJob
	{
		get
		{
			return DeveloperFlags.Get("suggestions_lab_yes_starts_job", defaultValue: true);
		}
		set
		{
			DeveloperFlags.Set("suggestions_lab_yes_starts_job", value);
		}
	}

	public static bool AsksForCardsThatDoItForYou
	{
		get
		{
			return DeveloperFlags.Get("suggestions_lab_autonomous_cards", defaultValue: true);
		}
		set
		{
			DeveloperFlags.Set("suggestions_lab_autonomous_cards", value);
		}
	}

	public static bool OpensWhenSweepLands
	{
		get
		{
			return DeveloperFlags.Get("suggestions_lab_open_on_land", defaultValue: true);
		}
		set
		{
			DeveloperFlags.Set("suggestions_lab_open_on_land", value);
		}
	}

	public static bool TalksThroughCards
	{
		get
		{
			return false;
		}
		set
		{
			DeveloperFlags.Set("suggestions_lab_talks_through_cards", value);
		}
	}

	public static string? TakeResearchToReuse()
	{
		string? result = researchToReuse;
		researchToReuse = null;
		return result;
	}
}
