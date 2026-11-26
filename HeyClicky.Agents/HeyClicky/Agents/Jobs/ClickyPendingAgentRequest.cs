using System;
using System.Text.Json.Serialization;

namespace HeyClicky.Agents.Jobs;

public sealed record ClickyPendingAgentRequest
{
	[JsonConverter(typeof(JsonStringEnumConverter<RequestKind>))]
	public enum RequestKind
	{
		[JsonStringEnumMemberName("computerUse")]
		ComputerUse,
		[JsonStringEnumMemberName("extraUsage")]
		ExtraUsage
	}

	public required string ThreadId { get; set; }

	public RequestKind Kind { get; set; }

	public string RequestText { get; set; } = "";

	public string? LeaseId { get; set; }

	public string? LeaseTurnId { get; set; }

	public string? ClickySlug { get; set; }

	public string? JobId { get; set; }

	public string? Title { get; set; }

	public string Prompt { get; set; } = "";

	public string? FinalSummary { get; set; }

	public DateTimeOffset AskedAt { get; set; }
}
