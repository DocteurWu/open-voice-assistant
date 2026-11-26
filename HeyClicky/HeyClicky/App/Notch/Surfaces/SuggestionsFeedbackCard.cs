using System;
using System.Numerics;
using HeyClicky.App.Design;
using HeyClicky.App.UI;
using HeyClicky.Contracts;
using HeyClicky.Core.Proactive;
using Microsoft.UI;
using Microsoft.UI.Composition;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Windows.System;

namespace HeyClicky.App.Notch.Surfaces;

public sealed class SuggestionsFeedbackCard : Grid
{
	public sealed record Actions(Action<SuggestionsFeedbackRating> Rate, Func<string, bool> Send, INotchHost Host);

	private readonly Actions? actions;

	private TextBox? field;

	private GelButton? send;

	private Grid? slot;

	private FrameworkElement? hint;

	private FrameworkElement? pill;

	private ActivitySurface? pillStrip;

	private bool listening;

	public bool FieldHasFocus
	{
		get
		{
			if ((object)field != null)
			{
				return field.FocusState != FocusState.Unfocused;
			}
			return false;
		}
	}

	private bool HasDraft => !string.IsNullOrWhiteSpace(field?.Text);

	private SuggestionsFeedbackCard(Actions? actions)
	{
		this.actions = actions;
	}

	public static SuggestionsFeedbackCard Step(SuggestionsFeedbackStep step, SuggestionsFeedbackRating? rating, string keysText, Actions? actions)
	{
		SuggestionsFeedbackCard suggestionsFeedbackCard = new SuggestionsFeedbackCard(actions)
		{
			VerticalAlignment = VerticalAlignment.Top
		};
		UIElementCollection children = suggestionsFeedbackCard.Children;
		children.Add(step switch
		{
			SuggestionsFeedbackStep.Rating => suggestionsFeedbackCard.RatingStep(), 
			SuggestionsFeedbackStep.Tell => suggestionsFeedbackCard.TellStep(keysText), 
			_ => suggestionsFeedbackCard.ThanksStep(rating), 
		});
		return suggestionsFeedbackCard;
	}

