using System.Collections.Generic;

namespace HeyClicky.Core.Voice;

internal sealed class ClickTargetPageFollow
{
	private readonly PointD armedCenter;

	private readonly RectD? armedFrame;

	private readonly Dictionary<string, PointD> pagePositionsWhenArmed;

	private string? followedAreaId;

	private double followedRegionSize;

	private double carriedX;

	private double carriedY;

	public PointD Center { get; private set; }

	public RectD? ControlFrame { get; private set; }

	public bool IsOutOfSight { get; private set; }

	public ClickTargetPageFollow(PointD armedCenter, RectD? armedFrame, IReadOnlyDictionary<string, PointD>? pagePositions = null)
	{
		this.armedCenter = armedCenter;
		this.armedFrame = armedFrame;
		pagePositionsWhenArmed = ((pagePositions == null) ? new Dictionary<string, PointD>() : new Dictionary<string, PointD>(pagePositions));
		Center = armedCenter;
		ControlFrame = armedFrame;
	}

	public bool PageMoved(in ScreenPageMove move)
	{
		if (move.IsGone)
		{
			pagePositionsWhenArmed.Remove(move.AreaId);
			if (followedAreaId != move.AreaId)
			{
				return false;
			}
			followedAreaId = null;
			followedRegionSize = 0.0;
			carriedX = Center.X - armedCenter.X;
			carriedY = Center.Y - armedCenter.Y;
			return false;
		}
		PointD value;
		bool flag = !pagePositionsWhenArmed.TryGetValue(move.AreaId, out value);
		if (flag)
		{
			value = new PointD(move.StartX, move.StartY);
			pagePositionsWhenArmed[move.AreaId] = value;
		}
		double num = move.RegionPx.Width * move.RegionPx.Height;
		string text = followedAreaId;
		if (text != null && text != move.AreaId)
		{
			if (!flag || move.IsLost || !move.RegionPx.Contains(Center) || num >= followedRegionSize)
			{
				return false;
			}
			followedAreaId = move.AreaId;
			followedRegionSize = num;
			carriedX = Center.X - armedCenter.X;
			carriedY = Center.Y - armedCenter.Y;
		}
		else if (followedAreaId == null)
		{
			if (!move.RegionPx.Contains(Center))
			{
				return false;
			}
			followedAreaId = move.AreaId;
			followedRegionSize = num;
		}
		else if (!move.IsLost)
		{
			followedRegionSize = num;
		}
		double num2 = Center.X - armedCenter.X;
		double num3 = Center.Y - armedCenter.Y;
		if (!move.IsLost)
		{
			num2 = carriedX + move.X - value.X;
			num3 = carriedY + move.Y - value.Y;
		}
		PointD pointD = new PointD(armedCenter.X + num2, armedCenter.Y + num3);
		bool flag2 = move.IsLost || !move.RegionPx.Contains(pointD);
		bool result = pointD != Center || flag2 != IsOutOfSight;
		Center = pointD;
		RectD? rectD = armedFrame;
		RectD? controlFrame;
		if (rectD.HasValue)
		{
			RectD valueOrDefault = rectD.GetValueOrDefault();
			controlFrame = new RectD(valueOrDefault.X + num2, valueOrDefault.Y + num3, valueOrDefault.Width, valueOrDefault.Height);
		}
		else
		{
			controlFrame = null;
		}
		ControlFrame = controlFrame;
		IsOutOfSight = flag2;
		return result;
	}
}
