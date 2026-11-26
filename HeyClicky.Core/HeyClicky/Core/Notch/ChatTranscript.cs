using System;
using System.Collections.Generic;
using System.Linq;
using HeyClicky.Contracts;

namespace HeyClicky.Core.Notch;

public static class ChatTranscript
{
	private abstract record TimelineItem
	{
		public sealed record Msg(ConversationMessage Value) : TimelineItem()
		{
			public override DateTimeOffset Date => Value.CreatedAt;
		}

		public sealed record Hand(ChatHandOff Entry) : TimelineItem()
		{
			public override DateTimeOffset Date => Entry.CreatedAt;
		}

		public abstract DateTimeOffset Date { get; }
	}

	public static readonly TimeSpan SeparatorGap = TimeSpan.FromHours(1);

	public static readonly TimeSpan TypingLifetime = TimeSpan.FromSeconds(90L);

	public const int RowPageSize = 40;

	private static readonly TimeSpan StartTurnSaveWindow = TimeSpan.FromMinutes(3L);

	private static readonly TimeSpan SentFromWindowMatch = TimeSpan.FromSeconds(5L);

	public static ChatLiveReply? LiveReply(bool rendersInChat, bool inProgress, string rawText, string? customStatus, string liveReplyId, DateTimeOffset now)
	{
		if (!rendersInChat || !inProgress)
		{
			return null;
		}
		List<string> list = ConversationMessage.BubbleSegmentsFrom(rawText);
		if (!rawText.EndsWith("\n\n", StringComparison.Ordinal) && list.Count > 0)
		{
			list.RemoveAt(list.Count - 1);
		}
		if (list.Count == 0)
		{
			string text = customStatus?.Trim();
			return new ChatLiveReply.Thinking(string.IsNullOrEmpty(text) ? null : text, liveReplyId);
		}
		return new ChatLiveReply.Streaming(new ConversationMessage
		{
			Id = liveReplyId,
			Role = "assistant",
			Content = string.Join(" ", list),
			Source = "text",
			CreatedAt = now,
			BubbleSegments = list
		});
	}

	private static List<TimelineItem> Timeline(IReadOnlyList<ConversationMessage> messages, IReadOnlyList<ChatHandOff> handOffs)
	{
		Dictionary<int, List<ChatHandOff>> insertionsAfterIndex = new Dictionary<int, List<ChatHandOff>>();
		List<ChatHandOff> list = new List<ChatHandOff>();
		List<ConversationMessage> list2 = messages.Where((ConversationMessage m) => !m.IsPending).ToList();
		foreach (ChatHandOff entry in handOffs)
		{
			int num = list2.FindIndex((ConversationMessage m) => m.CreatedAt >= entry.CreatedAt.AddSeconds(-1.0));
			if (num < 0)
			{
				list.Add(entry);
				continue;
			}
			bool flag = list2[num].CreatedAt - entry.CreatedAt <= StartTurnSaveWindow;
			ChatHandOffKind kind = entry.Kind;
			if ((kind == ChatHandOffKind.Started || kind == ChatHandOffKind.Text) && flag)
			{
				int num2 = num;
				if (list2[num2].IsUser && num2 + 1 < list2.Count && !list2[num2 + 1].IsUser)
				{
					num2++;
				}
				for (; num2 + 1 < list2.Count && !list2[num2 + 1].IsUser && (list2[num2 + 1].CreatedAt - list2[num2].CreatedAt).TotalSeconds < 5.0; num2++)
				{
				}
				Insert(num2, entry);
			}
			else
			{
				Insert((num == 0) ? (-1) : (num - 1), entry);
			}
		}
		List<TimelineItem> list3 = new List<TimelineItem>(EventsAfter(-1));
		for (int num3 = 0; num3 < list2.Count; num3++)
		{
			list3.Add(new TimelineItem.Msg(list2[num3]));
			list3.AddRange(EventsAfter(num3));
		}
		List<TimelineItem> source = messages.Where((ConversationMessage m) => m.IsPending).Select((Func<ConversationMessage, TimelineItem>)((ConversationMessage m) => new TimelineItem.Msg(m))).Concat(list.Select((ChatHandOff e) => new TimelineItem.Hand(e)))
			.ToList();
		list3.AddRange(from p in source.Select((TimelineItem item, int order) => (item: item, order: order))
			orderby p.item.Date, p.order
			select p.item);
		return list3;
		IEnumerable<TimelineItem> EventsAfter(int index)
		{
			if (!insertionsAfterIndex.TryGetValue(index, out List<ChatHandOff> value))
			{
				return Array.Empty<TimelineItem>();
			}
			return ((IEnumerable<(ChatHandOff, int)>)(from p in value.Select((ChatHandOff e, int order) => (e: e, order: order))
				orderby p.e.CreatedAt, p.order
				select p)).Select((Func<(ChatHandOff, int), TimelineItem>)(((ChatHandOff e, int order) p) => new TimelineItem.Hand(p.e)));
		}
		void Insert(int at, ChatHandOff item)
		{
			if (!insertionsAfterIndex.TryGetValue(at, out List<ChatHandOff> value))
			{
				value = (insertionsAfterIndex[at] = new List<ChatHandOff>());
			}
			value.Add(item);
		}
	}

