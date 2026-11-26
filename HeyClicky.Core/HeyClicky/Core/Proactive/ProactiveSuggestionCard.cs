using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace HeyClicky.Core.Proactive;

public sealed record ProactiveSuggestionCard
{
	public Guid Id { get; set; } = Guid.NewGuid();

	public required string Title { get; set; }

	public required string Description { get; set; }

	public required string AgentPrompt { get; set; }

	public ProactiveCheckReason CheckReason { get; set; }

	public int? ServerSuggestionId { get; set; }

	public string? ClickySlug { get; set; }

	public ProactiveNewClicky? NewClicky { get; set; }

	public ProactiveRoutine? Routine { get; set; }

	public string? IntegrationName { get; set; }

	public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.Now;

	public DateTimeOffset? ViewedAt { get; set; }

	public DateTimeOffset? GlancedAt { get; set; }

	public bool? FinishesOnItsOwn { get; set; }

	public string? Outcome { get; set; }

	public IReadOnlyList<string>? Plan { get; set; }

	public string? Result { get; set; }

	public string? ResultWhere { get; set; }

	public int? Minutes { get; set; }

	public IReadOnlyList<ProactiveSuggestionRead>? Reads { get; set; }

	public string? Gets { get; set; }

	public string? ResultKind { get; set; }

	public ProactiveSuggestionSocial? Social { get; set; }

	public string? Sketch { get; set; }

	public string? Drawing { get; set; }

	public bool? NeedsBrowser { get; set; }

	public static TimeSpan CardLifetime { get; private set; } = TimeSpan.FromHours(48);

	public DateTimeOffset? ExpiresAt
	{
		get
		{
			switch (CheckReason)
			{
			case ProactiveCheckReason.Onboarding:
				return null;
			case ProactiveCheckReason.Debug:
			{
				Func<bool>? debugCardsStayUp = DebugCardsStayUp;
				return (debugCardsStayUp != null && debugCardsStayUp()) ? ((DateTimeOffset?)null) : new DateTimeOffset?(CreatedAt + TimeSpan.FromMinutes(5L));
			}
			default:
				return CreatedAt + CardLifetime;
			}
		}
	}

	public static Func<bool>? DebugCardsStayUp { get; set; }

	public static readonly TimeSpan DailyInterval = TimeSpan.FromHours(24);

	public static bool NoteCardLifetime(double? hours)
	{
		if (hours.HasValue)
		{
			double valueOrDefault = hours.GetValueOrDefault();
			if (!(valueOrDefault <= 0.0) && !(valueOrDefault > 336.0))
			{
				CardLifetime = TimeSpan.FromHours(valueOrDefault);
				return true;
			}
		}
		return false;
	}

	public static void RestoreCardLifetime(double? storedHours)
	{
		if (!NoteCardLifetime(storedHours))
		{
			CardLifetime = TimeSpan.FromHours(48);
		}
	}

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

	[CompilerGenerated]
	[SetsRequiredMembers]
	private ProactiveSuggestionCard(ProactiveSuggestionCard original)
	{
		Id = original.Id;
		Title = original.Title;
		Description = original.Description;
		AgentPrompt = original.AgentPrompt;
		CheckReason = original.CheckReason;
		ServerSuggestionId = original.ServerSuggestionId;
		ClickySlug = original.ClickySlug;
		NewClicky = original.NewClicky;
		Routine = original.Routine;
		IntegrationName = original.IntegrationName;
		CreatedAt = original.CreatedAt;
		ViewedAt = original.ViewedAt;
		GlancedAt = original.GlancedAt;
		FinishesOnItsOwn = original.FinishesOnItsOwn;
		Outcome = original.Outcome;
		Plan = original.Plan;
		Result = original.Result;
		ResultWhere = original.ResultWhere;
		Minutes = original.Minutes;
		Reads = original.Reads;
		Gets = original.Gets;
		ResultKind = original.ResultKind;
		Social = original.Social;
		Sketch = original.Sketch;
		Drawing = original.Drawing;
		NeedsBrowser = original.NeedsBrowser;
	}

	public ProactiveSuggestionCard()
	{
	}
}
