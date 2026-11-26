using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using HeyClicky.App.Wiring;
using HeyClicky.Contracts;
using HeyClicky.Core.Settings;
using HeyClicky.Core.Telemetry;
using HeyClicky.Core.Voice;
using HeyClicky.Platform.Win32;
using Microsoft.Win32;

namespace HeyClicky.App.OneBrain;

public sealed class ClickySkipPills
{
	private const int PillCount = 6;

	private static volatile bool isWritingPills;

	private bool isArmed;

	private List<(string Text, string Plan)> preparedPills = new List<(string, string)>();

	private bool isPreparing;

	private List<(string Text, string Plan)> notedPills = new List<(string, string)>();

	private bool preparedAtSkip;

	private const bool UsesFixedPills = true;

	public const string PillsInstructions = "This turn is silent: write no say() at all and draw nothing. Write only nextQuestions([[pill, plan], [pill, plan], [pill, plan], [pill, plan], [pill, plan], [pill, plan]]): six pills, one of each of these, in this order. They skipped the tour, so they have no idea what you can do, and this is your one chance to start a run of useful answers on their own screen. The people who stay and pay go fast: in their first 20 minutes they ask a dozen quick things in a row, mostly to understand, check or practice something on their screen, in their own language. So each pill is the first of a run, an action on whatever they're looking at when they tap (a tap takes a fresh look at the screen), right on any screen. Read the screen and the apps they used lately only to pick the language, never to say what is on it. Never claim anything about their situation: no pill or plan names their problem, bug, error, file, project, person, number or a window's words, and never offer to fix or debug one specific thing. 1. Explain: \"Explain what's on my screen\", drawn on their screen with a card. 2. Check or practice: \"Check my answer\" or \"Quiz me on this\" when the screen looks like study material or questions, else \"Test me on this one question at a time\". 3. Summarize: \"Say this in simple words\", the page, document or chat in front of them. 4. Walk through: \"Walk me through this step by step\", with arrows on the real app. 5. Draw it out: \"Draw this out for me\", a picture or 3D model of the idea on their screen. 6. Language: when their screen or system isn't English, \"Talk to me in <their language>\" (you'll answer in it from then on); when it is English, a background job that builds them a guide or cheat sheet to keep from what's on their screen, made from the web. Never drive their screen or offer to take over, and no live look-ups of prices, news or scores. Each plan answers in a short, clear way that leaves them one obvious next thing to ask, so they keep going. Every pill must be done on the first tap with nothing more from them: no question back, nothing they have to open, paste, upload, sign into or connect. Nothing is connected yet, so a job only uses the web and their computer. Every pill makes sense at a glance: plain, everyday words, no jargon, no \"I saw you use...\". 2 to 7 words each. Each plan says exactly how you'll answer it (what you'll draw, point at, look up or do; the tap is their yes to start a job, which still asks before it changes anything of theirs). Write the pills in the language their screen is in, else the language the system is set to.";

	public static ClickySkipPills Shared { get; } = new ClickySkipPills();

	public static bool IsWritingPills => isWritingPills;

