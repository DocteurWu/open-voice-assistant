using System.Collections.Generic;
using HeyClicky.Contracts;

namespace HeyClicky.Core.Notch;

public static class TrayTooltip
{
	public static string Text(bool isSignedIn, bool isPaused, IReadOnlyList<string> workingClickyNames)
	{
		List<string> list = new List<string> { "HeyClicky" };
		if (!isSignedIn)
		{
			list.Add(Strings.Notch.SignedOut);
			return string.Join(" · ", list);
		}
		if (isPaused)
		{
			list.Add(Strings.Common.Paused);
		}
		if (workingClickyNames.Count == 1)
		{
			list.Add(Strings.Notch.IsWorking(workingClickyNames[0]));
		}
		else if (workingClickyNames.Count > 1)
		{
			list.Add(Strings.Notch.ClickysWorking(workingClickyNames.Count));
		}
		return string.Join(" · ", list);
	}
}
