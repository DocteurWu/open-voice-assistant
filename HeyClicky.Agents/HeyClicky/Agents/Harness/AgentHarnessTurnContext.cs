using System;
using System.Collections.Generic;

namespace HeyClicky.Agents.Harness;

public sealed record AgentHarnessTurnContext
{
	public required string Instructions { get; set; }

	public IReadOnlyList<AgentHarnessMcpServer> McpServers { get; set; } = Array.Empty<AgentHarnessMcpServer>();

	public IReadOnlyList<string> SkillDirectories { get; set; } = Array.Empty<string>();

	public required string WorkerBaseUrl { get; set; }

	public required string SessionToken { get; set; }

	public string? NotePath { get; set; }

	public bool IsKeptThing { get; set; }

	public bool WritesNoteWithTools { get; set; }

	public bool UsesPlanTool { get; set; }
}