	private static (string Text, string Plan)[] FixedRow => new(string, string)[7]
	{
		(Strings.Onboarding.ExplainWhatsOnMyScreen, "Look at their screen now. In the first line say in a few words what it is while you ring or arrow the main thing on it, then draw one small card explaining it in plain words. Two or three short lines in all. End with one easy question they can answer out loud."),
		(Strings.Onboarding.OpenTheBitcoinPaperAndDraw, "open_url https://bitcoin.org/bitcoin.pdf. You won't see the page until they talk to you again, so draw nothing on it yet and never ask them to say continue or tell you when it has loaded: in one short line say you've opened the original Bitcoin paper, then invite them to ask you about it in words they can just say back (\"Ask me to help you understand it.\"). When they ask, you'll see it on their screen: circle the title and say in a few words what this paper is, underline the one sentence that matters most, and beside it draw how one payment travels on a small card (the sender signs it, the network checks it, a block adds it to the chain). Three short lines at most. End by offering to quiz them on it, one question at a time."),
		(Strings.Onboarding.ShowMeAHeartIn3d, "Build a moving 3D model of a human heart with the four chambers and the valves labeled, saying one short line while it builds. Tell them they can drag it to turn it and click any part to ask about it. End by offering to test them on the parts."),
		(Strings.Onboarding.QuizMeOnThePeriodicTable, "open_url https://ptable.com and, in this same turn, ask the first question from what you know (one element: its symbol, its number, or what it's used for); you don't need to see the page for that, so never ask them to say continue or tell you when it has loaded. When they answer you'll see the table on their screen: say right or wrong in a few words while you point at the element on the page, keep a running streak on a small card, and ask the next one. One question at a time, short and quick."),
		(Strings.Onboarding.TestMeOnWhatsOnMyScreen, "Look at their screen now and ask one quick question about the main thing on it, answerable in a few words, with a ring on the part it's about. Wait for their answer, say whether it's right with a short why, then ask the next one. One question at a time, short and friendly."),
		(Strings.Onboarding.WhatsHappeningInTheWorldToday, "Run web_search for today's biggest news (freshness day). In the first line say in a few words what the top story is. Draw one small card with the three biggest stories of the day, each as a row with its photo (photo with {web: true}, or {from: url} for the article's own picture), a short headline and a few words on why it matters, and credit the sites you searched with sources() at the card's bottom. Mix the world with one story from where they are when there is a fresh one. Three short lines in all, never a lecture. End by inviting them to ask about any one of them."),
		(Strings.Onboarding.HelpMeThinkSomethingThrough, "Ask one short question: what are they deciding, planning or stuck on? Draw a small card with three example kinds while you ask (a choice to make, an idea to shape, a plan to sort out). When they answer, think it through with them one step at a time, drawing the options as a simple picture and asking one question at a time.")
	};

	private ClickySkipPills()
	{
	}

	public static void AnotherTurnStarted()
	{
		isWritingPills = false;
	}

	public void NotePills(string payload)
	{
		try
		{
			if (!(JsonNode.Parse(payload) is JsonArray jsonArray))
			{
				return;
			}
			List<(string, string)> list = new List<(string, string)>();
			foreach (JsonNode item in jsonArray)
			{
				string text = ((item != null && item["text"]?.GetValueKind() == JsonValueKind.String) ? item["text"].GetValue<string>() : "").Trim();
				if (text.Length != 0)
				{
					string text2 = ((item != null && item["plan"]?.GetValueKind() == JsonValueKind.String) ? item["plan"].GetValue<string>() : "").Trim();
					if (text.Length > 48)
					{
						text = text.Substring(0, 48);
					}
					if (text2.Length > 600)
					{
						text2 = text2.Substring(0, 600);
					}
					list.Add((text, (text2 == text) ? "" : text2));
					if (list.Count == 6)
					{
						break;
					}
				}
			}
			notedPills = list;
		}
		catch (JsonException)
		{
		}
	}

	public void NotePillsFromAskNext(string payload)
	{
		if (notedPills.Count > 0)
		{
			return;
		}
		try
		{
			if (!(JsonNode.Parse(payload) is JsonArray jsonArray))
			{
				return;
			}
			JsonArray jsonArray2 = new JsonArray();
			foreach (JsonNode item in jsonArray)
			{
				jsonArray2.Add(new JsonObject
				{
					["text"] = item?["text"]?.DeepClone(),
					["plan"] = item?["ask"]?.DeepClone()
				});
			}
			NotePills(jsonArray2.ToJsonString());
		}
		catch (JsonException)
		{
		}
	}

	public Task PrefetchDuringIntroVideoAsync(AppHost host)
	{
		return StartWritingAsync(host, duringIntroVideo: true, 3000);
	}

