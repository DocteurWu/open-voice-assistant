namespace HeyClicky.Core.Proactive;

public static class SuggestionsFeedbackWire
{
	public static string Wire(this SuggestionsFeedbackRating rating)
	{
		return rating switch
		{
			SuggestionsFeedbackRating.Liked => "liked", 
			SuggestionsFeedbackRating.Okay => "okay", 
			_ => "terrible", 
		};
	}

	public static string Wire(this SuggestionsFeedbackStep step)
	{
		return step switch
		{
			SuggestionsFeedbackStep.Rating => "rating", 
			SuggestionsFeedbackStep.Tell => "tell", 
			_ => "thanks", 
		};
	}

	public static SuggestionsFeedbackStep? ParseStep(string? raw)
	{
		return raw switch
		{
			"rating" => SuggestionsFeedbackStep.Rating, 
			"tell" => SuggestionsFeedbackStep.Tell, 
			"thanks" => SuggestionsFeedbackStep.Thanks, 
			_ => null, 
		};
	}
}
