using System.Text.Json.Nodes;
using System.Threading.Tasks;
using HeyClicky.App.Wiring;
using HeyClicky.Contracts;
using HeyClicky.Core.Telemetry;

namespace HeyClicky.App.OneBrain;

public sealed class ClickyShortcutReminder
{
	public const double UntilPressedSeconds = 21600.0;

	private bool pillTurnPending;

	private bool lineMayBeUp;

	private bool restoreAfterTurn;

	private int turnCount;

	public static ClickyShortcutReminder Shared { get; } = new ClickyShortcutReminder();

	public bool IsPending { get; private set; }

	private ClickyShortcutReminder()
	{
	}

	public void Arm()
	{
		IsPending = true;
		pillTurnPending = false;
		restoreAfterTurn = false;
	}

	public void NoteLineShown()
	{
		if (IsPending)
		{
			lineMayBeUp = true;
		}
	}

	public void NoteLineHidden()
	{
		lineMayBeUp = false;
	}

	public void NoteTurnStarted(AppHost host)
	{
		turnCount++;
		if (IsPending && lineMayBeUp)
		{
			lineMayBeUp = false;
			restoreAfterTurn = true;
			host.Real?.Cursor.HideMessage();
		}
	}

	public double HoldSeconds(double normal)
	{
		if (!IsPending)
		{
			return normal;
		}
		return 21600.0;
	}

	public void NotePillTapped()
	{
		if (IsPending)
		{
			pillTurnPending = true;
		}
	}

	public void NoteShortcutPressed(AppHost host)
	{
		if (IsPending)
		{
			IsPending = false;
			pillTurnPending = false;
			restoreAfterTurn = false;
			lineMayBeUp = false;
			host.Real?.Cursor.HideMessage();
			ClickyAnalytics.Capture("shortcut_reminder_learned", new JsonObject());
		}
	}

	public void NoteTypedMessage(AppHost host)
	{
		if (IsPending)
		{
			lineMayBeUp = false;
			restoreAfterTurn = false;
			host.Real?.Cursor.HideMessage();
		}
	}

	public async void NoteTurnFinished(AppHost host)
	{
		if (!IsPending || (!pillTurnPending && !restoreAfterTurn))
		{
			return;
		}
		string after = (pillTurnPending ? "pill_answer" : "answer");
		pillTurnPending = false;
		restoreAfterTurn = false;
		int turnAtFinish = turnCount;
		for (int i = 0; i < 60; i++)
		{
			RealStack real = host.Real;
			if (real == null || (!real.Canvas.IsStreamingNarration && real.Companion.State != VoiceState.Responding))
			{
				break;
			}
			await Task.Delay(250);
		}
		await Task.Delay(900);
		if (IsPending && turnCount == turnAtFinish)
		{
			string text = Strings.Onboarding.HoldToAnswer(host.Services.Settings.PushToTalkDisplay).ToLowerInvariant();
			ClickyAnalytics.Capture("shortcut_reminder_shown", new JsonObject { ["after"] = after });
			lineMayBeUp = true;
			host.SayAtCursorAsync(text, streamed: true, 21600.0);
		}
	}
}