	private async Task StartWritingAsync(AppHost host, bool duringIntroVideo, int delayMs)
	{
		if (isPreparing || preparedPills.Count > 0)
		{
			return;
		}
		isPreparing = true;
		string moment = (duringIntroVideo ? "intro_video" : "skip");
		try
		{
			await Task.Delay(delayMs);
			long waitStarted = Environment.TickCount64;
			while (true)
			{
				RealStack real = host.Real;
				if (real == null || (real.Companion.State == VoiceState.Idle && !isWritingPills) || Environment.TickCount64 - waitStarted >= 30000)
				{
					break;
				}
				await Task.Delay(250);
			}
			RealStack real2 = host.Real;
			if (real2 == null || real2.Companion.State != VoiceState.Idle || isWritingPills)
			{
				ClickyAnalytics.Capture("onboarding_skip_pills_prepared", new JsonObject
				{
					["count"] = 0,
					["moment"] = moment,
					["reason"] = "clicky_busy"
				});
				return;
			}
			List<(string, string)> list = await WriteAsync(host, duringIntroVideo);
			if (list.Count > 0)
			{
				preparedPills = list;
				preparedAtSkip = !duringIntroVideo;
			}
			JsonObject jsonObject = new JsonObject
			{
				["count"] = list.Count,
				["moment"] = moment,
				["seconds"] = (Environment.TickCount64 - waitStarted) / 1000
			};
			if (list.Count == 0)
			{
				jsonObject["reason"] = "none_written";
			}
			ClickyAnalytics.Capture("onboarding_skip_pills_prepared", jsonObject);
		}
		catch (Exception ex)
		{
			Log.Warn("skip pills", "not prepared: " + ex.Message);
		}
		finally
		{
			isPreparing = false;
		}
	}

	private async Task<List<(string Text, string Plan)>> WriteAsync(AppHost host, bool duringIntroVideo)
	{
		return FixedPills();
	}

	private static List<(string Text, string Plan)> FixedPills()
	{
		return FixedRow.ToList();
	}

	public async Task<List<(string Text, string Plan)>> WriteSilentlyAsync(AppHost host, string fact)
	{
		RealStack real = host.Real;
		if (real == null)
		{
			return new List<(string, string)>();
		}
		notedPills = new List<(string, string)>();
		isWritingPills = true;
		try
		{
			await real.Companion.SubmitFactAsync(fact, pointsOnly: false, silent: true, 2000);
		}
		finally
		{
			isWritingPills = false;
		}
		List<(string, string)> result = notedPills;
		notedPills = new List<(string, string)>();
		return result;
	}

	public void TourWasSkipped(AppHost host)
	{
		isArmed = true;
		StartWritingAsync(host, duringIntroVideo: false, 500);
	}

	public void ShowFreshForDeveloper(AppHost host)
	{
		if (!isPreparing)
		{
			preparedPills = new List<(string, string)>();
			preparedAtSkip = false;
			isArmed = true;
			StartWritingAsync(host, duringIntroVideo: false, 300);
			ShowIfArmedAsync(host, 0.15);
		}
	}

	public async Task ShowIfArmedAsync(AppHost host, double afterDelaySeconds)
	{
		if (!isArmed)
		{
			return;
		}
		isArmed = false;
		long asked = Environment.TickCount64;
		try
		{
			while (isPreparing && Environment.TickCount64 - asked < 30000)
			{
				await Task.Delay(200);
			}
			await Task.Delay(TimeSpan.FromSeconds(Math.Max(0.15, afterDelaySeconds)));
			RealStack real = host.Real;
			if (real == null)
			{
				return;
			}
			List<(string, string)> list = preparedPills;
			preparedPills = new List<(string, string)>();
			string origin = ((list.Count == 0) ? "written_after_skip" : (preparedAtSkip ? "prepared_at_skip" : "prepared_during_video"));
			preparedAtSkip = false;
			if (list.Count == 0)
			{
				if (real.Companion.State != VoiceState.Idle)
				{
					ClickyAnalytics.Capture("onboarding_skip_pills_shown", new JsonObject
					{
						["count"] = 0,
						["reason"] = "user_talking"
					});
					return;
				}
				list = await WriteAsync(host, duringIntroVideo: false);
			}
			int? aboutProcessId = ForegroundAppInfo.CaptureUserApp()?.ProcessId;
			int num = ClickyTourJobCards.Shared.ShowScreenPills(list, aboutProcessId);
			ClickyAnalytics.Capture("onboarding_skip_pills_shown", new JsonObject
			{
				["count"] = num,
				["origin"] = origin,
				["wait_ms"] = Environment.TickCount64 - asked
			});
		}
		catch (Exception ex)
		{
			Log.Warn("skip pills", "not shown: " + ex.Message);
		}
	}

