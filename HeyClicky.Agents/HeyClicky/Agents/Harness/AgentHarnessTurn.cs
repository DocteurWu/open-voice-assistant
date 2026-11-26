using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace HeyClicky.Agents.Harness;

public sealed record AgentHarnessTurn
{
	public required string HarnessThreadId { get; set; }

	public required string AppThreadId { get; set; }

	public bool IsFirstTurn { get; set; }

	public required string Text { get; set; }

	public IReadOnlyList<string> ImagePaths { get; set; } = Array.Empty<string>();

	public required string Workspace { get; set; }

	public AgentHarnessModel Model { get; set; }

	public required AgentHarnessTurnContext Context { get; set; }

	public IReadOnlyDictionary<string, string>? LeaseMetadata { get; set; }

	public string? TurnId { get; set; }

	[CompilerGenerated]
	[SetsRequiredMembers]
	private AgentHarnessTurn(AgentHarnessTurn original)
	{
		HarnessThreadId = original.HarnessThreadId;
		AppThreadId = original.AppThreadId;
		IsFirstTurn = original.IsFirstTurn;
		Text = original.Text;
		ImagePaths = original.ImagePaths;
		Workspace = original.Workspace;
		Model = original.Model;
		Context = original.Context;
		LeaseMetadata = original.LeaseMetadata;
		TurnId = original.TurnId;
	}

	public AgentHarnessTurn()
	{
	}
}
