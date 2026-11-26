using HeyClicky.Contracts;

namespace HeyClicky.Core.Ink;

public static class ClickyInkConnectRules
{
	public static string Title(ClickyInkConnections.Phase? phase, string appName, bool isAlreadyConnected, bool needsReconnect)
	{
		if (phase is ClickyInkConnections.Phase.Connected || isAlreadyConnected)
		{
			return Strings.Notes.IsConnected(appName);
		}
		if (!needsReconnect)
		{
			return Strings.Notes.Connect(appName);
		}
		return Strings.Notes.Reconnect(appName);
	}

	public static string Label(ClickyInkConnections.Phase? phase, bool isAlreadyConnected)
	{
		if (!(phase is ClickyInkConnections.Phase.Connected || isAlreadyConnected))
		{
			return Strings.Notes.AccessNeeded;
		}
		return Strings.Notes.AccessGranted;
	}

	public static bool ShowsConnectedStamp(ClickyInkConnections.Phase? phase, bool isAlreadyConnected)
	{
		if (!(phase is ClickyInkConnections.Phase.Connected))
		{
			return (object)phase == null && isAlreadyConnected;
		}
		return true;
	}
}
