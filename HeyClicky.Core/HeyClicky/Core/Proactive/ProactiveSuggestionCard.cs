using System;

namespace HeyClicky.Core.Proactive;

public sealed record ProactiveSuggestionCard
{
	public Guid Id { get; set; } = Guid.NewGuid();

	public string Title { get; set; }

	public string Description { get; set; }

	public string AgentPrompt { get; set; }

	public ProactiveCheckReason CheckReason { get; set; }

	public int? ServerSuggestionId { get; set; }

	public string? ClickySlug { get; set; }

	public ProactiveNewClicky? NewClicky { get; set; }

	public ProactiveRoutine? Routine { get; set; }

	public string? IntegrationName { get; set; }

	public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.Now;

	public DateTimeOffset? ViewedAt { get; set; }

	public DateTimeOffset? ExpiresAt => CheckReason switch
	{
		ProactiveCheckReason.Onboarding => (DateTimeOffset?)null, 
		ProactiveCheckReason.Debug => CreatedAt + TimeSpan.FromMinutes(5L), 
		_ => CreatedAt + DailyInterval, 
	};

	public static readonly TimeSpan DailyInterval = TimeSpan.FromHours(24);

	public bool IsExpired(DateTimeOffset now)
	{
		DateTimeOffset? expiresAt = ExpiresAt;
		if (expiresAt.HasValue)
		{
			DateTimeOffset valueOrDefault = expiresAt.GetValueOrDefault();
			return now >= valueOrDefault;
		}
		return false;
	}
}
