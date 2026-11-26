using System;

namespace HeyClicky.Agents.Harness;

public struct AgentHarnessSilenceWatch
{
	public static readonly TimeSpan Limit = TimeSpan.FromMinutes(20L);

	public DateTimeOffset LastProgressAt { get; private set; }

	public AgentHarnessSilenceWatch(DateTimeOffset startedAt)
	{
		LastProgressAt = startedAt;
	}

	public void NoteProgress(DateTimeOffset at)
	{
		if (at > LastProgressAt)
		{
			LastProgressAt = at;
		}
	}

	public void NoteWaitingOnUser(DateTimeOffset at)
	{
		NoteProgress(at);
	}

	public readonly bool IsStuck(DateTimeOffset at, bool isWaitingOnUser)
	{
		if (!isWaitingOnUser)
		{
			return at - LastProgressAt > Limit;
		}
		return false;
	}
}
