using System;
using HeyClicky.App.Billing;
using HeyClicky.App.Design;
using HeyClicky.App.Home;
using HeyClicky.App.Notch.Window;
using HeyClicky.App.UI;
using HeyClicky.Contracts;
using HeyClicky.Core.Billing;
using HeyClicky.Core.Worker;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.Foundation;
using Windows.UI;

namespace HeyClicky.App.Notch.Peek;

public sealed class UsageNudgeChatLine : Grid
{
	private const string LastOneLineSurface = "last_one_line";

	public const double RowHeight = 32.0;

	private readonly INotchHost host;

	private readonly bool isInWindow;

	private readonly MessagesPalette look;

	private string? shownLook;

	private bool attached;

	public double ReservedHeight
	{
		get
		{
			if (base.Visibility != Visibility.Visible)
			{
				return 0.0;
			}
			return 40.0;
		}
	}

	private string Surface
	{
		get
		{
			if (!isInWindow)
			{
				return "chat_line";
			}
			return "window_chat_line";
		}
	}

	public event Action? ShownChanged;

	private static event Action? Answered;

	public UsageNudgeChatLine(INotchHost host, bool isInWindow, MessagesPalette look)
	{
		this.host = host;
		this.isInWindow = isInWindow;
		this.look = look;
		base.Visibility = Visibility.Collapsed;
		base.VerticalAlignment = VerticalAlignment.Bottom;
		base.Height = 32.0;
		base.Loaded += delegate
		{
			Attach();
		};
		base.Unloaded += delegate
		{
			Detach();
		};
	}

	private void Attach()
	{
		if (!attached)
		{
			attached = true;
			BillingStateService billingStateService = host.Services.Billing?.State;
			if (billingStateService != null)
			{
				billingStateService.Changed += OnBillingChanged;
			}
			Answered += OnAnswered;
			Sync();
		}
	}

	private void Detach()
	{
		if (attached)
		{
			attached = false;
			BillingStateService billingStateService = host.Services.Billing?.State;
			if (billingStateService != null)
			{
				billingStateService.Changed -= OnBillingChanged;
			}
			Answered -= OnAnswered;
		}
	}

	private void OnBillingChanged(object? sender, EventArgs e)
	{
		base.DispatcherQueue.TryEnqueue(delegate
		{
			if (attached)
			{
				Sync();
			}
		});
	}

	private void OnAnswered()
	{
		base.DispatcherQueue.TryEnqueue(delegate
		{
			shownLook = null;
			if (attached)
			{
				Sync();
			}
		});
	}