	public static List<ChatRow> Rows(IReadOnlyList<ConversationMessage> messages, IReadOnlyList<ChatHandOff> handOffs, ChatLiveReply? liveReply, DateTimeOffset? lastAnswerEndedAt, DateTimeOffset now, string? waitingReplyId = null)
	{
		List<ConversationMessage> list = messages.Where(delegate(ConversationMessage m)
		{
			if (m.BubbleText.Length <= 0 && m.ActionCaption == null)
			{
				IReadOnlyList<string> attachmentPaths = m.AttachmentPaths;
				if (attachmentPaths != null)
				{
					return attachmentPaths.Count > 0;
				}
				return false;
			}
			return true;
		}).ToList();
		List<TimelineItem> list2 = Timeline(list, handOffs.Where((ChatHandOff h) => !h.IsSentFromWindow).ToList());
		List<ChatRow> list3 = new List<ChatRow>();
		DateTimeOffset? dateTimeOffset = null;
		for (int num = 0; num < list2.Count; num++)
		{
			TimelineItem timelineItem = list2[num];
			int num2;
			if (dateTimeOffset.HasValue)
			{
				DateTimeOffset valueOrDefault = dateTimeOffset.GetValueOrDefault();
				num2 = ((timelineItem.Date - valueOrDefault > SeparatorGap) ? 1 : 0);
			}
			else
			{
				num2 = 1;
			}
			bool flag = (byte)num2 != 0;
			if (flag)
			{
				list3.Add(new ChatRow.Separator(timelineItem.Date));
			}
			DateTimeOffset value;
			if (dateTimeOffset.HasValue)
			{
				DateTimeOffset valueOrDefault2 = dateTimeOffset.GetValueOrDefault();
				if (valueOrDefault2 > timelineItem.Date)
				{
					value = valueOrDefault2;
					goto IL_00f0;
				}
			}
			value = timelineItem.Date;
			goto IL_00f0;
			IL_00f0:
			dateTimeOffset = value;
			if (!(timelineItem is TimelineItem.Hand hand))
			{
				if (timelineItem is TimelineItem.Msg msg)
				{
					ConversationMessage value2 = msg.Value;
					ConversationMessage conversationMessage = ((num + 1 < list2.Count && list2[num + 1] is TimelineItem.Msg msg2) ? msg2.Value : null);
					ConversationMessage conversationMessage2 = ((num > 0 && list2[num - 1] is TimelineItem.Msg msg3) ? msg3.Value : null);
					bool flag2 = (object)conversationMessage == null || conversationMessage.CreatedAt - value2.CreatedAt > SeparatorGap;
					bool isLastOfRun = (object)conversationMessage == null || conversationMessage.IsUser != value2.IsUser || flag2;
					bool isFirstOfRun = (object)conversationMessage2 == null || conversationMessage2.IsUser != value2.IsUser || flag;
					list3.Add(new ChatRow.Message(value2, isLastOfRun, isFirstOfRun));
				}
			}
			else
			{
				list3.Add(new ChatRow.HandOff(hand.Entry));
			}
		}
		(ConversationMessage, ChatLiveTail)? tuple;
		if (!(liveReply is ChatLiveReply.Thinking thinking))
		{
			if (!(liveReply is ChatLiveReply.Streaming streaming))
			{
				if ((object)liveReply == null)
				{
					ConversationMessage conversationMessage3 = list.LastOrDefault();
					if ((object)conversationMessage3 != null && conversationMessage3.IsPending && conversationMessage3.IsUser && now - conversationMessage3.CreatedAt < TypingLifetime)
					{
						if (lastAnswerEndedAt.HasValue)
						{
							DateTimeOffset valueOrDefault3 = lastAnswerEndedAt.GetValueOrDefault();
							if (!(conversationMessage3.CreatedAt > valueOrDefault3))
							{
								goto IL_02ff;
							}
						}
						tuple = (Placeholder(waitingReplyId ?? "typing", now), new ChatLiveTail(null));
						goto IL_030b;
					}
				}
				goto IL_02ff;
			}
			tuple = (streaming.Message, new ChatLiveTail(null));
		}
		else
		{
			tuple = (Placeholder(thinking.ReplyId, now), new ChatLiveTail(thinking.Status));
		}
		goto IL_030b;
		IL_03e4:
		InsertSentStatus(list3, now, handOffs);
		return list3;
		IL_02ff:
		tuple = null;
		goto IL_030b;
		IL_03c8:
		(ConversationMessage, ChatLiveTail) valueOrDefault4;
		bool isFirstOfRun2;
		list3.Add(new ChatRow.Message(valueOrDefault4.Item1, IsLastOfRun: true, isFirstOfRun2, valueOrDefault4.Item2));
		goto IL_03e4;
		IL_030b:
		(ConversationMessage, ChatLiveTail)? tuple2 = tuple;
		if (tuple2.HasValue)
		{
			valueOrDefault4 = tuple2.GetValueOrDefault();
			isFirstOfRun2 = true;
			if (dateTimeOffset.HasValue)
			{
				DateTimeOffset valueOrDefault5 = dateTimeOffset.GetValueOrDefault();
				if (valueOrDefault4.Item1.CreatedAt - valueOrDefault5 > SeparatorGap)
				{
					list3.Add(new ChatRow.Separator(valueOrDefault4.Item1.CreatedAt));
					goto IL_03c8;
				}
			}
			if (list3.Count > 0)
			{
				if (list3[list3.Count - 1] is ChatRow.Message message)
				{
					ConversationMessage value3 = message.Value;
					if ((object)value3 != null && !value3.IsUser)
					{
						list3[list3.Count - 1] = message with
						{
							IsLastOfRun = false
						};
						isFirstOfRun2 = false;
					}
				}
			}
			goto IL_03c8;
		}
		goto IL_03e4;
	}

