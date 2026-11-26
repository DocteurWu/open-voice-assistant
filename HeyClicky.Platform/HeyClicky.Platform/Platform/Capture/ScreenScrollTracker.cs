using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;

namespace HeyClicky.Platform.Capture;

internal sealed class ScreenScrollTracker
{
	private const double SmallestScrollRegionPoints = 48.0;

	private const double CloseSearchWindowPoints = 8.0;

	private const double SearchWindowPoints = 72.0;

	private const double CrossSearchWindowPoints = 24.0;

	private const int EdgeContrast = 28;

	private const int InvisibleChange = 6;

	private const double EdgeShareOfContrast = 0.45;

	private const int MostEdges = 6000;

	private const int MostActiveEdges = 2000;

	private const int MostEdgesForLongSearch = 600;

	private const int FewestEdgesToJudge = 40;

	private const double CertainShare = 0.92;

	private const double GoodShare = 0.7;

	private const double GoodLead = 0.3;

	private const double LeastShare = 0.6;

	private const double ClearLead = 0.25;

	private const double WholeShare = 0.95;

	private const double WholeLead = 0.05;

	private const double LeastShareNearby = 0.4;

	private const double NearbyLead = 0.3;

	private const double NearbyShareOfRegion = 0.2;

	private const double ThinOverlapShare = 0.3;

	private const double ThinOverlapLeastShare = 0.9;

	private const double WholeNearbyShare = 0.985;

	private const double RepeatMargin = 0.1;

	private const double BetterByForWhole = 0.02;

	private const double BetterBy = 0.1;

	private const double OtherEdgesWithin = 0.1;

	private const double SteadyWithinPoints = 3.0;

	private const double WhatMovedSpreadShare = 0.5;

	private const double TwoPartsLeastShare = 0.2;

	private const double TwoPartsTogetherShare = 0.8;

	private const double TwoPartsLead = 0.2;

	private const int PageBandsPastWhatStays = 4;

	private const int MovedEdgesPastWhatStays = 24;

	private const double FocusMarginPoints = 48.0;

	private const double InPlaceShareOfBounds = 0.3;

	private const double RekeyShareOfRegion = 0.15;

	private const double RekeyBelowShare = 0.85;

	private const double LeastOverlapShare = 0.14;

	private const int CellSize = 16;

	private const int StillCellEvidence = 4;

	private const double BothWaysCloseWindowPoints = 2.0;

	private const double BothWaysSearchWindowPoints = 10.0;

	private const double BothWaysHintWindowPoints = 6.0;

	private const double BothWaysWideWindowPoints = 72.0;

	private const int BothWaysJudgedEdges = 1200;

	private const int BothWaysScanEdges = 128;

	private const int BothWaysFirstLook = 16;

	private const double BothWaysFirstLookLeastShare = 0.3;

	private const double DraggedPageShareOfWindow = 0.3;

	private const double DraggedSettledAfterPoints = 24.0;

	private const double DraggedThingGrowthShare = 0.5;

	private readonly double pixelsPerPoint;

	private ScrollFrame? key;

	private int keyOffsetX;

	private int keyOffsetY;

	private ScrollEdge[] verticalEdges = Array.Empty<ScrollEdge>();

	private ScrollEdge[]? horizontalEdges;

	private ScrollEdge[] activeVertical = Array.Empty<ScrollEdge>();

	private ScrollEdge[] activeHorizontal = Array.Empty<ScrollEdge>();

	private ScrollRegion activeRegion = ScrollRegion.Empty;

	private (double Share, int At)? repeatShareVertical;

	private (double Share, int At)? repeatShareHorizontal;

	private int shiftX;

	private int shiftY;

	private int velocityX;

	private int velocityY;

	private ScrollFrame? previous;

	private ScrollRegion changedRegion = ScrollRegion.Empty;

	private (int Y0, int Y1)? movingRows;

	private (int X0, int X1)? movingColumns;

	private (int X0, int X1)? changedColumns;

	private ScrollRegion? widenedRegion;

	private (ScrollRegion Region, int X0, int X1)? widenedFrom;

	private ScrollRegion bounds = ScrollRegion.Empty;

	private int cellColumns;

	private byte[] stillEvidence = Array.Empty<byte>();

	private bool[] movedEvidence = Array.Empty<bool>();

	private bool hasNewStillCells;

	private int[] stillCellCounts = Array.Empty<int>();

	private (int First, int Last)? stillCellCountColumns;

	private bool stillCellsChanged = true;

	private byte[] coveredCells = Array.Empty<byte>();

	private bool hasCoveredCells;

	private bool coveredCellsAreStale = true;

	private List<(int OffsetX, int OffsetY, ScrollEdge[] Edges, ScrollEdge[] Sideways)> newAnchors = new List<(int, int, ScrollEdge[], ScrollEdge[])>();

	private ((int X, int Y)[] Hand, (int X, int Y) Page)? handWhenLastFound;

	private (ScrollRegion Region, int X, int Y)? draggedFrom;

	private bool sawBothWaysMove;

	private int inPlaceFrameCount;

	private bool sawPageMove;

	private int steadyFrameCount;

	private int unmovedFrameCount;

	private const int BlankTolerance = 3;

	private const int BlankSampleStep = 7;

	private const double MarginSameShare = 0.3;

	private int[]? movedInColumnSoFar;

	private int[]? stayedInColumnSoFar;

	public bool PrefersHorizontal { get; set; }

	public bool MovesBothWays { get; set; }

	public bool IsDragged { get; set; }

	public (int X, int Y)[] Hints { get; set; } = Array.Empty<(int, int)>();

	public Action<string>? DebugLog { get; set; }

	public ScrollDragged Dragged { get; private set; }

	public bool ChangedMuchInPlace { get; private set; }

	public int LostFrameCount { get; private set; }

	public bool LastFrameChangedInPlace { get; private set; }

	public (int X, int Y) TotalOffset => (X: keyOffsetX + shiftX, Y: keyOffsetY + shiftY);

	private int Span => Pixels(1.0);

	private int SameAnswer => Math.Max(2, Span + 1);

	public ScrollRegion Region => widenedRegion ?? MovedRegion;

	private ScrollRegion MovedRegion
	{
		get
		{
			(int, int)? tuple = movingRows;
			if (tuple.HasValue)
			{
				(int, int) valueOrDefault = tuple.GetValueOrDefault();
				int num = Pixels(4.0);
				int num2 = changedRegion.X0;
				int num3 = changedRegion.X1;
				(int, int)? tuple2 = movingColumns;
				if (tuple2.HasValue)
				{
					(int, int) valueOrDefault2 = tuple2.GetValueOrDefault();
					if (valueOrDefault2.Item2 - valueOrDefault2.Item1 >= 32)
					{
						num2 = Math.Max(num2, valueOrDefault2.Item1 - num);
						num3 = Math.Min(num3, valueOrDefault2.Item2 + num);
					}
				}
				return new ScrollRegion(num2, Math.Max(changedRegion.Y0, valueOrDefault.Item1 - num), num3, Math.Min(changedRegion.Y1, valueOrDefault.Item2 + num));
			}
			return changedRegion;
		}
	}

	private ScrollRegion LookedAt
	{
		get
		{
			if (sawPageMove && !IsDragged)
			{
				(int, int)? tuple = movingRows;
				if (tuple.HasValue)
				{
					(int, int) valueOrDefault = tuple.GetValueOrDefault();
					if (!sawBothWaysMove)
					{
						(int, int) totalOffset = TotalOffset;
						if (totalOffset.Item1 == 0 || totalOffset.Item2 != 0)
						{
							return bounds;
						}
						int num = Pixels(48.0);
						ScrollRegion result = new ScrollRegion(bounds.X0, valueOrDefault.Item1 - num, bounds.X1, valueOrDefault.Item2 + num).Intersection(bounds);
						if (!result.IsEmpty)
						{
							return result;
						}
						return bounds;
					}
				}
			}
			return bounds;
		}
	}

	private bool IsChangeInPlace
	{
		get
		{
			if (IsDragged && Dragged != ScrollDragged.Page && sawPageMove)
			{
				return true;
			}
			if (sawPageMove)
			{
				return false;
			}
			if (activeVertical.Length < 40)
			{
				return true;
			}
			bool flag = (double)changedRegion.Width * (double)changedRegion.Height < (double)bounds.Width * (double)bounds.Height * 0.3;
			if (IsDragged)
			{
				if (!flag)
				{
					ChangedMuchInPlace = true;
				}
				return true;
			}
			return flag;
		}
	}

	public ScreenScrollTracker(double pixelsPerPoint = 1.0)
	{
		this.pixelsPerPoint = Math.Max(0.25, pixelsPerPoint);
	}

	private int Pixels(double points)
	{
		return Math.Max(1, (int)Math.Round(points * pixelsPerPoint, MidpointRounding.AwayFromZero));
	}

	public void Begin(ScrollFrame frame, ScrollRegion? scrollBounds)
	{
		ScrollRegion scrollRegion = new ScrollRegion(0, 0, frame.Width, frame.Height);
		ScrollRegion scrollRegion2 = scrollBounds?.Intersection(scrollRegion) ?? scrollRegion;
		ScrollRegion scrollRegion3 = (scrollRegion2.IsEmpty ? scrollRegion : scrollRegion2);
		int num = (frame.Width + 16 - 1) / 16;
		int num2 = num * ((frame.Height + 16 - 1) / 16);
		if (scrollRegion3 != bounds || num != cellColumns || stillEvidence.Length != num2)
		{
			cellColumns = num;
			stillEvidence = new byte[num2];
			movedEvidence = new bool[num2];
		}
		stillCellsChanged = true;
		coveredCellsAreStale = true;
		bounds = scrollRegion3;
		ScrollFrame.Set(ref previous, frame);
		keyOffsetX = (keyOffsetY = 0);
		shiftX = (shiftY = 0);
		velocityX = (velocityY = 0);
		LostFrameCount = 0;
		inPlaceFrameCount = 0;
		sawPageMove = false;
		steadyFrameCount = 0;
		unmovedFrameCount = 0;
		LastFrameChangedInPlace = false;
		changedRegion = ScrollRegion.Empty;
		movingRows = null;
		movingColumns = null;
		movedInColumnSoFar = null;
		stayedInColumnSoFar = null;
		newAnchors = new List<(int, int, ScrollEdge[], ScrollEdge[])>();
		repeatShareVertical = null;
		repeatShareHorizontal = null;
		widenedRegion = null;
		widenedFrom = null;
		changedColumns = null;
		sawBothWaysMove = false;
		ChangedMuchInPlace = false;
		draggedFrom = null;
		Hints = Array.Empty<(int, int)>();
		handWhenLastFound = null;
		UseAsKey(frame);
	}

	public void BeginDrag()
	{
		Dragged = ScrollDragged.Unknown;
		draggedFrom = null;
	}

	public void Finish()
	{
		ScrollFrame.Set(ref key, null);
		ScrollFrame.Set(ref previous, null);
		verticalEdges = Array.Empty<ScrollEdge>();
		horizontalEdges = null;
		activeVertical = Array.Empty<ScrollEdge>();
		activeHorizontal = Array.Empty<ScrollEdge>();
		activeRegion = ScrollRegion.Empty;
		newAnchors = new List<(int, int, ScrollEdge[], ScrollEdge[])>();
	}

	public List<(int OffsetX, int OffsetY, ScrollEdge[] Edges, ScrollEdge[] Sideways)> TakeNewAnchors()
	{
		List<(int OffsetX, int OffsetY, ScrollEdge[] Edges, ScrollEdge[] Sideways)> result = newAnchors;
		newAnchors = new List<(int, int, ScrollEdge[], ScrollEdge[])>();
		return result;
	}

