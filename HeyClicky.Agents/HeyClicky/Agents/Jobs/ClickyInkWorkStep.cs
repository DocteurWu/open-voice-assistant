using System;
using System.Runtime.CompilerServices;
using HeyClicky.Contracts;

namespace HeyClicky.Agents.Jobs;

public sealed record ClickyInkWorkStep(ClickyInkWorkStep.StepKind Kind, string? Object, DateTimeOffset At)
{
	public enum StepKind
	{
		Search,
		Read,
		Look,
		Math,
		Note,
		File,
		Apps,
		Mac
	}

	public string Present => Kind switch
	{
		StepKind.Search => Strings.Common.Searching(Object ?? Strings.Common.TheWeb), 
		StepKind.Read => Strings.Common.Reading(Object ?? Strings.Common.APage), 
		StepKind.Look => Strings.Notes.LookingThroughThePage, 
		StepKind.Math => Strings.Notes.DoingTheMath, 
		StepKind.Note => Strings.Notes.WritingTheNote, 
		StepKind.File => Strings.Common.WorkingOn(Object ?? Strings.Common.AFile), 
		StepKind.Apps => Strings.Common.CheckingObject(Object ?? Strings.Common.YourApps), 
		_ => Strings.Notes.UsingYourMac, 
	};

	public string Past => Kind switch
	{
		StepKind.Search => Strings.Common.Searched(Object ?? Strings.Common.TheWeb), 
		StepKind.Read => Strings.Common.Read(Object ?? Strings.Common.APage), 
		StepKind.Look => Strings.Notes.LookedThroughThePage, 
		StepKind.Math => Strings.Notes.DidTheMath, 
		StepKind.Note => Strings.Notes.WroteTheNote, 
		StepKind.File => Strings.Common.WorkedOn(Object ?? Strings.Common.AFile), 
		StepKind.Apps => Strings.Common.Checked(Object ?? Strings.Common.YourApps), 
		_ => Strings.Notes.UsedYourMac, 
	};

	public string Symbol => Kind switch
	{
		StepKind.Search => "magnifyingglass", 
		StepKind.Read => "doc.text", 
		StepKind.Look => "text.magnifyingglass", 
		StepKind.Math => "function", 
		StepKind.Note => "pencil.line", 
		StepKind.File => "doc", 
		StepKind.Apps => "square.grid.2x2", 
		_ => "cursorarrow", 
	};

	public const int Kept = 12;

	public bool IsSame(ClickyInkWorkStep other)
	{
		if (Kind == other.Kind)
		{
			return Object == other.Object;
		}
		return false;
	}

	[CompilerGenerated]
	private ClickyInkWorkStep(ClickyInkWorkStep original)
	{
		Kind = original.Kind;
		Object = original.Object;
		At = original.At;
	}
}
