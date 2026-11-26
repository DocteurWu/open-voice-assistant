namespace HeyClicky.Core.Proactive;

public static class SuggestionsTableTrashBin
{
	public const double Width = 104.0;

	public const double Height = 118.0;

	public const double RimHeight = 24.0;

	public const double BottomMargin = 30.0;

	public const double HiddenOffset = 172.0;

	public static (double X, double Y, double Width, double Height) Frame(double tableWidth, double tableHeight)
	{
		return (X: tableWidth / 2.0 - 52.0, Y: tableHeight - 30.0 - 118.0, Width: 104.0, Height: 118.0);
	}

	public static (double X, double Y) Mouth(double tableWidth, double tableHeight)
	{
		(double, double, double, double) tuple = Frame(tableWidth, tableHeight);
		return (X: tuple.Item1 + tuple.Item3 / 2.0, Y: tuple.Item2 + 12.0);
	}
}