	private static async Task<List<string>> WhatWeKnowAsync(AppHost host)
	{
		List<string> lines = new List<string>();
		string accountFirstNameForTour = host.AccountFirstNameForTour;
		if (accountFirstNameForTour != null)
		{
			lines.Add("Their first name: " + accountFirstNameForTour);
		}
		try
		{
			ForegroundApp foregroundApp = await ForegroundAppInfo.CaptureUserAppAsync();
			if ((object)foregroundApp != null)
			{
				string browserUrl = foregroundApp.BrowserUrl;
				Uri result;
				string text = ((browserUrl != null && Uri.TryCreate(browserUrl.Contains("://") ? browserUrl : ("https://" + browserUrl), UriKind.Absolute, out result)) ? (" (on " + result.Host + ")") : "");
				lines.Add("The app in front: " + foregroundApp.AppName + text);
			}
		}
		catch (Exception ex)
		{
			Log.Warn("skip pills", "front app: " + ex.Message);
		}
		List<string> list = OpenAppNames();
		if (list.Count > 0)
		{
			lines.Add("Apps open now, newest first: " + string.Join(", ", list));
		}
		List<string> list2 = await Task.Run((Func<List<string>>)RecentlyUsedAppNames);
		if (list2.Count > 0)
		{
			lines.Add("Apps they used in the last 30 days, most recent first: " + string.Join(", ", list2));
		}
		RealStack real = host.Real;
		if (real != null)
		{
			string text2 = real.Core.Settings.Read((AppSettings s) => s.Onboarding.DiscoveryChannel);
			string text3 = real.Core.Settings.Read((AppSettings s) => s.Onboarding.DiscoveryChannelOther);
			string text4 = ((text2 == "other" && !string.IsNullOrWhiteSpace(text3)) ? text3 : text2?.Replace("_ad", " ad").Replace('_', ' '));
			if (!string.IsNullOrWhiteSpace(text4))
			{
				lines.Add("How they found HeyClicky: " + text4);
			}
			List<string> list3 = (from code in VoiceCatalog.PickedLanguages(real.Core.Settings.Read((AppSettings s) => s.VoiceLanguageCode))
				select VoiceCatalog.Language(code)?.Name).OfType<string>().ToList();
			if (list3.Count > 0)
			{
				lines.Add("Languages they picked for HeyClicky: " + string.Join(", ", list3));
			}
			lines.Add($"Their keys: hold {real.Core.Settings.Read((AppSettings s) => s.EffectiveHotkeys.PushToTalk.DisplayText)} to talk to you, hold {real.Core.Settings.Read((AppSettings s) => s.EffectiveHotkeys.Dictation.DisplayText)} to dictate into any app");
		}
		return lines;
	}

	private static List<string> OpenAppNames()
	{
		List<(string, DateTime)> list = new List<(string, DateTime)>();
		Process[] processes = Process.GetProcesses();
		foreach (Process process in processes)
		{
			try
			{
				if (process.Id == Environment.ProcessId || process.MainWindowHandle == 0)
				{
					continue;
				}
				string item = process.ProcessName;
				try
				{
					string text = process.MainModule?.FileVersionInfo.FileDescription;
					if (text != null && text.Length > 0)
					{
						item = text;
					}
				}
				catch
				{
				}
				DateTime item2 = DateTime.MinValue;
				try
				{
					item2 = process.StartTime;
				}
				catch
				{
				}
				list.Add((item, item2));
			}
			catch
			{
			}
			finally
			{
				process.Dispose();
			}
		}
		return (from app in list
			orderby app.Started descending
			select app.Name).Distinct().Take(25).ToList();
	}

