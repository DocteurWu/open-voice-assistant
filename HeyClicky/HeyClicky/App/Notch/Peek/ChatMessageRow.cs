using System;
using System.Collections.Generic;
using System.Numerics;
using HeyClicky.App.Design;
using HeyClicky.App.Home;
using HeyClicky.App.UI;
using HeyClicky.Core.Notch;
using Microsoft.UI.Composition;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Hosting;

namespace HeyClicky.App.Notch.Peek;

public sealed class ChatMessageRow : Grid
{
	private readonly bool outgoing;

	private readonly MessagesPalette look = MessagesPalette.Current;

	private readonly string frame;

	private readonly StackPanel? bubbleStack;

	private readonly List<string> texts = new List<string>();

	private bool lastOfRun;

	private FrameworkElement? typingSlot;

	private string? typingStatus;

	public static readonly SwiftSpring ArrivalSpring = new SwiftSpring(0.4, 0.86);

	public ChatMessageRow(ConversationMessage message, bool isLastOfRun, Action<string> openAttachment, ChatLiveTail? liveTail = null)
	{
		outgoing = message.IsUser;
		frame = Frame(message);
		lastOfRun = isLastOfRun;
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 3.0,
			HorizontalAlignment = (outgoing ? HorizontalAlignment.Right : HorizontalAlignment.Left),
			MaxWidth = 390.0
		};
		if (outgoing)
		{
			IReadOnlyList<string> attachmentPaths = message.AttachmentPaths;
			if (attachmentPaths != null && attachmentPaths.Count > 0)
			{
				ChatSentAttachments chatSentAttachments = new ChatSentAttachments(attachmentPaths, openAttachment)
				{
					HorizontalAlignment = HorizontalAlignment.Right
				};
				if (!message.BubbleIsOnlyAboutAttachments)
				{
					chatSentAttachments.Margin = new Thickness(0.0, 0.0, 0.0, 3.0);
				}
				stackPanel.Children.Add(chatSentAttachments);
			}
		}
		if (!message.BubbleIsOnlyAboutAttachments)
		{
			IReadOnlyList<string> bubbleTexts = message.BubbleTexts;
			StackPanel obj = new StackPanel
			{
				Spacing = 2.0,
				HorizontalAlignment = (outgoing ? HorizontalAlignment.Right : HorizontalAlignment.Left)
			};
			StackPanel stackPanel2 = obj;
			bubbleStack = obj;
			StackPanel stackPanel3 = stackPanel2;
			bool flag = (object)liveTail != null && !outgoing;
			for (int i = 0; i < bubbleTexts.Count; i++)
			{
				stackPanel3.Children.Add(ChatBubbles.Bubble(bubbleTexts[i], outgoing, isLastOfRun && !flag && i == bubbleTexts.Count - 1, look));
			}
			texts.AddRange(bubbleTexts);
			if (flag)
			{
				typingStatus = liveTail.StatusText;
				stackPanel3.Children.Add(typingSlot = TypingSlot(typingStatus));
			}
			stackPanel.Children.Add(stackPanel3);
		}
		string actionCaption = message.ActionCaption;
		if (actionCaption != null)
		{
			StackPanel stackPanel4 = new StackPanel
			{
				Spacing = 2.0,
				Margin = new Thickness(6.0, 0.0, 6.0, 0.0)
			};
			foreach (ChatActionCaption.Item item in ChatActionCaption.Items(actionCaption))
			{
				TextBlock textBlock = Icons.Glyph(ChatBubbles.Glyph(item.Symbol), 9.0, look.TertiaryText);
				textBlock.FontWeight = FontWeights.SemiBold;
				textBlock.Width = 11.0;
				textBlock.VerticalAlignment = VerticalAlignment.Top;
				textBlock.Margin = new Thickness(0.0, 2.0, 0.0, 0.0);
				TextBlock textBlock2 = Ui.Text(item.Text, 10.5, FontWeights.Normal, look.TertiaryText, TextAlignment.Left, 2);
				textBlock2.TextWrapping = TextWrapping.Wrap;
				stackPanel4.Children.Add(Ui.H(5.0, textBlock, textBlock2));
			}
			stackPanel.Children.Add(stackPanel4);
		}
		stackPanel.Margin = (outgoing ? new Thickness(56.0, 0.0, 0.0, 0.0) : new Thickness(0.0, 0.0, 56.0, 0.0));
		base.Children.Add(stackPanel);
	}

	private static string Frame(ConversationMessage m)
	{
		global::_003C_003Ey__InlineArray4<object> buffer = default(global::_003C_003Ey__InlineArray4<object>);
		global::_003CPrivateImplementationDetails_003E.InlineArrayElementRef<global::_003C_003Ey__InlineArray4<object>, object>(ref buffer, 0) = m.IsUser;
		global::_003CPrivateImplementationDetails_003E.InlineArrayElementRef<global::_003C_003Ey__InlineArray4<object>, object>(ref buffer, 1) = m.BubbleIsOnlyAboutAttachments;
		global::_003CPrivateImplementationDetails_003E.InlineArrayElementRef<global::_003C_003Ey__InlineArray4<object>, object>(ref buffer, 2) = m.ActionCaption;
		global::_003CPrivateImplementationDetails_003E.InlineArrayElementRef<global::_003C_003Ey__InlineArray4<object>, object>(ref buffer, 3) = string.Join("\u001e", m.AttachmentPaths ?? Array.Empty<string>());
		return string.Join("\u001f", global::_003CPrivateImplementationDetails_003E.InlineArrayAsReadOnlySpan<global::_003C_003Ey__InlineArray4<object>, object>(in buffer, 4));
	}

	public bool TryGrow(ConversationMessage message, bool isLastOfRun, ChatLiveTail? liveTail = null)
	{
		if ((object)bubbleStack == null || Frame(message) != frame)
		{
			return false;
		}
		if (outgoing)
		{
			liveTail = null;
		}
		IReadOnlyList<string> bubbleTexts = message.BubbleTexts;
		if (bubbleTexts.Count < texts.Count)
		{
			return false;
		}
		for (int i = 0; i < texts.Count; i++)
		{
			if (bubbleTexts[i] != texts[i])
			{
				return false;
			}
		}
		bool flag = (object)liveTail != null;
		if (texts.Count > 0)
		{
			int num = texts.Count - 1;
			bool num2 = lastOfRun && (object)typingSlot == null;
			bool flag2 = isLastOfRun && !flag && num == bubbleTexts.Count - 1;
			if (num2 != flag2)
			{
				bubbleStack.Children[num] = ChatBubbles.Bubble(texts[num], outgoing, flag2, look);
			}
		}
		for (int j = texts.Count; j < bubbleTexts.Count; j++)
		{
			FrameworkElement frameworkElement = ChatBubbles.Bubble(bubbleTexts[j], outgoing, isLastOfRun && !flag && j == bubbleTexts.Count - 1, look);
			FrameworkElement frameworkElement2 = typingSlot;
			if ((object)frameworkElement2 != null)
			{
				int index = bubbleStack.Children.IndexOf(frameworkElement2);
				bubbleStack.Children.RemoveAt(index);
				bubbleStack.Children.Insert(index, MorphFromTyping(frameworkElement2, frameworkElement));
				typingSlot = null;
			}
			else
			{
				bubbleStack.Children.Add(frameworkElement);
				GrowIn(frameworkElement);
			}
			texts.Add(bubbleTexts[j]);
		}
		if (flag && (object)typingSlot == null)
		{
			typingStatus = liveTail.StatusText;
			bubbleStack.Children.Add(typingSlot = TypingSlot(typingStatus));
			if (texts.Count > 0)
			{
				ArriveLate(typingSlot);
			}
		}
		else if (flag && (object)typingSlot != null && typingStatus != liveTail.StatusText)
		{
			typingStatus = liveTail.StatusText;
			int index2 = bubbleStack.Children.IndexOf(typingSlot);
			bubbleStack.Children[index2] = (typingSlot = TypingSlot(typingStatus));
		}
		else if (!flag && (object)typingSlot != null)
		{
			bubbleStack.Children.Remove(typingSlot);
			typingSlot = null;
		}
		lastOfRun = isLastOfRun;
		return true;
	}

	private FrameworkElement TypingSlot(string? status)
	{
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 4.0,
			HorizontalAlignment = HorizontalAlignment.Left,
			VerticalAlignment = VerticalAlignment.Top
		};
		stackPanel.Children.Add(ChatBubbles.TypingBubble());
		if (status != null)
		{
			TextBlock textBlock = Ui.Text(status, 10.5, FontWeights.Normal, look.TertiaryText, TextAlignment.Left, 1);
			textBlock.Margin = new Thickness(8.0, 0.0, 0.0, 0.0);
			stackPanel.Children.Add(textBlock);
		}
		return stackPanel;
	}

	private static FrameworkElement MorphFromTyping(FrameworkElement typing, FrameworkElement bubble)
	{
		Grid slot = new Grid
		{
			HorizontalAlignment = HorizontalAlignment.Left
		};
		slot.Children.Add(bubble);
		if (Anim.ReduceMotion || Anim.Instant)
		{
			return slot;
		}
		slot.Children.Add(typing);
		UIElement words = ((bubble is Grid grid && grid.Children.Count > 1) ? grid.Children[1] : null);
		if ((object)words != null)
		{
			words.Opacity = 0.0;
		}
		bubble.SizeChanged += Go;
		return slot;
		void Go(object sender, SizeChangedEventArgs e)
		{
			bubble.SizeChanged -= Go;
			Visual visual = ElementCompositionPreview.GetElementVisual(bubble);
			Compositor compositor = visual.Compositor;
			CompositionRoundedRectangleGeometry compositionRoundedRectangleGeometry = compositor.CreateRoundedRectangleGeometry();
			compositionRoundedRectangleGeometry.Offset = new Vector2(8f, 0f);
			compositionRoundedRectangleGeometry.Size = new Vector2(60f, 30f);
			compositionRoundedRectangleGeometry.CornerRadius = new Vector2(15f);
			visual.Clip = compositor.CreateGeometricClip(compositionRoundedRectangleGeometry);
			SwiftSpring arrivalSpring = ArrivalSpring;
			compositionRoundedRectangleGeometry.StartAnimation("Offset", arrivalSpring.Vector2(compositor, new Vector2(-12f, -4f)));
			compositionRoundedRectangleGeometry.StartAnimation("Size", arrivalSpring.Vector2(compositor, new Vector2((float)e.NewSize.Width + 24f, (float)e.NewSize.Height + 16f)));
			compositionRoundedRectangleGeometry.StartAnimation("CornerRadius", arrivalSpring.Vector2(compositor, new Vector2(17f)));
			if ((object)words != null)
			{
				Anim.Opacity(words, 1f, 0.2, null, 0.14);
			}
			Anim.Opacity(typing, 0f, 0.12);
			Once.After(arrivalSpring.SettleTime.TotalSeconds, delegate
			{
				visual.Clip = null;
				slot.Children.Remove(typing);
			});
		}
	}

	private void ArriveLate(FrameworkElement typing)
	{
		if (!Anim.ReduceMotion && !Anim.Instant)
		{
			typing.Opacity = 0.0;
			typing.SizeChanged += Go;
		}
		void Go(object sender, SizeChangedEventArgs e)
		{
			typing.SizeChanged -= Go;
			Once.After(0.16, delegate
			{
				if ((object)typingSlot == typing)
				{
					Anim.ScaleUpFrom(typing, 0.6f, ArrivalSpring, new Vector3(8f, 30f, 0f));
					Anim.OpacitySpring(typing, 1f, ArrivalSpring);
				}
			});
		}
	}

	private void GrowIn(FrameworkElement bubble)
	{
		if (!Anim.ReduceMotion)
		{
			bubble.Opacity = 0.0;
			bubble.SizeChanged += Go;
		}
		void Go(object sender, SizeChangedEventArgs e)
		{
			bubble.SizeChanged -= Go;
			SwiftSpring spring = new SwiftSpring(0.34, 0.86);
			Anim.ScaleUpFrom(bubble, 0.92f, spring, new Vector3(outgoing ? ((float)e.NewSize.Width) : 0f, (float)e.NewSize.Height, 0f));
			Anim.OpacitySpring(bubble, 1f, spring);
		}
	}
}