	public void Sync()
	{
		BillingUi billing = host.Services.Billing;
		BillingStateService billingStateService = billing?.State;
		PlanUsageNudge nudge = billingStateService?.Credits?.Nudge;
		string userId = billingStateService?.AuthenticatedUserId;
		string text;
		if ((object)nudge != null)
		{
			string level = nudge.Level;
			if (!(level == "almost_out"))
			{
				if (level == "out")
				{
					string lastOneLine = nudge.LastOneLine;
					if (lastOneLine != null && lastOneLine.Length > 0)
					{
						text = nudge.LastOneLine;
						goto IL_0104;
					}
				}
			}
			else if ((object)nudge.PopOut == null)
			{
				string chatLine = nudge.ChatLine;
				if (chatLine != null && chatLine.Length > 0)
				{
					text = nudge.ChatLine;
					goto IL_0104;
				}
			}
		}
		text = null;
		goto IL_0104;
		IL_0104:
		string text2 = text;
		string seenSurface = ((nudge?.Level == "out") ? "last_one_line" : "chat_line");
		bool flag = billingStateService != null && !billingStateService.IsTeamManagedPlan && userId != null && text2 != null && HeaderPills.MayShowUsageNudge() && !NotchPreferences.HasSeenUsageNudge(seenSurface, userId, nudge.WindowKey ?? "no-window");
		string text3 = (flag ? $"{text2}|{nudge.CtaLabel}|{nudge.WindowKey}" : "");
		if (text3 == shownLook)
		{
			return;
		}
		shownLook = text3;
		bool num = base.Visibility == Visibility.Visible;
		base.Children.Clear();
		base.Visibility = ((!flag) ? Visibility.Collapsed : Visibility.Visible);
		if (flag)
		{
			UsageNudgeActions.NoteShown(nudge, Surface);
			Color ink = (isInWindow ? look.Ink : DS.White(1.0));
			TextBlock textBlock = Ui.Text(text2, 12.0, FontWeights.Medium, ink.WithAlpha(0.82));
			textBlock.VerticalAlignment = VerticalAlignment.Center;
			textBlock.TextTrimming = TextTrimming.CharacterEllipsis;
			StackPanel stackPanel = new StackPanel
			{
				Orientation = Orientation.Horizontal,
				Spacing = 9.0,
				VerticalAlignment = VerticalAlignment.Center
			};
			double progress = Math.Clamp((billingStateService.Credits?.UsedPercent ?? 90.0) / 100.0, 0.0, 1.0);
			stackPanel.Children.Add(NotchUsagePill.Ring(progress, ink.WithAlpha(0.14), UsageTint.AlmostOut));
			stackPanel.Children.Add(textBlock);
			string ctaLabel = nudge.CtaLabel;
			if (ctaLabel != null && ctaLabel.Length > 0)
			{
				GelButton gelButton = new GelButton(ctaLabel, GelAppearance.PrimaryBlue, GelButton.Sizing.Compact)
				{
					VerticalAlignment = VerticalAlignment.Center
				};
				gelButton.Click += delegate
				{
					Answer();
					UsageNudgeActions.RunCallToAction(billing, nudge, Surface);
				};
				stackPanel.Children.Add(gelButton);
			}
			Border closeFill = new Border
			{
				Width = 18.0,
				Height = 18.0,
				CornerRadius = new CornerRadius(9.0),
				Background = Ui.Brush(ink.WithAlpha(0.07))
			};
			Pressable pressable = new Pressable
			{
				VerticalAlignment = VerticalAlignment.Center,
				Width = 18.0,
				Height = 18.0
			};
			pressable.Children.Add(closeFill);
			pressable.Children.Add(new TextBlock
			{
				Text = "✕",
				FontSize = 9.0,
				Foreground = Ui.Brush(ink.WithAlpha(0.5)),
				HorizontalAlignment = HorizontalAlignment.Center,
				VerticalAlignment = VerticalAlignment.Center
			});
			pressable.HoverChanged += delegate(bool hovered)
			{
				closeFill.Background = Ui.Brush(ink.WithAlpha(hovered ? 0.14 : 0.07));
			};
			pressable.Click += delegate
			{
				UsageNudgeActions.NoteDismissed(nudge, Surface);
				Answer();
			};
			AutomationProperties.SetName(pressable, Strings.Common.Dismiss);
			stackPanel.Children.Add(pressable);
			Border item = new Border
			{
				Child = stackPanel,
				Padding = new Thickness(11.0, 5.0, 6.0, 5.0),
				CornerRadius = new CornerRadius(16.0),
				HorizontalAlignment = HorizontalAlignment.Center,
				VerticalAlignment = VerticalAlignment.Center,
				BorderThickness = new Thickness(1.0),
				Background = (isInWindow ? ((Brush)Ui.Brush(look.IncomingBubble)) : ((Brush)new LinearGradientBrush
				{
					StartPoint = new Point(0f, 0f),
					EndPoint = new Point(0f, 1f),
					GradientStops = 
					{
						new GradientStop
						{
							Color = Color.FromArgb(byte.MaxValue, 43, 43, 43),
							Offset = 0.0
						},
						new GradientStop
						{
							Color = Color.FromArgb(byte.MaxValue, 31, 31, 31),
							Offset = 1.0
						}
					}
				})),
				BorderBrush = new LinearGradientBrush
				{
					StartPoint = new Point(0f, 0f),
					EndPoint = new Point(0f, 1f),
					GradientStops = 
					{
						new GradientStop
						{
							Color = ink.WithAlpha(isInWindow ? 0.12 : 0.16),
							Offset = 0.0
						},
						new GradientStop
						{
							Color = ink.WithAlpha(isInWindow ? 0.06 : 0.05),
							Offset = 1.0
						}
					}
				}
			};
			base.Children.Add(item);
		}
		if (num != flag)
		{
			this.ShownChanged?.Invoke();
		}
		void Answer()
		{
			NotchPreferences.MarkUsageNudgeSeen(seenSurface, userId, nudge.WindowKey ?? "no-window");
			UsageNudgeChatLine.Answered?.Invoke();
		}
	}
}