	private static List<string> RecentlyUsedAppNames()
	{
		Dictionary<string, DateTime> dictionary = new Dictionary<string, DateTime>(StringComparer.OrdinalIgnoreCase);
		DateTime dateTime = DateTime.UtcNow.AddDays(-30.0);
		try
		{
			using RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\UserAssist");
			if (registryKey == null)
			{
				return new List<string>();
			}
			string[] subKeyNames = registryKey.GetSubKeyNames();
			foreach (string text in subKeyNames)
			{
				using RegistryKey registryKey2 = registryKey.OpenSubKey(text + "\\Count");
				if (registryKey2 == null)
				{
					continue;
				}
				string[] valueNames = registryKey2.GetValueNames();
				foreach (string text2 in valueNames)
				{
					if (!(registryKey2.GetValue(text2) is byte[] array) || array.Length < 68)
					{
						continue;
					}
					long num = BitConverter.ToInt64(array, 60);
					if (num <= 0)
					{
						continue;
					}
					DateTime dateTime2;
					try
					{
						dateTime2 = DateTime.FromFileTimeUtc(num);
					}
					catch (ArgumentOutOfRangeException)
					{
						continue;
					}
					if (dateTime2 < dateTime)
					{
						continue;
					}
					string path = Rot13(text2);
					string extension = Path.GetExtension(path);
					if (extension.Equals(".exe", StringComparison.OrdinalIgnoreCase) || extension.Equals(".lnk", StringComparison.OrdinalIgnoreCase))
					{
						string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(path);
						if (fileNameWithoutExtension.Length != 0 && !fileNameWithoutExtension.StartsWith("HeyClicky", StringComparison.OrdinalIgnoreCase) && !fileNameWithoutExtension.Contains("uninstall", StringComparison.OrdinalIgnoreCase) && (!dictionary.TryGetValue(fileNameWithoutExtension, out var value) || dateTime2 > value))
						{
							dictionary[fileNameWithoutExtension] = dateTime2;
						}
					}
				}
			}
		}
		catch (Exception ex2)
		{
			Log.Warn("skip pills", "recent apps: " + ex2.Message);
		}
		return (from app in dictionary
			orderby app.Value descending
			select app.Key).Take(30).ToList();
	}

	private static string Rot13(string text)
	{
		return new string(text.Select((char c) => (c < 'a' || c > 'z') ? ((c < 'A' || c > 'Z') ? c : ((char)(65 + (c - 65 + 13) % 26))) : ((char)(97 + (c - 97 + 13) % 26))).ToArray());
	}

	private static string Fact(bool duringIntroVideo, List<string> about)
	{
		string text = (duringIntroVideo ? "They're watching HeyClicky's intro video now. If they skip the welcome tour after it, they'll never see what you can do, so write the pills they'll get then." : "They just skipped the welcome tour, so they never saw what you can do.");
		string text2 = ((about.Count == 0) ? "" : ("\nWhat you can tell about them without asking:\n" + string.Join("\n", about.Select((string line) => "- " + line))));
		return "[App] " + text + text2 + "\nThis turn is silent: write no say() at all and draw nothing. Write only nextQuestions([[pill, plan], [pill, plan], [pill, plan], [pill, plan], [pill, plan], [pill, plan]]): six pills, one of each of these, in this order. They skipped the tour, so they have no idea what you can do, and this is your one chance to start a run of useful answers on their own screen. The people who stay and pay go fast: in their first 20 minutes they ask a dozen quick things in a row, mostly to understand, check or practice something on their screen, in their own language. So each pill is the first of a run, an action on whatever they're looking at when they tap (a tap takes a fresh look at the screen), right on any screen. Read the screen and the apps they used lately only to pick the language, never to say what is on it. Never claim anything about their situation: no pill or plan names their problem, bug, error, file, project, person, number or a window's words, and never offer to fix or debug one specific thing. 1. Explain: \"Explain what's on my screen\", drawn on their screen with a card. 2. Check or practice: \"Check my answer\" or \"Quiz me on this\" when the screen looks like study material or questions, else \"Test me on this one question at a time\". 3. Summarize: \"Say this in simple words\", the page, document or chat in front of them. 4. Walk through: \"Walk me through this step by step\", with arrows on the real app. 5. Draw it out: \"Draw this out for me\", a picture or 3D model of the idea on their screen. 6. Language: when their screen or system isn't English, \"Talk to me in <their language>\" (you'll answer in it from then on); when it is English, a background job that builds them a guide or cheat sheet to keep from what's on their screen, made from the web. Never drive their screen or offer to take over, and no live look-ups of prices, news or scores. Each plan answers in a short, clear way that leaves them one obvious next thing to ask, so they keep going. Every pill must be done on the first tap with nothing more from them: no question back, nothing they have to open, paste, upload, sign into or connect. Nothing is connected yet, so a job only uses the web and their computer. Every pill makes sense at a glance: plain, everyday words, no jargon, no \"I saw you use...\". 2 to 7 words each. Each plan says exactly how you'll answer it (what you'll draw, point at, look up or do; the tap is their yes to start a job, which still asks before it changes anything of theirs). Write the pills in the language their screen is in, else the language the system is set to.";
	}
}