	private FrameworkElement RatingStep()
	{
		TextBlock item = Ui.Text(Strings.Notch.HowWereYourSuggestions, 15.0, FontWeights.SemiBold, Colors.White, TextAlignment.Center, 0, wrap: true);
		StackPanel stackPanel = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Spacing = 8.0,
			HorizontalAlignment = HorizontalAlignment.Center
		};
		(string, SuggestionsFeedbackRating)[] array = new(string, SuggestionsFeedbackRating)[3]
		{
			(Strings.Notch.ILikedThem, SuggestionsFeedbackRating.Liked),
			(Strings.Notch.TheyWereOkay, SuggestionsFeedbackRating.Okay),
			(Strings.Notch.Terrible, SuggestionsFeedbackRating.Terrible)
		};
		for (int i = 0; i < array.Length; i++)
		{
			(string, SuggestionsFeedbackRating) tuple = array[i];
			string item2 = tuple.Item1;
			SuggestionsFeedbackRating rating = tuple.Item2;
			GelButton gelButton = new GelButton(item2, GelAppearance.SecondaryWhite, GelButton.Sizing.Normal, 100.0);
			gelButton.Click += delegate
			{
				actions?.Rate(rating);
			};
			stackPanel.Children.Add(gelButton);
		}
		return new StackPanel
		{
			Spacing = 14.0,
			HorizontalAlignment = HorizontalAlignment.Stretch,
			Children = 
			{
				(UIElement)item,
				(UIElement)stackPanel
			}
		};
	}

	private FrameworkElement TellStep(string keysText)
	{
		TextBlock item = Ui.Text(Strings.Notch.WhatCouldHaveBeen, 15.0, FontWeights.SemiBold, Colors.White, TextAlignment.Center, 0, wrap: true);
		TextBlock item2 = Ui.Text(Strings.Notch.TellMeAndIll, 12.0, FontWeights.Normal, DS.White(0.62), TextAlignment.Center, 0, wrap: true);
		StackPanel item3 = new StackPanel
		{
			Spacing = 4.0,
			HorizontalAlignment = HorizontalAlignment.Stretch,
			Children = 
			{
				(UIElement)item,
				(UIElement)item2
			}
		};
		field = new TextBox
		{
			PlaceholderText = Strings.Notch.TypeItHere,
			FontSize = 13.0,
			FontFamily = DS.Fonts.For(13.0),
			Height = 34.0,
			MinHeight = 34.0,
			Padding = new Thickness(12.0, 7.0, 12.0, 0.0),
			CornerRadius = new CornerRadius(10.0),
			BorderThickness = new Thickness(1.0),
			IsTextScaleFactorEnabled = false,
			IsSpellCheckEnabled = true,
			VerticalContentAlignment = VerticalAlignment.Center,
			Foreground = Ui.Brush(Colors.White)
		};
		ResourceDictionary resources = field.Resources;
		string[] array = new string[3] { "TextControlBackground", "TextControlBackgroundPointerOver", "TextControlBackgroundFocused" };
		foreach (string key in array)
		{
			resources[key] = Ui.Brush(DS.Rgb(0.17, 0.17, 0.17));
		}
		array = new string[2] { "TextControlBorderBrush", "TextControlBorderBrushPointerOver" };
		foreach (string key2 in array)
		{
			resources[key2] = Ui.Brush(DS.White(0.14));
		}
		resources["TextControlBorderBrushFocused"] = Ui.Brush(DS.Hex(8370431u));
		resources["TextControlBorderThemeThicknessFocused"] = new Thickness(1.5);
		array = new string[3] { "TextControlForeground", "TextControlForegroundPointerOver", "TextControlForegroundFocused" };
		foreach (string key3 in array)
		{
			resources[key3] = Ui.Brush(Colors.White);
		}
		object obj = (resources["TextControlPlaceholderForegroundFocused"] = Ui.Brush(DS.White(0.38)));
		object value = (resources["TextControlPlaceholderForegroundPointerOver"] = obj);
		resources["TextControlPlaceholderForeground"] = value;
		field.AddHandler(UIElement.PointerPressedEvent, (PointerEventHandler)delegate
		{
			actions?.Host.RequestKeyboard();
			field.Focus(FocusState.Pointer);
		}, handledEventsToo: true);
		field.KeyDown += delegate(object _, KeyRoutedEventArgs e)
		{
			if (e.Key == VirtualKey.Enter)
			{
				e.Handled = true;
				if (HasDraft)
				{
					Send();
				}
			}
		};
		string title = Strings.Common.Send;
		double? minimumHeight = 34.0;
		send = new GelButton(title, GelAppearance.PrimaryBlue, GelButton.Sizing.Compact, 15.0, null, null, minimumHeight)
		{
			Visibility = Visibility.Collapsed,
			VerticalAlignment = VerticalAlignment.Center
		};
		send.Click += Send;
		field.TextChanged += delegate
		{
			ShowSend(HasDraft);
		};
		Grid grid = new Grid
		{
			ColumnSpacing = 8.0
		};
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, GridUnitType.Star)
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		grid.Children.Add(field);
		Grid.SetColumn(send, 1);
		grid.Children.Add(send);
		TextBlock t = Ui.Text(Strings.Notch.OrHoldKeysAnd(keysText), 11.5, FontWeights.Medium, DS.White(0.5), TextAlignment.Center, 1);
		hint = Ui.Shrink(t, HorizontalAlignment.Center, 0.8);
		hint.VerticalAlignment = VerticalAlignment.Center;
		slot = new Grid
		{
			Height = 24.0,
			Children = { (UIElement)hint }
		};
		return new StackPanel
		{
			Spacing = 10.0,
			HorizontalAlignment = HorizontalAlignment.Stretch,
			Children = 
			{
				(UIElement)item3,
				(UIElement)grid,
				(UIElement)slot
			}
		};
	}

	private void Send()
	{
		if ((object)field != null && (object)actions != null && HasDraft && actions.Send(field.Text))
		{
			field.Text = "";
		}
	}

	private void ShowSend(bool shows)
	{
		if ((object)send == null || send.Visibility == Visibility.Visible == shows)
		{
			return;
		}
		SwiftSpring spring = new SwiftSpring(0.25, 0.8);
		if (shows)
		{
			send.Visibility = Visibility.Visible;
			if (!Anim.Instant && !Anim.ReduceMotion)
			{
				send.Opacity = 0.0;
				send.SizeChanged += CenterSend;
				Anim.ScaleUpFrom(send, 0.8f, spring);
				Anim.OpacitySpring(send, 1f, spring);
			}
		}
		else
		{
			send.Visibility = Visibility.Collapsed;
		}
	}

	private void CenterSend(object sender, SizeChangedEventArgs e)
	{
		if ((object)send != null)
		{
			send.CenterPoint = new Vector3((float)e.NewSize.Width / 2f, (float)e.NewSize.Height / 2f, 0f);
			send.SizeChanged -= CenterSend;
		}
	}

	public void SetListening(bool isListening, bool animated = true)
	{
		if ((object)slot == null || (object)actions == null || (isListening == listening && ((object)pill != null || !isListening)))
		{
			return;
		}
		listening = isListening;
		SwiftSpring spring = new SwiftSpring(0.32, 0.82);
		bool flag = animated && !Anim.Instant;
		if (isListening)
		{
			if ((object)pill == null)
			{
				INotchHost host = actions.Host;
				pillStrip = new ActivitySurface(ActivityPhase.Listening, "", recording: false, () => DS.CursorColor(host.Services.Settings.CursorColorHex), 12.0, Strings.Agents.ListeningLetGoTo);
				pillStrip.AttachAsPill(host.Services);
				double num = 24.0;
				Grid grid = new Grid
				{
					Height = num,
					Background = Ui.Brush(Colors.Black),
					CornerRadius = new CornerRadius(num / 2.0),
					Children = 
					{
						(UIElement)pillStrip.View,
						(UIElement)new Border
						{
							BorderBrush = Ui.Brush(DS.White(0.14)),
							BorderThickness = new Thickness(1.0),
							CornerRadius = new CornerRadius(num / 2.0),
							IsHitTestVisible = false
						}
					}
				};
				Ui.ClipRounded(grid, num / 2.0);
				Grid capsule = new Grid
				{
					HorizontalAlignment = HorizontalAlignment.Center,
					VerticalAlignment = VerticalAlignment.Center,
					Children = { (UIElement)grid }
				};
				pill = capsule;
				capsule.SizeChanged += delegate(object _, SizeChangedEventArgs sizeChange)
				{
					capsule.CenterPoint = new Vector3((float)sizeChange.NewSize.Width / 2f, (float)sizeChange.NewSize.Height / 2f, 0f);
				};
				slot.Children.Add(capsule);
			}
			if (!flag)
			{
				pill.Scale = new Vector3(0.86f, 0.86f, 1f);
				pill.Opacity = 1.0;
			}
			else if (Anim.ReduceMotion)
			{
				pill.Scale = new Vector3(0.86f, 0.86f, 1f);
				pill.Opacity = 0.0;
				Fade(pill, 1f);
			}
			else
			{
				pill.Opacity = 0.0;
				pill.Scale = new Vector3(0.688f, 0.688f, 1f);
				Anim.ScaleSpring(pill, 0.86f, spring);
				Fade(pill, 1f);
			}
			if ((object)hint != null)
			{
				if (flag)
				{
					Fade(hint, 0f);
				}
				else
				{
					hint.Opacity = 0.0;
				}
			}
			return;
		}
		if ((object)hint != null)
		{
			if (flag)
			{
				Fade(hint, 1f);
			}
			else
			{
				hint.Opacity = 1.0;
			}
		}
		FrameworkElement leaving = pill;
		if ((object)leaving == null)
		{
			return;
		}
		pill = null;
		pillStrip?.DetachPill();
		pillStrip = null;
		if (!flag)
		{
			slot.Children.Remove(leaving);
			return;
		}
		if (!Anim.ReduceMotion)
		{
			Anim.ScaleSpring(leaving, 0.688f, spring);
		}
		Fade(leaving, 0f);
		Microsoft.UI.Dispatching.DispatcherQueueTimer removalTimer = base.DispatcherQueue.CreateTimer().Rooted();
		removalTimer.Interval = TimeSpan.FromSeconds(Anim.ReduceMotion ? 0.2 : 0.45);
		removalTimer.IsRepeating = false;
		removalTimer.Tick += delegate
		{
			removalTimer.Stop();
			slot?.Children.Remove(leaving);
		};
		removalTimer.Start();
		void Fade(UIElement element, float to)
		{
			if (Anim.ReduceMotion)
			{
				FadeExactly(element, to, 0.15);
			}
			else
			{
				Anim.OpacitySpring(element, to, spring);
			}
		}
	}

	private static void FadeExactly(UIElement element, float to, double seconds)
	{
		Compositor compositor = Ui.Compositor;
		ScalarKeyFrameAnimation scalarKeyFrameAnimation = compositor.CreateScalarKeyFrameAnimation();
		scalarKeyFrameAnimation.InsertKeyFrame(1f, to, Easing.EaseOut(compositor));
		scalarKeyFrameAnimation.Duration = TimeSpan.FromSeconds(seconds);
		scalarKeyFrameAnimation.Target = "Opacity";
		element.StartAnimation(scalarKeyFrameAnimation);
	}

	public void Detach()
	{
		pillStrip?.DetachPill();
	}

	private FrameworkElement ThanksStep(SuggestionsFeedbackRating? rating)
	{
		bool num = rating == SuggestionsFeedbackRating.Liked;
		SuggestionsFeedbackSuccessBadge item = new SuggestionsFeedbackSuccessBadge((!num) ? SuggestionsFeedbackSuccessBadge.Glyph.Chat : SuggestionsFeedbackSuccessBadge.Glyph.Star, (object)actions != null)
		{
			HorizontalAlignment = HorizontalAlignment.Center
		};
		TextBlock textBlock = Ui.Text(num ? Strings.Notch.ThankYouMoreLike : Strings.Notch.ThankYouIllUse, 14.0, FontWeights.SemiBold, Colors.White, TextAlignment.Center, 0, wrap: true);
		if ((object)actions != null && !Anim.Instant && !Anim.ReduceMotion)
		{
			textBlock.Opacity = 0.0;
			textBlock.Translation = new Vector3(0f, 6f, 0f);
			Compositor compositor = Ui.Compositor;
			CubicBezierEasingFunction easingFunction = Easing.EaseOut(compositor);
			double value = 0.67;
			ScalarKeyFrameAnimation scalarKeyFrameAnimation = compositor.CreateScalarKeyFrameAnimation();
			scalarKeyFrameAnimation.InsertKeyFrame(1f, 1f, easingFunction);
			scalarKeyFrameAnimation.Duration = TimeSpan.FromSeconds(0.3);
			scalarKeyFrameAnimation.DelayTime = TimeSpan.FromSeconds(value);
			scalarKeyFrameAnimation.Target = "Opacity";
			textBlock.StartAnimation(scalarKeyFrameAnimation);
			Vector3KeyFrameAnimation vector3KeyFrameAnimation = compositor.CreateVector3KeyFrameAnimation();
			vector3KeyFrameAnimation.InsertKeyFrame(1f, Vector3.Zero, easingFunction);
			vector3KeyFrameAnimation.Duration = TimeSpan.FromSeconds(0.3);
			vector3KeyFrameAnimation.DelayTime = TimeSpan.FromSeconds(value);
			vector3KeyFrameAnimation.Target = "Translation";
			textBlock.StartAnimation(vector3KeyFrameAnimation);
		}
		return new StackPanel
		{
			Spacing = 12.0,
			Padding = new Thickness(0.0, 6.0, 0.0, 6.0),
			HorizontalAlignment = HorizontalAlignment.Stretch,
			Children = 
			{
				(UIElement)item,
				(UIElement)textBlock
			}
		};
	}
}
