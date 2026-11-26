using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using HeyClicky.App.Home;
using HeyClicky.App.UI;
using HeyClicky.App.Wiring;
using HeyClicky.Core.Settings;
using HeyClicky.Core.Telemetry;
using HeyClicky.Core.Tools;
using HeyClicky.Core.Voice;
using HeyClicky.Drawing;
using HeyClicky.Platform.Win32;
using Microsoft.UI.Dispatching;
using Windows.Graphics;

namespace HeyClicky.App.OneBrain;

public sealed class ClickyAnswerPills
{
	private sealed record Spot(RectInt32 Rect, string Title, string Ask, bool Job, int Index);

	private const double SecondsOnScreen = 90.0;

	private static readonly string RestPath = AppPaths.Combine("answer-pills.json");

	private readonly AnswerPillsRest rest = AnswerPillsRest.Load(RestPath);

	private readonly object gate = new object();

	private AppHost? host;

	private IReadOnlyList<(string Text, string Ask, bool Job)> pending = Array.Empty<(string, string, bool)>();

	private List<Spot> shownPills = new List<Spot>();

	private readonly List<(Spot Spot, ScreenDrawingCanvas.StandaloneButton Button)> panels = new List<(Spot, ScreenDrawingCanvas.StandaloneButton)>();

	private int layoutClearBottom;

	private DisplayInfo? shownOn;

	private DrawingSaveOffer? followedOffer;

	private int generation;

	private volatile bool showing;

	private const bool AlwaysDefault = false;

	private readonly HashSet<DispatcherQueueTimer> timers = new HashSet<DispatcherQueueTimer>();

	public static ClickyAnswerPills Shared { get; } = new ClickyAnswerPills();

	private ScreenDrawingCanvas? Canvas
	{
		get
		{
			ScreenDrawingCanvas screenDrawingCanvas = DemoCanvas;
			if (screenDrawingCanvas == null)
			{
				AppHost? appHost = host;
				if (appHost == null)
				{
					return null;
				}
				RealStack? real = appHost.Real;
				if (real == null)
				{
					return null;
				}
				screenDrawingCanvas = real.Canvas;
			}
			return screenDrawingCanvas;
		}
	}

	private DispatcherQueue Dq => host.DispatcherQueue;

	private bool PlaysSounds => host?.Real?.Core.Settings.Read((AppSettings s) => s.DrawingSoundsEnabled) == true;

	internal ScreenDrawingCanvas? DemoCanvas { get; set; }

	internal DrawingSaveOffer? DemoOffer { get; set; }

	internal IReadOnlyList<(nint Hwnd, RectInt32 Rect)> PillWindowsForSnapshots => panels.Select<(Spot, ScreenDrawingCanvas.StandaloneButton), (nint, RectInt32)>(((Spot Spot, ScreenDrawingCanvas.StandaloneButton Button) panel) => (Hwnd: panel.Button.Hwnd, RectPx: panel.Button.RectPx)).ToList();

	public static Func<bool> IsHeldForOnboarding { get; set; } = () => false;

	public bool IsAlwaysOn
	{
		get
		{
			lock (gate)
			{
				return rest.AlwaysShowsPills == true;
			}
		}
	}

	public bool RestsWhenIgnored
	{
		get
		{
			lock (gate)
			{
				return rest.RestsWhenIgnored;
			}
		}
	}

	public bool IsPausedByUser
	{
		get
		{
			lock (gate)
			{
				return rest.PausedByUser;
			}
		}
	}

	public bool IsSnoozed
	{
		get
		{
			lock (gate)
			{
				return rest.IsSnoozed(DateTimeOffset.Now);
			}
		}
	}

	public bool IsResting
	{
		get
		{
			lock (gate)
			{
				return rest.PausedByUser || rest.IsSnoozed(DateTimeOffset.Now) || (rest.RestsWhenIgnored && rest.AlwaysShowsPills != true && rest.IsResting(DateTimeOffset.Now));
			}
		}
	}

	public bool IsShowing => showing;

