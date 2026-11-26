using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace HeyClicky.Agents.Jobs;

public sealed record ClickyWorkEntry
{
	public required string Id { get; set; }

	public required string Title { get; set; }

	public DateTimeOffset LastActive { get; set; }

	public IReadOnlyList<string> Asks { get; set; } = Array.Empty<string>();

	public string? Result { get; set; }

	public required string State { get; set; }

	public string? FolderPath { get; set; }

	public bool IsEarlierClicky { get; set; }

	public string? ReportText { get; set; }

	[CompilerGenerated]
	[SetsRequiredMembers]
	private ClickyWorkEntry(ClickyWorkEntry original)
	{
		Id = original.Id;
		Title = original.Title;
		LastActive = original.LastActive;
		Asks = original.Asks;
		Result = original.Result;
		State = original.State;
		FolderPath = original.FolderPath;
		IsEarlierClicky = original.IsEarlierClicky;
		ReportText = original.ReportText;
	}

	public ClickyWorkEntry()
	{
	}
}
