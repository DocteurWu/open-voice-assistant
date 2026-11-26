using System;
using System.Collections.Generic;
using System.Linq;
using HeyClicky.Contracts;

namespace HeyClicky.Agents.Jobs;

public sealed record ClickyLiveLine(ClickyLiveLine.LineKind Kind, ClickyInkWorkStep.StepKind? StepKind, string Text, DateTimeOffset At)
{
	public enum LineKind
	{
		Thinking,
		Step
	}

	public DateTimeOffset ShownAt { get; set; } = DateTimeOffset.MinValue;

	public IReadOnlyList<ClickyLiveLineIcon> Icons { get; set; } = Array.Empty<ClickyLiveLineIcon>();

	public int MoreIcons { get; set; }

	public string? BatchId { get; set; }

	public static ClickyLiveLine FromStep(ClickyInkWorkStep step)
	{
		string text = step.Object?.Replace("“", "").Replace("”", "").Replace("…", "")
			.Trim();
		if (string.IsNullOrEmpty(text))
		{
			text = null;
		}
		string text2 = step.Kind switch
		{
			ClickyInkWorkStep.StepKind.Search => text ?? Strings.Common.TheWeb, 
			ClickyInkWorkStep.StepKind.Read => text ?? Strings.Common.APage, 
			ClickyInkWorkStep.StepKind.Look => Strings.Notes.LookingThroughThePage, 
			ClickyInkWorkStep.StepKind.Math => Strings.Notes.DoingTheMath, 
			ClickyInkWorkStep.StepKind.Note => Strings.Notes.WritingTheNote, 
			ClickyInkWorkStep.StepKind.File => text ?? Strings.Common.AFile, 
			ClickyInkWorkStep.StepKind.Apps => text ?? Strings.Common.YourApps, 
			_ => Strings.Notes.UsingYourMac, 
		};
		return new ClickyLiveLine(LineKind.Step, step.Kind, text2, step.At);
	}

	public static ClickyLiveLine? FromBatch(ClickyProgramBatch batch, DateTimeOffset at)
	{
		(string, ClickyInkWorkStep.StepKind)? summary = batch.Summary;
		if (summary.HasValue)
		{
			(string, ClickyInkWorkStep.StepKind) valueOrDefault = summary.GetValueOrDefault();
			IReadOnlyList<ClickyLiveLineIcon> icons = batch.Icons;
			return new ClickyLiveLine(LineKind.Step, valueOrDefault.Item2, valueOrDefault.Item1, at)
			{
				Icons = icons.Take(4).ToList(),
				MoreIcons = Math.Max(0, icons.Count - 4) + Math.Max(0, batch.SiteCount - batch.Sites.Count),
				BatchId = batch.Id
			};
		}
		return null;
	}

	public bool Equals(ClickyLiveLine? other)
	{
		if ((object)other != null && Kind == other.Kind && StepKind == other.StepKind && Text == other.Text && ShownAt == other.ShownAt && Icons.SequenceEqual(other.Icons))
		{
			return MoreIcons == other.MoreIcons;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(Kind, StepKind, Text, ShownAt, Icons.Count, MoreIcons);
	}
}