	public ScrollOutcome Track(ScrollFrame frame)
	{
		if (key == null || previous == null || frame.Width != key.Width || frame.Height != key.Height)
		{
			return ScrollOutcome.Still;
		}
		LastFrameChangedInPlace = false;
		ScrollRegion scrollRegion = ChangedRegion(previous, frame, LookedAt);
		(int, int)? tuple = (scrollRegion.IsEmpty ? (((int, int)?)null) : ExactChangedColumns(previous, frame, scrollRegion));
		ScrollFrame.Set(ref previous, frame);
		if (scrollRegion.IsEmpty)
		{
			velocityX = (velocityY = 0);
			if (LostFrameCount <= 0)
			{
				return ScrollOutcome.Still;
			}
			return Align(frame);
		}
		changedRegion = changedRegion.Union(scrollRegion);
		if (tuple.HasValue)
		{
			(int, int) valueOrDefault = tuple.GetValueOrDefault();
			(int, int)? tuple2 = changedColumns;
			(int, int) value;
			if (tuple2.HasValue)
			{
				(int, int) valueOrDefault2 = tuple2.GetValueOrDefault();
				value = (Math.Min(valueOrDefault2.Item1, valueOrDefault.Item1), Math.Max(valueOrDefault2.Item2, valueOrDefault.Item2));
			}
			else
			{
				value = valueOrDefault;
			}
			changedColumns = value;
		}
		int num = Pixels(48.0);
		if (changedRegion.Width < num || changedRegion.Height < num)
		{
			return ScrollOutcome.Still;
		}
		return Align(frame);
	}

	private ScrollOutcome Align(ScrollFrame frame)
	{
		(int, int, double)? tuple = Alignment(frame);
		(int, int, double) valueOrDefault;
		int num4;
		if (tuple.HasValue)
		{
			valueOrDefault = tuple.GetValueOrDefault();
			LostFrameCount = 0;
			inPlaceFrameCount = 0;
			ChangedMuchInPlace = false;
			int num = valueOrDefault.Item1 - shiftX;
			int num2 = valueOrDefault.Item2 - shiftY;
			if (num != 0 && num2 != 0)
			{
				sawBothWaysMove = true;
			}
			int num3 = Pixels(3.0);
			bool flag = (velocityX != 0 || velocityY != 0) && Math.Abs(num - velocityX) <= num3 && Math.Abs(num2 - velocityY) <= num3;
			steadyFrameCount = (flag ? (steadyFrameCount + 1) : 0);
			velocityX = num;
			velocityY = num2;
			if (velocityX == 0)
			{
				num4 = ((velocityY != 0) ? 1 : 0);
				if (num4 == 0)
				{
					goto IL_011d;
				}
			}
			else
			{
				num4 = 1;
			}
			sawPageMove = true;
			goto IL_011d;
		}
		steadyFrameCount = 0;
		if (IsChangeInPlace)
		{
			inPlaceFrameCount++;
			LastFrameChangedInPlace = true;
			return ScrollOutcome.Still;
		}
		LostFrameCount++;
		return ScrollOutcome.Lost;
		IL_0358:
		bool flag2;
		if (((uint)num4 & (flag2 ? 1u : 0u)) == 0)
		{
			return ScrollOutcome.Still;
		}
		return ScrollOutcome.Moved;
		IL_011d:
		(shiftX, shiftY, _) = valueOrDefault;
		SettleWhatIsDragged();
		flag2 = !IsDragged || Dragged == ScrollDragged.Page;
		if (flag2)
		{
			Learn(frame, valueOrDefault.Item3);
		}
		if ((double)Math.Abs(shiftY) > (double)changedRegion.Height * 0.15 || (double)Math.Abs(shiftX) > (double)changedRegion.Width * 0.15 || valueOrDefault.Item3 < 0.85)
		{
			keyOffsetX += shiftX;
			keyOffsetY += shiftY;
			shiftX = (shiftY = 0);
			UseAsKey(frame);
		}
		(int, int)? tuple3 = movingRows;
		if (tuple3.HasValue)
		{
			(int, int)? tuple4 = changedColumns;
			if (tuple4.HasValue)
			{
				(int, int) valueOrDefault2 = tuple4.GetValueOrDefault();
				if (keyOffsetX == 0 && shiftX == 0)
				{
					(int, int) columns = valueOrDefault2;
					tuple4 = movingColumns;
					if (tuple4.HasValue)
					{
						(int, int) valueOrDefault3 = tuple4.GetValueOrDefault();
						if (valueOrDefault3.Item2 - valueOrDefault3.Item1 >= 32)
						{
							int num5 = Pixels(4.0);
							columns = (Math.Max(valueOrDefault2.Item1, valueOrDefault3.Item1 - num5), Math.Min(valueOrDefault2.Item2, valueOrDefault3.Item2 + num5));
						}
					}
					ScrollRegion movedRegion = MovedRegion;
					(ScrollRegion, int, int)? tuple5 = widenedFrom;
					if (tuple5.HasValue)
					{
						(ScrollRegion, int, int) valueOrDefault4 = tuple5.GetValueOrDefault();
						if (!(valueOrDefault4.Item1 != movedRegion) && valueOrDefault4.Item2 == columns.Item1 && valueOrDefault4.Item3 == columns.Item2)
						{
							goto IL_0358;
						}
					}
					widenedFrom = (movedRegion, columns.Item1, columns.Item2);
					widenedRegion = Widened(movedRegion, columns, frame);
					goto IL_0358;
				}
			}
		}
		widenedRegion = null;
		widenedFrom = null;
		goto IL_0358;
	}

	private void SettleWhatIsDragged()
	{
		if (!IsDragged || Dragged != ScrollDragged.Unknown || !sawPageMove)
		{
			return;
		}
		ScrollRegion item = changedRegion;
		if ((double)item.Width >= (double)bounds.Width * 0.3 && (double)item.Height >= (double)bounds.Height * 0.3)
		{
			Dragged = ScrollDragged.Page;
			return;
		}
		(int, int) totalOffset = TotalOffset;
		(ScrollRegion, int, int)? tuple = draggedFrom;
		if (tuple.HasValue)
		{
			(ScrollRegion, int, int) valueOrDefault = tuple.GetValueOrDefault();
			int num = totalOffset.Item1 - valueOrDefault.Item2;
			int num2 = totalOffset.Item2 - valueOrDefault.Item3;
			int num3 = Pixels(24.0);
			if (Math.Abs(num) >= num3 || Math.Abs(num2) >= num3)
			{
				int num4;
				int num5;
				if (Math.Abs(num) >= Math.Abs(num2))
				{
					num4 = Math.Abs(num);
					num5 = ((num > 0) ? (item.X1 - valueOrDefault.Item1.X1) : (valueOrDefault.Item1.X0 - item.X0));
				}
				else
				{
					num4 = Math.Abs(num2);
					num5 = ((num2 > 0) ? (item.Y1 - valueOrDefault.Item1.Y1) : (valueOrDefault.Item1.Y0 - item.Y0));
				}
				Dragged = ((!((double)num5 >= (double)num4 * 0.5)) ? ScrollDragged.Page : ScrollDragged.Thing);
				DebugLog?.Invoke($"a drag moved what it holds {num4} px and the box around what changed grew {num5}: {((Dragged == ScrollDragged.Thing) ? "a thing over the page, which stays" : "the page")}");
			}
		}
		else
		{
			draggedFrom = (item, totalOffset.Item1, totalOffset.Item2);
		}
	}

	public (int All, int Outside) ReferenceEdgeCounts(ScrollRegion inside, ScrollRegion outside)
	{
		int num = 0;
		int num2 = 0;
		ScrollEdge[] array = verticalEdges;
		for (int i = 0; i < array.Length; i++)
		{
			ScrollEdge scrollEdge = array[i];
			if (inside.Contains(scrollEdge.X, scrollEdge.Y))
			{
				num++;
				if (!outside.Contains(scrollEdge.X, scrollEdge.Y))
				{
					num2++;
				}
			}
		}
		return (All: num, Outside: num2);
	}

	private void UseAsKey(ScrollFrame frame)
	{
		ScrollFrame.Set(ref key, frame);
		verticalEdges = ExtractEdges(frame, horizontal: false);
		horizontalEdges = null;
		activeRegion = ScrollRegion.Empty;
		ScrollEdge[] item = Array.Empty<ScrollEdge>();
		if (IsDragged || sawBothWaysMove)
		{
			item = (horizontalEdges = ExtractEdges(frame, horizontal: true));
		}
		newAnchors.Add((keyOffsetX, keyOffsetY, verticalEdges, item));
	}

	private void RefreshActiveEdges(bool needsHorizontal)
	{
		if (activeRegion != changedRegion || hasNewStillCells)
		{
			activeVertical = Active(verticalEdges, changedRegion);
			ScrollEdge[] array = horizontalEdges;
			activeHorizontal = ((array != null) ? Active(array, changedRegion) : Array.Empty<ScrollEdge>());
			activeRegion = changedRegion;
			hasNewStillCells = false;
		}
		if (needsHorizontal && horizontalEdges == null && key != null)
		{
			horizontalEdges = ExtractEdges(key, horizontal: true);
			activeHorizontal = Active(horizontalEdges, changedRegion);
		}
	}

	private ScrollEdge[] Active(ScrollEdge[] edges, ScrollRegion region)
	{
		List<ScrollEdge> list = new List<ScrollEdge>(Math.Min(edges.Length, 4000));
		for (int i = 0; i < edges.Length; i++)
		{
			ScrollEdge item = edges[i];
			if (region.Contains(item.X, item.Y) && !IsStill(item.X, item.Y))
			{
				list.Add(item);
			}
		}
		if (list.Count <= 2000)
		{
			return list.ToArray();
		}
		ScrollEdge[] array = new ScrollEdge[2000];
		double num = (double)list.Count / 2000.0;
		for (int j = 0; j < 2000; j++)
		{
			array[j] = list[(int)((double)j * num)];
		}
		return array;
	}

	private bool IsStill(int x, int y)
	{
		int num = y / 16 * cellColumns + x / 16;
		if (num < 0 || num >= stillEvidence.Length)
		{
			return false;
		}
		if (stillEvidence[num] >= 4)
		{
			return !movedEvidence[num];
		}
		return false;
	}

	private byte[]? Covered()
	{
		if (coveredCellsAreStale)
		{
			coveredCellsAreStale = false;
			if (coveredCells.Length != stillEvidence.Length)
			{
				coveredCells = new byte[stillEvidence.Length];
			}
			bool flag = false;
			for (int i = 0; i < stillEvidence.Length; i++)
			{
				bool flag2 = stillEvidence[i] >= 4 && !movedEvidence[i];
				coveredCells[i] = (flag2 ? ((byte)1) : ((byte)0));
				flag = flag || flag2;
			}
			hasCoveredCells = flag;
		}
		if (!hasCoveredCells || cellColumns <= 0)
		{
			return null;
		}
		return coveredCells;
	}

	private (int X, int Y, double Share)? Alignment(ScrollFrame frame)
	{
		(int, int, double)? result = AlignmentWhereverItIs(frame);
		if (result.HasValue)
		{
			(int, int, double) valueOrDefault = result.GetValueOrDefault();
			if (Hints.Length != 0)
			{
				handWhenLastFound = (Hints, (keyOffsetX + valueOrDefault.Item1, keyOffsetY + valueOrDefault.Item2));
			}
		}
		return result;
	}

