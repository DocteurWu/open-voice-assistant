using System;
using System.Linq;
using System.Runtime.CompilerServices;
using HeyClicky.Contracts;
using HeyClicky.Core.Browser;

namespace HeyClicky.App.Dock;

public sealed record CardFooterRequest(CardFooterRequest.Kinds Kind, string Text = "", CardReadyOutput? Ready = null, string? Page = null)
{
	public enum Kinds
	{
		ComputerUse,
		ExtraUsage,
		UserStep,
		ConnectChrome,
		Failed,
		Stopped,
		Ready
	}

	public static string OpenPageTitle => Strings.Agents.OpenPage;

	public static Func<(string BrowserName, bool AddsAgain)> ChromeSetup { get; set; } = () => (BrowserName: "Chrome", AddsAgain: false);

	public string Title => Kind switch
	{
		Kinds.ComputerUse => Strings.Agents.OneStepOnYour, 
		Kinds.ExtraUsage => Strings.Agents.NeedsMoreAgentMessages, 
		Kinds.ConnectChrome => ConnectChromeTitle(ChromeSetup().Item1, ChromeSetup().Item2), 
		Kinds.UserStep => Strings.Common.YourTurn, 
		Kinds.Failed => Strings.Common.DidntFinish, 
		Kinds.Stopped => Strings.Common.Interrupted, 
		_ => Ready?.Title ?? "", 
	};

	public string Detail
	{
		get
		{
			switch (Kind)
			{
			case Kinds.ComputerUse:
			{
				string text = Text.Trim();
				return (text != null && text.Length > 0) ? text : Strings.Agents.HeyclickyCanDoThis;
			}
			case Kinds.ExtraUsage:
				return Strings.Agents.ThisOnesBigLet;
			case Kinds.ConnectChrome:
				return ConnectChromeDetail(ChromeSetup().Item1, ChromeSetup().Item2);
			case Kinds.UserStep:
				return Text;
			case Kinds.Failed:
				return FirstLine(Text) ?? Strings.Agents.SomethingWentWrongPartway;
			case Kinds.Stopped:
				return (Text.Trim() == "Stopped by you.") ? Strings.Agents.YouStoppedItBefore : (FirstLine(Text) ?? Strings.Agents.ItWasCutOff);
			default:
				return Ready?.Detail ?? "";
			}
		}
	}

	public HandoffGlyph? Glyph => Kind switch
	{
		Kinds.ComputerUse => HandoffGlyph.MacStep, 
		Kinds.ConnectChrome => HandoffGlyph.ConnectChrome, 
		Kinds.UserStep => HandoffGlyph.YourTurn, 
		_ => null, 
	};

	public string Symbol => Kind switch
	{
		Kinds.ComputerUse => "cursorarrow.click.2", 
		Kinds.ExtraUsage => "bolt.fill", 
		Kinds.ConnectChrome => "globe", 
		Kinds.UserStep => "hand.point.up.left.fill", 
		Kinds.Failed => "exclamationmark.triangle.fill", 
		Kinds.Stopped => "stop.fill", 
		_ => Ready?.Symbol ?? "checkmark", 
	};

	public (uint Rgb, double Opacity) IconBackground => Kind switch
	{
		Kinds.Stopped => (Rgb: 1842724u, Opacity: 0.45), 
		Kinds.UserStep => (Rgb: 15241996u, Opacity: 1.0), 
		Kinds.ConnectChrome => (Rgb: 3375359u, Opacity: 1.0), 
		Kinds.Ready => (Rgb: Ready?.IconBackgroundRgb ?? 2269291, Opacity: 1.0), 
		_ => (Rgb: 14242877u, Opacity: 1.0), 
	};

	public static bool UserStepOffersOpenPage(string? page, bool threadUsedBrowser)
	{
		return ClickyBrowserBridge.WebPageUrl(page) != null || threadUsedBrowser;
	}

	public static string ConnectChromeTitle(string browserName, bool addsAgain)
	{
		if (!addsAgain)
		{
			return Strings.Agents.NeedsTheExtension(browserName);
		}
		return Strings.Agents.UpgradeTheExtension(browserName);
	}

	public static string ConnectChromeDetail(string browserName, bool addsAgain)
	{
		if (!addsAgain)
		{
			return Strings.Agents.ThisRunsInYour(browserName);
		}
		return Strings.Agents.TheNewVersionUpdates;
	}

	public static CardFooterRequest? FromTask(bool hasTask, string? pendingComputerUse, string? pendingComputerUseSummary, string speakableRequest, bool requiresExtraUsage, bool needsChrome, bool isCompleted, string? userStep, bool canRetryAfterFailure, bool canRetryAfterInterruption, string? failureSummary, string? userStepPage = null)
	{
		if (!hasTask)
		{
			return null;
		}
		string text = failureSummary?.Trim() ?? "";
		if (pendingComputerUse != null)
		{
			return new CardFooterRequest(Kinds.ComputerUse, pendingComputerUseSummary ?? speakableRequest);
		}
		if (requiresExtraUsage)
		{
			return new CardFooterRequest(Kinds.ExtraUsage);
		}
		if (needsChrome)
		{
			return new CardFooterRequest(Kinds.ConnectChrome);
		}
		if (isCompleted && userStep != null)
		{
			return new CardFooterRequest(Kinds.UserStep, userStep, null, userStepPage);
		}
		if (canRetryAfterFailure)
		{
			return new CardFooterRequest(Kinds.Failed, text);
		}
		if (canRetryAfterInterruption)
		{
			return new CardFooterRequest(Kinds.Stopped, text);
		}
		return null;
	}

	private static string? FirstLine(string text)
	{
		string text2 = text.Split((ReadOnlySpan<char>)new char[2] { '\n', '\r' }).FirstOrDefault((string l) => l.Length > 0)?.Trim() ?? "";
		if (text2.Length != 0)
		{
			return text2;
		}
		return null;
	}

	[CompilerGenerated]
	private CardFooterRequest(CardFooterRequest original)
	{
		Kind = original.Kind;
		Text = original.Text;
		Ready = original.Ready;
		Page = original.Page;
	}
}