	private static ConversationMessage Placeholder(string id, DateTimeOffset now)
	{
		return new ConversationMessage
		{
			Id = id,
			Role = "assistant",
			Content = "",
			Source = "text",
			CreatedAt = now
		};
	}

	private static void InsertSentStatus(List<ChatRow> rows, DateTimeOffset now, IReadOnlyList<ChatHandOff> handOffs)
	{
		for (int num = rows.Count - 1; num >= 0; num--)
		{
			ChatRow chatRow = rows[num];
			ChatRow.Message sentTo = chatRow as ChatRow.Message;
			if ((object)sentTo != null)
			{
				ConversationMessage value = sentTo.Value;
				if ((object)value != null)
				{
					string sentToAgentName = value.SentToAgentName;
					if (sentToAgentName != null)
					{
						ChatHandOff start = (from h in handOffs
							where h.IsSentFromWindow && (h.CreatedAt - sentTo.Value.CreatedAt).Duration() < SentFromWindowMatch
							orderby (h.CreatedAt - sentTo.Value.CreatedAt).Duration()
							select h).FirstOrDefault();
						if ((object)start != null && handOffs.LastOrDefault((ChatHandOff h) => h.TargetKey == start.TargetKey)?.Id == start.Id)
						{
							rows.Insert(num + 1, new ChatRow.LiveWork(start, "sent-to-live-" + sentTo.Value.RowId));
						}
						rows.Insert(num + 1, new ChatRow.SentStatus(Strings.Notch.SentTo(sentToAgentName), "sent-to-" + sentTo.Value.RowId));
					}
				}
			}
		}
		int num2 = rows.FindLastIndex(delegate(ChatRow r)
		{
			if (r is ChatRow.Message message2)
			{
				ConversationMessage value2 = message2.Value;
				if ((object)value2 != null)
				{
					return value2.IsUser;
				}
			}
			return false;
		});
		if (num2 < 0 || !(rows[num2] is ChatRow.Message message) || message.Value.SentToAgentName != null || now - message.Value.CreatedAt >= TimeSpan.FromDays(1))
		{
			return;
		}
		bool flag = rows.Skip(num2 + 1).Any(delegate(ChatRow r)
		{
			if (r is ChatRow.Message message2)
			{
				return !message2.Value.IsUser;
			}
			return r is ChatRow.HandOff;
		});
		rows.Insert(num2 + 1, new ChatRow.SentStatus(flag ? Strings.Notch.Read : Strings.Notch.Delivered));
	}
}
