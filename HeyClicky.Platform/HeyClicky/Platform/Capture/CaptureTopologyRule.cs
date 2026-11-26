using System;
using System.Collections.Generic;

namespace HeyClicky.Platform.Capture;

internal static class CaptureTopologyRule
{
	public static bool NeedsRebuild(IReadOnlyCollection<string>? builtFor, IEnumerable<string> displaysNow, bool aGpuWasRemoved, bool adaptersChanged = false)
	{
		if (builtFor == null || aGpuWasRemoved || adaptersChanged)
		{
			return true;
		}
		return !new HashSet<string>(displaysNow, StringComparer.OrdinalIgnoreCase).SetEquals(builtFor);
	}
}
