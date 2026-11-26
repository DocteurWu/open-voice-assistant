using System;
using System.Collections.Generic;

namespace HeyClicky;

public interface IScreenScrollFollower : IDisposable
{
	bool IsFollowing { get; }

	IReadOnlyDictionary<string, PointD> PositionsAt(long ticks)
	{
		return new Dictionary<string, PointD>();
	}

	IReadOnlyList<string> ForgetPagesLostBefore(long ticks)
	{
		return Array.Empty<string>();
	}
}