	private (int X, int Y, double Share)? AlignmentWhereverItIs(ScrollFrame frame)
	{
		int expectedX = shiftX + velocityX;
		int expectedY = shiftY + velocityY;
		bool flag = IsDragged || (MovesBothWays && sawBothWaysMove);
		if (flag)
		{
			(int, int, double)? tuple = AlignmentBothWays(frame, expectedX, expectedY);
			if (tuple.HasValue)
			{
				(int, int, double) valueOrDefault = tuple.GetValueOrDefault();
				unmovedFrameCount = 0;
				return valueOrDefault;
			}
		}
		if (IsDragged && (LostFrameCount < 6 || LostFrameCount % 6 == 0))
		{
			(int, int, double)? tuple = AlignmentBothWaysAnywhere(frame);
			if (tuple.HasValue)
			{
				(int, int, double) valueOrDefault2 = tuple.GetValueOrDefault();
				unmovedFrameCount = 0;
				return valueOrDefault2;
			}
		}
		bool lookedAnywhere = false;
		(int, int, double)? result = AlignmentAlongOneAxis(frame, expectedX, expectedY, MovesBothWays && !flag, ref lookedAnywhere);
		if (!MovesBothWays && !IsDragged)
		{
			return result;
		}
		if (result.HasValue)
		{
			(int, int, double) valueOrDefault3 = result.GetValueOrDefault();
			if (valueOrDefault3.Item1 != 0 || valueOrDefault3.Item2 != 0 || valueOrDefault3.Item3 >= 0.985)
			{
				if (MovesBothWays && !flag && valueOrDefault3.Item1 == 0 != (valueOrDefault3.Item2 == 0))
				{
					RefreshActiveEdges(needsHorizontal: true);
					if (!HoldsForOtherEdges(valueOrDefault3, valueOrDefault3.Item1 != 0, frame))
					{
						(int, int, double)? tuple = AlignmentBothWays(frame, expectedX, expectedY);
						if (tuple.HasValue)
						{
							(int, int, double) valueOrDefault4 = tuple.GetValueOrDefault();
							if (valueOrDefault4.Item1 != 0 || valueOrDefault4.Item2 != 0)
							{
								unmovedFrameCount = 0;
								return valueOrDefault4;
							}
						}
					}
				}
				return result;
			}
		}
		if (lookedAnywhere && !IsDragged)
		{
			(int, int, double)? tuple = AlignmentBothWaysAnywhere(frame);
			if (tuple.HasValue)
			{
				(int, int, double) valueOrDefault5 = tuple.GetValueOrDefault();
				unmovedFrameCount = 0;
				return valueOrDefault5;
			}
		}
		return result;
	}

	private List<(int X, int Y)> PlacesTheHandPoints()
	{
		List<(int, int)> list = new List<(int, int)>(8);
		((int, int)[], (int, int))? tuple = handWhenLastFound;
		if (tuple.HasValue)
		{
			((int, int)[], (int, int)) valueOrDefault = tuple.GetValueOrDefault();
			for (int i = 0; i < Math.Min(Math.Min(Hints.Length, valueOrDefault.Item1.Length), 4); i++)
			{
				(int, int) item = (valueOrDefault.Item2.Item1 + Hints[i].X - valueOrDefault.Item1[i].Item1 - keyOffsetX, valueOrDefault.Item2.Item2 + Hints[i].Y - valueOrDefault.Item1[i].Item2 - keyOffsetY);
				if (!list.Contains(item))
				{
					list.Add(item);
				}
			}
		}
		for (int j = 0; j < Math.Min(4, Hints.Length); j++)
		{
			(int, int) item2 = (Hints[j].X - keyOffsetX, Hints[j].Y - keyOffsetY);
			if (!list.Contains(item2))
			{
				list.Add(item2);
			}
		}
		return list;
	}

	private (int X, int Y, double Share)? AlignmentAlongOneAxis(ScrollFrame frame, int expectedX, int expectedY, bool bothWaysBeforeFar, ref bool lookedAnywhere)
	{
		RefreshActiveEdges(PrefersHorizontal);
		bool lookedAtWhatMovedNearby = false;
		(int, int, double)? result = AlignmentOfAllEdges(frame, expectedX, expectedY, ref lookedAtWhatMovedNearby);
		if (result.HasValue)
		{
			(int, int, double) valueOrDefault = result.GetValueOrDefault();
			if (valueOrDefault.Item1 != 0 || valueOrDefault.Item2 != 0 || valueOrDefault.Item3 >= 0.985)
			{
				unmovedFrameCount = 0;
				return result;
			}
		}
		if (!lookedAtWhatMovedNearby)
		{
			(int, int, double)? tuple = AlignmentOfWhatMoved(frame, PrefersHorizontal, expectedX, expectedY);
			if (tuple.HasValue)
			{
				(int, int, double) valueOrDefault2 = tuple.GetValueOrDefault();
				unmovedFrameCount = 0;
				return valueOrDefault2;
			}
		}
		if (bothWaysBeforeFar)
		{
			(int, int, double)? tuple = AlignmentBothWays(frame, expectedX, expectedY);
			if (tuple.HasValue)
			{
				(int, int, double) valueOrDefault3 = tuple.GetValueOrDefault();
				if (valueOrDefault3.Item1 != 0 || valueOrDefault3.Item2 != 0)
				{
					unmovedFrameCount = 0;
					return valueOrDefault3;
				}
			}
		}
		bool flag = (result.HasValue ? (unmovedFrameCount % 6 == 0) : ((LostFrameCount < 6 || LostFrameCount % 6 == 0) && inPlaceFrameCount % 6 == 0));
		if (result.HasValue)
		{
			unmovedFrameCount++;
		}
		lookedAnywhere = flag;
		if (flag)
		{
			(int, int, double)? tuple = AlignmentOfWhatMoved(frame, PrefersHorizontal, shiftX, shiftY, anywhere: true);
			if (tuple.HasValue)
			{
				(int, int, double) valueOrDefault4 = tuple.GetValueOrDefault();
				unmovedFrameCount = 0;
				return valueOrDefault4;
			}
		}
		return result;
	}

	private (int X, int Y, double Share)? AlignmentBothWays(ScrollFrame frame, int expectedX, int expectedY)
	{
		RefreshActiveEdges(needsHorizontal: true);
		ScrollEdge[] vertical = activeVertical;
		ScrollEdge[] horizontal = activeHorizontal;
		int num = vertical.Length + horizontal.Length;
		if (num < 40)
		{
			return null;
		}
		ScrollRegion region = changedRegion;
		ScrollRegion box = ScrollRegion.Empty;
		ScrollEdge[] array = EdgesNotWhereTheyWere(vertical, horizontal: false, frame, ref box);
		ScrollEdge[] array2 = EdgesNotWhereTheyWere(horizontal, horizontal: true, frame, ref box);
		int num2 = array.Length + array2.Length;
		double num3 = 1.0 - (double)num2 / (double)num;
		if (num3 >= 0.985)
		{
			return (0, 0, num3);
		}
		(int X, int Y, double Share)? unmoved = ((num3 >= 0.92) ? new(int, int, double)?((0, 0, num3)) : (((int, int, double)?)null));
		bool leavesOutWhatStays = num2 * 10 < num * 9 && num2 >= 40 && (double)box.Width >= (double)region.Width * 0.5 && (double)box.Height >= (double)region.Height * 0.5;
		if (leavesOutWhatStays)
		{
			vertical = array;
			horizontal = array2;
		}
		else if (unmoved.HasValue)
		{
			return unmoved;
		}
		int step = Math.Min(2, Span);
		List<string> notes = ((DebugLog == null) ? null : new List<string>());
		(int, int, double, double, double)? tuple = Search(expectedX, expectedY, 2.0, 1);
		if (tuple.HasValue)
		{
			(int, int, double, double, double) valueOrDefault = tuple.GetValueOrDefault();
			if ((leavesOutWhatStays ? IsSure(valueOrDefault) : (valueOrDefault.Item3 >= 0.92)) && Answer(valueOrDefault, out var settled))
			{
				return settled ?? unmoved;
			}
		}
		List<(int X, int Y, double Window)> centres = new List<(int, int, double)>(6);
		int apart = Pixels(4.0);
		List<(int, int)> list = PlacesTheHandPoints();
		if (IsDragged)
		{
			((int, int)[], (int, int))? tuple2 = handWhenLastFound;
			if (tuple2.HasValue && list.Count > 0)
			{
				Add(list[0].Item1, list[0].Item2, 6.0);
			}
		}
		Add(expectedX, expectedY, 10.0);
		foreach (var item2 in list)
		{
			Add(item2.Item1, item2.Item2, 6.0);
		}
		foreach (var item3 in centres)
		{
			tuple = Search(item3.X, item3.Y, item3.Window, step);
			if (tuple.HasValue)
			{
				(int, int, double, double, double) valueOrDefault2 = tuple.GetValueOrDefault();
				if (IsSure(valueOrDefault2) && Answer(valueOrDefault2, out var settled2))
				{
					return settled2 ?? unmoved;
				}
			}
		}
		if (!unmoved.HasValue && notes != null)
		{
			DebugLog?.Invoke($"both ways, nothing sure: {string.Join("; ", notes)}; {num2} of {num} edges moved{(leavesOutWhatStays ? " and looked for on their own" : "")}; the hand points at [{string.Join(", ", list.Select<(int, int), string>(((int X, int Y) place) => $"{place.X},{place.Y}"))}]");
		}
		return unmoved;
		void Add(int x, int y, double window)
		{
			if (centres.Count < 6 && centres.TrueForAll(((int X, int Y, double Window) centre) => Math.Max(Math.Abs(centre.X - x), Math.Abs(centre.Y - y)) > apart))
			{
				centres.Add((x, y, window));
			}
		}
		bool Answer((int X, int Y, double Share, double Lead, double Overlap) found, out (int X, int Y, double Share)? reference)
		{
			reference = null;
			if (found.X != 0 || found.Y != 0)
			{
				reference = (found.X, found.Y, found.Share);
				return true;
			}
			if (leavesOutWhatStays)
			{
				return false;
			}
			reference = ((found.Share >= 0.985) ? new(int, int, double)?((0, 0, found.Share)) : unmoved);
			return true;
		}
		bool IsSure((int X, int Y, double Share, double Lead, double Overlap) found)
		{
			if (!(found.Share >= 0.92) && (!(found.Share >= 0.7) || !(found.Lead >= 0.3)))
			{
				if (leavesOutWhatStays)
				{
					return IsFound(found.Share, found.Lead, found.Overlap);
				}
				return false;
			}
			return true;
		}
		(int X, int Y, double Share, double Lead, double Overlap)? Search(int x, int y, double window, int step2)
		{
			(int, int, double, double, double)? result = BestShiftBothWays(vertical, horizontal, frame, region, Span, x, y, Pixels(window), step2, SameAnswer, Covered(), cellColumns);
			List<string> list2 = notes;
			if (list2 != null)
			{
				object item;
				if (result.HasValue)
				{
					(int, int, double, double, double) valueOrDefault3 = result.GetValueOrDefault();
					item = $"around {x}, {y}: {valueOrDefault3.Item1}, {valueOrDefault3.Item2} share {valueOrDefault3.Item3:0.00} lead {valueOrDefault3.Item4:0.00}";
				}
				else
				{
					item = $"around {x}, {y}: nothing";
				}
				list2.Add((string)item);
			}
			return result;
		}
	}