	public void Attach(AppHost appHost)
	{
		host = appHost;
		ScreenDrawingCanvas.TakeAskButton = delegate(string title, string words)
		{
			if (DrawnOnboardingTour.IsRunning || GoodMorningBrief.IsPlaying)
			{
				return false;
			}
			if (IsHeldForOnboarding())
			{
				Log.Info("drawing", "button \"" + title + "\" not shown: onboarding is running");
				return true;
			}
			if (IsResting)
			{
				Log.Info("drawing", "button \"" + title + "\" not shown: pills are paused or resting");
				return true;
			}
			lock (gate)
			{
				if (pending.Count >= 3 || pending.Any<(string, string, bool)>(((string Text, string Ask, bool Job) p) => p.Ask == words))
				{
					return true;
				}
				IReadOnlyList<(string, string, bool)> readOnlyList = pending;
				int num = 0;
				(string, string, bool)[] array = new(string, string, bool)[1 + readOnlyList.Count];
				foreach (var item in readOnlyList)
				{
					array[num] = item;
					num++;
				}
				array[num] = (title, words, false);
				pending = new global::_003C_003Ez__ReadOnlyArray<(string, string, bool)>(array);
			}
			return true;
		};
	}

	public void SetAlwaysOn(bool on)
	{
		lock (gate)
		{
			rest.AlwaysShowsPills = on;
			rest.Save(RestPath);
		}
	}

	public void SetRestsWhenIgnored(bool on)
	{
		lock (gate)
		{
			rest.RestsWhenIgnored = on;
			rest.Save(RestPath);
		}
	}

	public (bool Offered, bool Always) RequestFlags()
	{
		bool item = !IsHeldForOnboarding();
		bool item2;
		lock (gate)
		{
			item2 = rest.AlwaysShowsPills == true && !rest.PausedByUser && !rest.IsSnoozed(DateTimeOffset.Now);
		}
		return (Offered: item, Always: item2);
	}

	public string? LiveStateNote()
	{
		lock (gate)
		{
			if (rest.PausedByUser)
			{
				return "[Pills] Pills are off: they asked you to stop the suggestions. Write no askNext() and no {ask} buttons; write pillsOn() only if they ask for them back.";
			}
			string text = rest.SnoozeNote(DateTimeOffset.Now);
			if (text != null)
			{
				return text;
			}
			if (rest.ResumedAfterPause)
			{
				return "[Pills] Pills are on again: they turned the suggestions back on. Write askNext() as usual, whatever an earlier answer, a noted() line or their memory says about not wanting them.";
			}
			return (rest.RestsWhenIgnored && rest.AlwaysShowsPills != true) ? rest.LiveStateNote(DateTimeOffset.Now) : null;
		}
	}

	public void SetPausedByUser(bool paused)
	{
		lock (gate)
		{
			if (rest.PausedByUser == paused)
			{
				return;
			}
			rest.PausedByUser = paused;
			rest.ResumedAfterPause = !paused;
			rest.Save(RestPath);
		}
		Track(paused ? "paused_by_user" : "resumed_by_user");
		Log.Info("drawing", paused ? "pills paused: they asked to stop them" : "pills back on: they asked for them");
		if (paused)
		{
			lock (gate)
			{
				pending = Array.Empty<(string, string, bool)>();
			}
			RetireRow(hideClear: true);
		}
	}

	public void Note(string payload)
	{
		if (IsHeldForOnboarding())
		{
			Log.Info("drawing", "askNext not shown: onboarding is running");
			return;
		}
		if (IsResting)
		{
			Log.Info("drawing", "askNext not shown: pills are paused or resting");
			return;
		}
		IReadOnlyList<(string, string, bool)> readOnlyList = AnswerPillsRest.ParsePayload(payload);
		lock (gate)
		{
			pending = readOnlyList;
		}
	}

