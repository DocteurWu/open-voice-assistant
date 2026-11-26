using System;
using System.Collections.Generic;
using System.Linq;
using HeyClicky.Contracts;

namespace HeyClicky.Core.Notch;

public static class ChatActionCaption
{
	public sealed record Item(string Symbol, string Text);

	public static List<Item> Items(string caption)
	{
		List<string> list = new List<string>();
		string text = null;
		string[] array = caption.Split("; ");
		for (int i = 0; i < array.Length; i++)
		{
			string text2 = array[i].Trim();
			if (text2.StartsWith("called ", StringComparison.Ordinal))
			{
				string text3 = text2;
				int length = "called ".Length;
				list.AddRange(from t in text3.Substring(length, text3.Length - length).Split(", ")
					select t.Trim() into t
					where t.Length > 0
					select t);
			}
			else if (text2.StartsWith("sources: ", StringComparison.Ordinal))
			{
				string text3 = text2;
				int length = "sources: ".Length;
				text = text3.Substring(length, text3.Length - length);
			}
		}
		List<Item> list2 = new List<Item>();
		bool flag = false;
		foreach (string item2 in list)
		{
			Item item = ItemForTool(item2);
			if (item2 == "web_search" && text != null)
			{
				item = item with
				{
					Text = item.Text + Strings.Notch.SourcesSources(text)
				};
				flag = true;
			}
			if (!list2.Any((Item item2) => item2.Text == item.Text))
			{
				list2.Add(item);
			}
		}
		if (text != null && !flag)
		{
			list2.Add(new Item("link", Strings.Notch.Sources + text));
		}
		return list2;
	}

	private static Item ItemForTool(string tool)
	{
		switch (tool)
		{
		case "web_search":
			return new Item("magnifyingglass", Strings.Notch.SearchedTheWeb);
		case "recall":
			return new Item("clock.arrow.circlepath", Strings.Notch.LookedBackThroughEarlier);
		case "save_memory":
			return new Item("bookmark.fill", Strings.Notch.SavedToMemory);
		case "forget_memory":
			return new Item("eraser", Strings.Notch.ForgotIt);
		case "open_url":
			return new Item("safari", Strings.Notch.OpenedAPage);
		case "play_on_spotify":
			return new Item("play.circle.fill", Strings.Notch.PlayedItOnSpotify);
		case "copy_to_clipboard":
			return new Item("doc.on.clipboard", Strings.Dictation.CopiedToYourClipboard);
		case "insert_text":
			return new Item("keyboard", Strings.Notch.TypedItIn);
		case "sessions_spawn":
			return new Item("paperplane.fill", Strings.Notch.StartedABackgroundJob);
		case "sessions_send":
			return new Item("arrowshape.turn.up.right.fill", Strings.Notch.SentItToA);
		case "sessions_interrupt":
			return new Item("stop.circle", Strings.Notch.StoppedABackgroundJob);
		case "sessions_answer_request":
			return new Item("checkmark.bubble", Strings.Notch.AnsweredABackgroundJob);
		case "sessions_yield":
			return new Item("hourglass", Strings.Notch.WaitedOnABackground);
		case "routines":
			return new Item("repeat", Strings.Notch.UpdatedYourRoutines);
		case "clicky_memory":
		case "session_status":
			return new Item("person.text.rectangle", Strings.Notch.CheckedOnABackground);
		case "clicky_artifacts":
			return new Item("doc.on.doc", Strings.Notch.LookedAtABackground);
		case "open_artifact":
			return new Item("doc.text", Strings.Notch.OpenedAFile);
		case "reveal_artifact":
			return new Item("folder", Strings.Notch.ShowedAFileInExplorer);
		case "open_agent_dashboard":
			return new Item("house", Strings.Notch.OpenedHome);
		case "shell_exec":
		case "exec_command":
			return new Item("terminal", Strings.Notch.RanAQuickCommand);
		case "file_list":
			return new Item("folder", Strings.Notch.LookedThroughYourFiles);
		case "file_read":
			return new Item("doc.text.magnifyingglass", Strings.Notch.ReadAFile);
		case "capture_screen":
			return new Item("camera.viewfinder", Strings.Notch.LookedAtYourScreen);
		case "google_calendar_find_events":
			return new Item("calendar", Strings.Notch.CheckedYourCalendar);
		case "google_calendar_create_event":
			return new Item("calendar.badge.plus", Strings.Notch.AddedItToYour);
		case "save_drawing":
			return new Item("square.and.arrow.down", Strings.Notch.SavedTheDrawing);
		case "send_to_higher_model":
			return new Item("brain", Strings.Notch.ThoughtItThrough);
		case "view_image":
			return new Item("photo", Strings.Notch.LookedAtAnImage);
		case "skip_onboarding_interview":
			return new Item("forward", Strings.Notch.SkippedTheInterview);
		default:
			if (tool == "mcp" || tool.StartsWith("connected_apps", StringComparison.Ordinal) || tool.StartsWith("COMPOSIO", StringComparison.Ordinal))
			{
				return new Item("tray.full", Strings.Notch.ReadYourApps);
			}
			return new Item("wrench.and.screwdriver", Strings.Notch.Used(tool.Replace('_', ' ')));
		}
	}
}