	private (int X, int Y, double Share)? AlignmentBothWaysAnywhere(ScrollFrame frame)
	{
		RefreshActiveEdges(needsHorizontal: true);
		ScrollEdge[] array = activeVertical;
		ScrollEdge[] array2 = activeHorizontal;
		if (array.Length + array2.Length < 40)
		{
			return null;
		}
		ScrollRegion box = ScrollRegion.Empty;
		ScrollEdge[] array3 = EdgesNotWhereTheyWere(array, horizontal: false, frame, ref box);
		ScrollEdge[] array4 = EdgesNotWhereTheyWere(array2, horizontal: true, frame, ref box);
		int num = array3.Length + array4.Length;
		if (num < array.Length + array2.Length && num >= 40 && (double)box.Width >= (double)changedRegion.Width * 0.5 && (double)box.Height >= (double)changedRegion.Height * 0.5)
		{
			array = array3;
			array2 = array4;
		}
		int num2 = Pixels(72.0);
		List<(int, int)> list = new List<(int, int)> { (shiftX, shiftY) };
		List<(int, int)> list2 = PlacesTheHandPoints();
		if (list2 != null && list2.Count > 0 && Math.Max(Math.Abs(list2[0].Item1 - shiftX), Math.Abs(list2[0].Item2 - shiftY)) > num2 / 2)
		{
			list.Insert(0, list2[0]);
		}
		foreach (var item in list)
		{
			(int, int, double, double, double)? tuple = BestShiftBothWays(array, array2, frame, changedRegion, Span, item.Item1, item.Item2, num2, Math.Min(2, Span), SameAnswer, Covered(), cellColumns);
			Action<string>? debugLog = DebugLog;
			if (debugLog != null)
			{
				string obj = $"wide search both ways around {item.Item1}, {item.Item2}{((array == array3) ? $" (what moved: {num} edges)" : "")}: ";
				object obj2;
				if (tuple.HasValue)
				{
					(int, int, double, double, double) valueOrDefault = tuple.GetValueOrDefault();
					obj2 = $"shift {valueOrDefault.Item1}, {valueOrDefault.Item2} share {valueOrDefault.Item3:0.00} lead {valueOrDefault.Item4:0.00}";
				}
				else
				{
					obj2 = "too few edges";
				}
				debugLog(obj + (string?)obj2);
			}
			if (tuple.HasValue)
			{
				(int, int, double, double, double) valueOrDefault2 = tuple.GetValueOrDefault();
				if ((valueOrDefault2.Item1 != 0 || valueOrDefault2.Item2 != 0) && IsFound(valueOrDefault2.Item3, valueOrDefault2.Item4, valueOrDefault2.Item5))
				{
					return (valueOrDefault2.Item1, valueOrDefault2.Item2, valueOrDefault2.Item3);
				}
			}
		}
		return null;
	}

	private ScrollEdge[] EdgesNotWhereTheyWere(ScrollEdge[] edges, bool horizontal, ScrollFrame frame, ref ScrollRegion box)
	{
		int width = frame.Width;
		int num = ((!horizontal) ? Span : 0) * width + (horizontal ? Span : 0);
		byte[] pixels = frame.Pixels;
		List<ScrollEdge> list = new List<ScrollEdge>(edges.Length);
		int num2 = (box.IsEmpty ? int.MaxValue : box.X0);
		int num3 = (box.IsEmpty ? (-1) : (box.X1 - 1));
		int num4 = (box.IsEmpty ? int.MaxValue : box.Y0);
		int num5 = (box.IsEmpty ? (-1) : (box.Y1 - 1));
		for (int i = 0; i < edges.Length; i++)
		{
			ScrollEdge item = edges[i];
			int num6 = item.Y * width + item.X;
			int num7 = pixels[num6] - pixels[num6 + num];
			int need = item.Need;
			if (!((need > 0) ? (num7 >= need) : (num7 <= need)))
			{
				list.Add(item);
				if (item.X < num2)
				{
					num2 = item.X;
				}
				if (item.X > num3)
				{
					num3 = item.X;
				}
				if (item.Y < num4)
				{
					num4 = item.Y;
				}
				if (item.Y > num5)
				{
					num5 = item.Y;
				}
			}
		}
		if (num3 >= num2 && num5 >= num4)
		{
			box = new ScrollRegion(num2, num4, num3 + 1, num5 + 1);
		}
		return list.ToArray();
	}

