using System;
using System.Collections.Generic;

namespace HeyClicky;

public interface IScreenDrawingCanvas : IDisposable
{
	bool IsShowing { get; }

	bool IsShowingDrawing => IsShowing;

	bool IsStreamingNarration
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	bool IsSwingingFiguresToFront => false;

	bool LatestAnswerPointsAtScreen => false;

	bool HidesLoneSources
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	int InkedMarkCount => 0;

	bool IsDrawingFadedAway => false;

	DisplayInfo? DrawingDisplay => null;

	DateTime? LatestLineReleasedAt => null;

	DateTime? NarrationAudioEndsAt
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	Action<ScreenPageMove>? PageScrolled
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	IReadOnlyDictionary<string, PointD> PagePositionsNow => new Dictionary<string, PointD>();

	Func<bool>? FollowsPageForPointer
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	event EventHandler<DrawingAction>? ActionRequested;

	event EventHandler<string>? UserActedOnScreen
	{
		add
		{
		}
		remove
		{
		}
	}

	void BeginProgram(ScreenCaptureFrame screenshot, string cursorColorHex);

	void BeginProgram(ScreenCaptureFrame screenshot, string cursorColorHex, bool followsScrolls)
	{
		BeginProgram(screenshot, cursorColorHex);
	}

	DrawingFeedResult Feed(string codeSoFar, bool done);

	void ReleaseLine(int index);

	void SetLineLength(int index, double seconds);

	void Clear(bool animated = true);

	void Finish()
	{
	}

	void NoteAnswerTold()
	{
	}

	bool CanContinueDrawing(ScreenCaptureFrame capture)
	{
		return false;
	}

	DrawingContinuation? ContinueStream()
	{
		return null;
	}

	DrawingContinuation? ContinueStream(ScreenCaptureFrame capture)
	{
		return ContinueStream();
	}

	DrawingContinuation? ContinueStream(ScreenCaptureFrame capture, bool followsScrolls)
	{
		return ContinueStream(capture);
	}

	string? DrawingStateForModel()
	{
		return null;
	}

	ScreenCaptureFrame? CaptureDrawingForModel(ScreenCaptureFrame capture)
	{
		return null;
	}

	void ForgetWhetherLatestAnswerPointsAtScreen()
	{
	}

	void PlayClearSoundIfShowingDrawing()
	{
	}

	void ShowLiveCaption(string line, double revealSeconds, double holdSeconds)
	{
	}

	void FadeDrawingKeepingAskButtons()
	{
	}

	void SetDrawingOpacity(double opacity, double durationSeconds)
	{
	}

	void SetBelowNotch(bool isBelow)
	{
	}

	bool TakePageWentMissingNote()
	{
		return false;
	}

	(double Dx, double Dy, bool Hidden) ScrolledBy(double x, double y)
	{
		return (Dx: 0.0, Dy: 0.0, Hidden: false);
	}

	void PrepareToFollowScrolls(ScreenCaptureFrame screenshot)
	{
	}

	void TurnNoLongerAwaitsDrawing(long capturedTicks)
	{
	}
}