	public void PopIfPending()
	{
		IReadOnlyList<(string, string, bool)> readOnlyList;
		lock (gate)
		{
			readOnlyList = pending;
			pending = Array.Empty<(string, string, bool)>();
		}
		if (readOnlyList.Count == 0)
		{
			return;
		}
		DrawingSaveOffer drawingSaveOffer = DemoOffer ?? host?.Lessons?.Offer;
		string text = (IsResting ? "pills are paused or resting" : (IsHeldForOnboarding() ? "onboarding is running" : ((Canvas == null) ? "no drawing canvas" : ((drawingSaveOffer == null) ? "no Clear to hang them under" : null))));
		if (text != null || drawingSaveOffer == null)
		{
			Log.Info("drawing", $"{readOnlyList.Count} pill(s) not shown: {text}");
			return;
		}
		RetireRow(hideClear: false);
		Follow(drawingSaveOffer);
		DisplayInfo display = drawingSaveOffer.ShownOn ?? DisplayEnumerator.DisplayContaining(DisplayEnumerator.CursorPositionPx());
		drawingSaveOffer.ShowForPills(display, delegate
		{
			Canvas?.Clear();
		});
		int? bottomPx = drawingSaveOffer.BottomPx;
		if (bottomPx.HasValue)
		{
			int valueOrDefault = bottomPx.GetValueOrDefault();
			shownOn = display;
			layoutClearBottom = valueOrDefault;
			int thisGeneration = ++generation;
			shownPills = RowSpots(readOnlyList, display, valueOrDefault, drawingSaveOffer.CenterXPx);
			Log.Info("drawing", $"{readOnlyList.Count} pill(s) under Clear (bottom at {valueOrDefault} px, {(drawingSaveOffer.IsForPillsOnly ? "Clear for them alone" : "the drawing's Clear")})");
			UpdateShowing();
			Track("shown", new JsonObject
			{
				["count"] = readOnlyList.Count,
				["jobs"] = readOnlyList.Count<(string, string, bool)>(((string Text, string Ask, bool Job) q) => q.Job)
			});
			foreach (Spot spot in shownPills)
			{
				After(0.15 + (double)spot.Index * 0.12, delegate
				{
					if (generation == thisGeneration)
					{
						ShowPill(spot, thisGeneration);
					}
				});
			}
			After(90.0, delegate
			{
				if (generation == thisGeneration && panels.Count != 0)
				{
					Track("timed_out");
					NoteHistory("They left them untapped until they went away.");
					NoteLeftUntapped();
				}
			});
		}
		else
		{
			Log.Info("drawing", $"{readOnlyList.Count} pill(s) not shown: Clear didn't go up");
		}
	}

	public void UserMovedOn()
	{
		lock (gate)
		{
			pending = Array.Empty<(string, string, bool)>();
		}
		if (panels.Count == 0)
		{
			if (IsShowing)
			{
				RetireRow(hideClear: true);
			}
		}
		else
		{
			Track("left");
			NoteHistory("They didn't tap any; they asked you something else.");
			NoteLeftUntapped();
		}
	}

	private void ShowPill(Spot spot, int thisGeneration)
	{
		ScreenDrawingCanvas canvas = Canvas;
		if (canvas == null)
		{
			return;
		}
		DisplayInfo displayInfo = shownOn;
		if ((object)displayInfo == null)
		{
			return;
		}
		RectInt32 rectPx = spot.Rect;
		int? num = followedOffer?.BottomPx;
		if (num.HasValue)
		{
			int valueOrDefault = num.GetValueOrDefault();
			rectPx = new RectInt32(rectPx.X, rectPx.Y + valueOrDefault - layoutClearBottom, rectPx.Width, rectPx.Height);
		}
		ScreenDrawingCanvas.StandaloneButton item = canvas.ShowStandaloneButton(spot.Title, spot.Job ? "handoff" : "ask", rectPx, displayInfo.Scale, delegate
		{
			Dq.TryEnqueue(delegate
			{
				if (generation == thisGeneration)
				{
					Track("tapped", new JsonObject
					{
						["index"] = spot.Index,
						["job"] = spot.Job
					});
					lock (gate)
					{
						rest.NoteTapped();
						rest.Save(RestPath);
					}
					NoteHistory(spot.Job ? ("They tapped \"" + spot.Title + "\", which started that job.") : ("They tapped \"" + spot.Title + "\"."));
					RetireRow(hideClear: true);
					if (!spot.Job)
					{
						Sounds.Play("clicky-text-send", 0.5);
						host.Services.Companion.AskFromDrawingAsync(spot.Ask, "button");
					}
					else
					{
						string payload = new JsonObject
						{
							["task"] = spot.Ask,
							["label"] = spot.Title
						}.ToJsonString();
						RealStack real = host.Real;
						if (real != null)
						{
							string text = AgentTools.HandOffArguments(payload);
							if (text != null)
							{
								real.Tools.Agents.RunAsync("sessions_spawn", new ToolArgs(text), CompanionToolContext.None).ContinueWith(delegate(Task<string> t)
								{
									Log.Info("drawing", "job pill: " + (t.IsCompletedSuccessfully ? t.Result : t.Exception?.GetBaseException().Message));
								}, TaskScheduler.Default);
								return;
							}
						}
						host.Services.Companion.AskFromDrawingAsync(spot.Ask, "button");
					}
				}
			});
		});
		panels.Add((spot, item));
		UpdateShowing();
		if (PlaysSounds)
		{
			canvas.PlaySound("badge-pop", 0.4f);
		}
	}

	private List<Spot> RowSpots(IReadOnlyList<(string Text, string Ask, bool Job)> questions, DisplayInfo display, int clearBottomPx, int? clearCenterXPx)
	{
		List<(double, double)> list = questions.Select<(string, string, bool), (double, double)>(((string Text, string Ask, bool Job) q) => Canvas.StandaloneButtonSize(q.Text, q.Job ? "handoff" : "ask")).ToList();
		double scale = display.Scale;
		double num = display.BoundsPx.X / scale;
		double num2 = display.BoundsPx.Y / scale;
		double num3 = display.BoundsPx.Width / scale;
		double num4 = (double)clearBottomPx / scale - num2;
		double num5 = (((double?)clearCenterXPx) ?? (display.BoundsPx.X + display.BoundsPx.Width / 2.0)) / scale - num;
		double num6 = list.Sum<(double, double)>(((double Width, double Height) z) => z.Width) + 2.0 * (double)(list.Count - 1);
		List<Spot> list2 = new List<Spot>();
		bool flag = num6 <= num3 - 64.0;
		double num7 = Math.Min(Math.Max(num5 - num6 / 2.0, 32.0), num3 - 32.0 - num6);
		double num8 = num4;
		for (int num9 = 0; num9 < list.Count; num9++)
		{
			(double, double) tuple = list[num9];
			double num10 = (flag ? num7 : (num3 / 2.0 - tuple.Item1 / 2.0));
			list2.Add(new Spot(new RectInt32((int)Math.Round((num + num10) * scale), (int)Math.Round((num2 + num8) * scale), (int)Math.Round(tuple.Item1 * scale), (int)Math.Round(tuple.Item2 * scale)), questions[num9].Text, questions[num9].Ask, questions[num9].Job, num9));
			if (flag)
			{
				num7 += tuple.Item1 + 2.0;
			}
			else
			{
				num8 += tuple.Item2 + 2.0;
			}
		}
		return list2;
	}

	private void Follow(DrawingSaveOffer offer)
	{
		if (followedOffer == offer)
		{
			return;
		}
		followedOffer = offer;
		offer.ClearPressed += NoteClearPressed;
		offer.Moved += delegate(int? bottom)
		{
			Dq.TryEnqueue(delegate
			{
				ControlsMoved(bottom);
			});
		};
	}

	private void NoteClearPressed()
	{
		if (panels.Count == 0)
		{
			if (IsShowing)
			{
				RetireRow(hideClear: false);
			}
			return;
		}
		Track("closed");
		DrawingSaveOffer drawingSaveOffer = followedOffer;
		if (drawingSaveOffer != null && !drawingSaveOffer.IsForPillsOnly)
		{
			Log.Info("drawing", "pills went with the drawing's Clear: left untapped, not cleared");
			NoteHistory("They cleared the drawing, and Clear took these with it, before tapping one.");
			NoteLeftUntapped();
			return;
		}
		Log.Info("drawing", "pills cleared with their own Clear");
		NoteHistory("They cleared them without tapping one.");
		bool flag;
		lock (gate)
		{
			rest.NoteClosed(DateTimeOffset.Now);
			flag = rest.NoteRowWentUntapped(DateTimeOffset.Now);
			rest.Save(RestPath);
		}
		if (flag)
		{
			NoteSnoozeStarted();
		}
		if (IsResting)
		{
			Track("resting");
		}
		RetireRow(hideClear: false);
	}

	private void ControlsMoved(int? bottom)
	{
		DisplayInfo displayInfo = shownOn;
		if ((object)displayInfo == null || shownPills.Count == 0)
		{
			return;
		}
		if (!bottom.HasValue)
		{
			followedOffer?.ShowForPills(displayInfo, delegate
			{
				Canvas?.Clear();
			});
		}
		else
		{
			if (panels.Count == 0)
			{
				return;
			}
			int num = panels.Min<(Spot, ScreenDrawingCanvas.StandaloneButton)>(((Spot Spot, ScreenDrawingCanvas.StandaloneButton Button) panel) => panel.Button.RectPx.Y);
			int num2 = bottom.Value - num;
			if (num2 == 0)
			{
				return;
			}
			foreach (var panel in panels)
			{
				ScreenDrawingCanvas.StandaloneButton item = panel.Button;
				RectInt32 rectPx = item.RectPx;
				item.SlideTo(rectPx.X, rectPx.Y + num2);
			}
		}
	}

	private void NoteLeftUntapped()
	{
		bool flag;
		lock (gate)
		{
			rest.NoteIgnored(DateTimeOffset.Now);
			flag = rest.NoteRowWentUntapped(DateTimeOffset.Now);
			rest.Save(RestPath);
		}
		if (flag)
		{
			NoteSnoozeStarted();
		}
		if (IsResting)
		{
			Track("resting");
		}
		RetireRow(hideClear: true);
	}

	private void NoteSnoozeStarted()
	{
		Track("snoozed_in_flow");
		Log.Info("drawing", "pills snoozed for an hour: eight rows in 30 minutes, none tapped");
	}

	private void RetireRow(bool hideClear)
	{
		generation++;
		List<ScreenDrawingCanvas.StandaloneButton> list = panels.Select<(Spot, ScreenDrawingCanvas.StandaloneButton), ScreenDrawingCanvas.StandaloneButton>(((Spot Spot, ScreenDrawingCanvas.StandaloneButton Button) panel) => panel.Button).ToList();
		panels.Clear();
		shownPills = new List<Spot>();
		shownOn = null;
		UpdateShowing();
		foreach (ScreenDrawingCanvas.StandaloneButton item in list)
		{
			item.Dispose();
		}
		if (hideClear)
		{
			followedOffer?.HideIfForPillsOnly();
		}
	}

	private void UpdateShowing()
	{
		showing = panels.Count > 0 || shownPills.Count > 0;
	}

	private void NoteHistory(string outcome)
	{
		if (shownPills.Count != 0)
		{
			string text = string.Join(", ", shownPills.Select((Spot spot) => "\"" + spot.Title + "\"" + (spot.Job ? " (a job)" : "")));
			host?.Real?.Core.BrainSession.NoteForNextTurn("[Pills] You offered " + text + " under the Clear button. " + outcome);
		}
	}

	private static void Track(string action, JsonObject? properties = null)
	{
		if (properties == null)
		{
			properties = new JsonObject();
		}
		properties["action"] = action;
		properties["surface"] = "under_clear";
		ClickyAnalytics.TrackProductEvent("answer_pills_action", null, null, properties);
	}

	private void After(double seconds, Action action)
	{
		if (host != null)
		{
			DispatcherQueueTimer t = Dq.CreateTimer().Rooted();
			t.Interval = TimeSpan.FromSeconds(Math.Max(0.001, seconds));
			t.IsRepeating = false;
			timers.Add(t);
			t.Tick += delegate
			{
				t.Stop();
				timers.Remove(t);
				action();
			};
			t.Start();
		}
	}
}
