using System.Collections.Generic;
using System.Linq;
using HeyClicky.Contracts;

namespace HeyClicky.Core.Proactive;

public readonly record struct ProactiveQueueStatus(ProactiveQueueStatusKind Kind, bool EarlierIsPaused = false)
{
	public string Title => Kind switch
	{
		ProactiveQueueStatusKind.Ready => Strings.Common.ReadyToStart, 
		ProactiveQueueStatusKind.Starting => Strings.Common.Starting, 
		ProactiveQueueStatusKind.Paused => Strings.App.ReadyToResume, 
		ProactiveQueueStatusKind.WaitingForClicky => Strings.Common.UpNext, 
		_ => Strings.Common.Queued, 
	};

	public string Acknowledgment
	{
		get
		{
			switch (Kind)
			{
			case ProactiveQueueStatusKind.Ready:
			case ProactiveQueueStatusKind.Starting:
				return Strings.Common.OnIt;
			case ProactiveQueueStatusKind.Paused:
				return Strings.Notch.SavedForLater;
			default:
				return Strings.Notch.QueuedUp;
			}
		}
	}

	public static ProactiveQueueStatus Resolve(QueuedProactiveTask entry, IReadOnlyList<QueuedProactiveTask> queue, bool isClickyBusy)
	{
		if (entry.IsLaunching)
		{
			return new ProactiveQueueStatus(ProactiveQueueStatusKind.Starting);
		}
		if (entry.IsPaused)
		{
			return new ProactiveQueueStatus(ProactiveQueueStatusKind.Paused);
		}
		QueuedProactiveTask queuedProactiveTask = queue.TakeWhile((QueuedProactiveTask e) => e.Id != entry.Id).FirstOrDefault((QueuedProactiveTask e) => e.ClickySlug == entry.ClickySlug);
		if ((object)queuedProactiveTask != null)
		{
			return new ProactiveQueueStatus(ProactiveQueueStatusKind.WaitingForEarlierTask, queuedProactiveTask.IsPaused);
		}
		if (!isClickyBusy)
		{
			return new ProactiveQueueStatus(ProactiveQueueStatusKind.Ready);
		}
		return new ProactiveQueueStatus(ProactiveQueueStatusKind.WaitingForClicky);
	}

	public string Detail(string clickyName)
	{
		return Kind switch
		{
			ProactiveQueueStatusKind.Ready => Strings.App.ApprovedStartingShortly, 
			ProactiveQueueStatusKind.Starting => Strings.App.ApprovedGettingStarted, 
			ProactiveQueueStatusKind.Paused => Strings.App.ApprovedSavedForLater, 
			ProactiveQueueStatusKind.WaitingForClicky => Strings.App.StartsAfterSCurrent(clickyName), 
			_ => EarlierIsPaused ? Strings.App.ResumeTheEarlierApproved : Strings.App.StartsAfterTheEarlier, 
		};
	}
}