	private static ScrollEdge[] Spread(ScrollEdge[] edges, int count)
	{
		if (edges.Length == 0 || count <= 0)
		{
			return Array.Empty<ScrollEdge>();
		}
		int num = Math.Max(1, (int)((double)edges.Length * 0.6180339887)) | 1;
		ScrollEdge[] array = new ScrollEdge[Math.Min(count, edges.Length)];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = edges[(int)((long)i * (long)num % edges.Length)];
		}
		return array;
	}

	private static (int X, int Y, double Share, double Lead, double Overlap)? BestShiftBothWays(ScrollEdge[] vertical, ScrollEdge[] horizontal, ScrollFrame frame, ScrollRegion region, int span, int centreX, int centreY, int window, int step, int sameAnswer, byte[]? covered = null, int coveredColumns = 0)
	{
		region = region.Intersection(new ScrollRegion(0, 0, frame.Width, frame.Height));
		if (region.IsEmpty || vertical.Length + horizontal.Length < 40 || step < 1)
		{
			return null;
		}
		if (vertical.Length + horizontal.Length > 1200)
		{
			int count = ((vertical.Length == 0 || horizontal.Length == 0) ? 1200 : 600);
			vertical = Spread(vertical, count);
			horizontal = Spread(horizontal, count);
		}
		int edgeCount = vertical.Length + horizontal.Length;
		int num = (int)((double)region.Width * 0.86);
		int num2 = (int)((double)region.Height * 0.86);
		int num3 = Math.Max(-num, centreX - window);
		int num4 = Math.Min(num, centreX + window);
		int num5 = Math.Max(-num2, centreY - window);
		int num6 = Math.Min(num2, centreY + window);
		int num7 = ((centreX >= num3) ? (centreX - (centreX - num3) / step * step) : num3);
		int num8 = ((centreY >= num5) ? (centreY - (centreY - num5) / step * step) : num5);
		if (num7 > num4 || num8 > num6)
		{
			return null;
		}
		int num9 = (num4 - num7) / step + 1;
		int num10 = (num6 - num8) / step + 1;
		int width = frame.Width;
		int verticalOffset = span * width;
		int horizontalOffset = span;
		ScrollEdge[] array = Spread(vertical, (horizontal.Length == 0) ? 128 : 64);
		ScrollEdge[] array2 = Spread(horizontal, (vertical.Length == 0) ? 128 : 64);
		int num11 = array.Length + array2.Length;
		int num12 = Math.Max(24, num11 / 8);
		int num13 = Math.Min(array.Length, (array2.Length == 0) ? 16 : 8);
		int num14 = Math.Min(array2.Length, (array.Length == 0) ? 16 : 8);
		ScrollEdge[] subArray = array[..num13];
		ScrollEdge[] subArray2 = array[num13..];
		ScrollEdge[] subArray3 = array2[..num14];
		ScrollEdge[] subArray4 = array2[num14..];
		float[] scores = new float[num9 * num10];
		Array.Fill(scores, -1f);
		for (int i = 0; i < num10; i++)
		{
			int y = num8 + i * step;
			for (int j = 0; j < num9; j++)
			{
				int x = num7 + j * step;
				(int, int) tuple = Tally(subArray, subArray3, x, y);
				if (tuple.Item1 * 4 >= 48 && (double)tuple.Item2 < (double)tuple.Item1 * 0.3)
				{
					scores[i * num9 + j] = (float)tuple.Item2 / (float)tuple.Item1;
					continue;
				}
				(int, int) tuple2 = Tally(subArray2, subArray4, x, y);
				int num15 = tuple.Item1 + tuple2.Item1;
				if (num15 >= num12)
				{
					scores[i * num9 + j] = (float)(tuple.Item2 + tuple2.Item2) / Math.Max(num15, (float)num11 * 0.3f);
				}
			}
		}
		List<int> list = new List<int>(3);
		for (int k = 0; k < scores.Length; k++)
		{
			if (scores[k] < 0f)
			{
				continue;
			}
			if (list.Count < 3)
			{
				list.Add(k);
			}
			else
			{
				if (!(scores[k] > scores[list[2]]))
				{
					continue;
				}
				list[2] = k;
			}
			list.Sort((int a, int b) => (scores[b] == scores[a]) ? a.CompareTo(b) : scores[b].CompareTo(scores[a]));
		}
		if (list.Count == 0)
		{
			return null;
		}
		(int, int, double)? tuple3 = null;
		foreach (int item in list)
		{
			int num16 = num7 + item % num9 * step;
			int num17 = num8 + item / num9 * step;
			double num18 = Rank(Whole(num16, num17));
			if (num18 >= 0.0 && (!tuple3.HasValue || num18 > tuple3.GetValueOrDefault().Item3))
			{
				tuple3 = (num16, num17, num18);
			}
		}
		if (tuple3.HasValue)
		{
			(int, int, double) valueOrDefault = tuple3.GetValueOrDefault();
			List<(int, int, double)> list2 = new List<(int, int, double)> { valueOrDefault };
			double bestRank = valueOrDefault.Item3;
			for (int num19 = -1; num19 <= 1; num19++)
			{
				for (int num20 = -1; num20 <= 1; num20++)
				{
					if (num20 == 0 && num19 == 0)
					{
						continue;
					}
					int num21 = valueOrDefault.Item1 + num20;
					int num22 = valueOrDefault.Item2 + num19;
					if (num21 < num3 || num21 > num4 || num22 < num5 || num22 > num6)
					{
						continue;
					}
					double num23 = Rank(Whole(num21, num22));
					if (!(num23 < 0.0))
					{
						list2.Add((num21, num22, num23));
						if (num23 > bestRank)
						{
							bestRank = num23;
						}
					}
				}
			}
			list2.RemoveAll(((int X, int Y, double Rank) candidate) => candidate.Rank < bestRank - 0.02);
			list2.Sort(delegate((int X, int Y, double Rank) a, (int X, int Y, double Rank) b)
			{
				int num32 = Math.Max(Math.Abs(a.X - centreX), Math.Abs(a.Y - centreY)).CompareTo(Math.Max(Math.Abs(b.X - centreX), Math.Abs(b.Y - centreY)));
				if (num32 != 0)
				{
					return num32;
				}
				return (a.Y == b.Y) ? a.X.CompareTo(b.X) : a.Y.CompareTo(b.Y);
			});
			(int, int, double) tuple4 = list2[0];
			if (list2.Count > 1 && span >= 2)
			{
				double num24 = -1.0;
				foreach (var item2 in list2)
				{
					double num25 = StrictShare(vertical, frame, region, verticalOffset, span / 2 * width, item2.Item1, item2.Item2, 0, span, covered, coveredColumns);
					double num26 = StrictShare(horizontal, frame, region, horizontalOffset, span / 2, item2.Item1, item2.Item2, span, 0, covered, coveredColumns);
					double num27 = (num25 * (double)vertical.Length + num26 * (double)horizontal.Length) / (double)edgeCount;
					if (num27 > num24 + 0.02)
					{
						num24 = num27;
						tuple4 = item2;
					}
				}
			}
			int num28 = Math.Max(sameAnswer, step);
			float num29 = 0f;
			for (int num30 = 0; num30 < num10; num30++)
			{
				bool flag = Math.Abs(num8 + num30 * step - tuple4.Item2) <= num28;
				for (int num31 = 0; num31 < num9; num31++)
				{
					if ((!flag || Math.Abs(num7 + num31 * step - tuple4.Item1) > num28) && scores[num30 * num9 + num31] > num29)
					{
						num29 = scores[num30 * num9 + num31];
					}
				}
			}
			(int, int) tuple5 = Whole(tuple4.Item1, tuple4.Item2);
			return (tuple4.Item1, tuple4.Item2, (double)tuple5.Item2 / (double)Math.Max(1, tuple5.Item1), tuple4.Item3 - (double)num29, (double)tuple5.Item1 / (double)Math.Max(1, edgeCount));
		}
		return null;
		double Rank((int Inside, int Found) counted)
		{
			if (counted.Inside < 40 || counted.Inside * 8 < edgeCount)
			{
				return -1.0;
			}
			return (double)counted.Found / Math.Max(counted.Inside, (double)edgeCount * 0.3);
		}
		(int Inside, int Found) Tally(ScrollEdge[] down, ScrollEdge[] across, int atShiftX, int atShiftY)
		{
			(int, int) tuple6 = Count(down, 1, frame, region, verticalOffset, atShiftX, atShiftY, 0, span, covered, coveredColumns);
			(int, int) tuple7 = Count(across, 1, frame, region, horizontalOffset, atShiftX, atShiftY, span, 0, covered, coveredColumns);
			return (Inside: tuple6.Item1 + tuple7.Item1, Found: tuple6.Item2 + tuple7.Item2);
		}
		(int Inside, int Found) Whole(int x2, int y2)
		{
			return Tally(vertical, horizontal, x2, y2);
		}
	}

	private (int X, int Y, double Share)? AlignmentOfAllEdges(ScrollFrame frame, int expectedX, int expectedY, ref bool lookedAtWhatMovedNearby)
	{
		bool prefersHorizontal = PrefersHorizontal;
		bool flag = !PrefersHorizontal;
		int num = expectedX;
		int num2 = expectedY;
		(int, double, double, double)? tuple = BestShift(frame, prefersHorizontal, num, num2, Pixels(8.0));
		if (tuple.HasValue)
		{
			(int, double, double, double) valueOrDefault = tuple.GetValueOrDefault();
			if (valueOrDefault.Item2 >= 0.92)
			{
				return CheckedAgainstRepeats(prefersHorizontal ? (X: valueOrDefault.Item1, Y: num2, Share: valueOrDefault.Item2) : (X: num, Y: valueOrDefault.Item1, Share: valueOrDefault.Item2), prefersHorizontal, frame);
			}
			if (steadyFrameCount >= 1 && valueOrDefault.Item2 >= 0.7 && valueOrDefault.Item3 >= 0.3 && (prefersHorizontal ? velocityY : velocityX) == 0 && (prefersHorizontal ? velocityX : velocityY) != 0 && Math.Abs(valueOrDefault.Item1 - (prefersHorizontal ? expectedX : expectedY)) <= Pixels(3.0))
			{
				return prefersHorizontal ? (valueOrDefault.Item1, num2, valueOrDefault.Item2) : (num, valueOrDefault.Item1, valueOrDefault.Item2);
			}
		}
		(int, double, double, double)? tuple2 = BestShift(frame, prefersHorizontal, num, num2, Pixels(72.0));
		if (tuple2.HasValue)
		{
			(int, double, double, double) valueOrDefault2 = tuple2.GetValueOrDefault();
			if (valueOrDefault2.Item2 >= 0.92 || (valueOrDefault2.Item2 >= 0.7 && valueOrDefault2.Item3 >= 0.3))
			{
				return CheckedAgainstRepeats(prefersHorizontal ? (X: valueOrDefault2.Item1, Y: num2, Share: valueOrDefault2.Item2) : (X: num, Y: valueOrDefault2.Item1, Share: valueOrDefault2.Item2), prefersHorizontal, frame);
			}
			if (valueOrDefault2.Item2 >= 0.4)
			{
				if (!prefersHorizontal)
				{
					(num2, _, _, _) = valueOrDefault2;
				}
				else
				{
					(num, _, _, _) = valueOrDefault2;
				}
			}
		}
		lookedAtWhatMovedNearby = true;
		(int, int, double)? tuple5 = AlignmentOfWhatMoved(frame, prefersHorizontal, expectedX, expectedY);
		if (tuple5.HasValue)
		{
			return tuple5.GetValueOrDefault();
		}
		bool sawTwoParts = false;
		if (tuple2.HasValue)
		{
			tuple5 = AlignmentOfThePartThatWentFurther(frame, prefersHorizontal, expectedX, expectedY, tuple2.GetValueOrDefault().Item1, anywhere: false, ref sawTwoParts);
			if (tuple5.HasValue)
			{
				return tuple5.GetValueOrDefault();
			}
		}
		RefreshActiveEdges(needsHorizontal: true);
		tuple = BestShift(frame, flag, num, num2, Pixels(24.0));
		if (tuple.HasValue)
		{
			(int, double, double, double) valueOrDefault3 = tuple.GetValueOrDefault();
			if (valueOrDefault3.Item2 >= 0.92)
			{
				(int, int, double) tuple6 = (flag ? (valueOrDefault3.Item1, num2, valueOrDefault3.Item2) : (num, valueOrDefault3.Item1, valueOrDefault3.Item2));
				if (HoldsForOtherEdges(tuple6, flag, frame))
				{
					return tuple6;
				}
			}
		}
		if ((LostFrameCount >= 6 && LostFrameCount % 6 != 0) || inPlaceFrameCount % 6 != 0)
		{
			return null;
		}
		bool[] array = new bool[2] { prefersHorizontal, flag };
		foreach (bool flag2 in array)
		{
			(int, double, double, double)? tuple7 = BestShift(frame, flag2, shiftX, shiftY, null);
			Action<string>? debugLog = DebugLog;
			if (debugLog != null)
			{
				string[] obj = new string[5]
				{
					"long search ",
					flag2 ? "x" : "y",
					": ",
					null,
					null
				};
				object obj2;
				if (tuple7.HasValue)
				{
					(int, double, double, double) valueOrDefault4 = tuple7.GetValueOrDefault();
					obj2 = $"shift {valueOrDefault4.Item1} share {valueOrDefault4.Item2:0.00} lead {valueOrDefault4.Item3:0.00}";
				}
				else
				{
					obj2 = "too few edges";
				}
				obj[3] = (string)obj2;
				obj[4] = $", {activeVertical.Length} edges, changed {changedRegion}";
				debugLog(string.Concat(obj));
			}
			if (!tuple7.HasValue)
			{
				continue;
			}
			(int, double, double, double) valueOrDefault5 = tuple7.GetValueOrDefault();
			double num3 = (flag2 ? changedRegion.Width : changedRegion.Height);
			if (flag2 == prefersHorizontal && !sawTwoParts && !IsFound(valueOrDefault5.Item2, valueOrDefault5.Item3, valueOrDefault5.Item4))
			{
				tuple5 = AlignmentOfThePartThatWentFurther(frame, flag2, shiftX, shiftY, valueOrDefault5.Item1, anywhere: true, ref sawTwoParts);
				if (tuple5.HasValue)
				{
					return tuple5.GetValueOrDefault();
				}
			}
			if (IsFound(valueOrDefault5.Item2, valueOrDefault5.Item3, valueOrDefault5.Item4) || (!sawTwoParts && valueOrDefault5.Item2 >= 0.4 && valueOrDefault5.Item3 >= 0.3 && (double)Math.Abs(valueOrDefault5.Item1 - (flag2 ? shiftX : shiftY)) <= num3 * 0.2))
			{
				(int, int, double) tuple8 = (flag2 ? (valueOrDefault5.Item1, shiftY, valueOrDefault5.Item2) : (shiftX, valueOrDefault5.Item1, valueOrDefault5.Item2));
				if (flag2 == prefersHorizontal || HoldsForOtherEdges(tuple8, flag2, frame))
				{
					return tuple8;
				}
			}
		}
		return null;
	}

	private (int X, int Y, double Share)? AlignmentOfThePartThatWentFurther(ScrollFrame frame, bool horizontal, int expectedX, int expectedY, int first, bool anywhere, ref bool sawTwoParts)
	{
		ScrollEdge[] array = (horizontal ? activeHorizontal : activeVertical);
		if (array.Length < 40 || first == 0)
		{
			return null;
		}
		int span = Span;
		ScrollRegion region = changedRegion.Intersection(new ScrollRegion(0, 0, frame.Width, frame.Height));
		int? window = (anywhere ? ((int?)null) : new int?(Pixels(72.0)));
		int stepX = (horizontal ? span : 0);
		int stepY = ((!horizontal) ? span : 0);
		int width = frame.Width;
		int offset = stepY * width + stepX;
		byte[] pixels = frame.Pixels;
		(int, int, ScrollRegion, List<ScrollEdge>) tuple = Split(array, horizontal ? first : expectedX, horizontal ? expectedY : first);
		int num = Math.Max(40, (int)((double)array.Length * 0.2));
		if (tuple.Item1 < num || tuple.Item4.Count < num)
		{
			return null;
		}
		(int, double, double, double)? tuple2 = BestShift(tuple.Item4.ToArray(), frame, changedRegion, horizontal, span, expectedX, expectedY, window, SameAnswer, Covered(), cellColumns);
		if (tuple2.HasValue)
		{
			(int, double, double, double) valueOrDefault = tuple2.GetValueOrDefault();
			DebugLog?.Invoke($"two parts? {first} finds {tuple.Item1} of {array.Length} edges; of the other {tuple.Item4.Count}, {valueOrDefault.Item1} finds {valueOrDefault.Item2:0.00} (lead {valueOrDefault.Item3:0.00})");
			if (valueOrDefault.Item1 == 0 || valueOrDefault.Item1 > 0 != first > 0 || Math.Abs(valueOrDefault.Item1 - first) <= SameAnswer || valueOrDefault.Item2 < 0.7 || valueOrDefault.Item3 < 0.2)
			{
				return null;
			}
			List<ScrollEdge> item = tuple.Item4;
			int byX;
			if (horizontal)
			{
				(byX, _, _, _) = valueOrDefault;
			}
			else
			{
				byX = expectedX;
			}
			int byY;
			if (!horizontal)
			{
				(byY, _, _, _) = valueOrDefault;
			}
			else
			{
				byY = expectedY;
			}
			(int, int, ScrollRegion, List<ScrollEdge>) tuple5 = Split(item, byX, byY);
			if (tuple5.Item1 < num || (double)(tuple.Item1 + tuple5.Item1) < (double)(array.Length - tuple5.Item2) * 0.8)
			{
				return null;
			}
			sawTwoParts = true;
			bool num2 = Math.Abs(first) > Math.Abs(valueOrDefault.Item1);
			int num3;
			if (!num2)
			{
				(num3, _, _, _) = valueOrDefault;
			}
			else
			{
				num3 = first;
			}
			int num4 = num3;
			int num5;
			if (num2)
			{
				(num5, _, _, _) = tuple;
			}
			else
			{
				(num5, _, _, _) = tuple5;
			}
			int num6 = num5;
			ScrollRegion scrollRegion = (num2 ? tuple.Item3 : tuple5.Item3);
			bool flag = (double)scrollRegion.Width >= (double)changedRegion.Width * 0.5 && (double)scrollRegion.Height >= (double)changedRegion.Height * 0.5;
			DebugLog?.Invoke($"two parts moved, by {first} ({tuple.Item1} edges) and by {valueOrDefault.Item1} ({tuple5.Item1} of the other {tuple.Item4.Count}): the page is the one that went further{(flag ? "" : ", but that one is not spread over the region")}");
			if (!flag)
			{
				return null;
			}
			double item2 = (double)num6 / (double)array.Length;
			return horizontal ? (num4, expectedY, item2) : (expectedX, num4, item2);
		}
		return null;
		(int Found, int Outside, ScrollRegion Box, List<ScrollEdge> Others) Split(IReadOnlyList<ScrollEdge> list, int num16, int num18)
		{
			List<ScrollEdge> list2 = new List<ScrollEdge>(list.Count);
			int num7 = 0;
			int num8 = 0;
			int num9 = int.MaxValue;
			int num10 = -1;
			int num11 = int.MaxValue;
			int num12 = -1;
			int x = region.X0;
			int num13 = region.X1 - stepX;
			int y = region.Y0;
			int num14 = region.Y1 - stepY;
			foreach (ScrollEdge item4 in list)
			{
				int num15 = item4.X + num16;
				int num17 = item4.Y + num18;
				if (num15 < x || num15 >= num13 || num17 < y || num17 >= num14)
				{
					list2.Add(item4);
					num8++;
				}
				else
				{
					int num19 = num17 * width + num15;
					int num20 = pixels[num19] - pixels[num19 + offset];
					int need = item4.Need;
					if (!((need > 0) ? (num20 >= need) : (num20 <= need)))
					{
						list2.Add(item4);
					}
					else
					{
						num7++;
						if (num15 < num9)
						{
							num9 = num15;
						}
						if (num15 > num10)
						{
							num10 = num15;
						}
						if (num17 < num11)
						{
							num11 = num17;
						}
						if (num17 > num12)
						{
							num12 = num17;
						}
					}
				}
			}
			ScrollRegion item3 = ((num10 >= num9 && num12 >= num11) ? new ScrollRegion(num9, num11, num10 + 1, num12 + 1) : default(ScrollRegion));
			return (Found: num7, Outside: num8, Box: item3, Others: list2);
		}
	}

	private (int X, int Y, double Share)? AlignmentOfWhatMoved(ScrollFrame frame, bool horizontal, int expectedX, int expectedY, bool anywhere = false)
	{
		ScrollEdge[] array = (horizontal ? activeHorizontal : activeVertical);
		if (array.Length < 40)
		{
			return null;
		}
		int width = frame.Width;
		int num = ((!horizontal) ? Span : 0) * width + (horizontal ? Span : 0);
		byte[] pixels = frame.Pixels;
		List<ScrollEdge> list = new List<ScrollEdge>(array.Length);
		int num2 = int.MaxValue;
		int num3 = -1;
		int num4 = int.MaxValue;
		int num5 = -1;
		ScrollEdge[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			ScrollEdge item = array2[i];
			int num6 = item.Y * width + item.X;
			int num7 = pixels[num6] - pixels[num6 + num];
			int need = item.Need;
			if (!((need > 0) ? (num7 >= need) : (num7 <= need)))
			{
				list.Add(item);
				if (item.X < num2)
				{
					num2 = item.X;
				}
				if (item.X > num3)
				{
					num3 = item.X;
				}
				if (item.Y < num4)
				{
					num4 = item.Y;
				}
				if (item.Y > num5)
				{
					num5 = item.Y;
				}
			}
		}
		if (list.Count >= array.Length || list.Count < 40 || (double)(num3 - num2) < (double)changedRegion.Width * 0.5 || (double)(num5 - num4) < (double)changedRegion.Height * 0.5)
		{
			return null;
		}
		(int, double, double, double)? tuple = BestShift(list.ToArray(), frame, changedRegion, horizontal, Span, expectedX, expectedY, anywhere ? ((int?)null) : new int?(Pixels(72.0)), SameAnswer, Covered(), cellColumns);
		(int, double, double, double) valueOrDefault;
		if (tuple.HasValue)
		{
			valueOrDefault = tuple.GetValueOrDefault();
			bool num8;
			if (!anywhere)
			{
				if (valueOrDefault.Item2 >= 0.92)
				{
					goto IL_026e;
				}
				if (!(valueOrDefault.Item2 >= 0.7))
				{
					goto IL_0263;
				}
				num8 = valueOrDefault.Item3 >= 0.3;
			}
			else
			{
				num8 = IsFound(valueOrDefault.Item2, valueOrDefault.Item3, valueOrDefault.Item4);
			}
			if (!num8)
			{
				goto IL_0263;
			}
			goto IL_026e;
		}
		return null;
		IL_026e:
		int num9;
		if (horizontal)
		{
			(num9, _, _, _) = valueOrDefault;
		}
		else
		{
			num9 = expectedX;
		}
		int num10 = num9;
		int num11;
		if (!horizontal)
		{
			(num11, _, _, _) = valueOrDefault;
		}
		else
		{
			num11 = expectedY;
		}
		int num12 = num11;
		if (num10 == 0 && num12 == 0)
		{
			return null;
		}
		DebugLog?.Invoke($"what stays over the page left out: {list.Count} of {array.Length} edges moved, by {valueOrDefault.Item1} (share {valueOrDefault.Item2:0.00})");
		return (num10, num12, valueOrDefault.Item2);
		IL_0263:
		return null;
	}

	private (int X, int Y, double Share)? CheckedAgainstRepeats((int X, int Y, double Share) nearby, bool horizontal, ScrollFrame frame)
	{
		if (steadyFrameCount >= 1)
		{
			int num = Pixels(3.0);
			if (Math.Abs(nearby.X - (shiftX + velocityX)) <= num && Math.Abs(nearby.Y - (shiftY + velocityY)) <= num)
			{
				return nearby;
			}
		}
		if (nearby.Share >= 0.985 || RepeatShare(horizontal) < nearby.Share - 0.1)
		{
			return nearby;
		}
		(int, double, double, double)? tuple = BestShift(frame, horizontal, nearby.X, nearby.Y, null);
		if (tuple.HasValue)
		{
			(int, double, double, double) valueOrDefault = tuple.GetValueOrDefault();
			int num2;
			if (horizontal)
			{
				(num2, _, _) = nearby;
			}
			else
			{
				num2 = nearby.Y;
			}
			int num3 = num2;
			if (Math.Abs(valueOrDefault.Item1 - num3) <= SameAnswer || valueOrDefault.Item4 < 0.3 || valueOrDefault.Item2 < nearby.Share + 0.02)
			{
				return nearby;
			}
			DebugLog?.Invoke($"the page repeats: {num3} finds {nearby.Share:0.000}, {valueOrDefault.Item1} finds {valueOrDefault.Item2:0.000}");
			if (valueOrDefault.Item2 < 0.95 && valueOrDefault.Item2 < nearby.Share + 0.1)
			{
				return null;
			}
			return horizontal ? (valueOrDefault.Item1, nearby.Y, valueOrDefault.Item2) : (nearby.X, valueOrDefault.Item1, valueOrDefault.Item2);
		}
		return nearby;
	}

	private double RepeatShare(bool horizontal)
	{
		int num = (horizontal ? keyOffsetX : keyOffsetY);
		double num2 = (horizontal ? changedRegion.Width : changedRegion.Height);
		(double, int)? tuple = (horizontal ? repeatShareHorizontal : repeatShareVertical);
		if (tuple.HasValue)
		{
			(double, int) valueOrDefault = tuple.GetValueOrDefault();
			if ((double)Math.Abs(valueOrDefault.Item2 - num) < num2 * 0.15)
			{
				return valueOrDefault.Item1;
			}
		}
		double num3 = 0.0;
		if (key != null)
		{
			(int, double, double, double)? tuple2 = BestShift(key, horizontal, 0, 0, null);
			if (tuple2.HasValue)
			{
				num3 = Math.Max(0.0, 1.0 - tuple2.GetValueOrDefault().Item3);
			}
		}
		if (horizontal)
		{
			repeatShareHorizontal = (num3, num);
		}
		else
		{
			repeatShareVertical = (num3, num);
		}
		return num3;
	}

	private bool HoldsForOtherEdges((int X, int Y, double Share) found, bool foundHorizontally, ScrollFrame frame)
	{
		bool num = !foundHorizontally;
		ScrollEdge[] edges = (num ? activeHorizontal : activeVertical);
		int num2 = (num ? Span : 0);
		int num3 = ((!num) ? Span : 0);
		(int, int) tuple = Count(edges, 1, frame, changedRegion, num3 * frame.Width + num2, found.X, found.Y, num2, num3, Covered(), cellColumns);
		if (tuple.Item1 < 40)
		{
			return true;
		}
		return (double)tuple.Item2 / (double)tuple.Item1 >= found.Share - 0.1;
	}

	private static bool IsFound(double share, double lead, double overlap)
	{
		if (overlap < 0.3)
		{
			if (share >= 0.9)
			{
				return lead >= 0.25;
			}
			return false;
		}
		if (!(share >= 0.6) || !(lead >= 0.25))
		{
			if (share >= 0.95)
			{
				return lead >= 0.05;
			}
			return false;
		}
		return true;
	}

	private static ScrollRegion ChangedRegion(ScrollFrame first, ScrollFrame second, ScrollRegion within)
	{
		int width = first.Width;
		int width2 = within.Width;
		if (width2 <= 0)
		{
			return ScrollRegion.Empty;
		}
		ReadOnlySpan<byte> readOnlySpan = first.Pixels;
		ReadOnlySpan<byte> readOnlySpan2 = second.Pixels;
		int num = int.MaxValue;
		int num2 = -1;
		int num3 = int.MaxValue;
		int num4 = -1;
		for (int i = within.Y0; i < within.Y1; i += 8)
		{
			int num5 = i * width + within.X0;
			if (!DiffersVisibly(readOnlySpan.Slice(num5, width2), readOnlySpan2.Slice(num5, width2)))
			{
				continue;
			}
			if (i < num)
			{
				num = i;
			}
			num2 = i;
			for (int j = 0; j < width2 && j < num3; j += 16)
			{
				int length = Math.Min(16, width2 - j);
				if (DiffersVisibly(readOnlySpan.Slice(num5 + j, length), readOnlySpan2.Slice(num5 + j, length)))
				{
					num3 = j;
					break;
				}
			}
			int num6 = (width2 - 1) / 16 * 16;
			while (num6 >= 0 && num6 + 16 > num4)
			{
				int length2 = Math.Min(16, width2 - num6);
				if (DiffersVisibly(readOnlySpan.Slice(num5 + num6, length2), readOnlySpan2.Slice(num5 + num6, length2)))
				{
					num4 = Math.Min(width2, num6 + 16);
					break;
				}
				num6 -= 16;
			}
		}
		if (num2 < 0 || num4 <= num3)
		{
			return ScrollRegion.Empty;
		}
		return new ScrollRegion(within.X0 + num3, num, within.X0 + num4, Math.Min(within.Y1, num2 + 8));
	}

	private static bool DiffersVisibly(ReadOnlySpan<byte> a, ReadOnlySpan<byte> b)
	{
		if (a.SequenceEqual(b))
		{
			return false;
		}
		int i = 0;
		int count = Vector<byte>.Count;
		Vector<byte> right = new Vector<byte>(6);
		for (; i + count <= a.Length; i += count)
		{
			Vector<byte> left = new Vector<byte>(a.Slice(i, count));
			Vector<byte> right2 = new Vector<byte>(b.Slice(i, count));
			if (Vector.GreaterThanAny(Vector.Max(left, right2) - Vector.Min(left, right2), right))
			{
				return true;
			}
		}
		for (; i < a.Length; i++)
		{
			if (Math.Abs(a[i] - b[i]) > 6)
			{
				return true;
			}
		}
		return false;
	}

	private static (int X0, int X1)? ExactChangedColumns(ScrollFrame first, ScrollFrame second, ScrollRegion changed)
	{
		int width = first.Width;
		byte[] pixels = first.Pixels;
		byte[] pixels2 = second.Pixels;
		int num = Math.Min(16, changed.Width);
		if (num <= 0)
		{
			return null;
		}
		int num2 = int.MaxValue;
		int num3 = -1;
		int num4 = changed.X1 - num;
		for (int i = changed.Y0; i < changed.Y1; i += 8)
		{
			int num5 = i * width;
			if (DiffersVisibly(pixels.AsSpan(num5 + changed.X0, num), pixels2.AsSpan(num5 + changed.X0, num)))
			{
				int j;
				for (j = changed.X0; j < changed.X0 + num && Math.Abs(pixels[num5 + j] - pixels2[num5 + j]) <= 6; j++)
				{
				}
				if (j < num2)
				{
					num2 = j;
				}
			}
			if (DiffersVisibly(pixels.AsSpan(num5 + num4, num), pixels2.AsSpan(num5 + num4, num)))
			{
				int num6 = changed.X1 - 1;
				while (num6 >= num4 && Math.Abs(pixels[num5 + num6] - pixels2[num5 + num6]) <= 6)
				{
					num6--;
				}
				if (num6 > num3)
				{
					num3 = num6;
				}
			}
		}
		if (num2 == int.MaxValue)
		{
			num2 = changed.X0;
		}
		if (num3 < 0)
		{
			num3 = changed.X1 - 1;
		}
		if (num2 > num3)
		{
			return null;
		}
		return (num2, num3 + 1);
	}

	private ScrollRegion Widened(ScrollRegion region, (int X0, int X1) columns, ScrollFrame frame)
	{
		(int Y0, int Y1) rows = movingRows ?? (region.Y0, region.Y1);
		if (rows.Y1 - rows.Y0 <= 2 || columns.X1 <= columns.X0)
		{
			return region;
		}
		byte[] pixels = frame.Pixels;
		int width = frame.Width;
		int num = region.X0;
		int num2 = region.X1;
		var (num3, _) = columns;
		if (num3 - 2 >= bounds.X0 && BackgroundCarriesOn(num3, num3 - 1))
		{
			int num4 = bounds.X0;
			for (int i = rows.Y0 + 3; i < rows.Y1; i += 7)
			{
				if (num4 >= num3 - 1)
				{
					break;
				}
				int num5 = i * width;
				int num6 = num3 - 2;
				while (num6 >= num4 && IsSameBlank(num5 + num6, num5 + num6 + 1))
				{
					num6--;
				}
				num4 = Math.Max(num4, num6 + 1);
			}
			num = Math.Min(num, num4);
		}
		int num7 = columns.X1 - 1;
		if (num7 + 2 < bounds.X1 && BackgroundCarriesOn(num7, num7 + 1))
		{
			int num8 = bounds.X1;
			for (int j = rows.Y0 + 3; j < rows.Y1; j += 7)
			{
				if (num8 <= num7 + 2)
				{
					break;
				}
				int num9 = j * width;
				int k;
				for (k = num7 + 2; k < num8 && IsSameBlank(num9 + k, num9 + k - 1); k++)
				{
				}
				num8 = Math.Min(num8, k);
			}
			num2 = Math.Max(num2, num8);
		}
		return new ScrollRegion(num, region.Y0, num2, region.Y1);
		bool BackgroundCarriesOn(int inside, int outside)
		{
			int num10 = 0;
			int num11 = 0;
			for (int l = rows.Y0 + 3; l < rows.Y1; l += 7)
			{
				num10++;
				if (IsSameBlank(l * width + inside, l * width + outside))
				{
					num11++;
				}
			}
			if (num10 > 0)
			{
				return (double)num11 >= (double)num10 * 0.3;
			}
			return false;
		}
		bool IsSameBlank(int first, int second)
		{
			int num10 = pixels[first] - pixels[second];
			if (num10 <= 3)
			{
				return num10 >= -3;
			}
			return false;
		}
	}

	private ScrollEdge[] ExtractEdges(ScrollFrame frame, bool horizontal)
	{
		ScrollRegion scrollRegion = bounds;
		if (scrollRegion.IsEmpty)
		{
			return Array.Empty<ScrollEdge>();
		}
		int width = frame.Width;
		int num = Math.Max(2, (int)Math.Ceiling(Math.Sqrt((double)scrollRegion.Width * (double)scrollRegion.Height / 110000.0)));
		int span = Span;
		int num2 = (horizontal ? span : 0);
		int num3 = ((!horizontal) ? span : 0);
		int num4 = num3 * width + num2;
		int num5 = (horizontal ? (span / 2) : (span / 2 * width));
		byte[] pixels = frame.Pixels;
		List<ScrollEdge> list = new List<ScrollEdge>(8192);
		int num6 = 0;
		int num7 = scrollRegion.Y0;
		while (num7 + num3 < scrollRegion.Y1)
		{
			int num8 = num7 * width;
			for (int i = scrollRegion.X0 + num6 * 3 % num; i + num2 < scrollRegion.X1; i += num)
			{
				int num9 = pixels[num8 + i] - pixels[num8 + i + num4];
				if ((num9 >= 28 || num9 <= -28) && !IsStill(i, num7))
				{
					int num10 = Math.Max(13, (int)((double)Math.Abs(num9) * 0.45));
					list.Add(new ScrollEdge(i, num7, (short)((num9 > 0) ? num10 : (-num10)), pixels[num8 + i + num5]));
				}
			}
			num7 += num;
			num6++;
		}
		if (list.Count <= 6000)
		{
			return list.ToArray();
		}
		ScrollEdge[] array = new ScrollEdge[6000];
		double num11 = (double)list.Count / 6000.0;
		for (int j = 0; j < 6000; j++)
		{
			array[j] = list[(int)((double)j * num11)];
		}
		return array;
	}

	private static (int Inside, int Found) Count(ScrollEdge[] edges, int every, ScrollFrame frame, ScrollRegion region, int offset, int atShiftX, int atShiftY, int stepX, int stepY, byte[]? covered = null, int coveredColumns = 0)
	{
		int width = frame.Width;
		int x = region.X0;
		int num = region.X1 - stepX;
		int y = region.Y0;
		int num2 = region.Y1 - stepY;
		byte[] pixels = frame.Pixels;
		int num3 = 0;
		int num4 = 0;
		for (int i = 0; i < edges.Length; i += every)
		{
			ref ScrollEdge reference = ref edges[i];
			int num5 = reference.X + atShiftX;
			int num6 = reference.Y + atShiftY;
			if (num5 >= x && num5 < num && num6 >= y && num6 < num2 && (covered == null || !IsCovered(covered, coveredColumns, num5, num6)))
			{
				num3++;
				int num7 = num6 * width + num5;
				int num8 = pixels[num7] - pixels[num7 + offset];
				int need = reference.Need;
				if ((need > 0) ? (num8 >= need) : (num8 <= need))
				{
					num4++;
				}
			}
		}
		return (Inside: num3, Found: num4);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static bool IsCovered(byte[] covered, int columns, int x, int y)
	{
		int num = y / 16 * columns + x / 16;
		if ((uint)num < (uint)covered.Length)
		{
			return covered[num] != 0;
		}
		return false;
	}

	private static double StrictShare(ScrollEdge[] edges, ScrollFrame frame, ScrollRegion region, int offset, int middleOffset, int shiftX, int shiftY, int stepX, int stepY, byte[]? covered = null, int coveredColumns = 0)
	{
		int width = frame.Width;
		int x = region.X0;
		int num = region.X1 - stepX;
		int y = region.Y0;
		int num2 = region.Y1 - stepY;
		byte[] pixels = frame.Pixels;
		int num3 = 0;
		int num4 = 0;
		for (int i = 0; i < edges.Length; i++)
		{
			ScrollEdge scrollEdge = edges[i];
			int num5 = scrollEdge.X + shiftX;
			int num6 = scrollEdge.Y + shiftY;
			if (num5 >= x && num5 < num && num6 >= y && num6 < num2 && (covered == null || !IsCovered(covered, coveredColumns, num5, num6)))
			{
				num3++;
				int num7 = num6 * width + num5;
				int num8 = pixels[num7] - pixels[num7 + offset];
				int need = scrollEdge.Need;
				if (((need > 0) ? (num8 >= need) : (num8 <= need)) && Math.Abs(pixels[num7 + middleOffset] - scrollEdge.Middle) <= Math.Abs(need))
				{
					num4++;
				}
			}
		}
		if (num3 <= 0)
		{
			return 0.0;
		}
		return (double)num4 / (double)num3;
	}

	private (int Shift, double Share, double Lead, double Overlap)? BestShift(ScrollFrame frame, bool horizontal, int fixedX, int fixedY, int? window)
	{
		ScrollEdge[] array = (horizontal ? activeHorizontal : activeVertical);
		if (array.Length < 40)
		{
			return null;
		}
		return BestShift(array, frame, changedRegion, horizontal, Span, fixedX, fixedY, window, SameAnswer, Covered(), cellColumns);
	}

	private static (int Shift, double Share, double Lead, double Overlap)? BestShift(ScrollEdge[] edges, ScrollFrame frame, ScrollRegion region, bool horizontal, int span, int fixedX, int fixedY, int? window, int sameAnswer, byte[]? covered = null, int coveredColumns = 0)
	{
		region = region.Intersection(new ScrollRegion(0, 0, frame.Width, frame.Height));
		if (region.IsEmpty)
		{
			return null;
		}
		int stepX = (horizontal ? span : 0);
		int stepY = ((!horizontal) ? span : 0);
		int offset = stepY * frame.Width + stepX;
		int num = (horizontal ? region.Width : region.Height);
		int num2 = (horizontal ? fixedX : fixedY);
		int num3 = (int)((double)num * 0.86);
		int val = -num3;
		int val2;
		if (window.HasValue)
		{
			int valueOrDefault = window.GetValueOrDefault();
			val2 = num2 - valueOrDefault;
		}
		else
		{
			val2 = -num3;
		}
		int num4 = Math.Max(val, val2);
		int val3;
		if (window.HasValue)
		{
			int valueOrDefault2 = window.GetValueOrDefault();
			val3 = num2 + valueOrDefault2;
		}
		else
		{
			val3 = num3;
		}
		int num5 = Math.Min(num3, val3);
		if (num4 > num5)
		{
			return null;
		}
		int num6 = (window.HasValue ? 1 : Math.Max(1, edges.Length / 600));
		float[] scores = new float[num5 - num4 + 1];
		int num7 = -1;
		for (int i = num4; i <= num5; i++)
		{
			float num8 = Score(i, num6);
			scores[i - num4] = num8;
			if (num7 < 0 || num8 > scores[num7])
			{
				num7 = i - num4;
			}
		}
		if (num7 < 0 || scores[num7] < 0f)
		{
			return null;
		}
		if (num6 > 1)
		{
			int[] array = (from index in Enumerable.Range(0, scores.Length)
				orderby scores[index] descending
				select index).Take(8).ToArray();
			float num9 = -1f;
			int[] array2 = array;
			foreach (int num11 in array2)
			{
				if (!(scores[num11] < 0f))
				{
					float num12 = Score(num11 + num4, 1);
					scores[num11] = num12;
					if (num12 > num9)
					{
						num9 = num12;
						num7 = num11;
					}
				}
			}
			if (scores[num7] < 0f)
			{
				return null;
			}
		}
		float num13 = scores[num7];
		List<int> list = new List<int>();
		for (int num14 = 0; num14 < scores.Length; num14++)
		{
			if (scores[num14] >= num13 - 0.02f && (window.HasValue || Math.Abs(num14 - num7) <= span))
			{
				list.Add(num14);
			}
		}
		if (list.Count > 1)
		{
			int nearest = (window.HasValue ? (num2 - num4) : num7);
			list.Sort(delegate(int a, int b)
			{
				int num23 = Math.Abs(a - nearest).CompareTo(Math.Abs(b - nearest));
				return (num23 == 0) ? a.CompareTo(b) : num23;
			});
			int num15 = list[0];
			if (span >= 2)
			{
				int middleOffset = (horizontal ? (span / 2) : (span / 2 * frame.Width));
				double num16 = -1.0;
				for (int num17 = 0; num17 < Math.Min(16, list.Count); num17++)
				{
					int num18 = list[num17] + num4;
					double num19 = StrictShare(edges, frame, region, offset, middleOffset, horizontal ? num18 : fixedX, horizontal ? fixedY : num18, stepX, stepY, covered, coveredColumns);
					if (num19 > num16 + 0.02)
					{
						num16 = num19;
						num15 = list[num17];
					}
				}
			}
			num7 = num15;
		}
		float num20 = 0f;
		for (int num21 = 0; num21 < scores.Length; num21++)
		{
			if (Math.Abs(num21 - num7) > sameAnswer && scores[num21] > num20)
			{
				num20 = scores[num21];
			}
		}
		int num22 = num7 + num4;
		(int, int) tuple = Count(edges, 1, frame, region, offset, horizontal ? num22 : fixedX, horizontal ? fixedY : num22, stepX, stepY, covered, coveredColumns);
		return (num22, (double)tuple.Item2 / (double)Math.Max(1, tuple.Item1), scores[num7] - num20, (double)tuple.Item1 / (double)Math.Max(1, edges.Length));
		float Score(int shift, int step)
		{
			(int, int) tuple2 = Count(edges, step, frame, region, offset, horizontal ? shift : fixedX, horizontal ? fixedY : shift, stepX, stepY, covered, coveredColumns);
			int num23 = (edges.Length + step - 1) / step;
			if (tuple2.Item1 < 40 || tuple2.Item1 * 8 < num23)
			{
				return -1f;
			}
			return (float)tuple2.Item2 / Math.Max(tuple2.Item1, (float)num23 * 0.3f);
		}
	}

	private void Learn(ScrollFrame frame, double share)
	{
		if (shiftX == 0 && shiftY == 0)
		{
			return;
		}
		int width = frame.Width;
		int span = Span;
		int num = span * width;
		ScrollRegion region = changedRegion;
		byte[] pixels = frame.Pixels;
		int num2 = region.Y1 - span;
		List<ScrollEdge> list = ((share < 0.97) ? new List<ScrollEdge>(activeVertical.Length) : null);
		int bandCount = frame.Height / 16 + 1;
		int[] array = new int[bandCount];
		int[] array2 = new int[bandCount];
		int[] array3 = new int[bandCount];
		int[] array4 = new int[bandCount];
		int[] array5 = new int[bandCount];
		Array.Fill(array4, int.MaxValue);
		Array.Fill(array5, -1);
		int num3 = width / 16 + 1;
		int[] array6 = new int[num3];
		int[] array7 = new int[num3];
		ScrollEdge[] array8 = activeVertical;
		for (int i = 0; i < array8.Length; i++)
		{
			ScrollEdge item = array8[i];
			int x = item.X;
			int y = item.Y;
			int need = item.Need;
			int num4 = x + shiftX;
			int num5 = y + shiftY;
			bool flag = false;
			bool flag2 = false;
			if (num4 >= region.X0 && num4 < region.X1 && num5 >= region.Y0 && num5 < num2 && !IsStill(num4, num5))
			{
				flag2 = true;
				int num6 = num5 * width + num4;
				int num7 = pixels[num6] - pixels[num6 + num];
				flag = ((need > 0) ? (num7 >= need) : (num7 <= need));
			}
			int num8 = y * width + x;
			int num9 = pixels[num8] - pixels[num8 + num];
			bool flag3 = ((need > 0) ? (num9 >= need) : (num9 <= need));
			int num10 = y / 16 * cellColumns + x / 16;
			if (flag && !flag3)
			{
				if (num10 < movedEvidence.Length && !movedEvidence[num10])
				{
					movedEvidence[num10] = true;
					if (stillEvidence[num10] >= 4)
					{
						stillCellsChanged = true;
						coveredCellsAreStale = true;
					}
				}
				array6[x / 16]++;
				if (num4 >= 0 && num4 < width)
				{
					array6[num4 / 16]++;
				}
				for (int j = 0; j < 2; j++)
				{
					int num11 = ((j == 0) ? y : num5);
					int num12 = num11 / 16;
					array[num12]++;
					if (num11 < array4[num12])
					{
						array4[num12] = num11;
					}
					if (num11 > array5[num12])
					{
						array5[num12] = num11;
					}
				}
			}
			else if (!flag && flag3)
			{
				array2[y / 16]++;
				array7[x / 16]++;
				if (flag2 && num10 < stillEvidence.Length && stillEvidence[num10] < byte.MaxValue)
				{
					stillEvidence[num10]++;
					if (stillEvidence[num10] == 4 && !movedEvidence[num10])
					{
						hasNewStillCells = true;
						stillCellsChanged = true;
						coveredCellsAreStale = true;
					}
				}
			}
			else if (flag2 && !flag)
			{
				array3[num5 / 16]++;
			}
			if (list != null && (flag || !flag2))
			{
				list.Add(item);
			}
		}
		int num13 = Math.Max(0, region.Y0 / 16);
		int num14 = Math.Min(bandCount - 1, Math.Max(0, region.Y1 - 1) / 16);
		int[] array9 = KnownStillCellCounts(region, bandCount);
		bool[] array10 = new bool[bandCount];
		bool[] array11 = new bool[bandCount];
		int[] pageBandsBefore = new int[bandCount + 1];
		int[] movedEdgesBefore = new int[bandCount + 1];
		for (int k = 0; k < bandCount; k++)
		{
			int num15 = array[k];
			if (k >= num13 && k <= num14)
			{
				int num16 = array2[k] + array9[k];
				array10[k] = num15 >= 2 && num15 > num16 + array3[k];
				array11[k] = num16 >= 2 && num16 > num15;
			}
			pageBandsBefore[k + 1] = pageBandsBefore[k] + (array10[k] ? 1 : 0);
			movedEdgesBefore[k + 1] = movedEdgesBefore[k] + (array10[k] ? num15 : 0);
		}
		(int, int)? tuple = movingRows;
		int num17;
		int num18;
		int num19;
		int num20;
		if (tuple.HasValue)
		{
			(int, int) valueOrDefault = tuple.GetValueOrDefault();
			num17 = Math.Min(bandCount - 1, Math.Max(0, valueOrDefault.Item1 / 16));
			num18 = Math.Min(bandCount - 1, Math.Max(0, (valueOrDefault.Item2 - 1) / 16));
			(num19, num20) = valueOrDefault;
		}
		else
		{
			int num21 = -1;
			for (int l = 0; l < bandCount; l++)
			{
				if (array10[l] && (num21 < 0 || array[l] > array[num21]))
				{
					num21 = l;
				}
			}
			if (num21 < 0)
			{
				if (list != null && list.Count >= 120)
				{
					activeVertical = list.ToArray();
				}
				return;
			}
			num17 = (num18 = num21);
			num19 = array4[num21];
			num20 = array5[num21] + 1;
		}
		if (array10[num17])
		{
			num19 = Math.Min(num19, array4[num17]);
		}
		if (array10[num18])
		{
			num20 = Math.Max(num20, array5[num18] + 1);
		}
		int num22 = num17 - 1;
		while (num22 >= 0 && (!array11[num22] || PageCarriesOnAbove(num22)))
		{
			if (array10[num22])
			{
				num19 = Math.Min(num19, array4[num22]);
			}
			num22--;
		}
		for (int m = num18 + 1; m < bandCount && (!array11[m] || PageCarriesOnBelow(m)); m++)
		{
			if (array10[m])
			{
				num20 = Math.Max(num20, array5[m] + 1);
			}
		}
		movingRows = (num19, num20);
		LearnColumns(array6, array7, region);
		if (list != null && list.Count >= 120)
		{
			activeVertical = list.ToArray();
		}
		bool PageCarriesOnAbove(int band)
		{
			if (pageBandsBefore[band] >= 4)
			{
				return movedEdgesBefore[band] >= 24;
			}
			return false;
		}
		bool PageCarriesOnBelow(int band)
		{
			if (pageBandsBefore[bandCount] - pageBandsBefore[band + 1] >= 4)
			{
				return movedEdgesBefore[bandCount] - movedEdgesBefore[band + 1] >= 24;
			}
			return false;
		}
	}

	private void LearnColumns(int[] moved, int[] stayed, ScrollRegion region)
	{
		int num = moved.Length;
		if (movedInColumnSoFar == null || movedInColumnSoFar.Length != num)
		{
			movedInColumnSoFar = new int[num];
			stayedInColumnSoFar = new int[num];
		}
		for (int i = 0; i < num; i++)
		{
			movedInColumnSoFar[i] += moved[i];
			stayedInColumnSoFar[i] += stayed[i];
		}
		int[] movedSoFar = movedInColumnSoFar;
		int[] stayedSoFar = stayedInColumnSoFar;
		int num2 = Math.Max(0, region.X0 / 16);
		int num3 = Math.Min(num - 1, Math.Max(0, region.X1 - 1) / 16);
		int num4 = -1;
		for (int j = num2; j <= num3; j++)
		{
			if (IsPage(j) && (num4 < 0 || movedSoFar[j] > movedSoFar[num4]))
			{
				num4 = j;
			}
		}
		if (num4 < 0)
		{
			return;
		}
		int num5 = num4;
		int num6 = num4;
		int num7 = num4 - 1;
		while (num7 >= num2 && !IsWall(num7))
		{
			if (IsPage(num7))
			{
				num5 = num7;
			}
			num7--;
		}
		for (int k = num4 + 1; k <= num3 && !IsWall(k); k++)
		{
			if (IsPage(k))
			{
				num6 = k;
			}
		}
		movingColumns = (num5 * 16, (num6 + 1) * 16);
		bool IsPage(int band)
		{
			if (movedSoFar[band] >= 2)
			{
				return movedSoFar[band] > stayedSoFar[band];
			}
			return false;
		}
		bool IsWall(int band)
		{
			if (stayedSoFar[band] >= 2)
			{
				return stayedSoFar[band] > movedSoFar[band];
			}
			return false;
		}
	}

	private int[] KnownStillCellCounts(ScrollRegion region, int bandCount)
	{
		int num = region.X0 / 16;
		int num2 = Math.Min(cellColumns - 1, Math.Max(0, region.X1 - 1) / 16);
		if (!stillCellsChanged && stillCellCounts.Length == bandCount)
		{
			(int, int)? tuple = stillCellCountColumns;
			if (tuple.HasValue)
			{
				(int, int) valueOrDefault = tuple.GetValueOrDefault();
				if (valueOrDefault.Item1 == num && valueOrDefault.Item2 == num2)
				{
					return stillCellCounts;
				}
			}
		}
		int[] array = new int[bandCount];
		if (cellColumns > 0 && num >= 0 && num <= num2)
		{
			for (int i = 0; i < bandCount; i++)
			{
				int num3 = i * cellColumns;
				if (num3 + num2 >= stillEvidence.Length)
				{
					break;
				}
				int num4 = 0;
				for (int j = num3 + num; j <= num3 + num2; j++)
				{
					if (stillEvidence[j] >= 4 && !movedEvidence[j])
					{
						num4++;
					}
				}
				array[i] = num4;
			}
		}
		stillCellCounts = array;
		stillCellCountColumns = (num, num2);
		stillCellsChanged = false;
		return array;
	}

	public int? Locate(ScrollEdge[] anchor, ScrollFrame frame, ScrollRegion region)
	{
		region = region.Intersection(new ScrollRegion(0, 0, frame.Width, frame.Height));
		if (region.IsEmpty)
		{
			return null;
		}
		ScrollEdge[] array = Active(anchor, region);
		if (array.Length < 120)
		{
			return null;
		}
		(int, double, double, double)? tuple = BestShift(array, frame, region, horizontal: false, Span, 0, 0, null, SameAnswer);
		if (tuple.HasValue)
		{
			(int, double, double, double) valueOrDefault = tuple.GetValueOrDefault();
			if (valueOrDefault.Item4 < 0.3 || !IsFound(valueOrDefault.Item2, valueOrDefault.Item3, valueOrDefault.Item4))
			{
				return null;
			}
			return valueOrDefault.Item1;
		}
		return null;
	}

	public (int X, int Y)? LocateBothWays(ScrollEdge[] anchor, ScrollEdge[] sideways, ScrollFrame frame, ScrollRegion region)
	{
		region = region.Intersection(new ScrollRegion(0, 0, frame.Width, frame.Height));
		if (region.IsEmpty || sideways.Length == 0)
		{
			return null;
		}
		ScrollEdge[] array = Active(anchor, region);
		ScrollEdge[] array2 = Active(sideways, region);
		if (array.Length + array2.Length < 120)
		{
			return null;
		}
		(int, int, double, double, double)? tuple = BestShiftBothWays(array, array2, frame, region, Span, 0, 0, Pixels(72.0), Math.Min(2, Span), SameAnswer);
		if (tuple.HasValue)
		{
			(int, int, double, double, double) valueOrDefault = tuple.GetValueOrDefault();
			if (valueOrDefault.Item5 < 0.3 || !IsFound(valueOrDefault.Item3, valueOrDefault.Item4, valueOrDefault.Item5))
			{
				return null;
			}
			return (valueOrDefault.Item1, valueOrDefault.Item2);
		}
		return null;
	}
}
