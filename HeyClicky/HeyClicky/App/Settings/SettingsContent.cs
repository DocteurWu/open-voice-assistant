using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using HeyClicky.Agents;
using HeyClicky.Agents.Backend;
using HeyClicky.Agents.Harness;
using HeyClicky.Agents.Routines;
using HeyClicky.App.Billing;
using HeyClicky.App.Browser;
using HeyClicky.App.Design;
using HeyClicky.App.Home;
using HeyClicky.App.Ink;
using HeyClicky.App.Interop;
using HeyClicky.App.Notch;
using HeyClicky.App.Notch.Peek;
using HeyClicky.App.Notch.Window;
using HeyClicky.App.Onboarding;
using HeyClicky.App.OneBrain;
using HeyClicky.App.Portraits;
using HeyClicky.App.Proactive;
using HeyClicky.App.Services;
using HeyClicky.App.Services.Updates;
using HeyClicky.App.UI;
using HeyClicky.Contracts;
using HeyClicky.Core.Billing;
using HeyClicky.Core.Browser;
using HeyClicky.Core.Connectors;
using HeyClicky.Core.Dictation;
using HeyClicky.Core.Ink;
using HeyClicky.Core.Notch;
using HeyClicky.Core.Settings;
using HeyClicky.Core.Telemetry;
using HeyClicky.Core.Voice;
using HeyClicky.Core.Worker;
using HeyClicky.Platform.Audio;
using HeyClicky.Platform.Input;
using Microsoft.UI;
using Microsoft.UI.Composition;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Automation.Peers;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Documents;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Microsoft.UI.Xaml.Shapes;
using Microsoft.VisualBasic.FileIO;
using Microsoft.Win32;
using WinRT;
using WinRT.HeyClickyVtableClasses;
using WinRT.Interop;
using Windows.ApplicationModel.DataTransfer;
using Windows.Foundation;
using Windows.Media.Core;
using Windows.Media.Playback;
using Windows.Storage;
using Windows.Storage.FileProperties;
using Windows.Storage.Pickers;
using Windows.System;
using Windows.UI;
using Windows.UI.Text;

namespace HeyClicky.App.Settings;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.IUIElementOverrides")]
[WinRTExposedType(typeof(HeyClicky_App_Settings_SettingsContentWinRTTypeDetails))]
public sealed class SettingsContent : Grid
{
	private enum DeletionStep
	{
		Reason,
		TypeToConfirm,
		Farewell
	}

	private enum BillingScreen
	{
		Overview,
		ChangePlan,
		ConfirmChange,
		Kept,
		SwitchToNewPlan
	}

	private sealed class BillingInfoDraft
	{
		public string Name = "";

		public string Line1 = "";

		public string Line2 = "";

		public string City = "";

		public string State = "";

		public string PostalCode = "";

		public string Country = "";
	}

	private enum BillingTone
	{
		Positive,
		Warning,
		Muted
	}

	private sealed class ConnectorDraft
	{
		public string? EditingId;

		public CustomConnector? Existing;

		public string Name = "";

		public bool Remote = true;

		public string Url = "";

		public string Command = "";

		public string Arguments = "";

		public string Auth = "browser";

		public string ApiKey = "";

		public string OAuthClientId = "";

		public string Headers = "";

		public string Environment = "";

		public bool ShowAdvanced;

		public bool AttemptedSave;

		public string? Problem;

		public bool UsesAdvanced
		{
			get
			{
				if (Remote && OAuthClientId.Trim().Length <= 0)
				{
					return Headers.Trim().Length > 0;
				}
				return true;
			}
		}

		public List<(string Key, string Value)> ParsedHeaders => KeyValueLines(Headers, new char[2] { ':', '=' });

		public List<(string Key, string Value)> ParsedEnvironment => KeyValueLines(Environment, new char[1] { '=' });

		public string? ValidationProblem
		{
			get
			{
				if (Name.Trim().Length == 0)
				{
					return Strings.Integrations.GiveTheConnectorA;
				}
				string text;
				if (Remote)
				{
					Uri result;
					bool flag = !Uri.TryCreate(Url.Trim(), UriKind.Absolute, out result);
					if (!flag)
					{
						text = result.Scheme;
						bool flag2 = ((text == "https" || text == "http") ? true : false);
						flag = !flag2;
					}
					if (flag || result.Host.Length == 0)
					{
						return Strings.Integrations.EnterTheServersFull;
					}
					if (Auth == "apiKey" && ApiKey.Trim().Length == 0)
					{
						return Strings.Integrations.PasteTheApiKey;
					}
					if (result.UserInfo.Length > 0)
					{
						return Strings.Integrations.RemoveCredentialsFromThe;
					}
					foreach (var parsedHeader in ParsedHeaders)
					{
						string item = parsedHeader.Key;
						if (CustomConnector.IsValidHeaderName(item))
						{
							continue;
						}
						text = Strings.Integrations.IsNotAValid(item);
						goto IL_0169;
					}
				}
				else
				{
					if (Command.Trim().Length == 0)
					{
						return Strings.Integrations.EnterTheCommandThat;
					}
					foreach (var item3 in ParsedEnvironment)
					{
						string item2 = item3.Key;
						if (CustomConnector.IsValidEnvironmentVariableName(item2))
						{
							continue;
						}
						text = Strings.Integrations.KeyIsNotA(item2);
						goto IL_0169;
					}
				}
				return null;
				IL_0169:
				return text;
			}
		}

		public string? AdvisoryNote
		{
			get
			{
				if (Remote)
				{
					if ((object)Existing != null && !new CustomConnector("", Name, "remote", Url, null, Array.Empty<string>(), Array.Empty<string>(), HasApiKey: false)
					{
						OAuthClientId = OAuthClientId
					}.HasSameAuthenticationTarget(Existing))
					{
						return Strings.Integrations.ChangingTheServerOr;
					}
					if (!Url.Trim().StartsWith("http://", StringComparison.OrdinalIgnoreCase))
					{
						return null;
					}
					return Strings.Integrations.ThisServerUsesPlain;
				}
				string text = Command.Trim();
				if (text.Length <= 0 || CommandResolver.IsResolvable(text))
				{
					return null;
				}
				return Strings.Integrations.WasntFoundOnThis(text);
			}
		}
	}

	private sealed record Departure(string Id, string Name, Func<FrameworkElement> Logo, int Index, Guid Token);

	private enum LanguageList
	{
		None,
		App,
		Voice,
		Dictation
	}

	private sealed record LanguageItem(string Code, string Name, string? EnglishName);

	private sealed class RoutineSettingsRow : StackPanel
	{
		private static readonly SwiftSpring RowSpring = new SwiftSpring(0.3, 0.86);

		private const double DescriptionLineHeight = 17.96;

		private readonly SettingsContent owner;

		private readonly string id;

		private readonly TextBlock title = Ui.Text("", 13.0, FontWeights.Medium, SK.TextPrimary, TextAlignment.Left, 1);

		private readonly TextBlock status = Ui.Text("", 11.0, FontWeights.Normal, SK.TextTertiary, TextAlignment.Left, 1);

		private readonly StackPanel trailing = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Spacing = 12.0,
			VerticalAlignment = VerticalAlignment.Center
		};

		private ClickyRoutine? routine;

		private bool confirmingDelete;

		private bool justStartedRun;

		private bool descriptionExpanded;

		private bool descriptionHovered;

		private DateTimeOffset? runStartedSeen;

		private (bool Confirming, bool Running, bool Paused, string Title)? trailingBuiltFor;

		private string? descriptionBuiltFor;

		private Pressable? descriptionButton;

		private readonly Grid descriptionHolder = new Grid
		{
			VerticalAlignment = VerticalAlignment.Top
		};

		private readonly TextBlock descriptionText = Ui.Text("", 12.0, FontWeights.Normal, SK.TextSecondary, TextAlignment.Left, 0, wrap: true);

		private TextBlock? moreLabel;

		private TextBlock? moreChevron;

		private SpringValue? descriptionHeight;

		private Action? descriptionSettled;

		private bool descriptionTicking;

		private RoutineScheduler? Scheduler => owner.host.Agents?.Routines;

		private bool IsRunning
		{
			get
			{
				if (!justStartedRun)
				{
					return routine?.IsRunInFlight(DateTimeOffset.Now, RoutineScheduler.RunStaleAfter) ?? false;
				}
				return true;
			}
		}

		private string Description => routine?.TaskPrompt.Trim() ?? "";

		private bool DescriptionOpens
		{
			get
			{
				if (Description.Length <= 140)
				{
					return Description.Contains('\n');
				}
				return true;
			}
		}

		public RoutineSettingsRow(SettingsContent owner, string id)
		{
			this.owner = owner;
			this.id = id;
			base.Spacing = 8.0;
			this.AsSettingsRow();
			StackPanel item = new StackPanel
			{
				Spacing = 2.5,
				VerticalAlignment = VerticalAlignment.Center,
				Margin = new Thickness(0.0, 0.0, 24.0, 0.0),
				Children = 
				{
					(UIElement)title,
					(UIElement)status
				}
			};
			Grid grid = new Grid
			{
				ColumnSpacing = 12.0
			};
			grid.ColumnDefinitions.Add(new ColumnDefinition());
			grid.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = GridLength.Auto
			});
			Grid.SetColumn(trailing, 1);
			grid.Children.Add(item);
			grid.Children.Add(trailing);
			base.Children.Add(grid);
			descriptionText.LineHeight = 17.96;
			descriptionText.MaxLines = 2;
			descriptionHolder.Children.Add(descriptionText);
		}

		public void Update(ClickyRoutine r)
		{
			if (r.LastRunStartedAt != runStartedSeen)
			{
				justStartedRun = false;
				runStartedSeen = r.LastRunStartedAt;
			}
			routine = r;
			Refresh(animated: false);
		}

		private void Refresh(bool animated)
		{
			using (MessagesPalette.Use(owner.look))
			{
				ClickyRoutine clickyRoutine = routine;
				if (clickyRoutine == null)
				{
					return;
				}
				title.Text = ((clickyRoutine.Title.Length == 0) ? Strings.Common.Routine : clickyRoutine.Title);
				title.Foreground = Ui.Brush(clickyRoutine.IsPaused ? SK.TextSecondary : SK.TextPrimary);
				status.Text = (confirmingDelete ? Strings.Settings.DeleteItItsPast : StatusLine(clickyRoutine));
				bool flag = clickyRoutine.IsPausedAfterRepeatedFailures || (clickyRoutine.LastRunFailed && !clickyRoutine.IsPaused);
				status.Foreground = Ui.Brush(confirmingDelete ? SK.TextSecondary : (flag ? SK.Warning : SK.TextTertiary));
				(bool, bool, bool, string) tuple = (confirmingDelete, IsRunning, clickyRoutine.IsPaused, clickyRoutine.Title);
				(bool, bool, bool, string)? tuple2 = trailingBuiltFor;
				(bool, bool, bool, string) tuple3 = tuple;
				bool hasValue = tuple2.HasValue;
				if (!hasValue)
				{
					goto IL_016c;
				}
				if (hasValue)
				{
					(bool, bool, bool, string) valueOrDefault = tuple2.GetValueOrDefault();
					if (valueOrDefault.Item1 != tuple3.Item1 || valueOrDefault.Item2 != tuple3.Item2 || valueOrDefault.Item3 != tuple3.Item3 || valueOrDefault.Item4 != tuple3.Item4)
					{
						goto IL_016c;
					}
				}
				goto IL_0208;
				IL_0208:
				RefreshDescription();
				return;
				IL_016c:
				tuple2 = trailingBuiltFor;
				bool flag2 = tuple2.HasValue && tuple2.GetValueOrDefault().Item1 != confirmingDelete;
				trailingBuiltFor = tuple;
				BuildTrailing(clickyRoutine);
				if (animated && flag2)
				{
					trailing.Opacity = 0.0;
					status.Opacity = 0.0;
					Anim.OpacitySpring(trailing, 1f, RowSpring);
					Anim.OpacitySpring(status, 1f, RowSpring);
				}
				goto IL_0208;
			}
		}

		private void BuildTrailing(ClickyRoutine r)
		{
			trailing.Children.Clear();
			if (confirmingDelete)
			{
				trailing.Children.Add(SK.PillButton(Strings.Common.Cancel, delegate
				{
					confirmingDelete = false;
					Refresh(animated: true);
				}));
				trailing.Children.Add(SK.PillButton(Strings.Common.Delete, delegate
				{
					confirmingDelete = false;
					Scheduler?.Delete(id, "settings");
				}, prominent: false, destructive: true));
				return;
			}
			bool isRunning = IsRunning;
			Pressable pressable = SK.PillButton(isRunning ? Strings.Settings.Running : Strings.Common.RunNow, delegate
			{
				if (!IsRunning)
				{
					RoutineScheduler scheduler = Scheduler;
					if (scheduler != null)
					{
						justStartedRun = true;
						Refresh(animated: false);
						scheduler.RunNowAsync(id).ContinueWith(delegate(Task<bool> t)
						{
							if (!t.IsCompletedSuccessfully || !t.Result)
							{
								owner.dq.TryEnqueue(delegate
								{
									justStartedRun = false;
									Refresh(animated: false);
								});
							}
						}, TaskScheduler.Default);
					}
				}
			});
			pressable.Opacity = (isRunning ? 0.55 : 1.0);
			pressable.VerticalAlignment = VerticalAlignment.Center;
			trailing.Children.Add(pressable);
			trailing.Children.Add(DeleteButton(r));
			Pressable pressable2 = SK.Switch(!r.IsPaused, delegate(bool on)
			{
				Scheduler?.SetPaused(id, !on, "settings");
			});
			pressable2.VerticalAlignment = VerticalAlignment.Center;
			pressable2.Tip(r.IsPaused ? Strings.Settings.TurnThisRoutineBack : Strings.Settings.PauseThisRoutine);
			AutomationProperties.SetName(pressable2, r.IsPaused ? Strings.Notes.TurnBackOn(r.Title) : Strings.Common.PauseTitle(r.Title));
			trailing.Children.Add(pressable2);
		}

		private Pressable DeleteButton(ClickyRoutine r)
		{
			Pressable button = new Pressable
			{
				Width = 26.0,
				Height = 26.0,
				CornerRadius = new CornerRadius(13.0),
				VerticalAlignment = VerticalAlignment.Center
			};
			TextBlock glyph = Icons.Glyph("\ue74d", 11.5, SK.TextTertiary);
			glyph.FontWeight = FontWeights.Medium;
			glyph.HorizontalAlignment = HorizontalAlignment.Center;
			glyph.VerticalAlignment = VerticalAlignment.Center;
			button.Children.Add(glyph);
			button.HoverChanged += delegate(bool hovered)
			{
				button.Background = Ui.Brush(DS.WithAlpha(owner.look.Ink, hovered ? 0.1 : 0.0));
				glyph.Foreground = Ui.Brush(hovered ? SK.Destructive : owner.look.ThemeTextTertiary);
			};
			button.Click += delegate
			{
				confirmingDelete = true;
				Refresh(animated: true);
			};
			button.Tip(Strings.Settings.DeleteThisRoutine);
			AutomationProperties.SetName(button, Strings.Settings.Delete(r.Title));
			return button;
		}

		private void RefreshDescription()
		{
			string description = Description;
			if (description == descriptionBuiltFor)
			{
				return;
			}
			descriptionBuiltFor = description;
			if ((object)descriptionButton != null)
			{
				base.Children.Remove(descriptionButton);
			}
			descriptionButton = null;
			moreLabel = (moreChevron = null);
			if (descriptionHolder.Parent is Panel panel)
			{
				panel.Children.Remove(descriptionHolder);
			}
			StopDescriptionAnimation();
			if (description.Length == 0)
			{
				return;
			}
			bool descriptionOpens = DescriptionOpens;
			if (!descriptionOpens)
			{
				descriptionExpanded = false;
			}
			descriptionText.Text = description;
			descriptionText.MaxLines = ((!descriptionExpanded) ? 2 : 0);
			StackPanel stackPanel = new StackPanel
			{
				Spacing = 4.0,
				Children = { (UIElement)descriptionHolder }
			};
			if (descriptionOpens)
			{
				moreLabel = Ui.Text(descriptionExpanded ? Strings.Common.ShowLess : Strings.Settings.ShowMore, 10.5, FontWeights.SemiBold, SK.TextTertiary);
				moreChevron = Icons.Glyph("\ue70d", 10.5, SK.TextTertiary);
				moreChevron.FontWeight = FontWeights.SemiBold;
				moreChevron.Rotation = (descriptionExpanded ? 180 : 0);
				TextBlock chevron = moreChevron;
				chevron.SizeChanged += delegate
				{
					chevron.CenterPoint = new Vector3((float)chevron.ActualWidth / 2f, (float)chevron.ActualHeight / 2f, 0f);
				};
				TextBlock[] array = new TextBlock[2] { moreLabel, moreChevron };
				for (int num = 0; num < array.Length; num++)
				{
					array[num].VerticalAlignment = VerticalAlignment.Center;
				}
				stackPanel.Children.Add(new StackPanel
				{
					Orientation = Orientation.Horizontal,
					Spacing = 3.0,
					Children = 
					{
						(UIElement)moreLabel,
						(UIElement)moreChevron
					}
				});
				ColorShowMore();
			}
			Pressable pressable = new Pressable(descriptionOpens)
			{
				HorizontalAlignment = HorizontalAlignment.Stretch
			};
			pressable.Children.Add(stackPanel);
			if (descriptionOpens)
			{
				pressable.HoverChanged += delegate(bool hovered)
				{
					descriptionHovered = hovered;
					ColorShowMore();
				};
				pressable.Click += ToggleDescription;
			}
			descriptionButton = pressable;
			base.Children.Add(pressable);
		}

		private void ColorShowMore()
		{
			SolidColorBrush foreground = Ui.Brush(descriptionHovered ? owner.look.ThemeTextSecondary : owner.look.ThemeTextTertiary);
			if ((object)moreLabel != null)
			{
				moreLabel.Foreground = foreground;
			}
			if ((object)moreChevron != null)
			{
				moreChevron.Foreground = foreground;
			}
		}

		private void ToggleDescription()
		{
			if (!DescriptionOpens || (object)moreLabel == null || (object)moreChevron == null)
			{
				return;
			}
			double actualWidth = descriptionText.ActualWidth;
			double actualHeight = descriptionHolder.ActualHeight;
			descriptionExpanded = !descriptionExpanded;
			moreLabel.Text = (descriptionExpanded ? Strings.Common.ShowLess : Strings.Settings.ShowMore);
			float num = ((!descriptionExpanded) ? 180 : 0);
			float num2 = (descriptionExpanded ? 180 : 0);
			moreChevron.Rotation = num2;
			if (!Anim.Instant && !Anim.ReduceMotion)
			{
				ScalarKeyFrameAnimation scalarKeyFrameAnimation = SpringCurve.Scalar(Ui.Compositor, RowSpring, num, num2);
				scalarKeyFrameAnimation.Target = "Rotation";
				moreChevron.StartAnimation(scalarKeyFrameAnimation);
			}
			double num3 = TextHeight(0, actualWidth);
			double target = (descriptionExpanded ? num3 : TextHeight(2, actualWidth));
			if (Anim.Instant || Anim.ReduceMotion || actualWidth <= 0.0 || actualHeight <= 0.0)
			{
				StopDescriptionAnimation();
				descriptionText.MaxLines = ((!descriptionExpanded) ? 2 : 0);
				return;
			}
			descriptionText.MaxLines = 0;
			descriptionText.Height = num3;
			if (descriptionHeight == null)
			{
				descriptionHeight = new SpringValue(actualHeight, 0.25);
			}
			if (!descriptionTicking)
			{
				descriptionHeight.To(Ui.Compositor, actualHeight, null);
			}
			descriptionHeight.To(Ui.Compositor, target, RowSpring);
			bool expanded = descriptionExpanded;
			descriptionSettled = delegate
			{
				descriptionText.MaxLines = ((!expanded) ? 2 : 0);
				descriptionText.Height = double.NaN;
			};
			if (!descriptionTicking)
			{
				descriptionTicking = true;
				CompositionTarget.Rendering += OnDescriptionFrame;
			}
		}

		private void OnDescriptionFrame(object? sender, object e)
		{
			SpringValue springValue = descriptionHeight;
			if (springValue == null)
			{
				StopDescriptionAnimation();
				return;
			}
			double num = Math.Max(0.0, springValue.ValueAt(SpringCurve.Now));
			descriptionHolder.Height = num;
			descriptionHolder.Clip = new RectangleGeometry
			{
				Rect = new Rect(0.0, 0.0, Math.Max(0.0, descriptionHolder.ActualWidth), num)
			};
			if (num == springValue.Target)
			{
				StopDescriptionAnimation();
			}
		}

		private void StopDescriptionAnimation()
		{
			if (descriptionTicking)
			{
				CompositionTarget.Rendering -= OnDescriptionFrame;
			}
			descriptionTicking = false;
			descriptionHeight = null;
			descriptionHolder.Height = double.NaN;
			descriptionHolder.Clip = null;
			Action? action = descriptionSettled;
			descriptionSettled = null;
			action?.Invoke();
		}

		private double TextHeight(int maxLines, double width)
		{
			TextBlock textBlock = Ui.Text(descriptionText.Text, 12.0, FontWeights.Normal, SK.TextSecondary, TextAlignment.Left, 0, wrap: true);
			textBlock.LineHeight = 17.96;
			textBlock.MaxLines = maxLines;
			textBlock.Measure(new Size(Math.Max(1.0, width), double.PositiveInfinity));
			return textBlock.DesiredSize.Height;
		}

		private static string CadenceWords(int minutes)
		{
			return ClickyInkRoutineControl.CadenceWords(minutes);
		}

		private static string NextRunWords(DateTimeOffset at)
		{
			DateTimeOffset dateTimeOffset = at.ToLocalTime();
			CultureInfo culture = Loc.Culture;
			string text = dateTimeOffset.ToString(culture.DateTimeFormat.ShortTimePattern, culture);
			if (dateTimeOffset.Date == DateTime.Today)
			{
				return Strings.Common.TodayTime(text);
			}
			if (dateTimeOffset.Date == DateTime.Today.AddDays(1.0))
			{
				return Strings.Common.Tomorrow(text);
			}
			return culture.DateTimeFormat.GetAbbreviatedDayName(dateTimeOffset.DayOfWeek) + " " + text;
		}

		private string StatusLine(ClickyRoutine r)
		{
			List<string> list = new List<string> { r.HasSetTime ? r.ScheduleLabel : CadenceWords(r.IntervalMinutes) };
			if (r.IsPausedAfterRepeatedFailures)
			{
				list.Add(Strings.Settings.PausedAfterFailedRuns(r.ConsecutiveFailedRunCount));
			}
			else if (r.IsPaused)
			{
				list.Add(Strings.Common.Paused);
			}
			else if (IsRunning)
			{
				list.Add(Strings.Settings.RunningNow);
			}
			else if (r.PendingRetryAt.HasValue)
			{
				list.Add(Strings.Settings.Retrying(NextRunWords(r.NextRunAt)));
			}
			else if (r.LastRunFailed)
			{
				list.Add(Strings.Settings.LastRunFailed);
			}
			else
			{
				list.Add(Strings.Settings.Next(NextRunWords(r.NextRunAt)));
			}
			if (r.RunCount > 0)
			{
				list.Add(Strings.Settings.Ran(r.RunCount));
			}
			return string.Join(" · ", list);
		}
	}

	private string? billingActionError;

	private bool keepingPlanFromAccount;

	private static readonly (string Capability, string Name, string Glyph, string SettingsUri, bool Pinned)[] PrivacyCapabilities = new(string, string, string, string, bool)[8]
	{
		("broadFileSystemAccess", Strings.Common.FilesFolders, "\ue8b7", "ms-settings:privacy-broadfilesystemaccess", true),
		("documentsLibrary", Strings.Common.Documents, "\ue8a5", "ms-settings:privacy-documents", false),
		("picturesLibrary", Strings.Settings.Pictures, "\ue91b", "ms-settings:privacy-pictures", false),
		("contacts", Strings.Common.Contacts, "\ue77b", "ms-settings:privacy-contacts", false),
		("appointments", Strings.Common.Calendar, "\ue787", "ms-settings:privacy-calendar", false),
		("microphone", Strings.Common.Microphone, "\ue720", "ms-settings:privacy-microphone", false),
		("webcam", Strings.Settings.Camera, "\ue722", "ms-settings:privacy-webcam", false),
		("location", Strings.Settings.Location, "\ue81d", "ms-settings:privacy-location", false)
	};

	private BillingOverview? billingOverview;

	private string? billingOverviewAccount;

	private bool billingShowsAllInvoices;

	private bool billingPlansAllowDowngrade = true;

	private bool billingLoading;

	private bool billingUnavailable;

	private bool billingEditingInfo;

	private string? billingError;

	private string? billingNotice;

	private string? billingBusy;

	private BillingScreen billingScreen;

	private string billingChangeInterval = "month";

	private BillingChangePreview? billingPreview;

	private (string Title, string Body)? billingKept;

	private BillingInfoDraft? billingInfoDraft;

	private bool billingReloadsOnReturn;

	private string? billingBannerShown;

	private bool isConfirmingBrowserDisconnect;

	private StackPanel? browserCardHost;

	private static readonly Dictionary<string, ImageSource> browserIcons = new Dictionary<string, ImageSource>();

	private static readonly HashSet<string> browserIconsLookedUp = new HashSet<string>();

	private ConnectorDraft? connectorDraft;

	private string? confirmRemoveConnector;

	private static readonly TimeSpan ParkedConnectorDraftRetention = TimeSpan.FromSeconds(120L);

	private static ConnectorDraft? parkedConnectorDraft;

	private static DateTime parkedConnectorDraftAt;

	private bool connectorEventsHooked;

	private static readonly (string Id, string Name)[] BrainModels = new(string, string)[19]
	{
		("gpt-6.2-sol-medium", "GPT-6.2 Sol Standard (medium)"),
		("gpt-6.2-sol-fast-medium", "GPT-6.2 Sol Fast (medium)"),
		("gpt-6.2-sol-ultrafast-medium", "GPT-6.2 Sol Ultrafast (medium)"),
		("gpt-6.2-astra-medium", "GPT-6.2 Astra Standard (medium)"),
		("gpt-6.2-astra-fast-medium", "GPT-6.2 Astra Fast (medium)"),
		("gpt-6.2-astra-ultrafast-medium", "GPT-6.2 Astra Ultrafast (medium)"),
		("gpt-6.1-sol", "GPT-6.1 Sol"),
		("gpt-6.1-sol-medium", "GPT-6.1 Sol (medium)"),
		("gpt-6.1-sol-fast", "GPT-6.1 Sol fast"),
		("gpt-6.1-sol-fast-medium", "GPT-6.1 Sol fast (medium)"),
		("gpt-6.1-sol-ultrafast", "GPT-6.1 Sol Ultrafast (low)"),
		("gpt-6.1-sol-ultrafast-medium", "GPT-6.1 Sol Ultrafast (medium)"),
		("gpt-6.1-sol-ultrafast-high", "GPT-6.1 Sol Ultrafast (high)"),
		("gpt-6.1-terra-fast-medium", "GPT-6.1 Terra fast (medium)"),
		("claude-haiku-5-5", "Claude Haiku 5.5 (experimental)"),
		("claude-sonnet-5-5", "Claude Sonnet 5.5 (experimental)"),
		("claude-opus-5-5", "Claude Opus 5.5 (experimental)"),
		("deepseek-v4.1-flash-medium", "DeepSeek V4.1 Flash 1017 (medium, experimental)"),
		("deepseek-v4.1-flash-high", "DeepSeek V4.1 Flash 1017 (high, experimental)")
	};

	private static DateTime? oneBrainFreshSessionStartedAt;

	private const string DefaultBrainModel = "gpt-6.2-sol-fast-medium";

	private static string developerSearchQuery = NotchPreferences.DeveloperSearchQuery;

	private const int MaxDictionaryWords = 50;

	private const int MaxDictionaryWordLength = 60;

	private string draftWord = "";

	private bool focusWordInputAfterRender;

	private AgentIntegrationCatalog? catalog;

	private bool loadingIntegrations;

	private string? integrationError;

	private string integrationSearch = "";

	private readonly HashSet<string> integrationBusy = new HashSet<string>();

	private readonly HashSet<string> accountBusy = new HashSet<string>();

	private string? confirmDisconnectIntegration;

	private string? confirmDisconnectAccount;

	private (string Id, int Baseline, DateTime Started)? awaitingConnection;

	private string? justConnected;

	private StackPanel? integrationListHost;

	private string? editingLabelAccount;

	private readonly Dictionary<string, Departure> departures = new Dictionary<string, Departure>();

	private List<(string Id, string Name, Func<FrameworkElement> Logo)> lastConnected = new List<(string, string, Func<FrameworkElement>)>();

	private readonly Dictionary<string, FrameworkElement> departureRows = new Dictionary<string, FrameworkElement>();

	private static readonly double[] ShimmerNameWidths = new double[6] { 92.0, 120.0, 74.0, 108.0, 86.0, 130.0 };

	private static readonly double[] ShimmerDescriptionFractions = new double[6] { 0.62, 0.48, 0.7, 0.55, 0.66, 0.44 };

	private LanguageList openLanguageList;

	private string languagePageSearch = "";

	private bool voiceLanguageLimitReached;

	private JsonObject? referral;

	private bool referralLoading;

	private bool referralFailed;

	private string? referralCopied;

	private bool editingReferralCode;

	private string referralCodeDraft = "";

	private string referralCodeProblem = "";

	private string friendCodeDraft = "";

	private string friendCodeMessage = "";

	private DateTimeOffset? referralLoadedAt;

	private string? referralLoadedFor;

	private bool isSurfaceSettled = true;

	private bool referralPageSettled = true;

	private bool referralSkeletonShown;

	private int referralSettleGeneration;

	private const double ReferralSectionGap = 24.0;

	private bool referralCelebrate;

	private readonly ReferralEstimatorCard.State estimatorState = new ReferralEstimatorCard.State();

	private const int ReferralFriendsPage = 10;

	private int referralVisibleFriends = 10;

	private static readonly (string Name, string Asset, string Plan, string Detail, string? Earned)[] SampleFriends = new(string, string, string, string, string)[3]
	{
		("Farza", "referral-sample-farza", "max", Strings.Referral.SubscribedFor2Months, "+$50"),
		("demo-user", "referral-sample-demo-user", "pro", Strings.Referral.SubscribedFor3Months, "+$15"),
		("Kelli", "referral-sample-kelli", "free", Strings.Referral.JoinedThroughYourLink, null)
	};

	private static readonly double[] ReferralSkeletonNameWidths = new double[3] { 80.0, 96.0, 70.0 };

	private readonly Dictionary<string, RoutineSettingsRow> routineRows = new Dictionary<string, RoutineSettingsRow>();

	private bool routinesHooked;

	private ShortcutRecorder? recorder;

	private ShortcutRecorder.Slot? conflictRow;

	private ShortcutRecorder.Slot? conflictWith;

	private bool recordingHooked;

	private static readonly (string Id, string Name, string Subtitle, string? Fill, string? Stroke, Color Color)[] Voices = new(string, string, string, string, string, Color)[10]
	{
		("cedar", "Cedar", Strings.Common.WarmDefault, "M12,2 C15.3,2 17.8,4.4 18,7.4 C20.3,8.2 21.8,10.3 21.8,12.7 C21.8,15.8 19.3,18.2 16.2,18.2 L13.2,18.2 L13.2,21 C13.2,21.6 12.7,22 12,22 C11.3,22 10.8,21.6 10.8,21 L10.8,18.2 L7.8,18.2 C4.7,18.2 2.2,15.8 2.2,12.7 C2.2,10.3 3.7,8.2 6,7.4 C6.2,4.4 8.7,2 12,2 Z", null, DS.Rgb(0.42, 0.72, 0.52)),
		("marin", "Marin", Strings.Common.BrightNatural, null, "M3,7 C5,4.8 7,4.8 9,7 C11,9.2 13,9.2 15,7 C17,4.8 19,4.8 21,7 M3,12 C5,9.8 7,9.8 9,12 C11,14.2 13,14.2 15,12 C17,9.8 19,9.8 21,12 M3,17 C5,14.8 7,14.8 9,17 C11,19.2 13,19.2 15,17 C17,14.8 19,14.8 21,17", DS.Rgb(0.36, 0.66, 1.0)),
		("alloy", "Alloy", Strings.Common.Balanced, "M9,5 a3,3 0 1 0 6,0 a3,3 0 1 0 -6,0 Z M2,12 a3,3 0 1 0 6,0 a3,3 0 1 0 -6,0 Z M9,12 a3,3 0 1 0 6,0 a3,3 0 1 0 -6,0 Z M16,12 a3,3 0 1 0 6,0 a3,3 0 1 0 -6,0 Z M9,19 a3,3 0 1 0 6,0 a3,3 0 1 0 -6,0 Z", null, DS.Rgb(0.6, 0.62, 0.7)),
		("ash", "Ash", Strings.Common.CalmEven, "M9.5,4 C11.7,4 13.6,5.4 14.2,7.4 C14.8,7.2 15.4,7.1 16,7.1 C18.6,7.1 20.6,9 20.8,11.5 C22.1,12.2 23,13.6 23,15.2 C23,17.6 21.1,19.5 18.7,19.5 L5.6,19.5 C3,19.5 1,17.5 1,15 C1,12.9 2.4,11.1 4.4,10.6 C4.4,10.4 4.4,10.2 4.4,10 C4.4,6.7 6.6,4 9.5,4 Z", null, DS.Rgb(0.55, 0.58, 0.64)),
		("ballad", "Ballad", Strings.Common.Expressive, "M10.2,4.2 L10.2,15.3 C9.5,14.9 8.7,14.7 7.8,14.7 C5.6,14.7 3.8,16.1 3.8,17.9 C3.8,19.6 5.6,21 7.8,21 C10,21 11.9,19.6 11.9,17.9 L11.9,8.3 C14.4,8.9 16.6,10.1 17.5,12.6 C17.9,11.8 18.1,10.9 18.1,10 C18.1,6.6 14.7,5.4 12.2,3.6 C11.4,3 10.2,3.2 10.2,4.2 Z", null, DS.Rgb(0.74, 0.46, 0.92)),
		("coral", "Coral", Strings.Common.Friendly, "M12,21 C12,21 2.5,15.3 2.5,8.8 C2.5,5.9 4.8,3.6 7.6,3.6 C9.4,3.6 11,4.6 12,6.1 C13,4.6 14.6,3.6 16.4,3.6 C19.2,3.6 21.5,5.9 21.5,8.8 C21.5,15.3 12,21 12,21 Z", null, DS.Rgb(1.0, 0.5, 0.55)),
		("echo", "Echo", Strings.Common.Crisp, "M10,12 a2,2 0 1 0 4,0 a2,2 0 1 0 -4,0 Z", "M8.3,8.3 A5.2,5.2 0 0 0 8.3,15.7 M15.7,8.3 A5.2,5.2 0 0 1 15.7,15.7 M5.2,5.2 A9.6,9.6 0 0 0 5.2,18.8 M18.8,5.2 A9.6,9.6 0 0 1 18.8,18.8", DS.Rgb(0.4, 0.7, 0.86)),
		("sage", "Sage", Strings.Common.Measured, "M20.6,3.2 C12.2,3.4 4.2,6.4 4.2,13.9 C4.2,15.8 4.8,17.4 5.8,18.7 L3.6,20.9 L4.9,22.2 L7.1,20 C8.3,20.9 9.8,21.4 11.5,21.4 C18.6,21.4 20.7,13.2 20.6,3.2 Z", null, DS.Rgb(0.46, 0.74, 0.46)),
		("shimmer", "Shimmer", Strings.Common.LightAiry, "M10,3 C10.6,7.6 12.4,9.4 17,10 C12.4,10.6 10.6,12.4 10,17 C9.4,12.4 7.6,10.6 3,10 C7.6,9.4 9.4,7.6 10,3 Z M18,13 C18.3,15.2 18.8,15.7 21,16 C18.8,16.3 18.3,16.8 18,19 C17.7,16.8 17.2,16.3 15,16 C17.2,15.7 17.7,15.2 18,13 Z M17,2 C17.2,3.4 17.6,3.8 19,4 C17.6,4.2 17.2,4.6 17,6 C16.8,4.6 16.4,4.2 15,4 C16.4,3.8 16.8,3.4 17,2 Z", null, DS.Rgb(0.96, 0.78, 0.36)),
		("verse", "Verse", Strings.Common.Lively, "M5,3.5 L19,3.5 A3,3 0 0 1 22,6.5 L22,15 A3,3 0 0 1 19,18 L11.5,18 L6.5,21.8 L6.5,18 L5,18 A3,3 0 0 1 2,15 L2,6.5 A3,3 0 0 1 5,3.5 Z M6.5,8 L6.5,9.8 L17.5,9.8 L17.5,8 Z M6.5,11.7 L6.5,13.5 L14,13.5 L14,11.7 Z", null, DS.Rgb(1.0, 0.62, 0.34))
	};

	private static readonly (string? Fill, string? Stroke, Color Color)[] ExpressiveGlyphs = new(string, string, Color)[30]
	{
		("M2,12 a10,10 0 1 0 20,0 a10,10 0 1 0 -20,0 Z M7.8,9.5 a1.5,1.7 0 1 0 3,0 a1.5,1.7 0 1 0 -3,0 Z M13.2,9.5 a1.5,1.7 0 1 0 3,0 a1.5,1.7 0 1 0 -3,0 Z M7.2,13.4 C8.4,17 15.6,17 16.8,13.4 L15.1,13.4 C14,15.3 10,15.3 8.9,13.4 Z", null, DS.Rgb(1.0, 0.7, 0.3)),
		("M7,12 a5,5 0 1 0 10,0 a5,5 0 1 0 -10,0 Z", "M12,1.8 L12,3.6 M12,20.4 L12,22.2 M1.8,12 L3.6,12 M20.4,12 L22.2,12 M4.8,4.8 L6.1,6.1 M17.9,17.9 L19.2,19.2 M4.8,19.2 L6.1,17.9 M17.9,6.1 L19.2,4.8", DS.Rgb(1.0, 0.84, 0.36)),
		(null, "M3,8 L14,8 C16,8 17,6.8 17,5.5 C17,4.2 16,3.2 14.7,3.2 C13.6,3.2 12.8,3.9 12.5,4.8 M3,12 L19,12 C20.8,12 22,13.2 22,14.8 C22,16.4 20.8,17.5 19.3,17.5 C18,17.5 17.1,16.7 16.8,15.6 M3,16 L11,16 C12.6,16 13.6,17.1 13.6,18.5 C13.6,19.9 12.6,20.8 11.3,20.8", DS.Rgb(0.52, 0.8, 0.92)),
		("M13.5,2 L4.5,13.5 L11,13.5 L10,22 L19.5,10 L13,10 Z", null, DS.Rgb(1.0, 0.48, 0.36)),
		("M12,2 C12.9,8.6 15.4,11.1 22,12 C15.4,12.9 12.9,15.4 12,22 C11.1,15.4 8.6,12.9 2,12 C8.6,11.1 11.1,8.6 12,2 Z", null, DS.Rgb(0.98, 0.56, 0.8)),
		("M12,2 C12.6,5.6 17.8,8.4 17.8,14.2 C17.8,18.6 15.2,22 12,22 C8.8,22 6.2,18.8 6.2,15.2 C6.2,12.2 7.8,10.3 9.2,9 C9.2,11 10,12.4 11.2,13 C10.8,9.4 11,5.4 12,2 Z", null, DS.Rgb(0.96, 0.58, 0.4)),
		("M7,21 C4.8,19.2 4,16.8 4,14 L4,9.5 C4,8.7 4.7,8 5.5,8 C6.3,8 7,8.7 7,9.5 L7,12 L8,12 L8,4.5 C8,3.7 8.7,3 9.5,3 C10.3,3 11,3.7 11,4.5 L11,11 L12,11 L12,3.5 C12,2.7 12.7,2 13.5,2 C14.3,2 15,2.7 15,3.5 L15,11 L16,11 L16,5 C16,4.2 16.7,3.5 17.5,3.5 C18.3,3.5 19,4.2 19,5 L19,15 C19,18.9 16.4,22 12.6,22 L10.5,22 C9.2,22 8,21.7 7,21 Z", "M20.8,2.6 C21.8,3.4 22.3,4.4 22.4,5.6", DS.Rgb(0.5, 0.78, 0.54)),
		("M3,21 L8.2,7.6 L16.4,15.8 Z", "M13,3 L13.6,5.6 M17,7.2 C18.6,6.2 20,6.6 21,7.8 M18.4,11.2 L21,11.8 M10.4,5.4 C11.1,4.5 11.1,3.5 10.5,2.7", DS.Rgb(0.7, 0.52, 0.96)),
		("M12,2 L21,12 L12,22 L3,12 Z", null, DS.Rgb(0.4, 0.62, 0.96)),
		("M3,4.5 C5.8,3.6 8.9,3.8 11.2,5.4 L11.2,20.4 C8.9,18.9 5.8,18.7 3,19.6 Z M12.8,5.4 C15.1,3.8 18.2,3.6 21,4.5 L21,19.6 C18.2,18.7 15.1,18.9 12.8,20.4 Z", null, DS.Rgb(0.58, 0.64, 0.74)),
		("M12,2 L20,5 L20,11 C20,16.2 16.6,20.4 12,22 C7.4,20.4 4,16.2 4,11 L4,5 Z", null, DS.Rgb(0.46, 0.56, 0.7)),
		("M7,13.5 a5,5 0 0 1 10,0 Z", "M12,3.5 L12,5.5 M5.4,6.6 L6.8,8 M18.6,6.6 L17.2,8 M2.5,13.5 L4.5,13.5 M19.5,13.5 L21.5,13.5 M4,17 L20,17 M7,20.5 L17,20.5", DS.Rgb(0.98, 0.74, 0.5)),
		("M12,2.5 L14.9,8.6 L21.5,9.4 L16.6,13.9 L17.9,20.5 L12,17.2 L6.1,20.5 L7.4,13.9 L2.5,9.4 L9.1,8.6 Z", null, DS.Rgb(1.0, 0.8, 0.3)),
		("M7,19.5 C4.2,19.5 2,17.4 2,14.7 C2,12.3 3.8,10.3 6.1,10 C6.8,6.9 9.4,4.5 12.6,4.5 C16.1,4.5 18.9,7.2 19.1,10.6 C21,11.2 22.3,12.9 22.3,15 C22.3,17.5 20.3,19.5 17.8,19.5 Z", null, DS.Rgb(0.66, 0.78, 0.92)),
		("M12,2.5 C12,2.5 5,10.4 5,14.8 C5,18.7 8.1,21.8 12,21.8 C15.9,21.8 19,18.7 19,14.8 C19,10.4 12,2.5 12,2.5 Z", null, DS.Rgb(0.38, 0.72, 0.96)),
		("M15,3 A9.3,9.3 0 1 0 21,15.6 A7.4,7.4 0 0 1 15,3 Z", null, DS.Rgb(0.62, 0.58, 0.86)),
		("M3,10 h2 v4 h-2 z M7,7 h2 v10 h-2 z M11,3 h2 v18 h-2 z M15,6 h2 v12 h-2 z M19,9 h2 v6 h-2 z", null, DS.Rgb(0.52, 0.66, 0.92)),
		("M12,2 L14.2,4.2 L17.3,3.6 L18.1,6.6 L21,7.8 L20.1,10.8 L21.9,13.4 L19.4,15.3 L19.4,18.4 L16.3,18.8 L14.6,21.5 L12,20 L9.4,21.5 L7.7,18.8 L4.6,18.4 L4.6,15.3 L2.1,13.4 L3.9,10.8 L3,7.8 L5.9,6.6 L6.7,3.6 L9.8,4.2 Z", null, DS.Rgb(0.9, 0.56, 0.74)),
		("M8,4.6 L11,6.3 L11,9.8 L8,11.5 L5,9.8 L5,6.3 Z M16,4.6 L19,6.3 L19,9.8 L16,11.5 L13,9.8 L13,6.3 Z M12,12.3 L15,14 L15,17.5 L12,19.2 L9,17.5 L9,14 Z", null, DS.Rgb(0.44, 0.8, 0.76)),
		("M1.5,20 L8.5,8 L12.4,14.6 L15.5,9.5 L22.5,20 Z", null, DS.Rgb(0.64, 0.56, 0.48)),
		("M12,2 C8.1,2 5,5 5,8.8 C5,11.3 6.3,13.1 7.8,14.5 C8.6,15.2 9,16 9,17 L15,17 C15,16 15.4,15.2 16.2,14.5 C17.7,13.1 19,11.3 19,8.8 C19,5 15.9,2 12,2 Z M9,18.5 L15,18.5 L15,19.8 L9,19.8 Z M10,21 L14,21 C14,21.8 13.1,22.4 12,22.4 C10.9,22.4 10,21.8 10,21 Z", null, DS.Rgb(0.98, 0.84, 0.42)),
		(Voices[4].Fill, null, DS.Rgb(0.96, 0.5, 0.62)),
		("M12,5 A8,8 0 1 0 19.5,16.5 A6.4,6.4 0 0 1 12,5 Z M18,2 C18.3,3.7 18.8,4.2 20.5,4.5 C18.8,4.8 18.3,5.3 18,7 C17.7,5.3 17.2,4.8 15.5,4.5 C17.2,4.2 17.7,3.7 18,2 Z", null, DS.Rgb(0.8, 0.74, 0.92)),
		("M2,13.5 L13,4.5 L11.5,10.5 L22,10.5 L11,19.5 L12.5,13.5 Z", null, DS.Rgb(0.4, 0.58, 0.8)),
		("M2,12 a10,10 0 1 0 20,0 a10,10 0 1 0 -20,0 Z M7,8.6 L17,8.6 L17,10.6 L7,10.6 Z M7,13.4 L17,13.4 L17,15.4 L7,15.4 Z", null, DS.Rgb(0.56, 0.7, 0.66)),
		(Voices[7].Fill, null, DS.Rgb(0.54, 0.72, 0.44)),
		("M2,12 a10,10 0 1 0 20,0 a10,10 0 1 0 -20,0 Z M6.5,11 L13.8,11 L11,8.2 L12.4,6.8 L17.6,12 L12.4,17.2 L11,15.8 L13.8,13 L6.5,13 Z", null, DS.Rgb(0.96, 0.56, 0.4)),
		("M4,6 L17,6 L17,12.5 C17,15.5 14.5,18 11.5,18 L9.5,18 C6.5,18 4,15.5 4,12.5 Z M17,7.5 L18.5,7.5 C20.4,7.5 21.8,8.9 21.8,10.6 C21.8,12.4 20.4,13.8 18.5,13.8 L16.8,13.8 L17,12 L18.5,12 C19.3,12 19.9,11.4 19.9,10.6 C19.9,9.9 19.3,9.3 18.5,9.3 L17,9.3 Z M2.5,19.5 L18.5,19.5 C18.5,20.6 17.6,21.5 16.5,21.5 L4.5,21.5 C3.4,21.5 2.5,20.6 2.5,19.5 Z", null, DS.Rgb(0.74, 0.58, 0.44)),
		(Voices[5].Fill, null, DS.Rgb(0.96, 0.6, 0.7)),
		("M12,3 L23,8.5 L12,14 L1,8.5 Z M5.5,11.5 L5.5,16 C7,18 9.4,19 12,19 C14.6,19 17,18 18.5,16 L18.5,11.5 L12,14.8 Z", "M21,9.5 L21,15", DS.Rgb(0.5, 0.62, 0.9))
	};

	private static readonly (double Multiplier, string Label)[] Speeds = new(double, string)[5]
	{
		(0.5, "0.5x"),
		(0.75, "0.75x"),
		(1.0, "1x"),
		(1.25, "1.25x"),
		(1.5, "1.5x")
	};

	private IReadOnlyList<AudioDeviceInfo> captureDevices = Array.Empty<AudioDeviceInfo>();

	private IReadOnlyList<AudioDeviceInfo> renderDevices = Array.Empty<AudioDeviceInfo>();

	private MediaPlayer? voicePreview;

	private int voicePreviewRequest;

	private readonly Dictionary<string, FrameworkElement> previewSpinners = new Dictionary<string, FrameworkElement>();

	private DispatcherTimer? previewSpinnerTimer;

	private WasapiMicrophoneCapture? micTest;

	private DispatcherTimer? micTestTimer;

	private double micTestLevel;

	private bool micTestHeard;

	private DateTime micTestStarted;

	private string micTestStatus = Strings.Voice.TapToTestSelected;

	private Color micTestStatusColor;

	private StackPanel? micBars;

	private TextBlock? micStatusText;

	private GelButton? micTestButton;

	private bool audioDeviceChangesHooked;

	private bool audioDeviceUnloadHooked;

	private readonly SettingsHost host;

	private readonly AppServices s;

	private readonly IAppActions actions;

	private readonly StackPanel sidebarItems = new StackPanel
	{
		Spacing = 16.0
	};

	private readonly ColumnDefinition sidebarColumn = new ColumnDefinition
	{
		Width = new GridLength(228.0)
	};

	private readonly ContentControl content = new ContentControl
	{
		HorizontalContentAlignment = HorizontalAlignment.Stretch,
		VerticalContentAlignment = VerticalAlignment.Stretch,
		IsTabStop = false
	};

	private readonly ScrollViewer scroller;

	private readonly Grid overlayLayer = new Grid();

	private readonly Microsoft.UI.Dispatching.DispatcherQueue dq;

	private readonly MessagesPalette look = MessagesPalette.Current;

	private SettingsWindow.Page page;

	private int quietWrites;

	private bool isShown = true;

	private bool subscribed;

	private bool loadedBefore;

	private readonly Grid sidebar;

	private SettingsWindow.Page? lastBuiltPage;

	private bool renderQueued;

	private readonly Dictionary<SettingsWindow.Page, (Pressable Row, FrameworkElement Chip, TextBlock Text)> sidebarRows = new Dictionary<SettingsWindow.Page, (Pressable, FrameworkElement, TextBlock)>();

	private readonly Dictionary<SettingsWindow.Page, bool> sidebarRowSelected = new Dictionary<SettingsWindow.Page, bool>();

	private string? sidebarSignature;

	private static readonly Dictionary<string, BitmapImage> AvatarImages = new Dictionary<string, BitmapImage>();

	private bool billingHooked;

	private string? shownPlanSignature;

	private static (string Name, string Glyph)[] DeletionReasons => new(string, string)[6]
	{
		(Strings.Account.NotUsefulForMe, "\ue9ce"),
		(Strings.Account.TooBuggy, "\uebe8"),
		(Strings.Account.TooExpensive, "\ue8c7"),
		(Strings.Account.PrivacyConcerns, "\ue72e"),
		(Strings.Account.FoundSomethingBetter, "\ue734"),
		(Strings.Common.Other, "\ue712")
	};

	public static BillingOverview? DemoBillingOverview { get; set; }

	private bool IsOnOriginalPlan
	{
		get
		{
			BillingUi? billing = host.Billing;
			if (billing == null)
			{
				return false;
			}
			return billing.State.Credits?.CanSwitchNow == true;
		}
	}

	public static AgentIntegrationCatalog? DemoCatalog { get; set; }

	private static string LanguagePageTitle
	{
		get
		{
			string language = Strings.Common.Language;
			if (!(language == "Language"))
			{
				return Strings.Settings.Language(language);
			}
			return language;
		}
	}

	public bool IsSurfaceSettled
	{
		get
		{
			return isSurfaceSettled;
		}
		set
		{
			if (isSurfaceSettled != value)
			{
				isSurfaceSettled = value;
				if (page == SettingsWindow.Page.Referral)
				{
					Render();
				}
			}
		}
	}

	public bool ReferralShowsSkeleton
	{
		get
		{
			if (page == SettingsWindow.Page.Referral && host.IsSignedIn && !referralFailed)
			{
				if (isSurfaceSettled && referralPageSettled)
				{
					return referral == null;
				}
				return true;
			}
			return false;
		}
	}

	public JsonObject? ReferralForTests => referral;

	public int ReferralRequestsForTests { get; private set; }

	private InviterReward InviterRewardForPlan
	{
		get
		{
			BillingStateService billingStateService = host.Billing?.State;
			if (billingStateService == null)
			{
				return InviterReward.ProMonth;
			}
			return InviteRewards.ForPlan(billingStateService.IsUnlimited, billingStateService.IsReferralProMonth, billingStateService.CurrentTier, billingStateService.IsTeamManagedPlan, billingStateService.Credits?.IsCredits ?? false);
		}
	}

	private bool EarnsFreeResets => InviterRewardForPlan == InviterReward.FreeReset;

	private ShortcutRecorder Recorder
	{
		get
		{
			if (recorder != null)
			{
				return recorder;
			}
			recorder = new ShortcutRecorder(dq);
			recorder.Validate = delegate(ShortcutRecorder.Slot slot, HotkeyBinding binding)
			{
				HotkeyBindings b = host.Read((AppSettings x) => x.EffectiveHotkeys);
				ShortcutRecorder.Slot? slot2 = HotkeyRules.Conflict(b, slot, binding);
				if (!slot2.HasValue)
				{
					return (string?)null;
				}
				ShortcutRecorder.Slot valueOrDefault = slot2.GetValueOrDefault();
				return ShortcutCaptureRules.ConflictLine(binding, HotkeyRules.Title(valueOrDefault), HotkeyRules.Get(b, valueOrDefault));
			};
			recorder.Changed += delegate
			{
				SetMonitorRecording(recorder.Mode.HasValue);
				if (page == SettingsWindow.Page.Shortcuts)
				{
					Render();
				}
			};
			return recorder;
		}
	}

	public SettingsWindow.Page CurrentPage => page;

	public SettingsHost Host => host;

	public double SidebarWidth
	{
		set
		{
			sidebarColumn.Width = new GridLength(value);
		}
	}

	private bool ShowsBillingSettings => host.Billing?.State.ShowsBillingSettings ?? true;

	public event Action<SettingsWindow.Page>? PageChanged;

	private FrameworkElement AccountPage()
	{
		if (!s.Auth.IsSignedIn)
		{
			GelButton gelButton = new GelButton(Strings.Common.SignInWithGoogle, GelAppearance.PrimaryBlue, GelButton.Sizing.Compact, 100.0)
			{
				HorizontalAlignment = HorizontalAlignment.Left
			};
			gelButton.Click += delegate
			{
				actions.SignIn();
			};
			StackPanel stackPanel = new StackPanel
			{
				Spacing = 12.0,
				Padding = new Thickness(16.0),
				Children = 
				{
					(UIElement)Ui.Text(Strings.Settings.YoureNotSignedIn, 14.0, FontWeights.SemiBold, SK.TextPrimary),
					(UIElement)Ui.Text(Strings.Settings.SignInToSync, 11.5, FontWeights.Medium, SK.TextSecondary, TextAlignment.Left, 0, wrap: true),
					(UIElement)gelButton
				}
			};
			GelButton gelButton2 = DevSignIn.Button(actions, GelButton.Sizing.Compact);
			if ((object)gelButton2 != null)
			{
				gelButton2.HorizontalAlignment = HorizontalAlignment.Left;
				stackPanel.Children.Add(gelButton2);
			}
			return SK.Scaffold(Strings.Common.Account, Strings.Settings.YourPlanUsageAnd, new global::_003C_003Ez__ReadOnlySingleElementList<FrameworkElement>(SK.Group(null, stackPanel)));
		}
		return SK.Scaffold(Strings.Common.Account, Strings.Settings.YourPlanUsageAnd, new global::_003C_003Ez__ReadOnlyArray<FrameworkElement>(new FrameworkElement[2]
		{
			PlanGroup(),
			AccountActionsGroup()
		}));
	}

	private FrameworkElement PlanGroup()
	{
		StackPanel body = new StackPanel
		{
			Spacing = 14.0,
			Padding = new Thickness(16.0)
		};
		BillingUi billing = host.Billing;
		if (billing == null)
		{
			body.Children.Add(Ui.Text(Strings.Settings.YourPlanShowsHere, 11.5, FontWeights.Medium, SK.TextSecondary, TextAlignment.Left, 0, wrap: true));
			return SK.Group(Strings.Common.Plan, body);
		}
		BillingPlanCard planCard = billing.PlanCard;
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 5.0
		};
		stackPanel.Children.Add(Ui.Text(planCard.Title, 14.0, FontWeights.SemiBold, SK.TextPrimary, TextAlignment.Left, 0, wrap: true));
		TextBlock descriptionText = null;
		string description = planCard.Description;
		if (description != null)
		{
			descriptionText = Ui.Text(description, 11.5, FontWeights.Medium, SK.TextSecondary, TextAlignment.Left, 0, wrap: true);
			descriptionText.HorizontalAlignment = HorizontalAlignment.Left;
			stackPanel.Children.Add(descriptionText);
		}
		string teamLabel = planCard.TeamLabel;
		if (teamLabel != null)
		{
			stackPanel.Children.Add(Ui.H(5.0, Icons.Glyph("\ue716", 10.0, SK.TextSecondary), Ui.Text(teamLabel, 11.0, FontWeights.SemiBold, SK.TextSecondary)));
		}
		string errorText = planCard.ErrorText;
		if (errorText != null)
		{
			stackPanel.Children.Add(Ui.Text(errorText, 11.0, FontWeights.SemiBold, SK.Destructive, TextAlignment.Left, 0, wrap: true));
		}
		string cancellationLabel = planCard.CancellationLabel;
		if (cancellationLabel != null)
		{
			stackPanel.Children.Add(SK.Alert(cancellationLabel, SK.Warning));
		}
		string referralProLabel = planCard.ReferralProLabel;
		if (referralProLabel != null)
		{
			stackPanel.Children.Add(Ui.H(5.0, Icons.PathIcon("M3,8 h18 v4 h-18 z M4,13 h7 v8 h-7 z M13,13 h7 v8 h-7 z M11,8 h2 v13 h-2 z M12,7.5 C10.5,4 7.5,3 6.6,4.6 C5.7,6.2 8,7.6 12,7.5 Z M12,7.5 C13.5,4 16.5,3 17.4,4.6 C18.3,6.2 16,7.6 12,7.5 Z", 10.0, SK.Positive), Ui.Text(referralProLabel, 11.0, FontWeights.SemiBold, SK.Positive)));
		}
		body.Children.Add(stackPanel);
		string creditsNotice = planCard.CreditsNotice;
		if (creditsNotice != null)
		{
			body.Children.Add(CreditsNoticeBox(creditsNotice));
		}
		Grid meters;
		if (planCard.Meters.Count > 0)
		{
			meters = new Grid
			{
				ColumnSpacing = 20.0
			};
			for (int i = 0; i < planCard.Meters.Count; i++)
			{
				meters.ColumnDefinitions.Add(new ColumnDefinition());
				FrameworkElement frameworkElement = UsageMeter(planCard.Meters[i].Title, planCard.Meters[i].ValueText, planCard.Meters[i].Progress, planCard.Meters[i].Level);
				Grid.SetColumn(frameworkElement, i);
				meters.Children.Add(frameworkElement);
			}
			if (planCard.Meters.Count == 1)
			{
				meters.HorizontalAlignment = HorizontalAlignment.Left;
				meters.Width = 420.0;
				if ((object)descriptionText != null)
				{
					descriptionText.SizeChanged += delegate
					{
						Fit();
					};
				}
				body.SizeChanged += delegate(object _, SizeChangedEventArgs e)
				{
					meters.MaxWidth = Math.Max(0.0, e.NewSize.Width - body.Padding.Left - body.Padding.Right);
				};
			}
			body.Children.Add(meters);
		}
		WrapPanel wrapPanel = SK.Wrap(10.0);
		StackPanel stackPanel2 = Ui.H(16.0);
		foreach (BillingPlanAction action in planCard.Actions)
		{
			if (action.Style == BillingActionStyle.QuietLink)
			{
				BillingPlanActionKind linkKind = action.Kind;
				stackPanel2.Children.Add(QuietLink(action.Title, delegate
				{
					RunPlanActionAsync(billing, linkKind);
				}));
				continue;
			}
			GelAppearance appearance = action.Style switch
			{
				BillingActionStyle.Primary => GelAppearance.PrimaryBlue, 
				BillingActionStyle.SecondaryWhite => GelAppearance.SecondaryWhite, 
				_ => GelAppearance.SecondaryOutline, 
			};
			bool num = action.Kind == BillingPlanActionKind.KeepPlan && keepingPlanFromAccount;
			GelButton gelButton = new GelButton(iconGlyph: (action.Kind != BillingPlanActionKind.ResetCredits) ? null : ClickyInkIcon.Resolve("arrow.counterclockwise")?.ToString(), title: num ? HeyClicky.Core.Billing.BillingPlanCard.KeepPlanBusyTitle : action.Title, appearance: appearance, size: GelButton.Sizing.Large, cornerRadius: 100.0);
			if (action.Kind == BillingPlanActionKind.KeepPlan)
			{
				gelButton.IsEnabledGel = !keepingPlanFromAccount;
			}
			BillingPlanActionKind kind = action.Kind;
			gelButton.Click += delegate
			{
				RunPlanActionAsync(billing, kind);
			};
			wrapPanel.Children.Add(gelButton);
		}
		if (wrapPanel.Children.Count > 0)
		{
			body.Children.Add(wrapPanel);
		}
		if (stackPanel2.Children.Count > 0)
		{
			body.Children.Add(stackPanel2);
		}
		string text = billingActionError;
		if (text != null)
		{
			body.Children.Add(SK.Alert(text, SK.Destructive));
		}
		return SK.Group(Strings.Common.Plan, body);
		void Fit()
		{
			Grid grid = meters;
			double val;
			if ((object)descriptionText != null && descriptionText.ActualWidth > 0.0)
			{
				TextBlock textBlock = descriptionText;
				val = textBlock.ActualWidth;
			}
			else
			{
				val = 420.0;
			}
			grid.Width = Math.Max(280.0, val);
		}
	}

	private static FrameworkElement QuietLink(string title, Action onClick)
	{
		TextBlock label = Ui.Text(title, 12.0, FontWeights.Medium, SK.TextSecondary);
		Pressable pressable = new Pressable();
		pressable.HorizontalAlignment = HorizontalAlignment.Left;
		pressable.Children.Add(label);
		pressable.HoverChanged += delegate(bool hovered)
		{
			label.Foreground = Ui.Brush(hovered ? SK.TextPrimary : SK.TextSecondary);
			label.TextDecorations = (hovered ? TextDecorations.Underline : TextDecorations.None);
		};
		pressable.Click += onClick;
		AutomationProperties.SetName(pressable, title);
		return pressable;
	}

	private async Task RunPlanActionAsync(BillingUi billing, BillingPlanActionKind kind)
	{
		billingActionError = null;
		Log.Info("settings", $"plan action: {kind}");
		switch (kind)
		{
		case BillingPlanActionKind.FixPayment:
		case BillingPlanActionKind.ManageSubscription:
			OpenBillingPage(BillingPageIntent.Overview);
			return;
		case BillingPlanActionKind.CancelPlan:
			OpenBillingPage(BillingPageIntent.Cancel);
			return;
		case BillingPlanActionKind.KeepPlan:
			await KeepPlanFromAccountAsync(billing);
			return;
		case BillingPlanActionKind.SwitchToYearly:
		{
			bool flag = billing.ManagesPlanInApp;
			if (flag)
			{
				string currentTier = billing.State.CurrentTier;
				bool flag2 = ((currentTier == "pro" || currentTier == "max") ? true : false);
				flag = flag2;
			}
			if (flag)
			{
				ClickyAnalytics.TrackAnnualBillingSwitchClicked(billing.State.CurrentTier);
				await billing.ShowPlanChangeAsync(billing.State.CurrentTier, "year");
				return;
			}
			break;
		}
		}
		string error = await billing.RunPlanActionAsync(kind);
		dq.TryEnqueue(delegate
		{
			billingActionError = error;
			if (page == SettingsWindow.Page.Account)
			{
				Render();
			}
		});
	}

	private async Task KeepPlanFromAccountAsync(BillingUi billing)
	{
		if (keepingPlanFromAccount)
		{
			return;
		}
		WorkerClient worker = host.Worker;
		if (worker == null)
		{
			return;
		}
		keepingPlanFromAccount = true;
		if (page == SettingsWindow.Page.Account)
		{
			Render();
		}
		string error = null;
		try
		{
			await worker.ManageBillingAsync("resume");
			TrackBillingPlanResumed(billingOverview?.Plan.Tier ?? billing.State.CurrentTier, fromCancelledScreen: false);
			await billing.RefreshAsync();
			if ((object)billingOverview != null)
			{
				await LoadBillingAsync();
			}
		}
		catch (Exception ex) when (!(ex is OutOfMemoryException))
		{
			Log.Warn("settings", "keep plan failed: " + ex.Message);
			error = ServerMessageOf(ex) ?? HeyClicky.Core.Billing.BillingPlanCard.ActionErrorText(signedOut: false);
		}
		dq.TryEnqueue(delegate
		{
			keepingPlanFromAccount = false;
			billingActionError = error;
			if (page == SettingsWindow.Page.Account)
			{
				Render();
			}
		});
	}

	private static FrameworkElement CreditsNoticeBox(string text)
	{
		TextBlock textBlock = Icons.Glyph("\ue946", 11.0, SK.TextSecondary);
		textBlock.VerticalAlignment = VerticalAlignment.Top;
		textBlock.Margin = new Thickness(0.0, 2.0, 0.0, 0.0);
		TextBlock textBlock2 = Ui.Text(text, 11.5, FontWeights.Medium, SK.TextPrimary, TextAlignment.Left, 0, wrap: true);
		Grid grid = new Grid
		{
			ColumnSpacing = 8.0
		};
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition());
		Grid.SetColumn(textBlock2, 1);
		grid.Children.Add(textBlock);
		grid.Children.Add(textBlock2);
		return new Border
		{
			Child = grid,
			Padding = new Thickness(12.0, 10.0, 12.0, 10.0),
			CornerRadius = new CornerRadius(10.0),
			Background = Ui.Brush(DS.WithAlpha(SK.Ink, 0.05)),
			BorderBrush = Ui.Brush(DS.WithAlpha(SK.Ink, 0.08)),
			BorderThickness = new Thickness(0.5)
		};
	}

	private static FrameworkElement UsageMeter(string title, string value, double progress, UsageLevel level = UsageLevel.Plenty)
	{
		Grid grid = new Grid
		{
			Height = 5.0
		};
		grid.Children.Add(new Border
		{
			Background = Ui.Brush(DS.WithAlpha(SK.Ink, 0.1))
		}.Capsule());
		Border border = new Border();
		Border border2 = border;
		border2.Background = Ui.Brush(level switch
		{
			UsageLevel.AlmostOut => SK.Destructive, 
			UsageLevel.Low => UsageTint.Low, 
			_ => DS.WithAlpha(SK.Ink, 0.85), 
		});
		border.HorizontalAlignment = HorizontalAlignment.Left;
		border.Width = 4.0;
		Border fill = border.Capsule();
		grid.Children.Add(fill);
		grid.SizeChanged += delegate(object _, SizeChangedEventArgs e)
		{
			fill.Width = Math.Max(4.0, e.NewSize.Width * Math.Clamp(progress, 0.0, 1.0));
		};
		return new StackPanel
		{
			Spacing = 4.0,
			Children = 
			{
				(UIElement)Ui.Text(title, 10.5, FontWeights.Medium, SK.TextTertiary),
				(UIElement)Ui.Text(value, 12.0, FontWeights.SemiBold, SK.TextPrimary),
				(UIElement)grid
			}
		};
	}

	private FrameworkElement AccountActionsGroup()
	{
		return SK.Group(Strings.Common.Account, SK.ActionRow(Strings.Settings.LogOut, s.Auth.User?.Email, delegate
		{
			Log.Info("settings", "log out");
			s.Auth.SignOutAsync();
		}, null, null), SK.ActionRow(Strings.Settings.DeleteAccount, Strings.Settings.PermanentlyEraseYourAccount, ShowAccountDeletion, null, null, destructive: true), SK.ActionRow(Strings.Common.QuitHeyclicky, null, actions.Quit, null, null, destructive: true));
	}

	private void ShowAccountDeletion()
	{
		Log.Info("settings", "account deletion: opened");
		DeletionStep step = DeletionStep.Reason;
		string picked = null;
		string detail = "";
		string confirmation = "";
		string error = null;
		bool deleting = false;
		GelButton deleteButton = null;
		Grid card = new Grid
		{
			Width = 400.0,
			Padding = new Thickness(24.0),
			CornerRadius = new CornerRadius(14.0)
		};
		Build();
		ShowOverlay(new Grid
		{
			Width = 400.0,
			Children = 
			{
				(UIElement)ClickyDottedSurface.PanelBackground(),
				(UIElement)card
			}
		});
		void Build()
		{
			card.Children.Clear();
			StackPanel stackPanel = new StackPanel
			{
				HorizontalAlignment = HorizontalAlignment.Stretch
			};
			Color color = DS.CursorColor(host.Read((AppSettings x) => x.CursorColorHex));
			Grid grid = new Grid
			{
				Height = 50.0,
				Width = 50.0,
				HorizontalAlignment = HorizontalAlignment.Center,
				Margin = new Thickness(0.0, 0.0, 0.0, 18.0)
			};
			grid.Children.Add(Ui.GlowSpot(color, 0.45, 80.0, 0.3).Pad(-15.0));
			grid.Children.Add(IntroMark.Create(34.0, color).Center());
			stackPanel.Children.Add(grid);
			string text = step switch
			{
				DeletionStep.Reason => Strings.Account.DeleteYourAccountForever, 
				DeletionStep.TypeToConfirm => Strings.Account.OneLastStep, 
				_ => Strings.Account.DoneTakeCare, 
			};
			object text2 = step switch
			{
				DeletionStep.Reason => Strings.Account.ThisWipesYourChats, 
				DeletionStep.TypeToConfirm => Strings.Settings.TypeDeleteInAll, 
				_ => Strings.Account.YourAccountAndEverything, 
			};
			stackPanel.Children.Add(Ui.Text(text, 20.0, FontWeights.SemiBold, DS.Colors.TextPrimary, TextAlignment.Center, 0, wrap: true));
			TextBlock textBlock = Ui.Text((string)text2, 13.0, FontWeights.Medium, DS.Colors.TextSecondary, TextAlignment.Center, 0, wrap: true);
			textBlock.Margin = new Thickness(0.0, 8.0, 0.0, 0.0);
			textBlock.LineHeight = 19.0;
			stackPanel.Children.Add(textBlock);
			if (step == DeletionStep.Reason)
			{
				WrapPanel wrapPanel = new WrapPanel
				{
					Spacing = 8.0,
					Margin = new Thickness(0.0, 22.0, 0.0, 0.0),
					HorizontalAlignment = HorizontalAlignment.Center
				};
				(string, string)[] deletionReasons = DeletionReasons;
				for (int num = 0; num < deletionReasons.Length; num++)
				{
					(string, string) tuple = deletionReasons[num];
					string name = tuple.Item1;
					string item = tuple.Item2;
					bool isPicked = picked == name;
					Pressable chip = new Pressable
					{
						CornerRadius = new CornerRadius(100.0),
						Background = Ui.Brush(isPicked ? Colors.White : DS.White(0.05)),
						BorderBrush = Ui.Brush(DS.White(isPicked ? 0.0 : 0.1)),
						BorderThickness = new Thickness(0.5)
					}.Capsule();
					chip.Children.Add(Ui.H(7.0, Icons.Glyph(item, 13.0, isPicked ? DS.Black(0.7) : DS.Colors.TextSecondary), Ui.Text(name, 13.0, FontWeights.Medium, isPicked ? DS.Black(0.9) : DS.Colors.TextPrimary)).Pad(13.0, 9.0, 13.0, 9.0));
					chip.HoverChanged += delegate(bool h)
					{
						if (!isPicked)
						{
							chip.Background = Ui.Brush(DS.White(h ? 0.12 : 0.05));
						}
					};
					chip.Click += delegate
					{
						picked = ((picked == name) ? null : name);
						Build();
					};
					wrapPanel.Children.Add(chip);
				}
				stackPanel.Children.Add(wrapPanel);
				(Grid Box, TextBox Input) tuple2 = SK.SearchField(Strings.Account.AnythingMoreYouWant, detail ?? "", delegate(string t)
				{
					detail = ((t.Length > 500) ? t.Substring(0, 500) : t);
				}, magnifier: false, 13.0);
				Grid item2 = tuple2.Box;
				TextBox item3 = tuple2.Input;
				item3.AcceptsReturn = true;
				item3.TextWrapping = TextWrapping.Wrap;
				item3.MinHeight = 52.0;
				item3.MaxHeight = 90.0;
				item3.CornerRadius = new CornerRadius(12.0);
				item2.MaxWidth = 320.0;
				item2.Margin = new Thickness(0.0, 14.0, 0.0, 0.0);
				stackPanel.Children.Add(item2);
				stackPanel.Children.Add(TwoButtons(Strings.Common.NeverMind, delegate
				{
					HideOverlay();
					Log.Info("settings", "account deletion: cancelled");
				}, Strings.Common.Continue, GelAppearance.PrimaryBlue, delegate
				{
					step = DeletionStep.TypeToConfirm;
					Build();
				}, rightEnabled: true));
			}
			else if (step == DeletionStep.TypeToConfirm)
			{
				var (grid2, input) = SK.SearchField("DELETE", confirmation ?? "", delegate(string t)
				{
					confirmation = t;
					UpdateDeleteButton();
				}, magnifier: false, 15.0);
				input.FontFamily = DS.Fonts.Mono;
				input.FontWeight = FontWeights.SemiBold;
				input.TextAlignment = TextAlignment.Center;
				input.CornerRadius = new CornerRadius(12.0);
				grid2.MaxWidth = 200.0;
				grid2.Margin = new Thickness(0.0, 22.0, 0.0, 0.0);
				input.Loaded += delegate
				{
					input.Focus(FocusState.Programmatic);
				};
				stackPanel.Children.Add(grid2);
				FrameworkElement frameworkElement = TwoButtons(Strings.Common.GoBack, delegate
				{
					error = null;
					confirmation = "";
					step = DeletionStep.Reason;
					Build();
				}, deleting ? Strings.Common.Deleting : Strings.Common.DeleteForever, GelAppearance.PrimaryBlue, delegate
				{
					PerformDeletion();
				}, confirmation?.Trim() == "DELETE" && !deleting);
				stackPanel.Children.Add(frameworkElement);
				deleteButton = (GelButton)((Grid)frameworkElement).Children[1];
				input.KeyDown += delegate(object _, KeyRoutedEventArgs e)
				{
					if (e.Key == VirtualKey.Enter && confirmation?.Trim() == "DELETE")
					{
						_ = PerformDeletion();
					}
				};
				if (error != null)
				{
					TextBlock textBlock2 = Ui.Text(error, 11.5, FontWeights.SemiBold, DS.Rgb(1.0, 0.62, 0.55), TextAlignment.Center, 0, wrap: true);
					textBlock2.Margin = new Thickness(0.0, 12.0, 0.0, 0.0);
					stackPanel.Children.Add(textBlock2);
				}
			}
			card.Children.Add(stackPanel);
			if (step != DeletionStep.Farewell)
			{
				Pressable pressable = new Pressable
				{
					Width = 22.0,
					Height = 22.0,
					CornerRadius = new CornerRadius(11.0),
					Background = Ui.Brush(DS.White(0.08)),
					HorizontalAlignment = HorizontalAlignment.Right,
					VerticalAlignment = VerticalAlignment.Top,
					Margin = new Thickness(0.0, -14.0, -14.0, 0.0)
				};
				TextBlock textBlock3 = Icons.Glyph("\ue711", 10.0, DS.White(0.72));
				textBlock3.FontWeight = FontWeights.Bold;
				pressable.Children.Add(textBlock3);
				pressable.Enabled = !deleting;
				pressable.Click += HideOverlay;
				card.Children.Add(pressable);
			}
		}
		async Task PerformDeletion()
		{
			if (deleting || confirmation?.Trim() != "DELETE")
			{
				return;
			}
			deleting = true;
			error = null;
			Build();
			bool flag = string.IsNullOrWhiteSpace(detail);
			string text = ((picked == null) ? ((!flag) ? detail.Trim() : null) : ((!flag) ? (picked + ": " + detail.Trim()) : picked));
			string text2 = text;
			Log.Info("settings", "account deletion: deleting (reason: " + (text2 ?? "none") + ")");
			try
			{
				WorkerClient? obj = host.Worker ?? throw new InvalidOperationException("Account deletion needs the HeyClicky servers.");
				ClickyAnalytics.FlushPendingEvents();
				await obj.DeleteAccountAsync(text2);
				await PurgeLocalAccountDataAsync();
				ClickyAnalytics.TrackAccountDeleted();
				dq.TryEnqueue(delegate
				{
					deleting = false;
					step = DeletionStep.Farewell;
					Build();
				});
				await Task.Delay(2400);
				dq.TryEnqueue(HideOverlay);
			}
			catch (Exception ex)
			{
				Exception ex2 = ex;
				Exception ex3 = ex2;
				Log.Warn("settings", "account deletion failed: " + ex3.Message);
				dq.TryEnqueue(delegate
				{
					deleting = false;
					string text3;
					if (ex3 is WorkerHttpException { Status: 401 })
					{
						text3 = Strings.Settings.YourSignInExpired;
					}
					else
					{
						bool flag2 = ((ex3 is TaskCanceledException || ex3 is HttpRequestException) ? true : false);
						text3 = (flag2 ? Strings.Settings.TheConnectionDroppedBefore("hi@heyclicky.com") : Strings.Settings.NothingWasDeletedPlease("hi@heyclicky.com"));
					}
					error = text3;
					Build();
				});
			}
		}
		void UpdateDeleteButton()
		{
			if ((object)deleteButton != null)
			{
				deleteButton.IsEnabledGel = confirmation?.Trim() == "DELETE" && !deleting;
			}
		}
	}

	private async Task PurgeLocalAccountDataAsync()
	{
		string projectsRoot = host.Agents?.ProjectsRoot;
		string codexHome = host.Agents?.CodexHome;
		try
		{
			AgentService agents = host.Agents;
			if (agents != null)
			{
				agents.ForgetWorkReportsForDeletedAccount(agents.CurrentUserId?.Invoke());
				await agents.SignOutAsync();
				agents.ClickyApps.ForgetAll();
				agents.DeleteAllLocalClickys();
			}
		}
		catch (Exception ex)
		{
			Log.Warn("settings", "purge: agents sign-out: " + ex.Message);
		}
		await s.Auth.SignOutAsync();
		NotchChat.History?.Reset();
		NotchChat.HandOffs?.Reset();
		(s.Presenter as NotchPresenter)?.Updates.Reset();
		ProactiveCoordinator.Current?.ForgetForAccountDeletion();
		ClickyRoster.Shared.ForgetAll();
		await Task.Run(delegate
		{
			AgentHarnessRunnerProcess.Stop();
			DictationTranscriptArchive.DeleteAll();
			string root = AppPaths.Root;
			string[] array = new string[3]
			{
				(projectsRoot == null) ? null : System.IO.Path.Combine(projectsRoot, "agents"),
				(projectsRoot == null) ? null : System.IO.Path.Combine(projectsRoot, "jobs"),
				LessonStore.Root
			};
			foreach (string text in array)
			{
				if (text != null && Directory.Exists(text))
				{
					try
					{
						FileSystem.DeleteDirectory(text, UIOption.OnlyErrorDialogs, RecycleOption.SendToRecycleBin);
						Log.Info("settings", "purge: " + text + " → Recycle Bin");
					}
					catch (Exception ex2)
					{
						Log.Warn("settings", "purge: " + text + ": " + ex2.Message);
					}
				}
			}
			array = new string[8]
			{
				System.IO.Path.Combine(root, "agents"),
				codexHome,
				System.IO.Path.Combine(root, "OneBrain"),
				System.IO.Path.Combine(root, "HeyClickyHistory"),
				System.IO.Path.Combine(root, "Ink"),
				System.IO.Path.Combine(root, "helper"),
				System.IO.Path.Combine(root, "ClickyApps"),
				GoodMorningBrief.ResearchFilePath
			};
			foreach (string text2 in array)
			{
				if (text2 != null)
				{
					try
					{
						if (Directory.Exists(text2))
						{
							Directory.Delete(text2, recursive: true);
							goto IL_0163;
						}
						if (File.Exists(text2))
						{
							File.Delete(text2);
							goto IL_0163;
						}
						goto end_IL_013c;
						IL_0163:
						Log.Info("settings", "purge: " + text2 + " erased");
						end_IL_013c:;
					}
					catch (Exception ex3)
					{
						Log.Warn("settings", "purge: " + text2 + ": " + ex3.Message);
					}
				}
			}
		});
		dq.TryEnqueue(delegate
		{
			GoodMorningBrief.Shared?.RefreshStatusFromDisk();
		});
	}

	private static FrameworkElement TwoButtons(string leftTitle, Action left, string rightTitle, GelAppearance rightAppearance, Action right, bool rightEnabled)
	{
		Grid obj = new Grid
		{
			ColumnSpacing = 10.0,
			MaxWidth = 320.0,
			Margin = new Thickness(0.0, 18.0, 0.0, 0.0),
			ColumnDefinitions = 
			{
				new ColumnDefinition(),
				new ColumnDefinition()
			}
		};
		GelButton gelButton = new GelButton(leftTitle, GelAppearance.SecondaryOutline, GelButton.Sizing.Large, 100.0)
		{
			HorizontalAlignment = HorizontalAlignment.Stretch
		};
		gelButton.Click += left;
		GelButton r = new GelButton(rightTitle, rightAppearance, GelButton.Sizing.Large, 100.0)
		{
			HorizontalAlignment = HorizontalAlignment.Stretch
		};
		r.IsEnabledGel = rightEnabled;
		r.Click += delegate
		{
			if (r.IsEnabledGel)
			{
				right();
			}
		};
		Grid.SetColumn(r, 1);
		obj.Children.Add(gelButton);
		obj.Children.Add(r);
		return obj;
	}

	private FrameworkElement AgentsPage()
	{
		AppSettings current = host.Current;
		string path = AgentFolders.Default;
		string agentFolderPath = current.AgentFolderPath;
		string trailingText = ((agentFolderPath != null) ? AgentFolders.Abbreviate(agentFolderPath) : Strings.Settings.HeyclickyDefault);
		List<FrameworkElement> list = new List<FrameworkElement> { SK.ActionRow(Strings.Settings.AgentFolder, Strings.Settings.WhereAgentsSpawnAnd, delegate
		{
			PickAgentFolderAsync();
		}, trailingText) };
		if (current.AgentFolderPath != null)
		{
			list.Add(SK.ActionRow(Strings.Settings.ResetToDefaultFolder, AgentFolders.Abbreviate(path), delegate
			{
				host.Set("agent_folder", "default", delegate(AppSettings x)
				{
					x.AgentFolderPath = null;
				});
			}, null, null));
		}
		return SK.Scaffold(Strings.Common.Agents, Strings.Settings.WhereAgentsWorkAnd, new global::_003C_003Ez__ReadOnlyArray<FrameworkElement>(new FrameworkElement[4]
		{
			SK.Group(Strings.Settings.Workspace, Strings.Settings.TheDefaultIsIn, list),
			SK.Group(Strings.Settings.Autonomy, null, new global::_003C_003Ez__ReadOnlyArray<FrameworkElement>(new FrameworkElement[3]
			{
				SK.ToggleRow(Strings.Settings.AutoApproveExtraUsage, Strings.Settings.LetLongTasksKeep, current.AgentAutoApproveExtraUsage, delegate(bool v)
				{
					Quiet("auto_approve_extra_usage", v, delegate(AppSettings x)
					{
						x.AgentAutoApproveExtraUsage = v;
					});
				}),
				SK.ToggleRow(Strings.Settings.AlwaysApproveFileUploads, Strings.Settings.LetJobsAddFiles, current.AgentAlwaysApproveFileUploads, delegate(bool v)
				{
					Quiet("always_approve_file_uploads", v, delegate(AppSettings x)
					{
						x.AgentAlwaysApproveFileUploads = v;
					});
				}),
				SK.ToggleRow(Strings.Settings.SuggestAgentTasks, Strings.Settings.FreshTaskSuggestionsEvery, current.ProactiveAgentSuggestionsEnabled, delegate(bool v)
				{
					Quiet("suggest_agent_tasks", v, delegate(AppSettings x)
					{
						x.ProactiveAgentSuggestionsEnabled = v;
					});
				})
			})),
			SK.Group(Strings.Settings.Announcements, Strings.Settings.HeyclickyStaysQuietWhile, new global::_003C_003Ez__ReadOnlyArray<FrameworkElement>(new FrameworkElement[2]
			{
				SK.ToggleRow(Strings.Settings.SpeakWhenAJob, Strings.Settings.HeyclickysVoiceTellsYou, current.AgentAnnouncementsVoiceEnabled, delegate(bool v)
				{
					Quiet("agent_voice_announcements", v, delegate(AppSettings x)
					{
						x.AgentAnnouncementsVoiceEnabled = v;
					});
				}),
				SK.ToggleRow(Strings.Settings.ShowUpdatesBesideThe, Strings.Settings.AJobsReplyStreams, current.AgentCursorTextAnnouncementsEnabled, delegate(bool v)
				{
					Quiet("agent_cursor_text_announcements", v, delegate(AppSettings x)
					{
						x.AgentCursorTextAnnouncementsEnabled = v;
					});
				})
			})),
			SK.Group(Strings.Settings.WhatAgentsCanReach, Strings.Settings.WindowsPrivacySettingsHeyclickys, PermissionRows())
		}));
	}

	private async Task PickAgentFolderAsync()
	{
		try
		{
			FolderPicker obj = new FolderPicker
			{
				SuggestedStartLocation = PickerLocationId.DocumentsLibrary,
				CommitButtonText = Strings.Settings.UseFolder,
				FileTypeFilter = { "*" }
			};
			InitializeWithWindow.Initialize(obj, Native.GetForegroundWindow());
			StorageFolder storageFolder = await obj.PickSingleFolderAsync();
			if ((object)storageFolder != null)
			{
				string path = storageFolder.Path;
				host.Set("agent_folder", path, delegate(AppSettings x)
				{
					x.AgentFolderPath = path;
				});
			}
		}
		catch (Exception ex)
		{
			Log.Warn("settings", "agent folder picker: " + ex.Message);
		}
	}

	private List<FrameworkElement?> PermissionRows()
	{
		List<FrameworkElement> list = new List<FrameworkElement>();
		(string, string, string, string, bool)[] privacyCapabilities = PrivacyCapabilities;
		for (int i = 0; i < privacyCapabilities.Length; i++)
		{
			(string, string, string, string, bool) tuple = privacyCapabilities[i];
			string item = tuple.Item1;
			string item2 = tuple.Item2;
			string item3 = tuple.Item3;
			string uri = tuple.Item4;
			bool item4 = tuple.Item5;
			string text = ConsentStatus(item);
			if (item4 || !(text != "GRANTED"))
			{
				list.Add(PermissionRow(item2, item3, item4 ? Strings.Settings.FoldersAnAgentOpens : null, item4 ? null : text, delegate
				{
					host.OpenUrl(uri);
				}));
			}
		}
		if (list.Count == 0)
		{
			list.Add(SK.Row(Strings.Settings.NothingGrantedYet, Strings.Settings.AgentsWillAskWhen, null));
		}
		return list;
	}

	private static string ConsentStatus(string capability)
	{
		try
		{
			using RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\CapabilityAccessManager\\ConsentStore\\" + capability);
			using RegistryKey registryKey2 = Registry.CurrentUser.OpenSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\CapabilityAccessManager\\ConsentStore\\" + capability + "\\NonPackaged");
			string text = registryKey?.GetValue("Value") as string;
			string text2 = registryKey2?.GetValue("Value") as string;
			if (text == "Deny" || text2 == "Deny")
			{
				return "DENIED";
			}
			if (text == "Allow" && text2 != "Deny")
			{
				return "GRANTED";
			}
			return "NOT GRANTED";
		}
		catch
		{
			return "UNKNOWN";
		}
	}

	private FrameworkElement PermissionRow(string name, string glyph, string? subtitle, string? status, Action onClick)
	{
		Pressable p = new Pressable();
		Grid grid = new Grid
		{
			ColumnSpacing = 12.0
		}.AsSettingsRow();
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(18.0)
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition());
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		TextBlock textBlock = Icons.Glyph(glyph, 12.0, SK.TextSecondary);
		textBlock.VerticalAlignment = VerticalAlignment.Center;
		grid.Children.Add(textBlock);
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 1.5,
			VerticalAlignment = VerticalAlignment.Center,
			Children = { (UIElement)Ui.Text(name, 13.0, FontWeights.Medium, SK.TextPrimary) }
		};
		if (subtitle != null)
		{
			stackPanel.Children.Add(Ui.Text(subtitle, 11.5, FontWeights.Normal, SK.TextSecondary));
		}
		Grid.SetColumn(stackPanel, 1);
		grid.Children.Add(stackPanel);
		if (status != null && status != "UNKNOWN")
		{
			Color color = ((status == "GRANTED") ? SK.Positive : ((status == "DENIED") ? SK.Destructive : SK.TextTertiary));
			TextBlock textBlock2 = Ui.Text(status, 10.0, FontWeights.Bold, color);
			textBlock2.CharacterSpacing = 40;
			Border border = new Border
			{
				CornerRadius = new CornerRadius(100.0),
				Background = Ui.Brush(DS.WithAlpha(color, 0.14)),
				Padding = new Thickness(8.0, 3.5, 8.0, 3.5),
				Child = textBlock2,
				VerticalAlignment = VerticalAlignment.Center
			}.Capsule();
			Grid.SetColumn(border, 2);
			grid.Children.Add(border);
		}
		p.Children.Add(grid);
		p.HoverChanged += delegate(bool h)
		{
			p.Background = Ui.Brush(DS.WithAlpha(look.Ink, h ? 0.05 : 0.0));
		};
		p.Click += onClick;
		return p;
	}

	private void OpenBillingPage(BillingPageIntent intent)
	{
		BillingPageNavigation.RequestFromSettings(intent);
		GoToPage(SettingsWindow.Page.Billing);
	}

	private void GoToPage(SettingsWindow.Page p)
	{
		if (page == p)
		{
			OnPageShown();
			Render(resetScroll: true);
			return;
		}
		OnPageLeft();
		page = p;
		Log.Info("settings", $"page {p}");
		Render(resetScroll: true);
		OnPageShown();
		this.PageChanged?.Invoke(p);
	}

	private async Task BillingPageShownAsync()
	{
		ResetBillingIfAccountChanged();
		billingNotice = null;
		billingError = null;
		billingScreen = BillingScreen.Overview;
		await LoadBillingAsync();
		BillingPageIntent intent = BillingPageNavigation.Pending;
		if ((object)intent == null)
		{
			return;
		}
		BillingPageNavigation.Pending = null;
		BillingOverview billingOverview = this.billingOverview;
		if ((object)billingOverview == null || !billingOverview.HasPersonalPlan || billingOverview.Plan.Cancelling)
		{
			return;
		}
		switch (intent.Kind)
		{
		case BillingPageIntentKind.Cancel:
			await OpenCancelFlowAsync();
			break;
		case BillingPageIntentKind.Change:
			if (!billingOverview.Plan.NeedsPayment)
			{
				billingChangeInterval = intent.Interval ?? billingOverview.Plan.Interval ?? "month";
				BillingChangeOption billingChangeOption = billingOverview.ChangeOptions.FirstOrDefault((BillingChangeOption o) => o.Plan == intent.Plan && o.Interval == billingChangeInterval && !o.Current);
				if ((object)billingChangeOption != null)
				{
					await PreviewBillingChangeAsync(billingChangeOption);
					break;
				}
				ShowBillingPlans(billingOverview, allowsDowngrade: false);
				RenderBilling();
			}
			break;
		}
	}

	private void ShowBillingPlans(BillingOverview overview, bool allowsDowngrade)
	{
		billingNotice = null;
		billingError = null;
		billingPlansAllowDowngrade = allowsDowngrade;
		billingChangeInterval = BillingChangeWords.InitialInterval(overview);
		billingScreen = BillingScreen.ChangePlan;
	}

	public void ShowBillingStateForTests(string state)
	{
		switch (state)
		{
		case "loading":
			billingOverview = null;
			billingLoading = true;
			billingError = null;
			break;
		case "failed":
			billingOverview = null;
			billingLoading = false;
			billingError = Strings.Billing.CouldntLoadYourBilling;
			break;
		case "editing":
		{
			BillingInfo billingInfo = billingOverview?.BillingInfo;
			if ((object)billingInfo != null)
			{
				StartEditingBillingInfo(billingInfo);
			}
			break;
		}
		case "error":
			billingError = Strings.Billing.SomethingWentWrongPlease;
			break;
		}
		Render();
		if (state == "bottom")
		{
			dq.TryEnqueue(Microsoft.UI.Dispatching.DispatcherQueuePriority.Low, delegate
			{
				scroller.ChangeView(null, 100000.0, null, disableAnimation: true);
			});
		}
	}

	private async Task LoadBillingAsync()
	{
		if (host.Worker == null)
		{
			BillingOverview demoBillingOverview = DemoBillingOverview;
			if ((object)demoBillingOverview != null && s.Auth.IsSignedIn)
			{
				this.billingOverview = demoBillingOverview;
				billingOverviewAccount = s.Auth.User?.UserId;
				billingUnavailable = false;
				billingLoading = false;
				RenderBilling();
				return;
			}
		}
		WorkerClient worker = host.Worker;
		if (worker == null)
		{
			billingUnavailable = true;
			RenderBilling();
			return;
		}
		ResetBillingIfAccountChanged();
		string requestedForAccount = s.Auth.User?.UserId;
		billingLoading = (object)this.billingOverview == null;
		if (billingLoading)
		{
			billingError = null;
		}
		RenderBilling();
		try
		{
			BillingOverview billingOverview = BillingOverview.From(await worker.ManageBillingAsync("overview"));
			if ((object)billingOverview != null && s.Auth.User?.UserId == requestedForAccount)
			{
				this.billingOverview = billingOverview;
				billingOverviewAccount = requestedForAccount;
				billingUnavailable = false;
				billingError = null;
				RefreshPlanIfOverviewDiffers(billingOverview);
				BillingScreen billingScreen = this.billingScreen;
				bool flag = ((billingScreen == BillingScreen.ConfirmChange || billingScreen == BillingScreen.SwitchToNewPlan) ? true : false);
				if (flag && (billingOverview.Plan.Cancelling || billingOverview.Plan.NeedsPayment))
				{
					this.billingScreen = BillingScreen.Overview;
				}
			}
		}
		catch (WorkerHttpException ex) when ((uint)(ex.Status - 404) <= 1u)
		{
			if (s.Auth.User?.UserId == requestedForAccount)
			{
				billingUnavailable = true;
			}
		}
		catch (Exception ex2) when (!(ex2 is OutOfMemoryException))
		{
			Log.Warn("settings", "billing overview failed: " + ex2.Message);
			if ((object)this.billingOverview == null && s.Auth.User?.UserId == requestedForAccount)
			{
				billingError = ServerMessageOf(ex2) ?? Strings.Billing.CouldntLoadYourBilling;
			}
		}
		billingLoading = false;
		RenderBilling();
	}

	private void RefreshPlanIfOverviewDiffers(BillingOverview overview)
	{
		if (!overview.HasPersonalPlan)
		{
			return;
		}
		BillingUi billing = host.Billing;
		if (billing != null)
		{
			bool num = overview.Plan.Tier != billing.State.CurrentTier;
			bool flag = (overview.Plan.Interval ?? "month") != (billing.State.CurrentBillingInterval ?? "month");
			if (num || flag)
			{
				billing.RefreshAsync();
			}
		}
	}

	private void ResetBillingIfAccountChanged()
	{
		if (billingOverviewAccount != null && !(billingOverviewAccount == s.Auth.User?.UserId))
		{
			ClearBillingPage();
		}
	}

	private void ClearBillingPage()
	{
		billingOverview = null;
		billingOverviewAccount = null;
		billingScreen = BillingScreen.Overview;
		billingError = null;
		billingNotice = null;
		billingUnavailable = false;
		billingPreview = null;
		billingKept = null;
		billingEditingInfo = false;
		billingInfoDraft = null;
		billingShowsAllInvoices = false;
		billingReloadsOnReturn = false;
		BillingPageNavigation.Pending = null;
	}

	private void RenderBilling()
	{
		dq.TryEnqueue(delegate
		{
			if (page == SettingsWindow.Page.Billing)
			{
				Render();
			}
		});
	}

	private static string? ServerMessageOf(Exception ex)
	{
		if (!(ex is WorkerHttpException ex2))
		{
			return null;
		}
		return WorkerClient.ServerMessage(ex2.Body);
	}

	private async Task RunBillingAsync(string name, Func<WorkerClient, Task> work)
	{
		if (billingBusy != null)
		{
			return;
		}
		WorkerClient worker = host.Worker;
		if (worker != null)
		{
			billingBusy = name;
			billingError = null;
			billingNotice = null;
			RenderBilling();
			string requestedForAccount = s.Auth.User?.UserId;
			try
			{
				await work(worker);
			}
			catch (Exception ex) when (!(ex is OutOfMemoryException))
			{
				Log.Warn("settings", "billing " + name + " failed: " + ex.Message);
				billingError = ServerMessageOf(ex) ?? Strings.Billing.SomethingWentWrongPlease;
			}
			if (s.Auth.User?.UserId != requestedForAccount)
			{
				ClearBillingPage();
			}
			billingBusy = null;
			RenderBilling();
		}
	}

	private void OpenBillingInBrowser(string url)
	{
		Uri result;
		bool flag = !Uri.TryCreate(url, UriKind.Absolute, out result);
		if (!flag)
		{
			string scheme = result.Scheme;
			bool flag2 = ((scheme == "https" || scheme == "http") ? true : false);
			flag = !flag2;
		}
		if (!flag)
		{
			billingReloadsOnReturn = true;
			BillingUi billing = host.Billing;
			if (billing != null)
			{
				billing.OpenStripePage(result.AbsoluteUri);
			}
			else
			{
				host.OpenUrl(result.AbsoluteUri);
			}
		}
	}

	private void OnPlanChangeFinished(string? notice, string? error)
	{
		dq.TryEnqueue(delegate
		{
			billingNotice = notice;
			billingError = error;
			if (notice != null)
			{
				billingReloadsOnReturn = true;
			}
			if (page == SettingsWindow.Page.Billing)
			{
				LoadBillingAsync();
			}
		});
	}

	private void OnBillingChangedForBillingPage()
	{
		if (page == SettingsWindow.Page.Billing && billingReloadsOnReturn)
		{
			billingReloadsOnReturn = false;
			LoadBillingAsync();
		}
	}

	private async Task PreviewBillingChangeAsync(BillingChangeOption option)
	{
		await RunBillingAsync("preview", async delegate(WorkerClient worker)
		{
			BillingChangePreview billingChangePreview = BillingChangePreview.From(await worker.ManageBillingAsync("preview_change", new JsonObject
			{
				["plan"] = option.Plan,
				["interval"] = option.Interval
			}));
			if ((object)billingChangePreview == null)
			{
				throw new InvalidOperationException("no preview");
			}
			billingPreview = billingChangePreview;
			billingScreen = BillingScreen.ConfirmChange;
		});
	}

	private async Task ConfirmBillingChangeAsync(BillingChangePreview preview)
	{
		await RunBillingAsync("change", async delegate(WorkerClient worker)
		{
			JsonObject jsonObject = await worker.ManageBillingAsync("change", new JsonObject
			{
				["plan"] = preview.Plan,
				["interval"] = preview.Interval,
				["proration_date"] = preview.ProrationDate,
				["source"] = "settings"
			});
			billingScreen = BillingScreen.Overview;
			if (jsonObject != null && BillingJson.Str(jsonObject, "status") == "needs_payment")
			{
				string text = BillingJson.Str(jsonObject, "pay_url");
				if (text != null)
				{
					OpenBillingInBrowser(text);
					billingNotice = Strings.Billing.ConfirmThePaymentIn;
				}
				else
				{
					billingError = BillingJson.Str(jsonObject, "message") ?? Strings.Billing.YourBankNeedsTo;
				}
			}
			else
			{
				await LoadBillingAsync();
				BillingUi billing = host.Billing;
				if (billing != null)
				{
					await billing.RefreshAsync();
				}
			}
		});
	}

	private async Task OpenCancelFlowAsync()
	{
		if (billingBusy != null)
		{
			return;
		}
		BillingUi billing = host.Billing;
		if (billing != null)
		{
			billingError = null;
			billingNotice = null;
			billingBusy = "cancel_options";
			RenderBilling();
			string text = await billing.StartCancelFlowAsync();
			billingBusy = null;
			if (text != null)
			{
				billingError = text;
			}
			RenderBilling();
		}
	}

	private async Task ResumeBillingPlanAsync()
	{
		await RunBillingAsync("resume", async delegate(WorkerClient worker)
		{
			await worker.ManageBillingAsync("resume");
			TrackBillingPlanResumed(billingOverview?.Plan.Tier ?? "unknown", fromCancelledScreen: false);
			billingNotice = Strings.Billing.YourPlanWillKeep(billingOverview?.Plan.Name);
			await LoadBillingAsync();
			BillingUi billing = host.Billing;
			if (billing != null)
			{
				await billing.RefreshAsync();
			}
		});
	}

	private static void TrackBillingPlanResumed(string tier, bool fromCancelledScreen)
	{
		ClickyAnalytics.TrackProductEvent("setting_changed", null, null, new JsonObject
		{
			["setting"] = "billing_plan_resumed",
			["value"] = tier,
			["surface"] = (fromCancelledScreen ? "cancelled_screen" : "settings")
		});
	}

	private async Task SwitchToNewPlanAsync()
	{
		await RunBillingAsync("switch_plan", async delegate(WorkerClient worker)
		{
			string planName = billingOverview?.Plan.Name ?? "Pro";
			CreditsSwitchResponse creditsSwitchResponse;
			try
			{
				creditsSwitchResponse = await worker.SwitchToCreditsAsync();
			}
			catch
			{
				ClickyAnalytics.TrackCreditsAction("switch_failed", "billing");
				throw;
			}
			if ((object)creditsSwitchResponse == null)
			{
				ClickyAnalytics.TrackCreditsAction("switch_failed", "billing");
				billingError = BillingStateService.SignedOutMessage;
			}
			else
			{
				ClickyAnalytics.TrackCreditsAction("switched_now", "billing");
				billingKept = (BillingNewPlan.KeptTitle(planName), BillingNewPlan.KeptBody);
				billingScreen = BillingScreen.Kept;
				BillingUi billing = host.Billing;
				if (billing != null)
				{
					await billing.RefreshAsync();
				}
				await LoadBillingAsync();
			}
		});
	}

	private async Task UpdateBillingCardAsync()
	{
		await RunBillingAsync("card", async delegate(WorkerClient worker)
		{
			JsonObject jsonObject = await worker.ManageBillingAsync("payment_method_start");
			if (jsonObject != null)
			{
				string text = BillingJson.Str(jsonObject, "url");
				if (text != null)
				{
					OpenBillingInBrowser(text);
				}
			}
		});
	}

	private async Task SaveBillingInfoAsync(BillingInfoDraft draft)
	{
		await RunBillingAsync("info", async delegate(WorkerClient worker)
		{
			await worker.ManageBillingAsync("update_billing_info", new JsonObject { ["billing_info"] = new JsonObject
			{
				["name"] = draft.Name,
				["address"] = new JsonObject
				{
					["line1"] = draft.Line1,
					["line2"] = draft.Line2,
					["city"] = draft.City,
					["state"] = draft.State,
					["postal_code"] = draft.PostalCode,
					["country"] = draft.Country.Trim().ToUpperInvariant()
				}
			} });
			billingNotice = Strings.Billing.BillingInformationSaved;
			billingEditingInfo = false;
			billingInfoDraft = null;
			await LoadBillingAsync();
		});
	}

	private FrameworkElement BillingPage()
	{
		string billing = Strings.Common.Billing;
		string yourPlanPaymentMethod = Strings.Settings.YourPlanPaymentMethod;
		ResetBillingIfAccountChanged();
		List<FrameworkElement> list = new List<FrameworkElement>();
		string text = null;
		if (!billingLoading)
		{
			string text2 = billingNotice;
			if (text2 != null)
			{
				list.Add(BillingPageParts.Banner(text2, isError: false, SK.TextPrimary, billingBannerShown != text2));
				text = text2;
			}
		}
		if (!billingLoading && (object)this.billingOverview != null)
		{
			string text3 = billingError;
			if (text3 != null)
			{
				list.Add(BillingPageParts.Banner(text3, isError: true, SK.TextPrimary, billingBannerShown != text3));
				text = text3;
			}
		}
		billingBannerShown = text;
		if (!s.Auth.IsSignedIn)
		{
			list.Add(SK.Group(null, Ui.Text(Strings.Billing.SignInToSee, 12.0, FontWeights.Medium, SK.TextSecondary).Pad(16.0)));
			return SK.Scaffold(billing, yourPlanPaymentMethod, list);
		}
		if (billingUnavailable)
		{
			Pressable trailing = SK.PillButton(Strings.Common.Open, delegate
			{
				OpenStripePortalFromBillingAsync();
			});
			list.Add(SK.Group(null, SK.Row(Strings.Billing.ManageYourPlanOn, Strings.Billing.BillingOpensInYour, trailing)));
		}
		else
		{
			BillingOverview billingOverview = this.billingOverview;
			if ((object)billingOverview != null)
			{
				List<FrameworkElement> list2 = list;
				IEnumerable<FrameworkElement> collection;
				switch (billingScreen)
				{
				case BillingScreen.ChangePlan:
					collection = BillingChangePlanSections(billingOverview);
					break;
				case BillingScreen.ConfirmChange:
				{
					BillingChangePreview billingChangePreview = billingPreview;
					if ((object)billingChangePreview != null)
					{
						collection = BillingConfirmSections(billingChangePreview);
						break;
					}
					goto default;
				}
				case BillingScreen.Kept:
					collection = BillingKeptSections();
					break;
				case BillingScreen.SwitchToNewPlan:
					collection = BillingSwitchToNewPlanSections(billingOverview);
					break;
				default:
					collection = BillingOverviewSections(billingOverview);
					break;
				}
				list2.AddRange(collection);
			}
			else if (billingLoading)
			{
				list.AddRange(BillingLoadingSkeleton());
			}
			else
			{
				string text4 = billingError;
				if (text4 != null)
				{
					list.Add(BillingLoadFailedCard(text4));
				}
			}
		}
		return SK.Scaffold(billing, yourPlanPaymentMethod, list);
	}

	private FrameworkElement BillingLoadFailedCard(string error)
	{
		BrandMark mark = BillingPageParts.BlinkingMark(64.0, SK.TextPrimary, 1.1);
		mark.HorizontalAlignment = HorizontalAlignment.Center;
		mark.Margin = new Thickness(0.0, 16.0, 0.0, 6.0);
		if (!Anim.Instant)
		{
			mark.Opacity = 0.0;
			mark.Loaded += delegate
			{
				Microsoft.UI.Dispatching.DispatcherQueueTimer dispatcherQueueTimer = mark.DispatcherQueue.CreateTimer().Rooted();
				dispatcherQueueTimer.Interval = TimeSpan.FromSeconds(0.05);
				dispatcherQueueTimer.IsRepeating = false;
				dispatcherQueueTimer.Tick += delegate
				{
					SwiftSpring spring = new SwiftSpring(0.45, 0.6);
					Anim.OpacitySpring(mark, 1f, spring);
					Anim.ScaleUpFrom(mark, 0.6f, spring, new Vector3((float)(mark.Width / 2.0), (float)(mark.Height / 2.0), 0f));
				};
				dispatcherQueueTimer.Start();
			};
		}
		TextBlock textBlock = Ui.Text(Strings.Billing.BillingDidntLoad, 17.0, FontWeights.Bold, SK.TextPrimary, TextAlignment.Center, 0, wrap: true);
		textBlock.HorizontalAlignment = HorizontalAlignment.Center;
		textBlock.Margin = new Thickness(0.0, 14.0, 0.0, 0.0);
		TextBlock textBlock2 = Ui.Text((error == Strings.Billing.CouldntLoadYourBilling) ? Strings.Billing.CheckYourConnectionThen : error, 12.5, FontWeights.Medium, SK.TextSecondary, TextAlignment.Center, 0, wrap: true);
		textBlock2.HorizontalAlignment = HorizontalAlignment.Center;
		textBlock2.MaxWidth = 340.0;
		textBlock2.LineHeight = Math.Ceiling(16.625) + 2.0;
		textBlock2.Margin = new Thickness(0.0, 6.0, 0.0, 0.0);
		GelButton gelButton = new GelButton(Strings.Common.TryAgain, GelAppearance.SecondaryWhite, GelButton.Sizing.Normal, 100.0, "\ue72c")
		{
			HorizontalAlignment = HorizontalAlignment.Center,
			Margin = new Thickness(0.0, 18.0, 0.0, 0.0)
		};
		gelButton.Click += delegate
		{
			LoadBillingAsync();
		};
		StackPanel stackPanel = new StackPanel
		{
			Padding = new Thickness(20.0, 28.0, 20.0, 28.0),
			Children = 
			{
				(UIElement)mark,
				(UIElement)textBlock,
				(UIElement)textBlock2,
				(UIElement)gelButton
			}
		};
		return SK.Group(null, stackPanel);
	}

	private static IEnumerable<FrameworkElement> BillingLoadingSkeleton()
	{
		Grid grid = new Grid
		{
			Padding = new Thickness(14.0, 16.0, 14.0, 16.0)
		};
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, GridUnitType.Star)
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		grid.Children.Add(new StackPanel
		{
			Spacing = 9.0,
			VerticalAlignment = VerticalAlignment.Center,
			Children = 
			{
				(UIElement)BillingAndReferralParts.SkeletonBar(110.0, 14.0),
				(UIElement)BillingAndReferralParts.SkeletonBar(150.0, 8.0)
			}
		});
		FrameworkElement frameworkElement = BillingAndReferralParts.SkeletonBar(56.0, 20.0);
		Grid.SetColumn(frameworkElement, 1);
		grid.Children.Add(frameworkElement);
		FrameworkElement frameworkElement2 = BillingAndReferralParts.SkeletonGroup(36.0, grid, SK.Divider(), BillingAndReferralParts.SkeletonRow(showsAvatar: false, 190.0, null, 104.0));
		AutomationProperties.SetName(frameworkElement2, Strings.Billing.LoadingYourBilling);
		yield return frameworkElement2;
		yield return BillingAndReferralParts.SkeletonGroup(62.0, BillingAndReferralParts.SkeletonRow(showsAvatar: false, 110.0, 80.0, 66.0), SK.Divider(), BillingAndReferralParts.SkeletonRow(showsAvatar: false, 150.0, 70.0, 48.0));
		List<FrameworkElement> list = new List<FrameworkElement>();
		for (int i = 0; i < 4; i++)
		{
			if (i > 0)
			{
				list.Add(SK.Divider());
			}
			Grid grid2 = new Grid
			{
				ColumnSpacing = 12.0,
				Padding = new Thickness(14.0, 0.0, 14.0, 0.0),
				MinHeight = 56.0
			};
			grid2.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = new GridLength(1.0, GridUnitType.Star)
			});
			grid2.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = GridLength.Auto
			});
			grid2.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = GridLength.Auto
			});
			grid2.Children.Add(BillingAndReferralParts.SkeletonBar(92.0, 10.0));
			FrameworkElement frameworkElement3 = BillingAndReferralParts.SkeletonBar(60.0, 10.0);
			Grid.SetColumn(frameworkElement3, 1);
			grid2.Children.Add(frameworkElement3);
			Ellipse ellipse = new Ellipse
			{
				Width = 28.0,
				Height = 28.0,
				Fill = Ui.Brush(DS.WithAlpha(SK.Ink, 0.08)),
				VerticalAlignment = VerticalAlignment.Center
			};
			Grid.SetColumn(ellipse, 2);
			grid2.Children.Add(ellipse);
			list.Add(grid2);
		}
		yield return BillingAndReferralParts.SkeletonGroup(60.0, list.ToArray());
	}

	private async Task OpenStripePortalFromBillingAsync()
	{
		BillingUi billing = host.Billing;
		if (billing != null)
		{
			string text = await billing.ManageBillingAsync();
			if (text != null)
			{
				billingError = text;
				RenderBilling();
			}
		}
	}

	private IEnumerable<FrameworkElement?> BillingOverviewSections(BillingOverview overview)
	{
		BillingPlanInfo plan = overview.Plan;
		yield return BillingPlanGroup(overview);
		if (IsOnOriginalPlan && overview.HasPersonalPlan && !plan.Cancelling && !plan.NeedsPayment)
		{
			yield return BillingNewPlanGroup(overview);
		}
		if (plan.NeedsPayment)
		{
			yield return BillingPaymentProblemGroup(plan);
		}
		if ((object)overview.BillingInfo != null)
		{
			yield return BillingPaymentGroup(overview);
		}
		if (overview.Invoices.Count > 0)
		{
			List<FrameworkElement> list = new List<FrameworkElement>();
			IEnumerable<BillingInvoice> enumerable;
			if (!billingShowsAllInvoices)
			{
				enumerable = overview.Invoices.Take(4);
			}
			else
			{
				IEnumerable<BillingInvoice> invoices = overview.Invoices;
				enumerable = invoices;
			}
			IEnumerable<BillingInvoice> source = enumerable;
			list.AddRange(source.Select(BillingInvoiceRow));
			if (overview.Invoices.Count > 4)
			{
				list.Add(BillingShowAllInvoicesToggle(overview.Invoices.Count));
			}
			yield return SK.Group(Strings.Billing.Invoices, null, list);
		}
		if (overview.HasPersonalPlan && !plan.Cancelling && !plan.NeedsPayment)
		{
			Pressable trailing = BillingAndReferralParts.Pill((billingBusy == "cancel_options") ? Strings.Billing.Opening : Strings.Common.Cancel, delegate
			{
				OpenCancelFlowAsync();
			}, null, prominent: false, billingBusy == null);
			yield return SK.Group(Strings.Billing.Cancellation, BillingCardRow(Strings.Billing.CancelPlan, BillingDates.CancellationLine(plan), trailing));
		}
	}

	private FrameworkElement BillingShowAllInvoicesToggle(int count)
	{
		Color textSecondary = SK.TextSecondary;
		TextBlock textBlock = Ui.Text(billingShowsAllInvoices ? Strings.Billing.ShowFewer : Strings.Common.ShowAll(count), 12.0, FontWeights.SemiBold, textSecondary);
		textBlock.VerticalAlignment = VerticalAlignment.Center;
		Viewbox viewbox = Icons.Vector(9.0, textSecondary, null, "M5,9 L12,16 L19,9", 4.0);
		viewbox.RenderTransformOrigin = new Point(0.5, 0.5);
		viewbox.RenderTransform = new RotateTransform
		{
			Angle = (billingShowsAllInvoices ? 180 : 0)
		};
		StackPanel stackPanel = Ui.H(5.0, textBlock, viewbox);
		stackPanel.HorizontalAlignment = HorizontalAlignment.Center;
		Pressable pressable = new Pressable();
		pressable.Padding = new Thickness(0.0, 11.0, 0.0, 11.0);
		pressable.Background = Ui.Transparent;
		pressable.ShowsDefaultHover = false;
		pressable.Children.Add(stackPanel);
		pressable.Click += delegate
		{
			billingShowsAllInvoices = !billingShowsAllInvoices;
			Render();
		};
		AutomationProperties.SetName(pressable, textBlock.Text);
		return pressable;
	}

	private GelButton BillingRowButton(string title, string? symbol, Action onClick, bool? enabled = null)
	{
		string iconGlyph = ((symbol == null) ? null : ClickyInkIcon.Resolve(symbol)?.ToString());
		Color? outlineInk = (MessagesPalette.Current.IsDark ? ((Color?)null) : new Color?(DS.Black(0.7)));
		GelButton gelButton = new GelButton(title, GelAppearance.SecondaryOutline, GelButton.Sizing.Compact, 100.0, iconGlyph, null, null, outlineInk);
		gelButton.IsEnabledGel = enabled ?? (billingBusy == null);
		gelButton.VerticalAlignment = VerticalAlignment.Center;
		gelButton.Click += onClick;
		AutomationProperties.SetName(gelButton, title);
		return gelButton;
	}

	private static Grid BillingCardRow(string title, string subtitle, FrameworkElement? trailing, int titleLines = 0, int subtitleLines = 0, double verticalPadding = 12.0)
	{
		return BillingCardRow(new StackPanel
		{
			Spacing = 2.0,
			VerticalAlignment = VerticalAlignment.Center,
			Children = 
			{
				(UIElement)Ui.Text(title, 13.0, FontWeights.SemiBold, SK.TextPrimary, TextAlignment.Left, titleLines, titleLines == 0),
				(UIElement)Ui.Text(subtitle, 11.5, FontWeights.Medium, SK.TextSecondary, TextAlignment.Left, subtitleLines, subtitleLines != 1)
			}
		}, trailing, verticalPadding);
	}

	private static Grid BillingCardRow(FrameworkElement leading, FrameworkElement? trailing, double verticalPadding = 12.0)
	{
		Grid grid = new Grid
		{
			ColumnSpacing = 12.0,
			Padding = new Thickness(14.0, verticalPadding, 14.0, verticalPadding)
		};
		grid.ColumnDefinitions.Add(new ColumnDefinition());
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		leading.VerticalAlignment = VerticalAlignment.Center;
		grid.Children.Add(leading);
		if ((object)trailing != null)
		{
			trailing.VerticalAlignment = VerticalAlignment.Center;
			Grid.SetColumn(trailing, 1);
			grid.Children.Add(trailing);
		}
		return grid;
	}

	private FrameworkElement BillingPlanGroup(BillingOverview overview)
	{
		BillingPlanInfo plan = overview.Plan;
		StackPanel stackPanel = Ui.H(8.0, Ui.Text((plan.Tier == "free") ? Strings.Billing.FreePlan : Strings.Billing.Plan(plan.Name), 17.0, FontWeights.SemiBold, SK.TextPrimary));
		FrameworkElement frameworkElement = BillingStatusCapsule(overview);
		if ((object)frameworkElement != null)
		{
			stackPanel.Children.Add(frameworkElement);
		}
		if (plan.Tier != "free" && overview.HasPersonalPlan)
		{
			BillingUi? billing = host.Billing;
			if (billing != null && billing.State?.Credits?.IsLegacy == true)
			{
				stackPanel.Children.Add(BillingCapsule(Strings.Billing.Legacy, BillingTone.Muted));
			}
		}
		StackPanel stackPanel2 = new StackPanel
		{
			Spacing = 4.0,
			VerticalAlignment = VerticalAlignment.Center
		};
		stackPanel2.Children.Add(stackPanel);
		stackPanel2.Children.Add(Ui.Text(BillingDates.PlanLine(overview), 12.0, FontWeights.Medium, SK.TextSecondary, TextAlignment.Left, 0, wrap: true));
		BillingDiscount discount = plan.Discount;
		if ((object)discount != null)
		{
			UIElementCollection children = stackPanel2.Children;
			string endsAt = discount.EndsAt;
			children.Add(Ui.Text((endsAt != null) ? Strings.Billing.Until(discount.Label, BillingDates.Short(endsAt)) : discount.Label, 11.0, FontWeights.SemiBold, SK.Positive));
		}
		Grid grid = new Grid
		{
			ColumnSpacing = 14.0,
			Padding = new Thickness(14.0, 16.0, 14.0, 16.0)
		};
		grid.ColumnDefinitions.Add(new ColumnDefinition());
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		grid.Children.Add(stackPanel2);
		GelButton gelButton = BillingPlanAction(overview);
		if (!overview.HasPersonalPlan && (object)gelButton != null)
		{
			Grid.SetColumn(gelButton, 1);
			grid.Children.Add(gelButton);
			gelButton = null;
		}
		else if (overview.HasPersonalPlan)
		{
			string priceDisplay = plan.PriceDisplay;
			if (priceDisplay != null)
			{
				FrameworkElement frameworkElement2 = BillingPriceTag(priceDisplay);
				Grid.SetColumn(frameworkElement2, 1);
				grid.Children.Add(frameworkElement2);
			}
		}
		List<FrameworkElement> list = new List<FrameworkElement> { grid };
		string text = BillingDates.PlanFooter(overview);
		if (text != null)
		{
			list.Add(BillingCardRow(Ui.Text(text, 12.0, FontWeights.Medium, SK.TextSecondary), gelButton));
		}
		else if ((object)gelButton != null)
		{
			gelButton.HorizontalAlignment = HorizontalAlignment.Right;
			gelButton.Margin = new Thickness(14.0, 12.0, 14.0, 12.0);
			list.Add(gelButton);
		}
		return SK.Group(Strings.Common.Plan, null, list);
	}

	private GelButton? BillingPlanAction(BillingOverview overview)
	{
		BillingPlanInfo plan = overview.Plan;
		GelButton gelButton = null;
		if (overview.HasPersonalPlan && !plan.NeedsPayment)
		{
			if (plan.Cancelling || plan.IsPaused)
			{
				gelButton = new GelButton(BillingDates.ResumeTitle(plan, billingBusy == "resume"), GelAppearance.PrimaryBlue, GelButton.Sizing.Normal, 100.0);
				gelButton.Click += delegate
				{
					ResumeBillingPlanAsync();
				};
			}
			else if (overview.ChangeOptions.Count > 1)
			{
				gelButton = new GelButton(Strings.Billing.ChangePlan, GelAppearance.SecondaryWhite, GelButton.Sizing.Normal, 100.0);
				gelButton.Click += delegate
				{
					BillingUi billing2 = host.Billing;
					if (billing2 != null)
					{
						billing2.ShowBillingPlans(allowsDowngrade: true);
					}
					else
					{
						ShowBillingPlans(overview, allowsDowngrade: true);
						Render(resetScroll: true);
					}
				};
			}
		}
		else if (!overview.HasPersonalPlan && plan.Source != "team")
		{
			BillingUi billing = host.Billing;
			if (billing != null)
			{
				BillingStateService state = billing.State;
				if (state != null && (object)state.ManualUpgradePayload != null)
				{
					gelButton = new GelButton(Strings.Common.Upgrade, GelAppearance.PrimaryBlue, GelButton.Sizing.Normal, 100.0);
					gelButton.Click += delegate
					{
						UpgradeFromBillingAsync(billing);
					};
				}
			}
		}
		if ((object)gelButton != null)
		{
			gelButton.IsEnabledGel = billingBusy == null;
			gelButton.VerticalAlignment = VerticalAlignment.Center;
		}
		return gelButton;
	}

	private static FrameworkElement BillingPriceTag(string priceDisplay)
	{
		(string Amount, string? Suffix) tuple = BillingDates.SplitMonthlyPrice(priceDisplay);
		string item = tuple.Amount;
		string item2 = tuple.Suffix;
		TextBlock textBlock = new TextBlock
		{
			FontSize = 22.0,
			FontWeight = FontWeights.Bold,
			FontFamily = DS.Fonts.For(22.0),
			Foreground = Ui.Brush(SK.TextPrimary),
			IsTextScaleFactorEnabled = false,
			VerticalAlignment = VerticalAlignment.Center,
			TextWrapping = TextWrapping.NoWrap
		};
		Typography.SetNumeralAlignment(textBlock, FontNumeralAlignment.Tabular);
		textBlock.Inlines.Add(new Run
		{
			Text = item
		});
		if (item2 != null)
		{
			textBlock.Inlines.Add(new Run
			{
				Text = "\u2009" + item2,
				FontSize = 11.5,
				FontWeight = FontWeights.Medium,
				FontFamily = DS.Fonts.For(11.5),
				Foreground = Ui.Brush(SK.TextTertiary)
			});
		}
		return textBlock;
	}

	private async Task UpgradeFromBillingAsync(BillingUi billing)
	{
		string text = await billing.RunPlanActionAsync(BillingPlanActionKind.Upgrade);
		if (text != null)
		{
			billingError = text;
			RenderBilling();
		}
	}

	private FrameworkElement BillingNewPlanGroup(BillingOverview overview)
	{
		GelButton trailing = BillingRowButton(Strings.Billing.SeeWhatsNew, null, delegate
		{
			if (billingBusy == null)
			{
				billingNotice = null;
				billingError = null;
				BillingUi billing = host.Billing;
				if (billing != null)
				{
					OpenSwitchToNewPlanAsync(billing);
				}
				else
				{
					billingScreen = BillingScreen.SwitchToNewPlan;
					Render(resetScroll: true);
				}
			}
		});
		int? agentsCap = host.Billing?.State.Plan?.Usage.Agents.Cap;
		return SK.Group(Strings.Billing.NewPlan, BillingCardRow(Strings.Billing.YoureOnTheOriginal(overview.Plan.Name), BillingNewPlan.OriginalPlanLine(agentsCap), trailing));
	}

	private async Task OpenSwitchToNewPlanAsync(BillingUi billing)
	{
		string text = await billing.PlansPopup.ShowSwitchToNewPlanAsync();
		if (text != null)
		{
			billingError = text;
			RenderBilling();
		}
	}

	private IEnumerable<FrameworkElement?> BillingSwitchToNewPlanSections(BillingOverview overview)
	{
		string planName = overview.Plan.Name;
		yield return BillingBackLink(Strings.Common.Billing, delegate
		{
			billingScreen = BillingScreen.Overview;
			Render(resetScroll: true);
		});
		yield return CancelHeading(Strings.Billing.TheNewPlanName(planName), Strings.Billing.YoureOnTheOriginalPlanAnd(planName));
		Grid comparison = new Grid
		{
			ColumnSpacing = 14.0,
			Padding = new Thickness(16.0, 6.0, 16.0, 6.0)
		};
		comparison.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		comparison.ColumnDefinitions.Add(new ColumnDefinition());
		comparison.ColumnDefinitions.Add(new ColumnDefinition());
		comparison.RowDefinitions.Add(new RowDefinition
		{
			Height = GridLength.Auto
		});
		string[] array = new string[3]
		{
			"",
			Strings.Billing.YourPlanNow,
			Strings.Billing.TheNewPlan
		};
		for (int num = 0; num < array.Length; num++)
		{
			TextBlock textBlock = Ui.Text(array[num], 10.5, FontWeights.Bold, SK.TextTertiary);
			textBlock.CharacterSpacing = 40;
			textBlock.Margin = new Thickness(0.0, 8.0, 0.0, 8.0);
			AddCell(textBlock, 0, num);
		}
		IReadOnlyList<(string, string, string)> readOnlyList = BillingNewPlan.ComparisonRows(host.Billing?.State.Plan?.Usage.Agents.Cap, overview.Plan.PriceDisplay);
		for (int num2 = 0; num2 < readOnlyList.Count; num2++)
		{
			int rowIndex = num2 + 1;
			comparison.RowDefinitions.Add(new RowDefinition
			{
				Height = GridLength.Auto
			});
			Border border = new Border
			{
				Height = 0.5,
				Background = Ui.Brush(DS.WithAlpha(SK.Ink, 0.08)),
				VerticalAlignment = VerticalAlignment.Top
			};
			Grid.SetColumnSpan(border, 3);
			AddCell(border, rowIndex, 0);
			var (text, text2, text3) = readOnlyList[num2];
			AddCell(Ui.Text(text, 12.5, FontWeights.SemiBold, SK.TextPrimary).Pad(0.0, 9.0, 0.0, 9.0), rowIndex, 0);
			AddCell(Ui.Text(text2, 12.5, FontWeights.Medium, SK.TextSecondary, TextAlignment.Left, 0, wrap: true).Pad(0.0, 9.0, 0.0, 9.0), rowIndex, 1);
			AddCell(Ui.Text(text3, 12.5, FontWeights.Medium, SK.TextSecondary, TextAlignment.Left, 0, wrap: true).Pad(0.0, 9.0, 0.0, 9.0), rowIndex, 2);
		}
		yield return new Border
		{
			Child = comparison,
			CornerRadius = new CornerRadius(14.0),
			Background = Ui.Brush(DS.WithAlpha(SK.Ink, 0.04)),
			BorderBrush = Ui.Brush(DS.WithAlpha(SK.Ink, 0.08)),
			BorderThickness = new Thickness(0.5)
		};
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 6.0
		};
		foreach (string item2 in BillingNewPlan.Notes(overview.Plan.Tier == "max"))
		{
			stackPanel.Children.Add(Ui.Text(item2, 11.5, FontWeights.Medium, SK.TextSecondary, TextAlignment.Left, 0, wrap: true));
		}
		yield return stackPanel;
		GelButton item = CancelFlowButton((billingBusy == "switch_plan") ? Strings.Common.Switching : Strings.Billing.SwitchToTheNew, isLoud: true, delegate
		{
			SwitchToNewPlanAsync();
		});
		GelButton gelButton = new GelButton(Strings.Billing.KeepMyPlan, GelAppearance.SecondaryWhite, GelButton.Sizing.Large, 100.0)
		{
			HorizontalAlignment = HorizontalAlignment.Stretch,
			IsEnabledGel = (billingBusy == null)
		};
		gelButton.Click += delegate
		{
			if (billingBusy == null)
			{
				ClickyAnalytics.TrackProductEvent("setting_changed", null, null, new JsonObject
				{
					["setting"] = "billing_new_plan_declined",
					["value"] = overview.Plan.Tier,
					["surface"] = "billing_settings"
				});
				billingScreen = BillingScreen.Overview;
				Render(resetScroll: true);
			}
		};
		Grid grid = new Grid
		{
			ColumnSpacing = 10.0,
			Margin = new Thickness(0.0, 4.0, 0.0, 0.0)
		};
		grid.ColumnDefinitions.Add(new ColumnDefinition());
		grid.ColumnDefinitions.Add(new ColumnDefinition());
		Grid.SetColumn(gelButton, 1);
		grid.Children.Add(item);
		grid.Children.Add(gelButton);
		yield return grid;
		void AddCell(FrameworkElement cell, int value, int columnIndex)
		{
			Grid.SetRow(cell, value);
			Grid.SetColumn(cell, columnIndex);
			comparison.Children.Add(cell);
		}
	}

	private static FrameworkElement? BillingStatusCapsule(BillingOverview overview)
	{
		BillingPlanInfo plan = overview.Plan;
		(string, BillingTone)? tuple = (plan.NeedsPayment ? new(string, BillingTone)?((Strings.Billing.PaymentFailed2, BillingTone.Warning)) : (plan.Cancelling ? new(string, BillingTone)?((Strings.Common.Canceled, BillingTone.Warning)) : (plan.IsPaused ? new(string, BillingTone)?((Strings.Common.Paused, BillingTone.Muted)) : ((plan.Source == "team") ? new(string, BillingTone)?((Strings.Common.Team, BillingTone.Muted)) : ((plan.Status == "trialing") ? new(string, BillingTone)?((Strings.Billing.Trial, BillingTone.Muted)) : ((plan.Status != null) ? new(string, BillingTone)?((Strings.Billing.Active, BillingTone.Positive)) : (((string, BillingTone)?)null)))))));
		if (tuple.HasValue)
		{
			(string, BillingTone) valueOrDefault = tuple.GetValueOrDefault();
			return BillingCapsule(valueOrDefault.Item1, valueOrDefault.Item2);
		}
		return null;
	}

	private static FrameworkElement BillingCapsule(string text, BillingTone tone)
	{
		Grid grid = new Grid
		{
			VerticalAlignment = VerticalAlignment.Center
		};
		UIElementCollection children = grid.Children;
		children.Add(new GelSurface(tone switch
		{
			BillingTone.Positive => GelAppearance.PrimaryBlue, 
			BillingTone.Warning => GelAppearance.Orange, 
			_ => GelAppearance.SecondaryOutline, 
		}, 100.0));
		Color color = ((tone != BillingTone.Muted) ? DS.WithAlpha(Colors.Black, 0.85) : DS.WithAlpha(SK.TextPrimary, 0.82));
		TextBlock textBlock = Ui.Text(text.ToUpperInvariant(), 9.5, FontWeights.ExtraBold, color);
		textBlock.CharacterSpacing = PaywallV3Parts.Kerning(0.5, 9.5);
		grid.Children.Add(textBlock.Pad(8.0, 3.0, 8.0, 3.0));
		return grid;
	}

	private static FrameworkElement BillingBadge(string text, Color color)
	{
		TextBlock textBlock = Ui.Text(text, 9.5, FontWeights.Bold, color);
		textBlock.CharacterSpacing = 50;
		return new Border
		{
			Child = textBlock,
			Padding = new Thickness(6.0, 2.0, 6.0, 3.0),
			CornerRadius = new CornerRadius(5.0),
			Background = Ui.Brush(DS.WithAlpha(color, 0.14)),
			VerticalAlignment = VerticalAlignment.Center
		};
	}

	private FrameworkElement BillingPaymentProblemGroup(BillingPlanInfo plan)
	{
		StackPanel stackPanel = Ui.H(10.0);
		string payUrl = plan.PayUrl;
		if (payUrl != null)
		{
			GelButton gelButton = new GelButton(Strings.Billing.PayNow, GelAppearance.PrimaryBlue, GelButton.Sizing.Normal, 100.0);
			gelButton.Click += delegate
			{
				OpenBillingInBrowser(payUrl);
			};
			stackPanel.Children.Add(gelButton);
		}
		GelButton gelButton2 = new GelButton((billingBusy == "card") ? Strings.Billing.Opening : Strings.Billing.UpdateCard, GelAppearance.SecondaryWhite, GelButton.Sizing.Normal, 100.0)
		{
			IsEnabledGel = (billingBusy == null)
		};
		gelButton2.Click += delegate
		{
			UpdateBillingCardAsync();
		};
		stackPanel.Children.Add(gelButton2);
		return SK.Group(null, BillingCardRow(Strings.Billing.YourLastPaymentDidnt, Strings.Billing.PayItNowOr, stackPanel, 0, 0, 14.0));
	}

	private FrameworkElement BillingPaymentGroup(BillingOverview overview)
	{
		BillingPaymentMethod paymentMethod = overview.PaymentMethod;
		List<FrameworkElement> list = new List<FrameworkElement> { BillingDetailRow(paymentMethod?.TitleLine ?? Strings.Billing.NoPaymentMethodOn, paymentMethod?.Expires, (object)paymentMethod == null, (billingBusy == "card") ? Strings.Billing.Opening : (((object)paymentMethod == null) ? Strings.Common.Add : Strings.Billing.Update), billingBusy == null, delegate
		{
			UpdateBillingCardAsync();
		}) };
		BillingInfo info = overview.BillingInfo;
		if ((object)info != null)
		{
			list.Add(billingEditingInfo ? BillingInfoEditor(info) : BillingDetailRow(info.PrimaryLine, info.SummaryLine, isTitleMuted: false, Strings.Common.Edit, enabled: true, delegate
			{
				StartEditingBillingInfo(info);
				Render();
			}));
		}
		return SK.Group(Strings.Billing.Payment, Strings.Billing.OpensASecureStripe, list);
	}

	private void StartEditingBillingInfo(BillingInfo info)
	{
		billingInfoDraft = new BillingInfoDraft
		{
			Name = (info.Name ?? ""),
			Line1 = (info.Address?.Line1 ?? ""),
			Line2 = (info.Address?.Line2 ?? ""),
			City = (info.Address?.City ?? ""),
			State = (info.Address?.State ?? ""),
			PostalCode = (info.Address?.PostalCode ?? ""),
			Country = (info.Address?.Country ?? "")
		};
		billingEditingInfo = true;
	}

	private static FrameworkElement BillingDetailRow(string title, string? subtitle, bool isTitleMuted, string actionTitle, bool enabled, Action action)
	{
		TextBlock textBlock = Ui.Text(title, 13.0, FontWeights.SemiBold, isTitleMuted ? SK.TextTertiary : SK.TextPrimary, TextAlignment.Left, 1);
		Typography.SetNumeralAlignment(textBlock, FontNumeralAlignment.Tabular);
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 2.0,
			VerticalAlignment = VerticalAlignment.Center,
			Children = { (UIElement)textBlock }
		};
		if (subtitle != null && subtitle.Length > 0)
		{
			stackPanel.Children.Add(Ui.Text(subtitle, 11.5, FontWeights.Medium, SK.TextSecondary, TextAlignment.Left, 2));
		}
		Grid grid = BillingAndReferralParts.Row(14.0);
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, GridUnitType.Star)
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		grid.Children.Add(stackPanel);
		Pressable pressable = BillingAndReferralParts.Pill(actionTitle, action, BillingPaymentMethod.ActionTitles, prominent: false, enabled);
		pressable.Margin = new Thickness(26.0, 0.0, 0.0, 0.0);
		Grid.SetColumn(pressable, 1);
		grid.Children.Add(pressable);
		return grid;
	}

	private FrameworkElement BillingInfoEditor(BillingInfo info)
	{
		BillingInfoDraft obj = this.billingInfoDraft;
		if (obj == null)
		{
			BillingInfoDraft obj2 = new BillingInfoDraft
			{
				Name = (info.Name ?? "")
			};
			BillingInfoDraft billingInfoDraft = obj2;
			this.billingInfoDraft = obj2;
			obj = billingInfoDraft;
		}
		BillingInfoDraft draft = obj;
		Pressable pressable = BillingAndReferralParts.Pill(Strings.Common.Cancel, delegate
		{
			billingEditingInfo = false;
			this.billingInfoDraft = null;
			Render();
		});
		Pressable pressable2 = BillingAndReferralParts.Pill((billingBusy == "info") ? Strings.Common.Saving : Strings.Common.Save, delegate
		{
			SaveBillingInfoAsync(draft);
		}, null, prominent: true, billingBusy == null);
		StackPanel stackPanel = Ui.H(10.0, pressable, pressable2);
		stackPanel.HorizontalAlignment = HorizontalAlignment.Right;
		return new StackPanel
		{
			Spacing = 10.0,
			Padding = new Thickness(14.0),
			Children = 
			{
				(UIElement)BillingTextField(Strings.Common.Name, draft.Name, delegate(string v)
				{
					draft.Name = v;
				}),
				(UIElement)BillingTextField(Strings.Billing.Address, draft.Line1, delegate(string v)
				{
					draft.Line1 = v;
				}),
				(UIElement)BillingTextField(Strings.Billing.ApartmentSuiteOptional, draft.Line2, delegate(string v)
				{
					draft.Line2 = v;
				}),
				(UIElement)Pair(BillingTextField(Strings.Billing.City, draft.City, delegate(string v)
				{
					draft.City = v;
				}), BillingTextField(Strings.Billing.StateOrRegion, draft.State, delegate(string v)
				{
					draft.State = v;
				})),
				(UIElement)Pair(BillingTextField(Strings.Billing.PostalCode, draft.PostalCode, delegate(string v)
				{
					draft.PostalCode = v;
				}), BillingTextField(Strings.Billing.Country2LettersLike, draft.Country, delegate(string v)
				{
					draft.Country = v;
				})),
				(UIElement)stackPanel
			}
		};
		static Grid Pair(FrameworkElement left, FrameworkElement right)
		{
			Grid obj3 = new Grid
			{
				ColumnSpacing = 10.0,
				ColumnDefinitions = 
				{
					new ColumnDefinition(),
					new ColumnDefinition()
				},
				Children = { (UIElement)left }
			};
			Grid.SetColumn(right, 1);
			obj3.Children.Add(right);
			return obj3;
		}
	}

	private static FrameworkElement BillingTextField(string label, string value, Action<string> changed)
	{
		(Grid Box, TextBox Input) tuple = SK.SearchField("", value, changed, magnifier: false, 12.5);
		Grid item = tuple.Box;
		TextBox item2 = tuple.Input;
		item2.Padding = new Thickness(10.0, 7.0, 10.0, 7.0);
		item2.CornerRadius = new CornerRadius(8.0);
		item2.FontWeight = FontWeights.Medium;
		return new StackPanel
		{
			Spacing = 4.0,
			Children = 
			{
				(UIElement)Ui.Text(label, 10.5, FontWeights.Medium, SK.TextTertiary),
				(UIElement)item
			}
		};
	}

	private FrameworkElement BillingInvoiceRow(BillingInvoice invoice)
	{
		Grid grid = BillingAndReferralParts.Row();
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, GridUnitType.Star),
			MinWidth = 8.0
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		TextBlock textBlock = Ui.Text(BillingDates.Short(invoice.Date), 13.0, FontWeights.Medium, SK.TextPrimary);
		textBlock.VerticalAlignment = VerticalAlignment.Center;
		grid.Children.Add(textBlock);
		if (invoice.ShowsStatus)
		{
			FrameworkElement frameworkElement = ((invoice.Status == "open") ? BillingBadge(invoice.StatusText.ToUpperInvariant(), SK.Warning) : Ui.Text(invoice.StatusText, 12.0, FontWeights.Medium, SK.TextTertiary, TextAlignment.Left, 1));
			frameworkElement.VerticalAlignment = VerticalAlignment.Center;
			Grid.SetColumn(frameworkElement, 1);
			grid.Children.Add(frameworkElement);
		}
		TextBlock textBlock2 = Ui.Text(invoice.AmountDisplay, 13.0, FontWeights.SemiBold, SK.TextPrimary);
		textBlock2.VerticalAlignment = VerticalAlignment.Center;
		Typography.SetNumeralAlignment(textBlock2, FontNumeralAlignment.Tabular);
		Grid.SetColumn(textBlock2, 3);
		grid.Children.Add(textBlock2);
		string link = invoice.PdfUrl ?? invoice.Url;
		FrameworkElement frameworkElement2 = BillingInvoiceDownloadButton(invoice.HasPdf ? Strings.Billing.DownloadPdf : Strings.Billing.ViewInvoice, invoice.HasPdf ? "M12,4 L12,20 M5.5,13.5 L12,20 L18.5,13.5" : "M5,19 L19,5 M8,5 L19,5 L19,16", link != null, delegate
		{
			if (link != null)
			{
				BillingUi billing = host.Billing;
				if (billing != null)
				{
					billing.OpenStripePage(link, watchForPlanChange: false);
				}
				else
				{
					host.OpenUrl(link);
				}
			}
		});
		Grid.SetColumn(frameworkElement2, 4);
		grid.Children.Add(frameworkElement2);
		return grid;
	}

	private static FrameworkElement BillingInvoiceDownloadButton(string label, string glyphPath, bool enabled, Action action)
	{
		Color ink = SK.Ink;
		Color secondary = SK.TextSecondary;
		Color primary = SK.TextPrimary;
		Ellipse disc = new Ellipse
		{
			Fill = Ui.Brush(DS.WithAlpha(ink, 0.07))
		};
		Viewbox glyph = Icons.Vector(11.0, secondary, null, glyphPath, 3.4);
		Pressable button = new Pressable
		{
			Width = 28.0,
			Height = 28.0,
			CornerRadius = new CornerRadius(14.0),
			Enabled = enabled,
			VerticalAlignment = VerticalAlignment.Center
		};
		button.Children.Add(disc);
		button.Children.Add(glyph);
		if (!enabled)
		{
			button.Opacity = 0.4;
		}
		button.HoverChanged += delegate(bool hovered)
		{
			if (button.Enabled)
			{
				disc.Fill = Ui.Brush(DS.WithAlpha(ink, hovered ? 0.14 : 0.07));
				if (glyph.Child is Grid grid)
				{
					foreach (Microsoft.UI.Xaml.Shapes.Path item in grid.Children.OfType<Microsoft.UI.Xaml.Shapes.Path>())
					{
						item.Stroke = Ui.Brush(hovered ? primary : secondary);
					}
				}
			}
		};
		button.Click += delegate
		{
			if (button.Enabled)
			{
				action();
			}
		};
		button.Tip(label);
		AutomationProperties.SetName(button, label);
		return button;
	}

	private IEnumerable<FrameworkElement?> BillingChangePlanSections(BillingOverview overview)
	{
		yield return BillingBackLink(Strings.Common.Billing, delegate
		{
			billingScreen = BillingScreen.Overview;
			Render(resetScroll: true);
		});
		yield return Ui.Text(BillingChangeWords.PlansPageTitle(overview, billingPlansAllowDowngrade), 17.0, FontWeights.SemiBold, SK.TextPrimary);
		if (overview.ChangeOptions.Any((BillingChangeOption o) => o.Interval == "year"))
		{
			string label = BillingChangeWords.YearlyChipTitle(host.Billing?.State.Plan?.Pricing?.YearlySavingsLabel);
			yield return Ui.H(6.0, SK.Chip(Strings.Billing.Monthly, billingChangeInterval == "month", gelSelection: true, delegate
			{
				billingChangeInterval = "month";
				Render();
			}), SK.Chip(label, billingChangeInterval == "year", gelSelection: true, delegate
			{
				billingChangeInterval = "year";
				Render();
			}));
		}
		Grid grid = new Grid
		{
			ColumnSpacing = 12.0
		};
		IReadOnlyList<BillingChangeOption> readOnlyList = BillingChangeWords.PlansPageOptions(overview, billingChangeInterval, billingPlansAllowDowngrade);
		for (int num = 0; num < readOnlyList.Count; num++)
		{
			grid.ColumnDefinitions.Add(new ColumnDefinition());
			FrameworkElement frameworkElement = BillingPlanCard(readOnlyList[num]);
			Grid.SetColumn(frameworkElement, num);
			grid.Children.Add(frameworkElement);
		}
		yield return grid;
		yield return Ui.Text(Strings.Billing.ChangesTakeEffectRight, 10.5, FontWeights.Medium, SK.TextTertiary, TextAlignment.Left, 0, wrap: true);
	}

	private FrameworkElement BillingPlanCard(BillingChangeOption option)
	{
		string plan = option.Plan;
		string text = ((plan == "mini") ? Strings.Billing.ForGettingStarted : ((!(plan == "max")) ? Strings.Billing.ForEverydayWork : Strings.Billing.N5xMoreUsageThan));
		string text2 = text;
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 6.0,
			Padding = new Thickness(14.0)
		};
		stackPanel.Children.Add(Ui.Text(option.Name, 15.0, FontWeights.SemiBold, SK.TextPrimary));
		stackPanel.Children.Add(Ui.Text(text2, 11.0, FontWeights.Medium, SK.TextTertiary));
		TextBlock textBlock = Ui.Text(option.PriceDisplay, 20.0, FontWeights.SemiBold, SK.TextPrimary);
		textBlock.Margin = new Thickness(0.0, 4.0, 0.0, 4.0);
		stackPanel.Children.Add(textBlock);
		if (option.Current)
		{
			TextBlock textBlock2 = Ui.Text(Strings.Billing.YourCurrentPlan, 11.5, FontWeights.SemiBold, SK.TextTertiary);
			textBlock2.HorizontalAlignment = HorizontalAlignment.Center;
			textBlock2.Margin = new Thickness(0.0, 8.0, 0.0, 8.0);
			stackPanel.Children.Add(textBlock2);
		}
		else
		{
			GelButton gelButton = new GelButton((billingBusy == "preview") ? Strings.Billing.OneMoment : Strings.Billing.SwitchTo(option.Name), GelAppearance.PrimaryBlue, GelButton.Sizing.Normal, 100.0)
			{
				HorizontalAlignment = HorizontalAlignment.Stretch,
				IsEnabledGel = (billingBusy == null)
			};
			gelButton.Click += delegate
			{
				PreviewBillingChangeAsync(option);
			};
			stackPanel.Children.Add(gelButton);
		}
		return new Border
		{
			Child = stackPanel,
			CornerRadius = new CornerRadius(14.0),
			Background = Ui.Brush(DS.WithAlpha(SK.Ink, option.Current ? 0.03 : 0.05)),
			BorderBrush = Ui.Brush(DS.WithAlpha(SK.Ink, 0.07)),
			BorderThickness = new Thickness(1.0)
		};
	}

	private IEnumerable<FrameworkElement?> BillingConfirmSections(BillingChangePreview preview)
	{
		yield return BillingBackLink(Strings.Billing.Plans, delegate
		{
			billingScreen = BillingScreen.ChangePlan;
			Render(resetScroll: true);
		});
		string switchTitle = BillingChangeWords.SwitchTitle(host.Billing?.State.CurrentTier, preview);
		yield return Ui.Text(switchTitle, 17.0, FontWeights.SemiBold, SK.TextPrimary);
		List<FrameworkElement> list = new List<FrameworkElement> { SK.Row(Strings.Billing.DueToday, null, Ui.Text(preview.DueTodayDisplay, 13.0, FontWeights.SemiBold, SK.TextPrimary)) };
		string creditDisplay = preview.CreditDisplay;
		if (creditDisplay != null)
		{
			list.Add(SK.Row(Strings.Billing.CreditForYourNext, null, Ui.Text(creditDisplay, 13.0, FontWeights.SemiBold, SK.Positive)));
		}
		string[] obj = new string[2] { preview.PriceDisplay, null };
		string nextBillAt = preview.NextBillAt;
		obj[1] = ((nextBillAt != null) ? Strings.Common.From(BillingDates.Long(nextBillAt)) : null);
		string text = string.Join(" ", obj.OfType<string>());
		list.Add(SK.Row(Strings.Billing.Then, null, Ui.Text(text, 12.5, FontWeights.SemiBold, SK.TextPrimary)));
		yield return SK.Group(null, null, list);
		yield return Ui.Text(preview.ChargesToday ? Strings.Billing.TodaysAmountIsThe : ((preview.CreditDisplay != null) ? Strings.Billing.WhatsLeftOfYour : Strings.Billing.NothingIsDueToday), 11.0, FontWeights.Medium, SK.TextTertiary, TextAlignment.Left, 0, wrap: true);
		GelButton gelButton = new GelButton((billingBusy == "change") ? Strings.Common.Switching : (preview.ChargesToday ? Strings.Billing.PayAndSwitch(preview.DueTodayDisplay) : switchTitle), GelAppearance.PrimaryBlue, GelButton.Sizing.Normal, 100.0)
		{
			IsEnabledGel = (billingBusy == null)
		};
		gelButton.Click += delegate
		{
			ConfirmBillingChangeAsync(preview);
		};
		GelButton gelButton2 = new GelButton(Strings.Common.Back, GelAppearance.SecondaryWhite, GelButton.Sizing.Normal, 100.0)
		{
			IsEnabledGel = (billingBusy == null)
		};
		gelButton2.Click += delegate
		{
			billingScreen = BillingScreen.ChangePlan;
			Render();
		};
		yield return Ui.H(10.0, gelButton, gelButton2);
	}

	private static FrameworkElement CancelHeading(string title, string line, string? eyebrow = null)
	{
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 5.0
		};
		if (eyebrow != null)
		{
			stackPanel.Children.Add(Ui.Text(eyebrow, 11.0, FontWeights.SemiBold, SK.TextTertiary));
		}
		stackPanel.Children.Add(Ui.Text(title, 17.0, FontWeights.SemiBold, SK.TextPrimary, TextAlignment.Left, 0, wrap: true));
		stackPanel.Children.Add(Ui.Text(line, 12.0, FontWeights.Medium, SK.TextSecondary, TextAlignment.Left, 0, wrap: true));
		return stackPanel;
	}

	private GelButton CancelFlowButton(string title, bool isLoud, Action onClick)
	{
		GelButton gelButton = new GelButton(title, (!isLoud) ? GelAppearance.SecondaryOutline : GelAppearance.PrimaryBlue, GelButton.Sizing.Large, 100.0);
		gelButton.HorizontalAlignment = HorizontalAlignment.Stretch;
		gelButton.IsEnabledGel = billingBusy == null;
		gelButton.Click += delegate
		{
			if (billingBusy == null)
			{
				onClick();
			}
		};
		return gelButton;
	}

	private IEnumerable<FrameworkElement?> BillingKeptSections()
	{
		var (title, line) = billingKept ?? (Strings.Billing.YourPlanStaysAs, "");
		yield return CancelHeading(title, line);
		GelButton gelButton = new GelButton(Strings.Billing.BackToBilling, GelAppearance.PrimaryBlue, GelButton.Sizing.Large, 100.0)
		{
			HorizontalAlignment = HorizontalAlignment.Left
		};
		gelButton.Click += delegate
		{
			billingScreen = BillingScreen.Overview;
			billingKept = null;
			Render(resetScroll: true);
		};
		yield return gelButton;
	}

	private static FrameworkElement BillingBackLink(string title, Action onClick)
	{
		TextBlock label = Ui.Text("‹ " + title, 12.0, FontWeights.SemiBold, SK.TextSecondary);
		Pressable pressable = new Pressable();
		pressable.HorizontalAlignment = HorizontalAlignment.Left;
		pressable.Children.Add(label);
		pressable.HoverChanged += delegate(bool hovered)
		{
			label.Foreground = Ui.Brush(hovered ? SK.TextPrimary : SK.TextSecondary);
		};
		pressable.Click += onClick;
		AutomationProperties.SetName(pressable, title);
		return pressable;
	}

	public void OnBrowserConnectionChanged()
	{
		if (page == SettingsWindow.Page.Integrations && (object)browserCardHost != null)
		{
			FillBrowserCard();
		}
	}

	private FrameworkElement BrowserConnectionSection()
	{
		browserCardHost = new StackPanel();
		FillBrowserCard();
		Task.Run(async delegate
		{
			ClickyBrowserBridge.Shared.RefreshSetupBrowserName();
			await ClickyBrowserBridge.Shared.StartIfEnabledAsync();
		});
		return browserCardHost;
	}

	private void FillBrowserCard()
	{
		using (MessagesPalette.Use(look))
		{
			using (InPageLook())
			{
				if ((object)browserCardHost != null)
				{
					browserCardHost.Children.Clear();
					bool flag = integrationSearch.Length == 0 || "chrome browser connection heyclicky".Contains(integrationSearch.Trim(), StringComparison.OrdinalIgnoreCase);
					browserCardHost.Visibility = ((!flag) ? Visibility.Collapsed : Visibility.Visible);
					if (flag)
					{
						browserCardHost.Children.Add(SK.Group(Strings.Chrome.Browser, Strings.Chrome.WorksWithChromeEdge, BrowserConnectionRows(isEmbedded: false)));
					}
				}
			}
		}
	}

	public IEnumerable<FrameworkElement?> BrowserConnectionRows(bool isEmbedded = true)
	{
		ClickyBrowserBridge bridge = ClickyBrowserBridge.Shared;
		yield return BrowserHeader(isEmbedded);
		if (!bridge.IsConnected)
		{
			yield break;
		}
		string browserName = bridge.SetupBrowserName;
		IReadOnlyList<string> profiles = bridge.Profiles;
		if (profiles.Count > 1)
		{
			int selected = Math.Max(0, profiles.ToList().IndexOf(bridge.SelectedProfile ?? ""));
			Pressable pressable = SK.MenuPicker(profiles.Select((string _, int i) => Strings.Chrome.Profile(i + 1)).ToList(), selected, delegate(int i)
			{
				if (!(profiles[i] == bridge.SelectedProfile))
				{
					TrackBrowserSettingsAction("settings_profile_changed", isEmbedded, new JsonObject
					{
						["profile_count"] = bridge.Profiles.Count,
						["profile_index"] = bridge.Profiles.ToList().IndexOf(profiles[i])
					});
					bridge.SelectedProfile = profiles[i];
				}
			});
			pressable.MaxWidth = 140.0;
			pressable.Enabled = bridge.ActiveCount == 0;
			pressable.Opacity = ((bridge.ActiveCount == 0) ? 1.0 : 0.5);
			yield return SK.Row(Strings.Chrome.BrowserNameProfile(browserName), Strings.Chrome.TheProfileHeyclickyWorks, pressable);
		}
		if (isConfirmingBrowserDisconnect)
		{
			yield return BrowserDisconnectRow(browserName, isEmbedded);
		}
	}

	private Grid BrowserHeader(bool isEmbedded)
	{
		ClickyBrowserBridge shared = ClickyBrowserBridge.Shared;
		ChromeSetupFlow shared2 = ChromeSetupFlow.Shared;
		string browserName = shared2.BrowserName;
		Image image = new Image
		{
			FlowDirection = FlowDirection.LeftToRight,
			Width = 32.0,
			Height = 32.0,
			Stretch = Stretch.Uniform,
			VerticalAlignment = VerticalAlignment.Center
		};
		LoadBrowserIcon(image);
		StackPanel stackPanel = Ui.H(7.0, Ui.Text(browserName, 13.0, FontWeights.SemiBold, SK.TextPrimary));
		FrameworkElement frameworkElement = BrowserStatusBadge(shared, shared2);
		if ((object)frameworkElement != null)
		{
			frameworkElement.VerticalAlignment = VerticalAlignment.Center;
			stackPanel.Children.Add(frameworkElement);
		}
		object obj;
		if (shared.ActiveCount <= 0)
		{
			if (!shared.IsConnected)
			{
				string setupFailureMessage = shared.SetupFailureMessage;
				obj = ((setupFailureMessage != null && !shared2.IsBusy) ? setupFailureMessage : (shared2.IsBusy ? Strings.Chrome.SettingItUpIt(browserName) : (shared.IsAwaitingExtension ? Strings.Chrome.FinishInAddHeyclicky(browserName) : (shared2.AddsAgain ? Strings.Chrome.TheresANewVersion : Strings.Chrome.LetHeyclickyWorkIn))));
			}
			else
			{
				obj = Strings.Chrome.HeyclickyCanWorkIn;
			}
		}
		else
		{
			obj = Strings.Chrome.AJobIsUsing(browserName);
		}
		string text = (string)obj;
		StackPanel stackPanel2 = Ui.V(3.0, stackPanel, Ui.Text(text, 11.5, FontWeights.Normal, SK.TextTertiary, TextAlignment.Left, 0, wrap: true));
		stackPanel2.VerticalAlignment = VerticalAlignment.Center;
		Grid grid = new Grid
		{
			ColumnSpacing = 12.0
		}.AsSettingsRow();
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition());
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		Grid.SetColumn(stackPanel2, 1);
		grid.Children.Add(image);
		grid.Children.Add(stackPanel2);
		FrameworkElement frameworkElement2 = BrowserHeaderAction(shared, shared2, isEmbedded);
		if ((object)frameworkElement2 != null)
		{
			frameworkElement2.VerticalAlignment = VerticalAlignment.Center;
			frameworkElement2.Margin = new Thickness(0.0, 0.0, 0.0, 0.0);
			Grid.SetColumn(frameworkElement2, 2);
			grid.Children.Add(frameworkElement2);
		}
		return grid;
	}

	private FrameworkElement? BrowserHeaderAction(ClickyBrowserBridge bridge, ChromeSetupFlow flow, bool isEmbedded)
	{
		if (bridge.ActiveCount > 0)
		{
			GelButton gelButton = new GelButton(Strings.Common.Stop, GelAppearance.SecondaryWhite, GelButton.Sizing.Normal, 15.0, "\ue71a");
			gelButton.Click += delegate
			{
				bridge.StopAccessForUser("settings");
			};
			return gelButton;
		}
		if (!bridge.IsConnected && flow.IsBusy)
		{
			GelButton gelButton2 = new GelButton(Strings.Common.Stop, GelAppearance.SecondaryWhite);
			gelButton2.Click += delegate
			{
				TrackBrowserSettingsAction("settings_setup_stopped", isEmbedded);
				flow.Stop();
			};
			return gelButton2;
		}
		if (bridge.IsConnected)
		{
			if (isConfirmingBrowserDisconnect)
			{
				return null;
			}
			GelButton gelButton3 = new GelButton(Strings.Common.Disconnect, GelAppearance.SecondaryOutline, GelButton.Sizing.Compact);
			gelButton3.Click += delegate
			{
				isConfirmingBrowserDisconnect = true;
				TrackBrowserSettingsAction("settings_disconnect_asked", isEmbedded);
				FillBrowserCard();
			};
			return gelButton3;
		}
		StackPanel stackPanel = Ui.H(8.0);
		if (flow.CanDoItForThem)
		{
			GelButton gelButton4 = new GelButton(Strings.Common.GetNewExtension);
			gelButton4.Click += delegate
			{
				TrackBrowserSettingsAction("settings_setup_pressed", isEmbedded, new JsonObject { ["choice"] = "do_it_for_me" });
				flow.Choose(ChromeSetupFlow.Choice.DoItForMe, ChromeSetupFlow.Target.None);
			};
			stackPanel.Children.Add(gelButton4);
		}
		GelButton gelButton5 = new GelButton(flow.CanDoItForThem ? Strings.Common.IllDoIt : (flow.AddsAgain ? Strings.Common.ShowMeHow : Strings.Common.AddTo(flow.BrowserName)), flow.CanDoItForThem ? GelAppearance.SecondaryWhite : GelAppearance.PrimaryBlue);
		gelButton5.Click += delegate
		{
			TrackBrowserSettingsAction("settings_setup_pressed", isEmbedded, new JsonObject
			{
				["choice"] = "show_me_how",
				["do_it_for_me_offered"] = flow.CanDoItForThem,
				["adds_again"] = flow.AddsAgain
			});
			flow.Choose(ChromeSetupFlow.Choice.ShowMeHow, ChromeSetupFlow.Target.None);
		};
		stackPanel.Children.Add(gelButton5);
		return stackPanel;
	}

	private static void TrackBrowserSettingsAction(string action, bool isEmbedded, JsonObject? properties = null)
	{
		ClickyBrowserBridge shared = ClickyBrowserBridge.Shared;
		if (properties == null)
		{
			properties = new JsonObject();
		}
		properties["action"] = action;
		properties["is_connected"] = shared.IsConnected;
		properties["helper_registered"] = shared.IsEnabled;
		properties["is_embedded"] = isEmbedded;
		ClickyAnalytics.TrackProductEvent("browser_connection_action", null, null, properties);
	}

	private static FrameworkElement? BrowserStatusBadge(ClickyBrowserBridge bridge, ChromeSetupFlow flow)
	{
		(string, Color, bool)? tuple = ((bridge.ActiveCount > 0) ? new(string, Color, bool)?((Strings.Common.Working, DS.Hex(3111935u), true)) : (bridge.IsConnected ? new(string, Color, bool)?((Strings.Common.Connected, SK.Positive, false)) : ((bridge.SetupFailureMessage != null && !flow.IsBusy) ? new(string, Color, bool)?((Strings.Chrome.SetupFailed, SK.Destructive, false)) : ((bridge.IsAwaitingExtension || flow.IsBusy) ? new(string, Color, bool)?((Strings.Chrome.Waiting, SK.Warning, false)) : (((string, Color, bool)?)null)))));
		if (tuple.HasValue)
		{
			(string, Color, bool) valueOrDefault = tuple.GetValueOrDefault();
			Ellipse ellipse = new Ellipse
			{
				Width = 6.0,
				Height = 6.0,
				Fill = Ui.Brush(valueOrDefault.Item2),
				VerticalAlignment = VerticalAlignment.Center
			};
			if (valueOrDefault.Item3 && !MotionPreference.Reduced)
			{
				Anim.LoopScalar(ellipse, "Opacity", 1.4, delegate(double t)
				{
					double num = ((t < 0.7) ? (t / 0.7) : (2.0 - t / 0.7));
					double num2 = (1.0 - Math.Cos(Math.PI * num)) / 2.0;
					return (float)(1.0 - 0.7 * num2);
				});
			}
			TextBlock textBlock = Ui.Text(valueOrDefault.Item1, 11.5, FontWeights.Medium, valueOrDefault.Item2);
			return Ui.H(5.0, ellipse, textBlock);
		}
		return null;
	}

	private FrameworkElement BrowserDisconnectRow(string browserName, bool isEmbedded)
	{
		if (isConfirmingBrowserDisconnect)
		{
			GelButton gelButton = new GelButton(Strings.Common.Cancel, GelAppearance.SecondaryWhite, GelButton.Sizing.Compact);
			gelButton.Click += delegate
			{
				isConfirmingBrowserDisconnect = false;
				TrackBrowserSettingsAction("settings_disconnect_cancelled", isEmbedded);
				FillBrowserCard();
			};
			GelButton gelButton2 = new GelButton(Strings.Common.Disconnect, GelAppearance.SecondaryOutline, GelButton.Sizing.Compact);
			gelButton2.Click += delegate
			{
				isConfirmingBrowserDisconnect = false;
				ClickyBrowserBridge.Shared.Disconnect();
				FillBrowserCard();
			};
			return SK.Row(Strings.Common.DisconnectDisplayName(browserName), Strings.Chrome.HeyclickyStopsUsingIt, Ui.H(8.0, gelButton, gelButton2), SK.Destructive);
		}
		return SK.Row(Strings.Common.DisconnectDisplayName(browserName), Strings.Chrome.HeyclickyStopsUsingIt, null, SK.Destructive);
	}

	private static void LoadBrowserIcon(Image image)
	{
		string name = ClickyBrowserBridge.Shared.SetupBrowserName;
		if (browserIcons.TryGetValue(name, out ImageSource value))
		{
			image.Source = value;
			return;
		}
		string text = System.IO.Path.Combine(AppContext.BaseDirectory, "Assets", "AppIcon.ico");
		if (File.Exists(text))
		{
			image.Source = new BitmapImage(new Uri(text));
		}
		string executable;
		if (browserIconsLookedUp.Add(name))
		{
			executable = ChromiumBrowsers.ExecutablePathFor(name);
			if (executable != null && executable.Length > 0)
			{
				LoadAsync();
			}
		}
		async Task LoadAsync()
		{
			_ = 2;
			try
			{
				using StorageItemThumbnail thumb = await (await StorageFile.GetFileFromPathAsync(executable)).GetThumbnailAsync(ThumbnailMode.SingleItem, 64u, ThumbnailOptions.UseCurrentScale);
				BitmapImage bitmap = new BitmapImage();
				await bitmap.SetSourceAsync(thumb);
				browserIcons[name] = bitmap;
				image.Source = bitmap;
			}
			catch (Exception ex)
			{
				Log.Warn("settings", "browser icon: " + ex.Message);
			}
		}
	}

	private static List<(string Key, string Value)> KeyValueLines(string text, char[] separators)
	{
		List<(string, string)> list = new List<(string, string)>();
		string[] array = text.Split('\n');
		for (int i = 0; i < array.Length; i++)
		{
			string text2 = array[i].Trim();
			if (text2.Length != 0 && !text2.StartsWith('#'))
			{
				int num = text2.IndexOfAny(separators);
				if (num > 0)
				{
					string item = text2.Substring(0, num).Trim();
					string text3 = text2;
					int num2 = num + 1;
					list.Add((item, text3.Substring(num2, text3.Length - num2).Trim()));
				}
			}
		}
		return list;
	}

	internal static List<string> ParseArguments(string line)
	{
		List<string> list = new List<string>();
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = false;
		bool flag2 = false;
		char? c = null;
		foreach (char c2 in line)
		{
			if (flag2)
			{
				stringBuilder.Append(c2);
				flag = true;
				flag2 = false;
			}
			else if (c2 == '\\' && c != '\'')
			{
				flag2 = true;
			}
			else if (c.HasValue)
			{
				char valueOrDefault = c.GetValueOrDefault();
				if (c2 == valueOrDefault)
				{
					c = null;
				}
				else
				{
					stringBuilder.Append(c2);
				}
			}
			else if ((c2 == '"' || c2 == '\'') ? true : false)
			{
				c = c2;
				flag = true;
			}
			else if (char.IsWhiteSpace(c2))
			{
				if (flag)
				{
					list.Add(stringBuilder.ToString());
					stringBuilder.Clear();
					flag = false;
				}
			}
			else
			{
				stringBuilder.Append(c2);
				flag = true;
			}
		}
		if (flag)
		{
			list.Add(stringBuilder.ToString());
		}
		return list;
	}

	internal static string JoinArguments(IEnumerable<string> args)
	{
		return string.Join(' ', args.Select((string a) => (a.Length != 0 && !a.Any(delegate(char c)
		{
			bool flag = char.IsWhiteSpace(c);
			if (!flag)
			{
				bool flag2 = ((c == '"' || c == '\'' || c == '\\') ? true : false);
				flag = flag2;
			}
			return flag;
		})) ? a : ("\"" + a.Replace("\\", "\\\\").Replace("\"", "\\\"") + "\"")));
	}

	private void ParkConnectorDraft()
	{
		if (connectorDraft != null)
		{
			parkedConnectorDraft = connectorDraft;
			parkedConnectorDraftAt = DateTime.UtcNow;
			connectorDraft = null;
			Log.Info("settings", "custom connector draft parked");
		}
	}

	private void RestoreParkedConnectorDraftIfFresh()
	{
		if (this.connectorDraft != null)
		{
			return;
		}
		ConnectorDraft connectorDraft = parkedConnectorDraft;
		if (connectorDraft == null)
		{
			return;
		}
		if (!(DateTime.UtcNow - parkedConnectorDraftAt > ParkedConnectorDraftRetention) && host.IsSignedIn)
		{
			string id = connectorDraft.EditingId;
			if (id == null || !CustomConnectorStore.Load().All((CustomConnector c) => c.Id != id))
			{
				this.connectorDraft = connectorDraft;
				parkedConnectorDraft = null;
				Log.Info("settings", "custom connector draft restored");
				return;
			}
		}
		ClearParkedConnectorDraft();
	}

	public static void ClearParkedConnectorDraft()
	{
		parkedConnectorDraft = null;
		parkedConnectorDraftAt = default(DateTime);
	}

	private void HookConnectorEvents()
	{
		if (connectorEventsHooked)
		{
			return;
		}
		connectorEventsHooked = true;
		ConnectorAuth.Changed += delegate
		{
			dq.TryEnqueue(delegate
			{
				if (page == SettingsWindow.Page.Integrations && isShown)
				{
					FillIntegrationList();
				}
			});
		};
		ObsidianVault.Changed += delegate
		{
			dq.TryEnqueue(delegate
			{
				if (page == SettingsWindow.Page.Integrations && isShown)
				{
					FillIntegrationList();
				}
			});
		};
	}

	public void DemoOpenConnectorEditor()
	{
		if (connectorDraft == null)
		{
			OpenConnectorEditor(null);
		}
	}

	private void OpenConnectorEditor(CustomConnector? existing)
	{
		if ((object)existing == null)
		{
			ConnectorDraft connectorDraft = this.connectorDraft;
			if (connectorDraft != null && connectorDraft.EditingId == null)
			{
				this.connectorDraft = null;
				Render();
				return;
			}
		}
		this.connectorDraft = new ConnectorDraft();
		if ((object)existing != null)
		{
			CustomConnectorSecrets secrets = CustomConnectorStore.ReadSecrets(existing.Id);
			this.connectorDraft = new ConnectorDraft
			{
				EditingId = existing.Id,
				Existing = existing,
				Name = existing.Name,
				Remote = existing.IsRemote,
				Url = (existing.Url ?? ""),
				Command = (existing.Command ?? ""),
				Arguments = JoinArguments(existing.Arguments),
				Auth = (existing.UsesPlainBearerToken ? "apiKey" : "browser"),
				ApiKey = (existing.UsesPlainBearerToken ? (secrets.BearerToken ?? "") : ""),
				OAuthClientId = existing.TrimmedOAuthClientId,
				Headers = string.Join("\n", existing.HeaderNames.Select((string n) => n + ": " + secrets.Headers.GetValueOrDefault(n, ""))),
				Environment = string.Join("\n", existing.EnvironmentNames.Select((string n) => n + "=" + secrets.Environment.GetValueOrDefault(n, "")))
			};
			this.connectorDraft.ShowAdvanced = this.connectorDraft.UsesAdvanced;
		}
		Log.Info("settings", ((object)existing == null) ? "custom connector: add" : ("custom connector: edit " + existing.Name));
		Render();
	}

	private FrameworkElement? ConnectorEditor()
	{
		ConnectorDraft d = connectorDraft;
		if (d == null)
		{
			return null;
		}
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 14.0,
			Padding = new Thickness(14.0)
		};
		string label = ((d.EditingId == null) ? Strings.Integrations.NewConnector : Strings.Integrations.Edit((d.Name.Trim().Length == 0) ? "connector" : d.Name.Trim()));
		stackPanel.Children.Add(Field(Strings.Common.Name, Strings.Integrations.EGMetaAds, d.Name, delegate(string t)
		{
			d.Name = t;
		}));
		if (d.Remote)
		{
			stackPanel.Children.Add(Field(Strings.Integrations.ServerUrl, Strings.Integrations.EGHttpsMcp, d.Url, delegate(string t)
			{
				d.Url = t;
			}));
			StackPanel control = Ui.H(6.0, SK.Chip(Strings.Integrations.SignInWithBrowser, d.Auth == "browser", gelSelection: false, delegate
			{
				d.Auth = "browser";
				Render();
			}), SK.Chip(Strings.Integrations.ApiKey, d.Auth == "apiKey", gelSelection: false, delegate
			{
				d.Auth = "apiKey";
				Render();
			}), SK.Chip(Strings.Integrations.None, d.Auth == "none", gelSelection: false, delegate
			{
				d.Auth = "none";
				Render();
			}));
			stackPanel.Children.Add(Labeled(Strings.Integrations.Authentication, control, (d.Auth == "browser") ? Strings.Integrations.YoullSignInThrough : null));
			if (d.Auth == "apiKey")
			{
				stackPanel.Children.Add(Field(Strings.Integrations.ApiKey, Strings.Integrations.PasteYourKey, d.ApiKey, delegate(string t)
				{
					d.ApiKey = t;
				}, secret: true));
			}
		}
		else
		{
			stackPanel.Children.Add(Field(Strings.Common.Command, Strings.Integrations.EGNpx, d.Command, delegate(string t)
			{
				d.Command = t;
			}));
			stackPanel.Children.Add(Field(Strings.Integrations.Arguments, Strings.Integrations.EGYSome, d.Arguments, delegate(string t)
			{
				d.Arguments = t;
			}, secret: false, multiline: false, Strings.Integrations.EverythingAfterTheCommand));
		}
		Pressable pressable = new Pressable
		{
			HorizontalAlignment = HorizontalAlignment.Left
		};
		TextBlock textBlock = Icons.Glyph(Icons.ChevronForward, 9.0, SK.TextSecondary);
		textBlock.FontWeight = FontWeights.Bold;
		textBlock.RenderTransformOrigin = new Point(0.5, 0.5);
		textBlock.RenderTransform = new RotateTransform
		{
			Angle = (d.ShowAdvanced ? 90 : 0)
		};
		pressable.Children.Add(Ui.H(6.0, textBlock, Ui.Text(Strings.Integrations.Advanced, 12.0, FontWeights.SemiBold, SK.TextSecondary)));
		pressable.Click += delegate
		{
			d.ShowAdvanced = !d.ShowAdvanced;
			Render();
		};
		stackPanel.Children.Add(pressable);
		if (d.ShowAdvanced)
		{
			stackPanel.Children.Add(Labeled(Strings.Integrations.Type, Ui.H(6.0, SK.Chip(Strings.Integrations.RemoteUrl, d.Remote, gelSelection: false, delegate
			{
				d.Remote = true;
				Render();
			}), SK.Chip(Strings.Integrations.CommandOnThisMac, !d.Remote, gelSelection: false, delegate
			{
				d.Remote = false;
				Render();
			})), null));
			if (d.Remote)
			{
				stackPanel.Children.Add(Field(Strings.Integrations.OauthClientId, "e.g. 123456789012345", d.OAuthClientId, delegate(string t)
				{
					d.OAuthClientId = t;
				}, secret: false, multiline: false, Strings.Integrations.OnlyForServersThat(McpOAuth.RedirectUri())));
				stackPanel.Children.Add(Field(Strings.Integrations.ExtraHeaders, Strings.Integrations.EGXApi, d.Headers, delegate(string t)
				{
					d.Headers = t;
				}, secret: false, multiline: true, Strings.Integrations.OnePerLineLike));
			}
			else
			{
				stackPanel.Children.Add(Field(Strings.Integrations.EnvironmentVariables, Strings.Integrations.EGApiToken, d.Environment, delegate(string t)
				{
					d.Environment = t;
				}, secret: false, multiline: true, Strings.Integrations.OnePerLineLikeApiTokenValueKept));
			}
		}
		if (d.AttemptedSave)
		{
			string text = d.ValidationProblem ?? d.Problem;
			if (text != null)
			{
				stackPanel.Children.Add(SK.Alert(text, SK.Destructive));
				goto IL_0534;
			}
		}
		string advisoryNote = d.AdvisoryNote;
		if (advisoryNote != null)
		{
			stackPanel.Children.Add(SK.Alert(advisoryNote, SK.Warning));
		}
		goto IL_0534;
		IL_0534:
		GelButton gelButton = new GelButton(Strings.Common.Cancel, GelAppearance.SecondaryWhite);
		gelButton.Click += delegate
		{
			connectorDraft = null;
			ClearParkedConnectorDraft();
			Render();
		};
		GelButton gelButton2 = new GelButton((d.EditingId == null) ? Strings.Integrations.AddConnector : Strings.Common.SaveChanges);
		gelButton2.Click += SaveConnectorDraft;
		StackPanel stackPanel2 = Ui.H(8.0, gelButton, gelButton2);
		stackPanel2.HorizontalAlignment = HorizontalAlignment.Right;
		stackPanel.Children.Add(stackPanel2);
		return SK.Group(label, stackPanel);
	}

	private static FrameworkElement Labeled(string label, FrameworkElement control, string? detail)
	{
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 5.0
		};
		stackPanel.Children.Add(Ui.Text(label, 12.0, FontWeights.SemiBold, SK.TextPrimary));
		stackPanel.Children.Add(control);
		if (detail != null)
		{
			stackPanel.Children.Add(Ui.Text(detail, 10.5, FontWeights.Medium, SK.TextTertiary, TextAlignment.Left, 0, wrap: true));
		}
		return stackPanel;
	}

	private static FrameworkElement Field(string label, string placeholder, string value, Action<string> changed, bool secret = false, bool multiline = false, string? detail = null)
	{
		FrameworkElement control;
		if (secret)
		{
			PasswordBox box = new PasswordBox
			{
				Password = value,
				PlaceholderText = placeholder,
				FontSize = 12.0,
				CornerRadius = new CornerRadius(9.0),
				BorderThickness = new Thickness(0.0),
				MinHeight = 0.0,
				Padding = new Thickness(11.0, 6.0, 9.0, 6.0)
			};
			ResourceDictionary resources = box.Resources;
			ResourceDictionary resources2 = box.Resources;
			object obj = (box.Resources["TextControlBackgroundFocused"] = Ui.Brush(DS.WithAlpha(SK.Ink, 0.07)));
			object value2 = (resources2["TextControlBackgroundPointerOver"] = obj);
			resources["TextControlBackground"] = value2;
			box.PasswordChanged += delegate
			{
				changed(box.Password);
			};
			control = box;
		}
		else
		{
			(Grid Box, TextBox Input) tuple = SK.SearchField(placeholder, value, changed, magnifier: false, 12.5, DS.WithAlpha(SK.TextTertiary, 0.7));
			Grid item = tuple.Box;
			TextBox item2 = tuple.Input;
			item2.FontFamily = DS.Fonts.Mono;
			item2.Padding = new Thickness(11.0, 7.0, 11.0, 7.0);
			if (multiline)
			{
				item2.AcceptsReturn = true;
				item2.TextWrapping = TextWrapping.Wrap;
				item2.MinHeight = 48.0;
			}
			control = item;
		}
		return Labeled(label, control, detail);
	}

	private void SaveConnectorDraft()
	{
		ConnectorDraft connectorDraft = this.connectorDraft;
		if (connectorDraft == null)
		{
			return;
		}
		connectorDraft.AttemptedSave = true;
		connectorDraft.Problem = null;
		string validationProblem = connectorDraft.ValidationProblem;
		if (validationProblem != null)
		{
			Log.Info("settings", "custom connector not saved: " + validationProblem);
			Render();
			return;
		}
		if (connectorDraft.EditingId == null && IntegrationUpgradePaywall.CustomConnectorsNeedUpgrade(host.Billing))
		{
			IntegrationUpgradePaywall.PresentCustomConnector(host.Billing);
			connectorDraft.Problem = IntegrationLimits.CustomConnectorNeedsUpgradeLine;
			Log.Info("settings", "custom connector not saved: custom connectors need Pro or Max");
			Render();
			return;
		}
		CustomConnectorSecrets customConnectorSecrets = new CustomConnectorSecrets();
		if (connectorDraft.Remote)
		{
			if (connectorDraft.Auth == "apiKey")
			{
				customConnectorSecrets.BearerToken = connectorDraft.ApiKey.Trim();
			}
			else
			{
				CustomConnector existing = connectorDraft.Existing;
				if ((object)existing != null && existing.UsesBrowserSignIn && existing.HasApiKey && connectorDraft.Auth == "browser")
				{
					customConnectorSecrets.BearerToken = CustomConnectorStore.ReadSecrets(existing.Id).BearerToken;
				}
			}
			foreach (var (key, text) in connectorDraft.ParsedHeaders)
			{
				if (text.Length > 0)
				{
					customConnectorSecrets.Headers[key] = text;
				}
			}
		}
		else
		{
			foreach (var (key2, text2) in connectorDraft.ParsedEnvironment)
			{
				if (text2.Length > 0)
				{
					customConnectorSecrets.Environment[key2] = text2;
				}
			}
		}
		string text3 = connectorDraft.OAuthClientId.Trim();
		CustomConnector obj = new CustomConnector(connectorDraft.EditingId ?? Guid.NewGuid().ToString("N").Substring(0, 12), connectorDraft.Name.Trim(), connectorDraft.Remote ? "remote" : "stdio", connectorDraft.Remote ? connectorDraft.Url.Trim() : null, connectorDraft.Remote ? null : connectorDraft.Command.Trim(), connectorDraft.Remote ? ((IReadOnlyList<string>)new List<string>()) : ((IReadOnlyList<string>)ParseArguments(connectorDraft.Arguments)), Array.Empty<string>(), HasApiKey: false)
		{
			OAuthClientId = ((connectorDraft.Remote && text3.Length > 0) ? text3 : null),
			DerivedCapabilityDescription = connectorDraft.Existing?.DerivedCapabilityDescription
		};
		CustomConnector? existing2 = connectorDraft.Existing;
		obj.TokenFromSignIn = (object)existing2 != null && existing2.TokenFromSignIn && connectorDraft.Auth == "browser";
		CustomConnector customConnector = obj;
		bool isNew;
		string text4 = CustomConnectorStore.Save(customConnector, customConnectorSecrets, out isNew);
		if (text4 != null)
		{
			Log.Info("settings", "custom connector not saved: " + text4);
			connectorDraft.Problem = text4;
			Render();
			return;
		}
		Log.Info("settings", $"custom connector {(isNew ? "added" : "edited")}: {customConnector.Name} (auth {connectorDraft.Auth}{((connectorDraft.Auth == "apiKey") ? $", {connectorDraft.ApiKey.Trim().Length}-char key" : "")})");
		ClickyAnalytics.TrackProductEvent("custom_connector_action", null, null, new JsonObject
		{
			["action"] = (isNew ? "add" : "edit"),
			["connector_id"] = customConnector.Id,
			["transport"] = (connectorDraft.Remote ? "remote" : "local")
		});
		if (isNew)
		{
			ClickyAnalytics.TrackIntegrationConnected(customConnector.IntegrationId, customConnector.Name, new global::_003C_003Ez__ReadOnlySingleElementList<string>(customConnector.ServerKey), "agent_space_settings", "connected", 1, 1);
		}
		this.connectorDraft = null;
		ClearParkedConnectorDraft();
		ConnectorAuth.AfterSave(customConnector.Id);
		Render(resetScroll: true);
	}

	private List<FrameworkElement> CustomConnectorRows()
	{
		List<FrameworkElement> list = new List<FrameworkElement>();
		foreach (CustomConnector item in from c in CustomConnectorStore.Load()
			orderby c.CreatedAt
			select c)
		{
			list.Add(CustomConnectorRow(item));
		}
		return list;
	}

	private static ConnectorSignInState EffectiveState(CustomConnector c)
	{
		ConnectorSignInState connectorSignInState = ConnectorAuth.StateFor(c.Id);
		if (!c.UsesPlainBearerToken)
		{
			return connectorSignInState;
		}
		ConnectorSignInKind kind = connectorSignInState.Kind;
		if ((kind != ConnectorSignInKind.Checking && kind != ConnectorSignInKind.NotNeeded && (uint)(kind - 7) > 1u) || 1 == 0)
		{
			return new ConnectorSignInState(ConnectorSignInKind.NotNeeded);
		}
		return connectorSignInState;
	}

	private static (string Text, Color Color) ConnectorStatus(CustomConnector c, ConnectorSignInState s)
	{
		switch (s.Kind)
		{
		case ConnectorSignInKind.NeedsSignIn:
			return (Text: Strings.Integrations.NeedsSignIn, Color: SK.Warning);
		case ConnectorSignInKind.Checking:
			return (Text: Strings.Integrations.Checking, Color: SK.Warning);
		case ConnectorSignInKind.AwaitingBrowser:
			return (Text: Strings.Integrations.SigningIn, Color: SK.Warning);
		case ConnectorSignInKind.NotNeeded:
		case ConnectorSignInKind.SignedIn:
			return (Text: Strings.Common.Connected, Color: SK.Positive);
		case ConnectorSignInKind.Failed:
			return (Text: c.UsesPlainBearerToken ? Strings.Integrations.CheckFailed : Strings.Integrations.SignInFailed, Color: SK.Destructive);
		case ConnectorSignInKind.SignInUnavailable:
			return (Text: Strings.Integrations.NeedsAToken, Color: SK.Warning);
		case ConnectorSignInKind.TokenRejected:
			return (Text: Strings.Integrations.TokenRejected, Color: SK.Destructive);
		default:
			if (c.UsesBrowserSignIn && c.HasApiKey)
			{
				return (Text: Strings.Common.Connected, Color: SK.Positive);
			}
			if (c.TrimmedOAuthClientId.Length > 0 || c.BrowserSignInSupport == "supported")
			{
				return (Text: Strings.Integrations.NeedsSignIn, Color: SK.Warning);
			}
			if (c.BrowserSignInSupport == "unsupported")
			{
				return (Text: Strings.Integrations.NeedsAToken, Color: SK.Warning);
			}
			return (Text: Strings.Common.Connected, Color: SK.Positive);
		}
	}

	private FrameworkElement CustomConnectorRow(CustomConnector c)
	{
		ConnectorSignInState connectorSignInState = EffectiveState(c);
		(string Text, Color Color) tuple = ConnectorStatus(c, connectorSignInState);
		string item = tuple.Text;
		Color item2 = tuple.Color;
		FrameworkElement frameworkElement = ConnectorGlyph(c, 26.0);
		StackPanel item3 = Ui.H(7.0, Ui.Text(c.Name, 13.0, FontWeights.Medium, SK.TextPrimary, TextAlignment.Left, 1), StatusChip(item, item2));
		ConnectorSignInKind kind = connectorSignInState.Kind;
		bool flag = ((kind == ConnectorSignInKind.SignInUnavailable || (uint)(kind - 7) <= 1u) ? true : false);
		string text = (flag ? connectorSignInState.Text : null);
		string effectiveCapabilityDescription = c.EffectiveCapabilityDescription;
		string text2 = ((connectorSignInState.Kind == ConnectorSignInKind.AwaitingBrowser) ? Strings.Integrations.FinishConnectingInYour : ((effectiveCapabilityDescription.Length == 0) ? c.LocationSummary : (effectiveCapabilityDescription + " · " + c.LocationSummary)));
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 1.5,
			VerticalAlignment = VerticalAlignment.Center,
			Children = 
			{
				(UIElement)item3,
				(UIElement)Ui.Text(text2, 11.5, FontWeights.Normal, SK.TextSecondary, TextAlignment.Left, 2)
			}
		};
		if (text != null)
		{
			stackPanel.Children.Add(Ui.Text(text, 10.5, FontWeights.Medium, SK.Destructive, TextAlignment.Left, 0, wrap: true));
		}
		FrameworkElement frameworkElement2;
		if (confirmRemoveConnector == c.Id)
		{
			GelButton gelButton = new GelButton(Strings.Common.Remove, GelAppearance.SecondaryWhite);
			gelButton.Click += delegate
			{
				confirmRemoveConnector = null;
				if (connectorDraft?.EditingId == c.Id)
				{
					connectorDraft = null;
				}
				ClickyAnalytics.TrackProductEvent("custom_connector_action", null, null, new JsonObject
				{
					["action"] = "remove",
					["connector_id"] = c.Id
				});
				ClickyAnalytics.TrackIntegrationDisconnected(c.IntegrationId, c.Name, new global::_003C_003Ez__ReadOnlySingleElementList<string>(c.ServerKey), "agent_space_settings", ConnectorAuth.NeedsReconnect(c.Id) ? "needs_reconnect" : "connected", 1, 1, 1);
				CustomConnectorStore.Remove(c.Id);
				ConnectorAuth.Removed(c.Id);
				Render();
			};
			GelButton gelButton2 = new GelButton(Strings.Common.Keep);
			gelButton2.Click += delegate
			{
				confirmRemoveConnector = null;
				Render();
			};
			frameworkElement2 = Ui.H(6.0, gelButton, gelButton2);
		}
		else
		{
			StackPanel stackPanel2 = Ui.H(8.0);
			FrameworkElement frameworkElement3 = SignInControl(c, connectorSignInState);
			if ((object)frameworkElement3 != null)
			{
				stackPanel2.Children.Add(frameworkElement3);
			}
			GelButton gelButton3 = new GelButton(Strings.Common.Edit);
			gelButton3.Click += delegate
			{
				OpenConnectorEditor(c);
			};
			GelButton gelButton4 = new GelButton(Strings.Common.Remove, GelAppearance.SecondaryWhite);
			gelButton4.Click += delegate
			{
				confirmRemoveConnector = c.Id;
				Render();
			};
			stackPanel2.Children.Add(gelButton3);
			stackPanel2.Children.Add(gelButton4);
			frameworkElement2 = stackPanel2;
		}
		Grid grid = new Grid
		{
			ColumnSpacing = 12.0,
			Tag = "connector:" + c.Id
		}.AsSettingsRow();
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(26.0)
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition());
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		frameworkElement.VerticalAlignment = VerticalAlignment.Center;
		grid.Children.Add(frameworkElement);
		Grid.SetColumn(stackPanel, 1);
		grid.Children.Add(stackPanel);
		frameworkElement2.VerticalAlignment = VerticalAlignment.Center;
		Grid.SetColumn(frameworkElement2, 2);
		grid.Children.Add(frameworkElement2);
		Grid hover = new Grid
		{
			Background = Ui.Transparent,
			Children = { (UIElement)grid }
		};
		hover.PointerEntered += delegate
		{
			hover.Background = Ui.Brush(DS.WithAlpha(look.Ink, 0.04));
		};
		hover.PointerExited += delegate(object _, PointerRoutedEventArgs e)
		{
			if (!PointerFrames.IsStale(e))
			{
				hover.Background = Ui.Transparent;
			}
		};
		return hover;
	}

	private FrameworkElement? SignInControl(CustomConnector c, ConnectorSignInState s)
	{
		bool usesBrowserSignIn = c.UsesBrowserSignIn;
		bool flag = c.UsesPlainBearerToken;
		if (flag)
		{
			ConnectorSignInKind kind = s.Kind;
			bool flag2 = (uint)(kind - 7) <= 1u;
			flag = flag2;
		}
		bool flag3 = flag;
		if (!usesBrowserSignIn && !flag3)
		{
			return null;
		}
		switch (s.Kind)
		{
		case ConnectorSignInKind.Checking:
			return Ui.Text(c.UsesPlainBearerToken ? Strings.Common.Checking : Strings.Integrations.CheckingSignIn, 11.0, FontWeights.Medium, SK.TextTertiary);
		case ConnectorSignInKind.AwaitingBrowser:
			return Ui.Text(Strings.Integrations.FinishInYourBrowser, 11.0, FontWeights.Medium, SK.TextTertiary);
		case ConnectorSignInKind.SignedIn:
			return Button(Strings.Integrations.SignInAgain, SignIn);
		case ConnectorSignInKind.NotNeeded:
			return null;
		case ConnectorSignInKind.SignInUnavailable:
			return Button(Strings.Integrations.AddToken, Edit);
		case ConnectorSignInKind.TokenRejected:
			return Button(Strings.Integrations.EditToken, Edit);
		case ConnectorSignInKind.Failed:
			return Button(Strings.Common.TryAgain, c.UsesPlainBearerToken ? ((Action)delegate
			{
				ConnectorAuth.VerifyToken(c.Id, userInitiated: true);
			}) : new Action(SignIn));
		case ConnectorSignInKind.NeedsSignIn:
			return Button(Strings.Integrations.SignIn, SignIn);
		default:
			if (c.HasApiKey)
			{
				return Button(Strings.Integrations.SignInAgain, SignIn);
			}
			if (c.TrimmedOAuthClientId.Length > 0 || c.BrowserSignInSupport == "supported")
			{
				return Button(Strings.Integrations.SignIn, SignIn);
			}
			if (c.BrowserSignInSupport == "unsupported")
			{
				return Button(Strings.Integrations.AddToken, Edit);
			}
			return null;
		}
		static GelButton Button(string title, Action click)
		{
			GelButton gelButton = new GelButton(title);
			gelButton.Click += click;
			return gelButton;
		}
		void Edit()
		{
			OpenConnectorEditor(c);
		}
		void SignIn()
		{
			ConnectorAuth.SignIn(c.Id);
		}
	}

	private FrameworkElement ConnectorGlyph(CustomConnector c, double size)
	{
		Border border = new Border
		{
			Width = size,
			Height = size,
			CornerRadius = new CornerRadius(size * 0.27),
			Background = Ui.Brush(DS.WithAlpha(SK.Ink, 0.1)),
			Child = Icons.Glyph(c.IsRemote ? "\ue774" : "\ue756", size * 0.46, SK.TextSecondary)
		};
		string text = c.LogoUrl(host.WorkerBaseUrl);
		if (text == null)
		{
			return border;
		}
		return IntegrationLogos.Remote(text, size, border);
	}

	private FrameworkElement CursorPage()
	{
		AppSettings current = host.Current;
		StackPanel stackPanel = Ui.H(12.0);
		(string, string, Color)[] array = new(string, string, Color)[4]
		{
			("red", Strings.Onboarding.Red, DS.Colors.CursorRed),
			("blue", Strings.Onboarding.Blue, DS.Colors.CursorBlue),
			("yellow", Strings.Onboarding.Yellow, DS.Colors.CursorYellow),
			("green", Strings.Onboarding.Green, DS.Colors.CursorGreen)
		};
		for (int i = 0; i < array.Length; i++)
		{
			(string, string, Color) tuple = array[i];
			string key = tuple.Item1;
			string item = tuple.Item2;
			Color item2 = tuple.Item3;
			bool selected = string.Equals(DS.ToHex(item2), DS.ToHex(DS.CursorColor(current.CursorColorHex)), StringComparison.OrdinalIgnoreCase);
			string hex = DS.ToHex(item2);
			FrameworkElement frameworkElement = CursorSwatch(item2, selected, delegate
			{
				host.Set("cursor_color", key, delegate(AppSettings x)
				{
					x.CursorColorHex = hex;
				});
				s.Cursor?.SetColor(hex);
			});
			ToolTipService.SetToolTip(frameworkElement, Strings.Settings.CursorSetsTheCursor(item));
			ReadOnlySpan<char> readOnlySpan = new ReadOnlySpan<char>(char.ToUpperInvariant(key[0]));
			string text = key;
			AutomationProperties.SetName(frameworkElement, Strings.Settings.CapitalizedCursor(string.Concat(readOnlySpan, text.Substring(1, text.Length - 1))));
			stackPanel.Children.Add(frameworkElement);
		}
		StackPanel stackPanel2 = new StackPanel
		{
			Spacing = 10.0,
			Children = 
			{
				(UIElement)SK.GroupHeading(Strings.Settings.Color),
				(UIElement)stackPanel
			}
		};
		return SK.Scaffold(Strings.Settings.Cursor, Strings.Settings.TheHeyclickyCursorThat, new global::_003C_003Ez__ReadOnlyArray<FrameworkElement>(new FrameworkElement[2]
		{
			stackPanel2,
			SK.Group(Strings.Settings.Visibility, null, new global::_003C_003Ez__ReadOnlySingleElementList<FrameworkElement>(SK.ToggleRow(Strings.Settings.HideFloatingCursor, Strings.Settings.HidesTheCursorAnd, current.CursorDocked, delegate(bool v)
			{
				quietWrites++;
				try
				{
					Log.Info("settings", $"dock_cursor = {v}");
					host.App?.SetCursorDocked(v);
					SettingsHost.TrackSettingChanged("dock_cursor", v);
				}
				finally
				{
					quietWrites--;
				}
				Microsoft.UI.Dispatching.DispatcherQueueTimer dispatcherQueueTimer = dq.CreateTimer().Rooted();
				dispatcherQueueTimer.Interval = TimeSpan.FromSeconds(1.2);
				dispatcherQueueTimer.IsRepeating = false;
				dispatcherQueueTimer.Tick += delegate
				{
					if (page == SettingsWindow.Page.Cursor)
					{
						RenderSoon();
					}
				};
				dispatcherQueueTimer.Start();
			})))
		}));
	}

	private FrameworkElement CursorSwatch(Color color, bool selected, Action onPick)
	{
		Color ink = look.Ink;
		Pressable pressable = new Pressable
		{
			Width = 92.0,
			Height = 92.0,
			CornerRadius = new CornerRadius(18.0)
		};
		pressable.Children.Add(SK.DottedCardBorder(18.0));
		Border wash = new Border
		{
			CornerRadius = new CornerRadius(18.0),
			Background = Ui.Brush(DS.WithAlpha(ink, selected ? 0.05 : 0.0)),
			IsHitTestVisible = false
		};
		pressable.Children.Add(wash);
		if (!selected)
		{
			pressable.Children.Add(new Border
			{
				CornerRadius = new CornerRadius(18.0),
				BorderBrush = Ui.Brush(DS.WithAlpha(ink, 0.12)),
				BorderThickness = new Thickness(1.0),
				IsHitTestVisible = false
			});
		}
		Grid grid = new Grid
		{
			Width = 26.0,
			Height = 26.0,
			HorizontalAlignment = HorizontalAlignment.Center,
			VerticalAlignment = VerticalAlignment.Center,
			IsHitTestVisible = false
		};
		grid.Children.Add(Ui.GlowSpot(color, 0.45, 56.0, 0.3).Pad(-15.0));
		grid.Children.Add(IntroMark.Cursor(26.0, color, -20.0));
		pressable.Children.Add(grid);
		if (selected)
		{
			pressable.Children.Add(new GelSelectionBorder(18.0)
			{
				Margin = new Thickness(0.0)
			});
			FrameworkElement frameworkElement = IntroWindow.GelCheckmark(18.0);
			frameworkElement.HorizontalAlignment = HorizontalAlignment.Right;
			frameworkElement.VerticalAlignment = VerticalAlignment.Top;
			frameworkElement.Margin = new Thickness(0.0, 7.0, 7.0, 0.0);
			pressable.Children.Add(frameworkElement);
		}
		pressable.HoverChanged += delegate(bool h)
		{
			if (!selected)
			{
				wash.Background = Ui.Brush(DS.WithAlpha(ink, h ? 0.04 : 0.0));
			}
		};
		pressable.Click += onPick;
		return SK.MarkDottedCard(pressable);
	}

	private FrameworkElement FreshSessionRow()
	{
		Pressable row = null;
		row = SK.ActionRow("Start a fresh session", "Drops this session's earlier turns, so your next turn starts from turn 1 with an empty conversation. The session that ends still gets its note and memory written.", delegate
		{
			host.App?.Real?.Companion.StartFreshSession();
			oneBrainFreshSessionStartedAt = DateTime.Now;
			Log.Info("settings", "one brain: fresh session");
			if ((object)row != null)
			{
				TextBlock textBlock = TrailingTextOf(row);
				if ((object)textBlock != null)
				{
					textBlock.Text = Trailing();
				}
			}
		}, Trailing(), null);
		return row;
		static string Trailing()
		{
			DateTime? dateTime = oneBrainFreshSessionStartedAt;
			if (!dateTime.HasValue)
			{
				return "";
			}
			return "Started " + dateTime.GetValueOrDefault().ToString("t");
		}
	}

	private static TextBlock? TrailingTextOf(DependencyObject element)
	{
		if (element is TextBlock { MaxWidth: 220.0 } textBlock)
		{
			return textBlock;
		}
		IEnumerable<UIElement> enumerable = ((element is Panel panel) ? panel.Children : ((!(element is Border { Child: { } child })) ? ((IEnumerable<UIElement>)Array.Empty<UIElement>()) : ((IEnumerable<UIElement>)new global::_003C_003Ez__ReadOnlySingleElementList<UIElement>(child))));
		foreach (UIElement item in enumerable)
		{
			TextBlock textBlock2 = TrailingTextOf(item);
			if ((object)textBlock2 != null)
			{
				return textBlock2;
			}
		}
		return null;
	}

	private FrameworkElement NewAgentFeaturesGroup()
	{
		List<FrameworkElement> list = BrowserConnectionRows().ToList();
		if (host.ShowsDeveloperSection)
		{
			list.Add(SK.ActionRow("Preview HeyClicky drive", "The card, the sounds, the pill and the glow, with nothing clicked.", delegate
			{
				host.App?.PreviewClickyDrive();
			}, null, "\ue768"));
		}
		return SK.Group("Chrome and HeyClicky drive", null, list);
	}

	private FrameworkElement DeveloperPage()
	{
		AppSettings c = host.Current;
		Pressable trailing = SK.MenuPicker(BrainModels.Select(((string Id, string Name) m) => m.Name).ToList(), Math.Max(0, Array.FindIndex(BrainModels, ((string Id, string Name) m) => m.Id == (c.OneBrainModel ?? "gpt-6.2-sol-fast-medium"))), delegate(int index)
		{
			string id = BrainModels[index].Id;
			Quiet("one_brain_model", id, delegate(AppSettings x)
			{
				x.OneBrainModel = ((id == "gpt-6.2-sol-fast-medium") ? null : id);
			});
		});
		IReadOnlyList<AgentHarnessModel> harnessModels = AgentHarnessNames.AllModels;
		Pressable trailing2 = SK.MenuPicker(harnessModels.Select((AgentHarnessModel model) => model.DisplayName()).ToList(), harnessModels.ToList().IndexOf(AgentHarnessPreferences.Model), delegate(int index)
		{
			AgentDefaults.Set("ClickyAgentHarnessModel", harnessModels[index].RawValue());
		});
		string text = "Live (use Worker)";
		string[] names = PlanFixtures.Names;
		int num = 0;
		string[] array = new string[1 + names.Length];
		array[num] = text;
		num++;
		ReadOnlySpan<string> readOnlySpan = new ReadOnlySpan<string>(names);
		readOnlySpan.CopyTo(new Span<string>(array).Slice(num, readOnlySpan.Length));
		num += readOnlySpan.Length;
		global::_003C_003Ez__ReadOnlyArray<string> options = new global::_003C_003Ez__ReadOnlyArray<string>(array);
		string current = PlanFixtures.Current;
		int selected = ((current != null) ? (Array.IndexOf(PlanFixtures.Names, current) + 1) : 0);
		Action<int> picked = delegate(int index)
		{
			PlanFixtures.Apply(host.Billing, (index <= 0) ? null : PlanFixtures.Names[index - 1]);
		};
		text = "Live";
		array = PlanFixtures.Names;
		num = 0;
		names = new string[1 + array.Length];
		names[num] = text;
		num++;
		readOnlySpan = new ReadOnlySpan<string>(array);
		readOnlySpan.CopyTo(new Span<string>(names).Slice(num, readOnlySpan.Length));
		num += readOnlySpan.Length;
		Pressable trailing3 = SK.MenuPicker(options, selected, picked, new global::_003C_003Ez__ReadOnlyArray<string>(names));
		List<FrameworkElement> list = new List<FrameworkElement>();
		list.Add(NewAgentFeaturesGroup());
		list.Add(SK.Group("Drawing on screen", null, new global::_003C_003Ez__ReadOnlyArray<FrameworkElement>(new FrameworkElement[3]
		{
			SK.ToggleRow("Drawing sounds", "Every sound a drawing makes: a photo or card landing, a button appearing, the click target, typing, the model's sfx() accents, and the sweep when it's cleared. Off silences them all, saved drawings too. The same setting as Voice → Drawing sounds.", c.DrawingSoundsEnabled, delegate(bool v)
			{
				Quiet("screen_drawing_sounds_developer", v, delegate(AppSettings x)
				{
					x.DrawingSoundsEnabled = v;
				});
			}),
			SK.ToggleRow("Pen sounds", "Also a soft felt-tip, pencil or handwriting sound under every stroke and word, following the pen's speed. Off by default.", c.DrawingPenSoundsEnabled, delegate(bool v)
			{
				Quiet("screen_drawing_pen_sounds", v, delegate(AppSettings x)
				{
					x.DrawingPenSoundsEnabled = v;
				});
			}),
			SK.ToggleRow("JavaScript JIT", "V8 compiles the drawing engine's JavaScript and the 3D kernel's three.js to machine code. Off runs them interpreted, to compare. Takes effect after you quit and reopen HeyClicky.", c.DrawingJavaScriptJit, delegate(bool v)
			{
				Quiet("screen_drawing_javascript_jit", v, delegate(AppSettings x)
				{
					x.DrawingJavaScriptJit = v;
				});
			})
		})));
		list.Add(SK.Group("One brain", "The Worker honors these for internal testers only.", new global::_003C_003Ez__ReadOnlyArray<FrameworkElement>(new FrameworkElement[7]
		{
			SK.Row("One brain model", "The model one brain answers every turn with (sent as brain_model).", trailing),
			SK.ToggleRow("One brain reads apps", "One brain reads your connected apps itself for a quick look (an email, an event, a doc) and hands bigger digs to a job. Read only: after a read the rest of that turn only talks. GPT-6.1 Sol models only. The local Worker needs its HTTPS tunnel (npm run dev:mcp).", c.OneBrainReadsApps, delegate(bool v)
			{
				Quiet("one_brain_reads_apps", v, delegate(AppSettings x)
				{
					x.OneBrainReadsApps = v;
				});
			}),
			SK.ToggleRow("Keep screens in history", "Each turn's screenshot of the display with your cursor stays in the conversation, so HeyClicky can look back at what was on screen a few turns ago. It's read back from the cache at about a tenth of the price; compaction folds old ones away, and they're removed when the session ends.", c.OneBrainKeepsScreensInHistory, delegate(bool v)
			{
				Quiet("one_brain_keeps_screens", v, delegate(AppSettings x)
				{
					x.OneBrainKeepsScreensInHistory = v;
				});
			}),
			SK.ToggleRow("Always show pills", "Every answer ends with next-step pills under the Clear button, no exceptions, unless you asked HeyClicky to stop them.", ClickyAnswerPills.Shared.IsAlwaysOn, delegate(bool v)
			{
				Log.Info("settings", $"one_brain_always_pills = {v}");
				ClickyAnswerPills.Shared.SetAlwaysOn(v);
				SettingsHost.TrackSettingChanged("one_brain_always_pills", v);
			}),
			SK.ToggleRow("Rest pills when ignored", "Clearing the pills 3 times in a row, or leaving 8 rows untapped, rests them for a day (then 2, 4, up to 7). Off: they never rest on their own.", ClickyAnswerPills.Shared.RestsWhenIgnored, delegate(bool v)
			{
				Log.Info("settings", $"one_brain_pills_rest = {v}");
				ClickyAnswerPills.Shared.SetRestsWhenIgnored(v);
				SettingsHost.TrackSettingChanged("one_brain_pills_rest", v);
			}),
			SK.ToggleRow("Show one brain stats", "A small panel in the top-left corner: tokens in the conversation and how many until compaction, kept screenshots, the prompt cache on the last turn (read, written, fresh), each step's timing from key release to first voice, and session events. Hidden from screenshots, so Clicky never sees it.", c.ShowOneBrainStats, delegate(bool v)
			{
				Quiet("one_brain_stats_hud", v, delegate(AppSettings x)
				{
					x.ShowOneBrainStats = v;
				});
			}),
			FreshSessionRow()
		})));
		list.Add(SK.Group("Agent harness", "The Worker honors this for internal testers only.", new global::_003C_003Ez__ReadOnlySingleElementList<FrameworkElement>(SK.Row("H1 model", "New jobs start on it at the server's effort; a job keeps the model it started on. Default is the server's model, what everyone else runs on.", trailing2))));
		list.AddRange(ProactiveDeveloperGroups());
		list.Add(SK.Group("Debug toggles", null, new global::_003C_003Ez__ReadOnlyArray<FrameworkElement>(new FrameworkElement[3]
		{
			SK.ToggleRow("Show agent names", "The notch's activity strip shows what each agent is working on. Off shows only the working Clicky's face.", c.ShowAgentLabelsInActivityStrip, delegate(bool v)
			{
				Quiet("show_agent_names", v, delegate(AppSettings x)
				{
					x.ShowAgentLabelsInActivityStrip = v;
				});
			}),
			SK.ToggleRow("Preview app update", "Home's header and the notch peek show the orange Update app pill as if an update were downloaded. Resets on relaunch.", HeaderPills.PreviewUpdateReady, delegate(bool v)
			{
				HeaderPills.PreviewUpdateReady = v;
			}),
			SK.Row("Force plan state", "Shows Settings → Account in each payment state without a Stripe trip. Resets on relaunch.", trailing3)
		})));
		List<FrameworkElement> list2 = new List<FrameworkElement>();
		list2.AddRange(AppHost.NotchCardPreviews.Select<(string, string), Pressable>(((string Title, string Key) card) => SK.ActionRow(card.Title, null, delegate
		{
			host.App?.PreviewNotchCardForDebug(card.Key);
		}, null, null)));
		list.Add(SK.Group("Notches", "Every notch card now, with made-up words, to check its look. Nothing is remembered as shown and nothing is sent. Agent cards are about your newest job (else your newest Clicky).", new global::_003C_003Ez__ReadOnlyList<FrameworkElement>(list2)));
		list.Add(SK.Group("Voice offer", "The one-time card offering the expressive voices to people who spoke another language than English in the last 30 days (the team's list, public.voice_offers). A pick in the preview is a real pick; the preview isn't remembered as shown.", new global::_003C_003Ez__ReadOnlySingleElementList<FrameworkElement>(SK.ActionRow("Preview voice offer", "Shows the card now, with samples in your first voice language (else Hindi).", delegate
		{
			host.App?.PreviewVoiceOfferForDebug();
		}, null, null))));
		List<FrameworkElement> list3 = new List<FrameworkElement>();
		list3.AddRange(PaywallPreviewRows());
		list.Add(SK.Group("Paywalls", "Every paywall window, each drawn for the plan it names whatever this account pays for. Plan buttons do nothing in a preview; nothing is used up or recorded.", new global::_003C_003Ez__ReadOnlyList<FrameworkElement>(list3)));
		list.Add(SK.Group("Debug actions", null, new global::_003C_003Ez__ReadOnlyArray<FrameworkElement>(new FrameworkElement[9]
		{
			SK.ActionRow("Preview onboarding tutorial", null, actions.StartTutorial, null, null),
			SK.ActionRow("Show the language step", "Opens onboarding on its first step, the language picker. Continue closes it, or restarts HeyClicky in the language you picked.", delegate
			{
				host.App?.PreviewOnboardingLanguageStep();
			}, null, null),
			SK.ActionRow("Reset paywall video", "The limit-hit paywall plays its intro video again.", delegate
			{
				host.App?.ResetPaywallIntroVideo();
			}, null, null),
			SK.ActionRow("Show the intro", "The pre-sign-in welcome, squad and color picker.", actions.ShowIntro, null, null),
			SK.ActionRow("Dry-run the intro reel's cues", "Fires the reel's demo cues at their timestamps without the video (they open pages and launch the demo agents).", delegate
			{
				host.App?.StartOnboardingVideoDemoDryRun();
			}, null, null),
			SK.ActionRow("Reset onboarding", "The notch's welcome and permission cards show again.", delegate
			{
				host.Set("reset_onboarding", true, delegate(AppSettings x)
				{
					x.Onboarding.HasCompletedOnboarding = false;
					x.Onboarding.HasAcknowledgedPermissionIntro = false;
					x.Onboarding.TutorialCompletedAtEpochSeconds = null;
				});
			}, null, null),
			SK.ActionRow("Reset intro", "The pre-sign-in intro shows again on the next launch.", delegate
			{
				host.Set("reset_intro", true, delegate(AppSettings x)
				{
					x.Onboarding.PreSignInIntroDismissed = false;
				});
			}, null, null),
			SK.ActionRow("Open logs folder", Log.Directory, delegate
			{
				host.OpenUrl(Log.Directory);
			}, null, null),
			SK.ActionRow("Relaunch HeyClicky", "Quits and opens HeyClicky again, e.g. after switching the JIT.", delegate
			{
				actions.Relaunch();
			}, null, null)
		})));
		FrameworkElement?[] sections = list.ToArray();
		TextBlock nothing = Ui.Text("", 12.5, FontWeights.Normal, SK.TextTertiary, TextAlignment.Left, 0, wrap: true);
		nothing.Margin = new Thickness(4.0, 0.0, 4.0, 0.0);
		Grid searchBox = null;
		(Grid, TextBox) tuple = SK.SearchField("Search developer settings", developerSearchQuery, delegate(string query)
		{
			developerSearchQuery = query;
			NotchPreferences.DeveloperSearchQuery = query;
			FilterDeveloperSections(sections, query, nothing);
			SpaceDeveloperSearch(searchBox, query);
		}, magnifier: true, 12.5);
		(searchBox, _) = tuple;
		tuple.Item2.Padding = new Thickness(26.0, 8.0, 9.0, 8.0);
		FilterDeveloperSections(sections, developerSearchQuery, nothing);
		SpaceDeveloperSearch(searchBox, developerSearchQuery);
		FrameworkElement frameworkElement = searchBox;
		FrameworkElement frameworkElement2 = nothing;
		FrameworkElement[] array2 = sections;
		num = 0;
		FrameworkElement[] array3 = new FrameworkElement[2 + array2.Length];
		array3[num] = frameworkElement;
		num++;
		array3[num] = frameworkElement2;
		num++;
		ReadOnlySpan<FrameworkElement> readOnlySpan2 = new ReadOnlySpan<FrameworkElement>(array2);
		readOnlySpan2.CopyTo(new Span<FrameworkElement>(array3).Slice(num, readOnlySpan2.Length));
		num += readOnlySpan2.Length;
		return SK.Scaffold("Developer", "Previews and debug tools.", new global::_003C_003Ez__ReadOnlyArray<FrameworkElement>(array3));
	}

	private static void SpaceDeveloperSearch(FrameworkElement? searchBox, string query)
	{
		if ((object)searchBox != null)
		{
			searchBox.Margin = new Thickness(0.0, 0.0, 0.0, (query.Trim().Length > 0) ? (-10.0) : 0.0);
		}
	}

	private static string FoldForSearch(string text)
	{
		return new string((from ch in text.Normalize(NormalizationForm.FormD)
			where CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark
			select ch).ToArray()).ToLowerInvariant();
	}

	private static IEnumerable<string> TextsIn(UIElement? element)
	{
		if (!(element is TextBlock textBlock))
		{
			if (!(element is Panel panel))
			{
				if (!(element is Border border))
				{
					if (!(element is ContentControl { Content: UIElement element2 }))
					{
						yield break;
					}
					foreach (string item in TextsIn(element2))
					{
						yield return item;
					}
					yield break;
				}
				foreach (string item2 in TextsIn(border.Child))
				{
					yield return item2;
				}
				yield break;
			}
			foreach (UIElement child in panel.Children)
			{
				foreach (string item3 in TextsIn(child))
				{
					yield return item3;
				}
			}
		}
		else
		{
			yield return textBlock.Text;
		}
	}

	private static bool MatchesSearch(IEnumerable<string> texts, string[] words)
	{
		string text = FoldForSearch(string.Join(" ", texts));
		return words.All(text.Contains);
	}

	private static bool IsGroupDivider(UIElement element)
	{
		if (element is Border { Child: null } border)
		{
			return border.Height == 1.0;
		}
		return false;
	}

	private static void FilterDeveloperSections(IEnumerable<FrameworkElement?> sections, string query, TextBlock nothing)
	{
		string[] array = FoldForSearch(query).Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
		bool flag = array.Length != 0;
		bool flag2 = false;
		foreach (FrameworkElement section in sections)
		{
			if ((object)section == null)
			{
				continue;
			}
			Border card = (section as Panel)?.Children.OfType<Border>().FirstOrDefault((Border b) => b.Child is StackPanel);
			if (!(card?.Child is StackPanel stackPanel))
			{
				section.Visibility = ((flag && !MatchesSearch(TextsIn(section), array)) ? Visibility.Collapsed : Visibility.Visible);
				flag2 |= section.Visibility == Visibility.Visible;
				continue;
			}
			IEnumerable<UIElement> source = ((Panel)section).Children.Where((UIElement child) => child != card);
			bool flag3 = !flag || MatchesSearch(source.SelectMany(TextsIn), array);
			bool flag4 = false;
			List<UIElement> list = stackPanel.Children.ToList();
			foreach (UIElement item in list.Where((UIElement i) => !IsGroupDivider(i)))
			{
				bool flag5 = flag3 || MatchesSearch(TextsIn(item), array);
				item.Visibility = ((!flag5) ? Visibility.Collapsed : Visibility.Visible);
				flag4 = flag4 || flag5;
			}
			UIElement uIElement = null;
			bool flag6 = false;
			foreach (UIElement item2 in list)
			{
				if (IsGroupDivider(item2))
				{
					item2.Visibility = Visibility.Collapsed;
					uIElement = item2;
				}
				else if (item2.Visibility == Visibility.Visible)
				{
					if (flag6 && (object)uIElement != null)
					{
						uIElement.Visibility = Visibility.Visible;
					}
					flag6 = true;
					uIElement = null;
				}
			}
			section.Visibility = ((!(flag3 || flag4)) ? Visibility.Collapsed : Visibility.Visible);
			flag2 |= section.Visibility == Visibility.Visible;
		}
		nothing.Text = ((flag && !flag2) ? ("Nothing here matches “" + query.Trim() + "”.") : "");
		nothing.Visibility = ((nothing.Text.Length <= 0) ? Visibility.Collapsed : Visibility.Visible);
	}

	private IEnumerable<FrameworkElement> PaywallPreviewRows()
	{
		yield return Do("Preview onboarding paywall", "Shows Try for free, Pro and Max without replaying onboarding or changing your plan. Uses what the Worker says about Mini for this account.", delegate(BillingUi billing)
		{
			billing.PreviewOnboardingPaywall(null);
		});
		yield return Row("Preview onboarding paywall (no Mini)", "Free, Pro and Max: what people outside the Mini countries see after onboarding.", PaywallPreview.OnboardingPlans);
		yield return Row("Preview onboarding paywall (with Mini)", "Free, Mini, Pro and Max: what people in a Mini country see after onboarding. Mini's $8 price is filled in if this account has none.", PaywallPreview.OnboardingPlansWithMini);
		yield return Do("Preview onboarding paywall (invited by a friend)", "What someone who joined through a friend's link sees: \"You're getting 25% off… from Farza's invite\" and the crossed-out prices. Uses the program's live discount when this account has it.", delegate(BillingUi billing)
		{
			billing.PreviewInvitedPaywall(limitHit: false);
		});
		yield return Do("Preview onboarding paywall (invited, discount on Yearly too)", "Opens on Yearly with the friend's discount off the yearly prices as well: \"your first year\" and the yearly prices crossed out. Switch to Monthly to compare.", delegate(BillingUi billing)
		{
			billing.PreviewInvitedPaywall(limitHit: false, true);
		});
		yield return Do("Preview onboarding paywall (invited, discount on Monthly only)", "Opens on Yearly where the friend's discount doesn't apply, so the yearly prices stay as they are. Switch to Monthly to see it come off.", delegate(BillingUi billing)
		{
			billing.PreviewInvitedPaywall(limitHit: false, false);
		});
		yield return Do("Preview 100% paywall (invited by a friend)", "The same invite discount on the paywall a Free user gets when they run out.", delegate(BillingUi billing)
		{
			billing.PreviewInvitedPaywall(limitHit: true);
		});
		yield return Row("Preview 100% paywall (Free)", "\"I'm out of juice for today.\" with Pro and Max, no Mini.", PaywallPreview.FreeOutOfUsage);
		yield return Row("Preview 100% paywall (Free, with Mini)", "\"I am out of power.\" with Mini beside Pro and Max.", PaywallPreview.FreeOutOfUsageWithMini);
		yield return Row("Preview 100% paywall (Mini user)", "\"I'm out of usage for this month.\" with Pro as the next step.", PaywallPreview.MiniOutOfUsage);
		yield return Row("Preview 100% paywall (Pro user)", "\"Your Pro usage is at 100% this month.\" with Max beside the $10 reset. A real Pro user sees it in the billing popup.", PaywallPreview.ProOutOfUsage);
		yield return Row("Preview 100% paywall (Max user)", "\"Wow, you ran out of Max usage.\" with Email us.", PaywallPreview.MaxOutOfUsage);
		yield return Row("Preview app limit (first time)", "\"Connect Notion with Pro.\" Made-up apps; nothing is recorded.", PaywallPreview.AppLimitFirst);
		yield return Row("Preview app limit (again)", "\"You tried to connect 4 more apps.\"", PaywallPreview.AppLimitAgain);
		yield return Do("Preview app limit popup", "\"Uh oh, you've hit the app limit\" before the paywall.", delegate(BillingUi billing)
		{
			billing.PreviewFeatureLimitWindow(customConnector: false);
		});
		yield return Do("Preview custom connector popup", "\"Bring your own connectors with Pro\" before the paywall.", delegate(BillingUi billing)
		{
			billing.PreviewFeatureLimitWindow(customConnector: true);
		});
		yield return Row("Preview custom connector paywall", "\"Add your own connectors with Pro.\"", PaywallPreview.CustomConnector);
		yield return Row("Preview payment problem", "\"Your payment didn't go through.\" with Update card (does nothing here).", PaywallPreview.PaymentProblem);
		yield return Row("Preview reset window", "\"Reset this month.\" Reset does nothing here.", PaywallPreview.ResetWindow);
		yield return Row("Preview invite window", "\"Get a month of Pro free.\" with a made-up link.", PaywallPreview.InviteWindow);
		yield return Row("Open Change plan", "The billing popup's plans for your real plan (paying accounts only).", PaywallPreview.ChangePlan);
		yield return Row("Preview confirm the switch", "\"Switch to Max\" with $79.51 due today, for a made-up Pro subscription. Pay does nothing.", PaywallPreview.ConfirmSwitch);
		foreach (BillingConfirmSwitchPreview move in BillingConfirmSwitchPreviews.All.Skip(1))
		{
			yield return Do("Preview confirm: " + BillingConfirmSwitchPreviews.Title(move), "Made-up amounts in USD; Pay does nothing.", delegate(BillingUi billing)
			{
				billing.PreviewConfirmSwitch(move);
			});
		}
		yield return Row("Preview switch to the new plan", "What someone on the original Pro plan sees. Switch does nothing.", PaywallPreview.SwitchToNewPlan);
		FrameworkElement Do(string title, string detail, Action<BillingUi> preview)
		{
			return SK.ActionRow(title, detail, delegate
			{
				BillingUi billingUi = host.App?.Billing;
				if (billingUi != null)
				{
					preview(billingUi);
				}
			}, null, null);
		}
		FrameworkElement Row(string title, string detail, PaywallPreview kind)
		{
			return SK.ActionRow(title, detail, delegate
			{
				host.App?.PreviewPaywall(kind);
			}, null, null);
		}
	}

	private IEnumerable<FrameworkElement> DemoAgentMomentRows()
	{
		yield return SK.ActionRow("Run welcome-website agent", "Shippy builds the personalized welcome website, as at 1:25 in the intro video.", delegate
		{
			host.App?.DebugLaunchOnboardingWebsiteAgent();
		}, null, null);
		yield return SK.ActionRow("Run SpaceX report agent", "Research Buddy writes the SpaceX competitor report, as at 1:07 in the intro video.", delegate
		{
			host.App?.DebugLaunchOnboardingSpaceXReportAgent();
		}, null, null);
	}

	private FrameworkElement DictationPage()
	{
		AppSettings current = host.Current;
		StackPanel stackPanel = SK.Group(Strings.Common.Language, null, DictationLanguageRows(current));
		List<string> dictationCustomWords = current.DictationCustomWords;
		var (item, wordInput) = SK.SearchField(Strings.Settings.AddAWord, draftWord, delegate(string t)
		{
			draftWord = t;
		}, magnifier: false, 12.5);
		wordInput.KeyDown += delegate(object _, KeyRoutedEventArgs e)
		{
			if (e.Key == VirtualKey.Enter)
			{
				e.Handled = true;
				CommitDraftWord();
			}
		};
		GelButton add = new GelButton(Strings.Common.Add, GelAppearance.PrimaryBlue, GelButton.Sizing.Normal, 100.0)
		{
			Opacity = (string.IsNullOrWhiteSpace(draftWord) ? 0.5 : 1.0)
		};
		wordInput.TextChanged += delegate
		{
			add.Opacity = (string.IsNullOrWhiteSpace(wordInput.Text) ? 0.5 : 1.0);
		};
		add.Click += CommitDraftWord;
		Grid grid = new Grid
		{
			ColumnSpacing = 8.0
		};
		grid.ColumnDefinitions.Add(new ColumnDefinition());
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		Grid.SetColumn(add, 1);
		grid.Children.Add(item);
		grid.Children.Add(add);
		StackPanel stackPanel2 = new StackPanel
		{
			Spacing = 12.0,
			Padding = new Thickness(14.0),
			Children = { (UIElement)grid }
		};
		if (dictationCustomWords.Count > 0)
		{
			WrapPanel wrapPanel = SK.Wrap(6.0);
			foreach (string item2 in dictationCustomWords)
			{
				wrapPanel.Children.Add(WordChip(item2));
			}
			stackPanel2.Children.Add(wrapPanel);
		}
		if (focusWordInputAfterRender)
		{
			focusWordInputAfterRender = false;
			wordInput.Loaded += delegate
			{
				wordInput.Focus(FocusState.Programmatic);
			};
		}
		return SK.Scaffold(Strings.Common.Dictation, Strings.Settings.LanguagesAndTheWords, new global::_003C_003Ez__ReadOnlyArray<FrameworkElement>(new FrameworkElement[2]
		{
			stackPanel,
			SK.Group(Strings.Common.Dictionary, Strings.Settings.UpTo50Words, new global::_003C_003Ez__ReadOnlySingleElementList<FrameworkElement>(stackPanel2))
		}));
	}

	private void CommitDraftWord()
	{
		string word = draftWord.Trim();
		if (word.Length == 0)
		{
			return;
		}
		List<string> words = host.Read((AppSettings x) => x.DictationCustomWords.ToList());
		if (word.Length <= 60 && words.Count < 50 && !words.Any((string w) => string.Equals(w, word, StringComparison.OrdinalIgnoreCase)))
		{
			words.Add(word);
			host.Set("dictation_dictionary", $"add ({words.Count} words)", delegate(AppSettings x)
			{
				x.DictationCustomWords = words;
			});
		}
		draftWord = "";
		focusWordInputAfterRender = true;
		Render();
	}

	private FrameworkElement WordChip(string word)
	{
		Border chip = new Border
		{
			CornerRadius = new CornerRadius(100.0),
			Background = Ui.Brush(DS.WithAlpha(SK.Ink, 0.08)),
			Padding = new Thickness(10.0, 5.5, 10.0, 5.5)
		}.Capsule();
		Pressable pressable = new Pressable
		{
			Width = 12.0,
			Height = 12.0
		};
		TextBlock textBlock = Icons.Glyph("\ue711", 7.5, SK.TextTertiary);
		textBlock.FontWeight = FontWeights.Bold;
		pressable.Children.Add(textBlock);
		pressable.Click += delegate
		{
			List<string> words = host.Read((AppSettings s) => s.DictationCustomWords.Where((string w) => !string.Equals(w, word, StringComparison.OrdinalIgnoreCase)).ToList());
			host.Set("dictation_dictionary", "remove", delegate(AppSettings s)
			{
				s.DictationCustomWords = words;
			});
		};
		chip.Child = Ui.H(5.0, Ui.Text(word, 11.5, FontWeights.Medium, SK.TextPrimary), pressable);
		chip.PointerEntered += delegate
		{
			chip.Background = Ui.Brush(DS.WithAlpha(look.Ink, 0.12));
		};
		chip.PointerExited += delegate(object _, PointerRoutedEventArgs e)
		{
			if (!PointerFrames.IsStale(e))
			{
				chip.Background = Ui.Brush(DS.WithAlpha(look.Ink, 0.08));
			}
		};
		return chip;
	}

	private FrameworkElement GeneralPage()
	{
		AppSettings current = host.Current;
		AppConfigLinks links = SettingsHost.Links;
		return SK.Scaffold(Strings.Settings.General, Strings.Settings.HowHeyclickyBehavesOn, new global::_003C_003Ez__ReadOnlyArray<FrameworkElement>(new FrameworkElement[5]
		{
			SK.Group(Strings.Settings.Behavior, null, new global::_003C_003Ez__ReadOnlyArray<FrameworkElement>(new FrameworkElement[3]
			{
				SK.ToggleRow(Strings.Settings.ShowInTaskbar, Strings.Settings.TurnOffToKeep, current.ShowInTaskbar, delegate(bool v)
				{
					Quiet("show_in_taskbar", v, delegate(AppSettings x)
					{
						x.ShowInTaskbar = v;
					});
				}),
				SK.ToggleRow(Strings.Settings.ShowInScreenRecordings, Strings.Settings.LetScreenSharingAnd, current.ShowInScreenRecordings, delegate(bool v)
				{
					Quiet("show_in_screen_recordings", v, delegate(AppSettings x)
					{
						x.ShowInScreenRecordings = v;
					});
				}),
				SK.ToggleRow(Strings.Settings.SuggestNextSteps, Strings.Settings.AfterAnAnswerShowAFew, !ClickyAnswerPills.Shared.IsPausedByUser, delegate(bool v)
				{
					Log.Info("settings", $"suggest_next_steps = {v}");
					ClickyAnswerPills.Shared.SetPausedByUser(!v);
					SettingsHost.TrackSettingChanged("suggest_next_steps", v);
				})
			})),
			UpdatesGroup(),
			SK.Group(Strings.Settings.Community, null, new global::_003C_003Ez__ReadOnlyArray<FrameworkElement>(new FrameworkElement[2]
			{
				BrandLinkRow(Strings.Settings.WhatsappCommunity, "whatsapp-logo.png", delegate
				{
					if (!string.IsNullOrEmpty(links.CommunityWhatsApp))
					{
						ClickyAnalytics.TrackCommunityLinkOpened("whatsapp");
					}
					host.OpenUrl(links.CommunityWhatsApp);
				}),
				BrandLinkRow(Strings.Settings.Reddit, "reddit-logo.svg", delegate
				{
					if (!string.IsNullOrEmpty(links.CommunityReddit))
					{
						ClickyAnalytics.TrackCommunityLinkOpened("reddit");
					}
					host.OpenUrl(links.CommunityReddit);
				})
			})),
			SK.Group(Strings.Settings.Support, null, new global::_003C_003Ez__ReadOnlySingleElementList<FrameworkElement>(SK.ActionRow(Strings.Settings.ReportABug, null, delegate
			{
				BugReport.Run(host);
			}, null, null))),
			SK.Group(Strings.Settings.WelcomeTour, null, new global::_003C_003Ez__ReadOnlySingleElementList<FrameworkElement>(SK.ActionRow(Strings.Settings.ReplayTheWelcomeTour, null, delegate
			{
				Log.Info("settings", "replay_welcome_tour");
				SettingsHost.TrackSettingChanged("replay_welcome_tour", null);
				if (actions is AppHost appHost)
				{
					appHost.ReplayOnboardingExperienceFromSettings();
				}
				else
				{
					actions.StartTutorial();
				}
			}, null, "play.fill")))
		}));
	}

	private FrameworkElement BrandLinkRow(string title, string asset, Action onClick)
	{
		Pressable p = new Pressable();
		string uriString = System.IO.Path.Combine(AppContext.BaseDirectory, "Assets", "Logos", asset);
		FrameworkElement frameworkElement = ((!asset.EndsWith(".svg", StringComparison.OrdinalIgnoreCase)) ? new Image
		{
			FlowDirection = FlowDirection.LeftToRight,
			Width = 16.0,
			Height = 16.0,
			Source = new BitmapImage(new Uri(uriString))
		} : new Image
		{
			FlowDirection = FlowDirection.LeftToRight,
			Width = 16.0,
			Height = 16.0,
			Source = new SvgImageSource(new Uri(uriString))
			{
				RasterizePixelWidth = 32.0,
				RasterizePixelHeight = 32.0
			}
		});
		frameworkElement.VerticalAlignment = VerticalAlignment.Center;
		Grid grid = new Grid
		{
			ColumnSpacing = 10.0
		}.AsSettingsRow();
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition());
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		TextBlock textBlock = Ui.Text(title, 13.0, FontWeights.Medium, SK.TextPrimary);
		textBlock.VerticalAlignment = VerticalAlignment.Center;
		FrameworkElement frameworkElement2 = SK.TrailingSymbol("arrow.up.right");
		Grid.SetColumn(textBlock, 1);
		Grid.SetColumn(frameworkElement2, 2);
		grid.Children.Add(frameworkElement);
		grid.Children.Add(textBlock);
		grid.Children.Add(frameworkElement2);
		p.Children.Add(grid);
		p.HoverChanged += delegate(bool h)
		{
			p.Background = Ui.Brush(DS.WithAlpha(look.Ink, h ? 0.05 : 0.0));
		};
		p.Click += onClick;
		return p;
	}

	private async Task RefreshIntegrationsAsync()
	{
		if (host.Agents == null)
		{
			AgentIntegrationCatalog demo = DemoCatalog;
			if ((object)demo != null && host.IsSignedIn)
			{
				dq.TryEnqueue(delegate
				{
					catalog = demo;
					integrationError = null;
					loadingIntegrations = false;
					if (page == SettingsWindow.Page.Integrations)
					{
						Render();
					}
				});
				return;
			}
		}
		AgentService agents = host.Agents;
		if (agents == null || !host.IsSignedIn)
		{
			dq.TryEnqueue(delegate
			{
				if (page == SettingsWindow.Page.Integrations)
				{
					Render();
				}
			});
			return;
		}
		loadingIntegrations = true;
		try
		{
			AgentIntegrationCatalog result = await agents.ListIntegrationsAsync();
			ConnectedApps.SetCatalog(result);
			dq.TryEnqueue(delegate
			{
				catalog = result;
				string text = integrationError;
				integrationError = (result.ComposioConfigured ? null : Strings.Integrations.IntegrationsArentSetUp);
				loadingIntegrations = false;
				Log.Info("settings", $"integrations: {result.Integrations.Count} in the catalog, {result.Integrations.Count((AgentIntegration i) => i.IsActiveConnection)} connected");
				CheckAwaitedConnection();
				if (page == SettingsWindow.Page.Integrations)
				{
					if (text == integrationError && (object)integrationListHost != null)
					{
						FillIntegrationList();
					}
					else
					{
						Render();
					}
				}
			});
		}
		catch (Exception ex)
		{
			Log.Warn("settings", "integrations fetch failed: " + ex.Message);
			dq.TryEnqueue(delegate
			{
				loadingIntegrations = false;
				integrationError = Strings.Integrations.HeyclickyCouldntLoadYour;
				if (page == SettingsWindow.Page.Integrations)
				{
					Render();
				}
			});
		}
	}

	public void OnIntegrationCallback(string? toolkit)
	{
		Log.Info("settings", "integration callback (" + (toolkit ?? "?") + ")");
		RefreshIntegrationsAsync();
	}

	private void CheckAwaitedConnection()
	{
		(string, int, DateTime)? tuple = awaitingConnection;
		if (!tuple.HasValue)
		{
			return;
		}
		(string Id, int Baseline, DateTime Started) waiting = tuple.GetValueOrDefault();
		if ((object)catalog != null)
		{
			AgentIntegration agentIntegration = catalog.Integrations.FirstOrDefault((AgentIntegration i) => i.Id == waiting.Id);
			if ((object)agentIntegration != null && agentIntegration.ActiveAccounts.Count > waiting.Baseline)
			{
				Log.Info("settings", $"integration connected: {waiting.Id} ({agentIntegration.ActiveAccounts.Count} account(s))");
				TrackIntegration("connected", agentIntegration);
				awaitingConnection = null;
				justConnected = waiting.Id;
				host.Agents?.InvalidateConnectedApps();
			}
			else if (DateTime.UtcNow - waiting.Started > TimeSpan.FromMinutes(5L))
			{
				awaitingConnection = null;
			}
		}
	}

	private async Task PollAwaitedConnectionAsync()
	{
		while (true)
		{
			(string, int, DateTime)? tuple = awaitingConnection;
			if (!tuple.HasValue)
			{
				break;
			}
			await Task.Delay(3000);
			tuple = awaitingConnection;
			if (!tuple.HasValue)
			{
				break;
			}
			await RefreshIntegrationsAsync();
		}
	}

	private void ScheduleConnectorStateRefresh()
	{
		if (CustomConnectorStore.Load().Count == 0)
		{
			return;
		}
		Task.Run(async delegate
		{
			await Task.Delay(4000);
			if (page == SettingsWindow.Page.Integrations && isShown)
			{
				await ConnectorAuth.RefreshStatesAsync();
			}
		});
	}

	private FrameworkElement IntegrationsPage()
	{
		HookConnectorEvents();
		RestoreParkedConnectorDraftIfFresh();
		List<FrameworkElement> list = new List<FrameworkElement>();
		list.Add(BrowserConnectionSection());
		Grid item = SK.SearchField(Strings.Common.SearchIntegrations, integrationSearch, delegate(string t)
		{
			integrationSearch = t;
			FillIntegrationList();
			FillBrowserCard();
		}).Box;
		GelButton gelButton = new GelButton(Strings.Integrations.AddCustomConnector, GelAppearance.SecondaryWhite);
		gelButton.Click += delegate
		{
			if (!IntegrationUpgradePaywall.CustomConnectorsNeedUpgrade(host.Billing) || !IntegrationUpgradePaywall.PresentCustomConnector(host.Billing))
			{
				OpenConnectorEditor(null);
			}
		};
		Grid grid = new Grid
		{
			ColumnSpacing = 8.0
		};
		grid.ColumnDefinitions.Add(new ColumnDefinition());
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		Grid.SetColumn(gelButton, 1);
		grid.Children.Add(item);
		grid.Children.Add(gelButton);
		StackPanel stackPanel = new StackPanel
		{
			Children = { (UIElement)grid }
		};
		FrameworkElement frameworkElement = ConnectorEditor();
		if ((object)frameworkElement != null)
		{
			frameworkElement.Margin = new Thickness(0.0, 20.0, 0.0, 0.0);
			stackPanel.Children.Add(frameworkElement);
		}
		list.Add(stackPanel);
		string text = integrationError;
		if (text != null)
		{
			list.Add(SK.Alert(text, SK.Destructive));
		}
		integrationListHost = new StackPanel
		{
			Spacing = 24.0
		};
		FillIntegrationList();
		list.Add(integrationListHost);
		return SK.Scaffold(Strings.Common.Integrations, Strings.Settings.AppsYourAgentsCan, list);
	}

	private void ResetDepartures()
	{
		departures.Clear();
		departureRows.Clear();
		lastConnected = new List<(string, string, Func<FrameworkElement>)>();
	}

	private void TrackDepartures(List<(string Id, string Name, Func<FrameworkElement> Logo)> connected, bool retain)
	{
		if (!retain)
		{
			departures.Clear();
			lastConnected = connected;
			return;
		}
		HashSet<string> hashSet = connected.Select<(string, string, Func<FrameworkElement>), string>(((string Id, string Name, Func<FrameworkElement> Logo) c) => c.Id).ToHashSet();
		foreach (string item in departures.Keys.Where(hashSet.Contains).ToList())
		{
			departures.Remove(item);
		}
		for (int num = 0; num < lastConnected.Count; num++)
		{
			(string, string, Func<FrameworkElement>) tuple = lastConnected[num];
			if (!hashSet.Contains(tuple.Item1) && !departures.ContainsKey(tuple.Item1))
			{
				Guid token = Guid.NewGuid();
				departures[tuple.Item1] = new Departure(tuple.Item1, tuple.Item2, tuple.Item3, num, token);
				Log.Info("settings", "integration departing: " + tuple.Item1);
				FinishDepartureAsync(tuple.Item1, token);
			}
		}
		lastConnected = connected;
	}

	private async Task FinishDepartureAsync(string id, Guid token)
	{
		await Task.Delay(1200);
		dq.TryEnqueue(async delegate
		{
			if (departures.TryGetValue(id, out Departure value) && !(value.Token != token))
			{
				if (departureRows.TryGetValue(id, out FrameworkElement value2) && !Anim.ReduceMotion)
				{
					Anim.Opacity(value2, 0f, 0.26);
					await Task.Delay(260);
				}
				if (departures.TryGetValue(id, out Departure value3) && !(value3.Token != token))
				{
					departures.Remove(id);
					departureRows.Remove(id);
					FillIntegrationList();
				}
			}
		});
	}

	private FrameworkElement DepartedRow(Departure d)
	{
		StackPanel item = Ui.H(7.0, Ui.Text(d.Name, 13.0, FontWeights.Medium, SK.TextPrimary), Ui.H(3.0, Icons.Glyph("\ue73e", 9.0, SK.TextSecondary), Ui.Text(Strings.Common.Disconnected, 10.0, FontWeights.SemiBold, SK.TextSecondary)).Align(HorizontalAlignment.Left, VerticalAlignment.Center));
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 1.5,
			VerticalAlignment = VerticalAlignment.Center,
			Children = 
			{
				(UIElement)item,
				(UIElement)Ui.Text(Strings.Settings.HeyclickyNoLongerHas, 11.5, FontWeights.Normal, SK.TextSecondary, TextAlignment.Left, 2)
			}
		};
		Grid grid = new Grid
		{
			ColumnSpacing = 12.0,
			Tag = "departed:" + d.Id
		}.AsSettingsRow();
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(26.0)
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition());
		FrameworkElement frameworkElement = d.Logo();
		frameworkElement.VerticalAlignment = VerticalAlignment.Center;
		grid.Children.Add(frameworkElement);
		Grid.SetColumn(stackPanel, 1);
		grid.Children.Add(stackPanel);
		departureRows[d.Id] = grid;
		return grid;
	}

	private void FillIntegrationList()
	{
		using (MessagesPalette.Use(look))
		{
			using (InPageLook())
			{
				if ((object)integrationListHost == null)
				{
					return;
				}
				integrationListHost.Children.Clear();
				bool flag = integrationSearch.Trim().Length > 0;
				if (!host.IsSignedIn)
				{
					integrationListHost.Children.Add(EmptyText(Strings.Common.SignInToConnect));
					return;
				}
				List<AgentIntegration> source = IntegrationSearch.Sorted((catalog?.Integrations ?? Array.Empty<AgentIntegration>()).Where((AgentIntegration i) => !i.IsLocalIntegration).Append(ObsidianVault.Row()));
				List<AgentIntegration> connected = source.Where((AgentIntegration i) => i.IsActiveConnection || i.Status == "needs_reconnect" || (i.Id == awaitingConnection?.Id && i.Accounts.Count > 0)).ToList();
				List<CustomConnector> source2 = (from c in CustomConnectorStore.Load()
					orderby c.CreatedAt
					select c).ToList();
				List<(string, string, Func<FrameworkElement>, Func<FrameworkElement>)> source3 = connected.Select((AgentIntegration i) => ((string Id, string DisplayName, Func<FrameworkElement>, Func<FrameworkElement>))(Id: i.Id, DisplayName: i.DisplayName, () => IntegrationLogo(i, 26.0), () => IntegrationRow(i))).Concat<(string, string, Func<FrameworkElement>, Func<FrameworkElement>)>(source2.Select((CustomConnector c) => ((string IntegrationId, string Name, Func<FrameworkElement>, Func<FrameworkElement>))(IntegrationId: c.IntegrationId, Name: c.Name, () => ConnectorGlyph(c, 26.0), () => CustomConnectorRow(c)))).ToList();
				TrackDepartures(source3.Select(((string, string, Func<FrameworkElement>, Func<FrameworkElement>) e) => (e.Item1, e.Item2, e.Item3)).ToList(), !flag && (object)catalog != null);
				List<FrameworkElement> list = source3.Select(((string, string, Func<FrameworkElement>, Func<FrameworkElement>) e) => e.Item4()).ToList();
				foreach (Departure item in departures.Values.OrderBy((Departure d) => d.Index))
				{
					list.Insert(Math.Min(item.Index, list.Count), DepartedRow(item));
				}
				if (!flag && list.Count > 0)
				{
					integrationListHost.Children.Add(SK.Group(Strings.Common.Connected, null, list, 52.0));
				}
				if ((object)catalog == null && (loadingIntegrations || integrationError == null))
				{
					integrationListHost.Children.Add(IntegrationsLoadingShimmer());
					return;
				}
				List<AgentIntegration> list2 = (flag ? source.Where((AgentIntegration i) => IntegrationSearch.Matches(i, integrationSearch)) : source.Where((AgentIntegration i) => !connected.Contains(i) && !departures.ContainsKey(i.Id))).ToList();
				if (list2.Count == 0)
				{
					integrationListHost.Children.Add(EmptyText(flag ? Strings.Common.NothingMatches(integrationSearch) : ((connected.Count > 0) ? Strings.Settings.NoMoreIntegrationsTo : Strings.Settings.NoIntegrationsAvailableYet)));
					return;
				}
				integrationListHost.Children.Add(SK.Group(flag ? Strings.Common.SearchResults : Strings.Common.AvailableIntegrations, Strings.Integrations.CustomConnectorsAreAny, list2.Select((AgentIntegration i) => IntegrationRow(i)).ToList(), 52.0));
			}
		}
	}

	private static FrameworkElement EmptyText(string text)
	{
		TextBlock textBlock = Ui.Text(text, 12.0, FontWeights.Medium, SK.TextTertiary, TextAlignment.Left, 0, wrap: true);
		textBlock.Margin = new Thickness(0.0, 6.0, 0.0, 0.0);
		return textBlock;
	}

	private static FrameworkElement IntegrationLogo(AgentIntegration i, double size)
	{
		return IntegrationLogos.Artwork(i.PrimaryToolkitSlug, i.DisplayName, size, 12.0, i.LogoUrl);
	}

	private FrameworkElement IntegrationRow(AgentIntegration i)
	{
		bool flag = integrationBusy.Contains(i.Id);
		bool flag2 = awaitingConnection?.Id == i.Id;
		bool flag3 = !i.IsLocalIntegration && i.Accounts.Count > 0 && (i.IsActiveConnection || i.Status == "needs_reconnect");
		bool shouldDisconnect = !i.IsLocalIntegration && i.ConnectedCount > 0 && i.Status != "needs_reconnect";
		bool flag4 = justConnected == i.Id;
		StackPanel stackPanel = Ui.H(7.0, Ui.Text(i.DisplayName, 13.0, FontWeights.Medium, SK.TextPrimary));
		if (flag2)
		{
			stackPanel.Children.Add(ConnectionBadge(Strings.Common.Checking, SK.Warning, connected: false));
		}
		else if (flag4)
		{
			stackPanel.Children.Add(ConnectionBadge(Strings.Common.Connected, SK.Positive, connected: true));
		}
		else if ((i.IsActiveConnection || i.Status == "needs_reconnect") && !flag3)
		{
			(string, Color) tuple;
			switch (i.Status)
			{
			case "connected":
				tuple = ((!i.IsLocalIntegration) ? (Strings.Common.Connected, SK.Positive) : (Strings.Common.Configured, SK.Positive));
				break;
			case "partial":
				tuple = (Strings.Common.Partial, SK.Warning);
				break;
			case "needs_reconnect":
				tuple = (Strings.Common.ReconnectRequired, SK.Warning);
				break;
			case "unavailable":
			case "error":
				tuple = ((i.Status == "error") ? Strings.Common.Error : Strings.Common.Unavailable, SK.Destructive);
				break;
			default:
				tuple = (Strings.Common.NotConnected, SK.TextTertiary);
				break;
			}
			var (text, color) = tuple;
			stackPanel.Children.Add(StatusChip(text, color));
		}
		string text2 = (flag2 ? Strings.Integrations.FinishSigningInTo(i.DisplayName) : ((flag4 && !i.IsLocalIntegration) ? Strings.Integrations.YoureAllSetHeyclicky : i.Description));
		StackPanel stackPanel2 = new StackPanel
		{
			Spacing = 1.5,
			VerticalAlignment = VerticalAlignment.Center,
			Children = 
			{
				(UIElement)stackPanel,
				(UIElement)Ui.Text(text2, 11.5, FontWeights.Normal, SK.TextSecondary, TextAlignment.Left, 2)
			}
		};
		FrameworkElement frameworkElement = null;
		if (flag2)
		{
			GelButton gelButton = new GelButton(Strings.Common.Refresh, GelAppearance.SecondaryWhite);
			gelButton.Click += delegate
			{
				RefreshIntegrationsAsync();
			};
			frameworkElement = gelButton;
		}
		else if (flag3)
		{
			frameworkElement = null;
		}
		else if (flag)
		{
			frameworkElement = Ui.Text(shouldDisconnect ? Strings.Common.Disconnecting : ((i.Status == "needs_reconnect") ? Strings.Common.Reconnecting : Strings.Common.Connecting), 11.0, FontWeights.Medium, SK.Warning);
		}
		else if (confirmDisconnectIntegration == i.Id)
		{
			GelButton gelButton2 = new GelButton(Strings.Common.Disconnect, GelAppearance.SecondaryOutline);
			gelButton2.Click += delegate
			{
				DisconnectAsync(i, null);
			};
			GelButton gelButton3 = new GelButton(Strings.Common.Keep);
			gelButton3.Click += delegate
			{
				confirmDisconnectIntegration = null;
				Render();
			};
			frameworkElement = Ui.H(6.0, gelButton2, gelButton3);
		}
		else if (i.IsLocalIntegration || i.Status != "unavailable")
		{
			string title;
			if (i.IsLocalIntegration)
			{
				string status = i.Status;
				string text3 = ((status == "connected") ? Strings.Common.Change : ((!(status == "needs_reconnect")) ? Strings.Common.Configure : Strings.Common.Reconnect));
				title = text3;
			}
			else
			{
				title = ((i.Status == "needs_reconnect") ? Strings.Common.Reconnect : (shouldDisconnect ? Strings.Common.Disconnect : Strings.Common.Connect));
			}
			GelButton gelButton4 = new GelButton(title, shouldDisconnect ? GelAppearance.SecondaryOutline : GelAppearance.PrimaryBlue);
			gelButton4.Click += delegate
			{
				if (shouldDisconnect)
				{
					confirmDisconnectIntegration = i.Id;
					Render();
				}
				else
				{
					ConnectAsync(i);
				}
			};
			frameworkElement = gelButton4;
			if (i.Status == "needs_reconnect" && i.Accounts.Count == 0)
			{
				GelButton gelButton5 = new GelButton("", GelAppearance.SecondaryWhite, GelButton.Sizing.Normal, 15.0, "\ue711");
				gelButton5.Click += delegate
				{
					DisconnectAsync(i, null);
				};
				gelButton5.Tip(Strings.Settings.RemoveThisExpiredConnection);
				frameworkElement = Ui.H(6.0, gelButton4, gelButton5);
			}
		}
		else
		{
			frameworkElement = Ui.Text(Strings.Common.Unavailable, 11.0, FontWeights.Medium, SK.TextTertiary);
		}
		Grid grid = new Grid
		{
			ColumnSpacing = 12.0
		};
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(26.0)
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition());
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		FrameworkElement frameworkElement2 = IntegrationLogo(i, 26.0);
		frameworkElement2.VerticalAlignment = VerticalAlignment.Center;
		grid.Children.Add(frameworkElement2);
		Grid.SetColumn(stackPanel2, 1);
		grid.Children.Add(stackPanel2);
		if ((object)frameworkElement != null)
		{
			frameworkElement.VerticalAlignment = VerticalAlignment.Center;
			Grid.SetColumn(frameworkElement, 2);
			grid.Children.Add(frameworkElement);
		}
		StackPanel stackPanel3 = new StackPanel
		{
			Spacing = 8.0,
			VerticalAlignment = VerticalAlignment.Center,
			Children = { (UIElement)grid }
		}.AsSettingsRow();
		if (flag3)
		{
			stackPanel3.Children.Add(AccountsCard(i));
		}
		Grid hover = new Grid
		{
			Background = Ui.Transparent,
			Children = { (UIElement)stackPanel3 }
		};
		hover.PointerEntered += delegate
		{
			hover.Background = Ui.Brush(DS.WithAlpha(look.Ink, 0.04));
		};
		hover.PointerExited += delegate(object _, PointerRoutedEventArgs e)
		{
			if (!PointerFrames.IsStale(e))
			{
				hover.Background = Ui.Transparent;
			}
		};
		return hover;
	}

	private static FrameworkElement ConnectionBadge(string title, Color tint, bool connected)
	{
		FrameworkElement frameworkElement = (connected ? new Microsoft.UI.Xaml.Shapes.Path
		{
			Data = (Geometry)XamlBindingHelper.ConvertValue(typeof(Geometry), "M1,6 L4.5,9 L11,2"),
			Stroke = Ui.Brush(tint),
			StrokeThickness = 1.8,
			StrokeStartLineCap = PenLineCap.Round,
			StrokeEndLineCap = PenLineCap.Round,
			StrokeLineJoin = PenLineJoin.Round,
			Width = 12.0,
			Height = 12.0
		} : (Anim.ReduceMotion ? ((FrameworkElement)Icons.Glyph("\ue823", 10.0, tint)) : ((FrameworkElement)new ProgressRing
		{
			Width = 9.0,
			Height = 9.0,
			MinWidth = 0.0,
			MinHeight = 0.0,
			IsActive = true,
			Foreground = Ui.Brush(tint)
		})));
		Grid grid = new Grid
		{
			Width = 12.0,
			Height = 12.0,
			Children = { (UIElement)frameworkElement }
		};
		frameworkElement.HorizontalAlignment = HorizontalAlignment.Center;
		frameworkElement.VerticalAlignment = VerticalAlignment.Center;
		TextBlock textBlock = Ui.Text(title, 10.0, FontWeights.SemiBold, tint);
		textBlock.VerticalAlignment = VerticalAlignment.Center;
		Border border = new Border();
		border.Background = Ui.Brush(DS.WithAlpha(tint, 0.1));
		border.Padding = new Thickness(7.0, 4.0, 7.0, 4.0);
		border.VerticalAlignment = VerticalAlignment.Center;
		border.Child = Ui.H(5.0, grid, textBlock);
		return border.Capsule();
	}

	private static FrameworkElement StatusChip(string text, Color color)
	{
		return Ui.H(4.0, new Ellipse
		{
			Width = 5.0,
			Height = 5.0,
			Fill = Ui.Brush(color),
			VerticalAlignment = VerticalAlignment.Center
		}, Ui.Text(text, 10.0, FontWeights.SemiBold, color).Align(HorizontalAlignment.Left, VerticalAlignment.Center));
	}

	private FrameworkElement AccountsCard(AgentIntegration i)
	{
		StackPanel stackPanel = new StackPanel();
		bool flag = i.Accounts.Count > 1;
		List<string> freeQuickLabels = new string[2] { "Work", "Personal" }.Where((string l) => !i.Accounts.Any((AgentIntegrationAccount a) => string.Equals(a.TrimmedLabel, l, StringComparison.OrdinalIgnoreCase))).ToList();
		for (int num = 0; num < i.Accounts.Count; num++)
		{
			if (num > 0)
			{
				stackPanel.Children.Add(SK.Divider(52.0));
			}
			stackPanel.Children.Add(AccountRow(i, i.Accounts[num], num, !flag, freeQuickLabels));
		}
		if (i.Status != "needs_reconnect")
		{
			stackPanel.Children.Add(SK.Divider(0.0));
			if (i.HasReachedActiveAccountLimit)
			{
				stackPanel.Children.Add(Ui.H(10.0, Icons.Glyph("\ue946", 11.0, SK.TextTertiary).Size(30.0, 30.0), Ui.Text(Strings.Settings.AccountsIsTheMost(5L), 11.0, FontWeights.Medium, SK.TextTertiary, TextAlignment.Left, 0, wrap: true)).Pad(10.0, 7.0, 10.0, 7.0));
			}
			else
			{
				Pressable pressable = new Pressable();
				bool flag2 = integrationBusy.Contains(i.Id) || awaitingConnection?.Id == i.Id;
				Grid grid = new Grid
				{
					Width = 30.0,
					Height = 30.0
				};
				grid.Children.Add(new Ellipse
				{
					Stroke = Ui.Brush(DS.WithAlpha(SK.Ink, 0.22)),
					StrokeThickness = 1.0,
					StrokeDashArray = new DoubleCollection { 3.0, 2.5 }
				});
				grid.Children.Add(flag2 ? ((FrameworkElement)new ProgressRing
				{
					Width = 12.0,
					Height = 12.0,
					IsActive = true
				}) : ((FrameworkElement)Icons.Glyph("\ue710", 10.5, SK.TextSecondary)));
				TextBlock label = Ui.Text(flag2 ? Strings.Settings.CheckingForYourNew(i.DisplayName) : Strings.Settings.AddAnotherAccount(i.DisplayName), 12.0, FontWeights.Medium, SK.TextSecondary, TextAlignment.Left, 1);
				label.VerticalAlignment = VerticalAlignment.Center;
				pressable.Children.Add(Ui.H(10.0, grid, label).Pad(10.0, 7.0, 10.0, 7.0));
				pressable.HoverChanged += delegate(bool h)
				{
					label.Foreground = Ui.Brush(h ? look.ThemeTextPrimary : look.ThemeTextSecondary);
				};
				pressable.Tip(Strings.Settings.ConnectAnotherAccountLike(i.DisplayName));
				if (!flag2)
				{
					pressable.Click += delegate
					{
						ConnectAsync(i, addingAnother: true);
					};
				}
				stackPanel.Children.Add(pressable);
			}
		}
		return new Border
		{
			Margin = new Thickness(38.0, 0.0, 0.0, 0.0),
			CornerRadius = new CornerRadius(11.0),
			Background = Ui.Brush(DS.WithAlpha(SK.Ink, 0.04)),
			BorderBrush = Ui.Brush(DS.WithAlpha(SK.Ink, 0.07)),
			BorderThickness = new Thickness(1.0),
			Child = stackPanel
		};
	}

	private FrameworkElement AccountRow(AgentIntegration i, AgentIntegrationAccount a, int position, bool isOnly, List<string> freeQuickLabels)
	{
		string text = a.TrimmedAccountName ?? a.TrimmedLabel;
		string text2 = text ?? (isOnly ? Strings.Common.DisplayNameAccount(i.DisplayName) : Strings.Common.DisplayNameAccountPosition(i.DisplayName, position + 1));
		Grid grid = new Grid
		{
			Width = 30.0,
			Height = 30.0,
			Opacity = (a.IsActive ? 1.0 : 0.75)
		};
		if (text != null)
		{
			grid.Children.Add(new Border
			{
				CornerRadius = new CornerRadius(a.IsOrganization ? 7.800000000000001 : 15.0),
				Background = Ui.Brush(InitialColor(text))
			});
			grid.Children.Add(Ui.Text(text.Substring(0, 1).ToUpperInvariant(), 13.5, FontWeights.SemiBold, Colors.White).Center());
		}
		else
		{
			grid.Children.Add(new Ellipse
			{
				Fill = Ui.Brush(DS.WithAlpha(SK.Ink, 0.1))
			});
			grid.Children.Add(IntegrationLogo(i, 17.0).Center());
		}
		string avatarUrl = a.AvatarUrl;
		if (avatarUrl != null && Uri.TryCreate(avatarUrl, UriKind.Absolute, out Uri result) && result.Scheme == "https")
		{
			grid.Children.Add(new Ellipse
			{
				FlowDirection = FlowDirection.LeftToRight,
				Fill = new ImageBrush
				{
					ImageSource = new BitmapImage(result),
					Stretch = Stretch.UniformToFill
				}
			});
		}
		if (!a.IsActive)
		{
			grid.Children.Add(new Ellipse
			{
				Width = 9.0,
				Height = 9.0,
				Fill = Ui.Brush(SK.Warning),
				Stroke = Ui.Brush(DS.Black(0.6)),
				StrokeThickness = 1.5,
				HorizontalAlignment = HorizontalAlignment.Right,
				VerticalAlignment = VerticalAlignment.Bottom,
				Margin = new Thickness(0.0, 0.0, -1.0, -1.0)
			});
		}
		StackPanel stackPanel = Ui.H(6.0, Ui.Text(text2, 13.0, FontWeights.SemiBold, SK.TextPrimary, TextAlignment.Left, 1));
		bool flag = editingLabelAccount == a.ConnectedAccountId;
		if (flag)
		{
			(Grid, TextBox) tuple = SK.SearchField(Strings.Settings.LabelLikeWork, a.TrimmedLabel ?? "", delegate
			{
			}, magnifier: false, 11.5);
			Grid item = tuple.Item1;
			TextBox input = tuple.Item2;
			item.Width = 120.0;
			input.Padding = new Thickness(7.0, 1.5, 7.0, 1.5);
			input.CornerRadius = new CornerRadius(6.0);
			input.Loaded += delegate
			{
				input.Focus(FocusState.Programmatic);
			};
			input.KeyDown += delegate(object _, KeyRoutedEventArgs e)
			{
				if (e.Key == VirtualKey.Enter)
				{
					e.Handled = true;
					_ = SaveLabelAsync(i, a, input.Text);
				}
				else if (e.Key == VirtualKey.Escape)
				{
					editingLabelAccount = null;
					Render();
				}
			};
			input.LostFocus += delegate
			{
				if (editingLabelAccount == a.ConnectedAccountId)
				{
					SaveLabelAsync(i, a, input.Text);
				}
			};
			stackPanel.Children.Add(item);
		}
		else if (a.TrimmedAccountName != null && !isOnly)
		{
			string trimmedLabel = a.TrimmedLabel;
			if (trimmedLabel != null)
			{
				Pressable badge = new Pressable
				{
					CornerRadius = new CornerRadius(100.0),
					Background = Ui.Brush(DS.Rgb(0.36, 0.58, 1.0, 0.18))
				};
				badge.Children.Add(Ui.Text(trimmedLabel, 10.5, FontWeights.SemiBold, DS.Rgb(0.62, 0.78, 1.0)).Pad(7.0, 2.0, 7.0, 2.0));
				badge.HoverChanged += delegate(bool h)
				{
					badge.Background = Ui.Brush(DS.Rgb(0.36, 0.58, 1.0, h ? 0.26 : 0.18));
				};
				badge.Tip(Strings.Settings.RenameThisLabel);
				badge.Click += delegate
				{
					editingLabelAccount = a.ConnectedAccountId;
					Render();
				};
				stackPanel.Children.Add(badge);
			}
		}
		FrameworkElement item2;
		if (!a.IsActive)
		{
			item2 = Ui.Text(Strings.Settings.SignInExpired, 11.0, FontWeights.SemiBold, SK.Warning);
		}
		else if (flag)
		{
			item2 = Ui.Text(Strings.Integrations.PressEnterToSave, 11.5, FontWeights.Normal, SK.TextSecondary);
		}
		else
		{
			StackPanel stackPanel2 = Ui.H(6.0, StatusChip(Strings.Common.Connected, SK.Positive));
			if (!isOnly && a.TrimmedLabel == null)
			{
				if (freeQuickLabels.Count == 0)
				{
					stackPanel2.Children.Add(LabelChip(Strings.Common.AddLabel, delegate
					{
						editingLabelAccount = a.ConnectedAccountId;
						Render();
					}));
				}
				else
				{
					stackPanel2.Children.Add(Ui.Text(Strings.Common.LabelAs, 11.5, FontWeights.Normal, SK.TextSecondary).Tip(Strings.Settings.LabelYourAccountsSo));
					foreach (string quick in freeQuickLabels)
					{
						stackPanel2.Children.Add(LabelChip(quick, delegate
						{
							SaveLabelAsync(i, a, quick);
						}));
					}
					stackPanel2.Children.Add(LabelChip(Strings.Integrations.Other, delegate
					{
						editingLabelAccount = a.ConnectedAccountId;
						Render();
					}));
				}
			}
			else
			{
				List<string> list = new List<string>();
				if (a.IsOrganization)
				{
					list.Add(Strings.Common.Organization);
				}
				DateTimeOffset? connectedDate = a.ConnectedDate;
				if (connectedDate.HasValue)
				{
					DateTimeOffset valueOrDefault = connectedDate.GetValueOrDefault();
					list.Add("since " + valueOrDefault.ToLocalTime().ToString((valueOrDefault.Year == DateTime.Now.Year) ? "MMM d" : "MMM d, yyyy", CultureInfo.InvariantCulture));
				}
				if (list.Count > 0)
				{
					stackPanel2.Children.Add(Ui.Text("· " + string.Join(" · ", list), 11.5, FontWeights.Normal, SK.TextSecondary, TextAlignment.Left, 1));
				}
			}
			item2 = stackPanel2;
		}
		StackPanel stackPanel3 = new StackPanel
		{
			Spacing = 2.0,
			VerticalAlignment = VerticalAlignment.Center,
			Children = 
			{
				(UIElement)stackPanel.Size(0.0, 20.0),
				(UIElement)item2
			}
		};
		bool flag2 = accountBusy.Contains(a.ConnectedAccountId) || (isOnly && integrationBusy.Contains(i.Id));
		FrameworkElement frameworkElement;
		if (a.IsActive)
		{
			if (flag2)
			{
				frameworkElement = new GelButton(Strings.Common.Disconnect, GelAppearance.SecondaryOutline, GelButton.Sizing.Compact)
				{
					IsEnabledGel = false
				};
			}
			else if (confirmDisconnectAccount == a.ConnectedAccountId)
			{
				GelButton gelButton = new GelButton(Strings.Common.Disconnect, GelAppearance.SecondaryOutline, GelButton.Sizing.Compact);
				gelButton.Click += delegate
				{
					DisconnectAsync(i, isOnly ? null : a);
				};
				GelButton gelButton2 = new GelButton(Strings.Common.Keep, GelAppearance.PrimaryBlue, GelButton.Sizing.Compact);
				gelButton2.Click += delegate
				{
					confirmDisconnectAccount = null;
					Render();
				};
				frameworkElement = Ui.H(6.0, gelButton, gelButton2);
			}
			else
			{
				GelButton gelButton3 = new GelButton(Strings.Common.Disconnect, GelAppearance.SecondaryOutline, GelButton.Sizing.Compact);
				gelButton3.Click += delegate
				{
					confirmDisconnectAccount = a.ConnectedAccountId;
					Render();
				};
				frameworkElement = gelButton3;
			}
		}
		else
		{
			GelButton gelButton4 = new GelButton("", GelAppearance.SecondaryOutline, GelButton.Sizing.Compact, 15.0, "\ue711");
			gelButton4.Tip(Strings.Settings.RemoveThisExpiredAccount);
			gelButton4.Click += delegate
			{
				DisconnectAsync(i, (i.Accounts.Count <= 1) ? null : a);
			};
			GelButton gelButton5 = new GelButton(Strings.Common.Reconnect, GelAppearance.PrimaryBlue, GelButton.Sizing.Compact);
			gelButton5.Tip(Strings.Settings.SignInToThis(i.DisplayName));
			gelButton5.Click += delegate
			{
				ConnectAsync(i, i.IsActiveConnection);
			};
			frameworkElement = Ui.H(6.0, gelButton4, gelButton5);
		}
		Grid obj = new Grid
		{
			Padding = new Thickness(10.0, 8.0, 10.0, 8.0),
			ColumnSpacing = 10.0,
			ColumnDefinitions = 
			{
				new ColumnDefinition
				{
					Width = GridLength.Auto
				},
				new ColumnDefinition(),
				new ColumnDefinition
				{
					Width = GridLength.Auto
				}
			}
		};
		grid.VerticalAlignment = VerticalAlignment.Center;
		obj.Children.Add(grid);
		Grid.SetColumn(stackPanel3, 1);
		obj.Children.Add(stackPanel3);
		frameworkElement.VerticalAlignment = VerticalAlignment.Center;
		Grid.SetColumn(frameworkElement, 2);
		obj.Children.Add(frameworkElement);
		return obj;
	}

	private static Pressable LabelChip(string title, Action onClick)
	{
		MessagesPalette look = MessagesPalette.Current;
		Pressable p = new Pressable
		{
			CornerRadius = new CornerRadius(100.0),
			Background = Ui.Brush(DS.WithAlpha(SK.Ink, 0.07)),
			BorderBrush = Ui.Brush(DS.WithAlpha(SK.Ink, 0.08)),
			BorderThickness = new Thickness(1.0)
		};
		TextBlock t = Ui.Text(title, 10.5, FontWeights.Medium, SK.TextSecondary);
		p.Children.Add(t.Pad(7.0, 2.0, 7.0, 2.0));
		p.HoverChanged += delegate(bool h)
		{
			p.Background = Ui.Brush(DS.WithAlpha(look.Ink, h ? 0.12 : 0.07));
			t.Foreground = Ui.Brush(h ? look.ThemeTextPrimary : look.ThemeTextSecondary);
		};
		p.Click += onClick;
		return p;
	}

	private static Color InitialColor(string identity)
	{
		uint num = 5381u;
		string text = identity.ToLowerInvariant();
		foreach (char c in text)
		{
			num = num * 33 + c;
		}
		double num2 = (double)(num % 360) / 360.0;
		double num3 = 0.42;
		double num4 = 0.58;
		int num5 = (int)(num2 * 6.0);
		double num6 = num2 * 6.0 - (double)num5;
		double num7 = num4 * (1.0 - num3);
		double num8 = num4 * (1.0 - num6 * num3);
		double num9 = num4 * (1.0 - (1.0 - num6) * num3);
		var (r, g, b) = (num5 % 6) switch
		{
			0 => (num4, num9, num7), 
			1 => (num8, num4, num7), 
			2 => (num7, num4, num9), 
			3 => (num7, num8, num4), 
			4 => (num9, num7, num4), 
			_ => (num4, num7, num8), 
		};
		return DS.Rgb(r, g, b);
	}

	private async Task ConnectAsync(AgentIntegration i, bool addingAnother = false)
	{
		if (i.IsLocalIntegration)
		{
			TrackIntegration("initiated", i);
			if (ObsidianVault.Configure(Native.GetForegroundWindow()))
			{
				justConnected = i.Id;
				TrackIntegration("connected", ObsidianVault.Row());
			}
			FillIntegrationList();
			return;
		}
		AgentService agents = host.Agents;
		if (agents == null || integrationBusy.Contains(i.Id))
		{
			return;
		}
		if (IntegrationUpgradePaywall.ConnectNeedsUpgrade(host.Billing, i, catalog ?? ConnectedApps.Catalog) && IntegrationUpgradePaywall.PresentAppLimit(host.Billing, i.Id))
		{
			Log.Info("settings", "integration connect: " + i.Id + " past Free's app limit → paywall");
			return;
		}
		integrationBusy.Add(i.Id);
		integrationError = null;
		Render();
		TrackIntegration("initiated", i);
		try
		{
			string url = await agents.ConnectIntegrationAsync(i.PrimaryToolkitSlug);
			dq.TryEnqueue(delegate
			{
				integrationBusy.Remove(i.Id);
				awaitingConnection = (i.Id, i.ActiveAccounts.Count, DateTime.UtcNow);
				justConnected = null;
				Log.Info("settings", "integration connect: " + i.Id + (addingAnother ? " (another account)" : "") + " → browser");
				host.App?.FoldNotchForOpenedLink();
				host.OpenUrl(url);
				Render();
				PollAwaitedConnectionAsync();
			});
		}
		catch (Exception ex)
		{
			Exception ex2 = ex;
			Exception ex3 = ex2;
			Log.Warn("settings", "integration connect " + i.Id + " failed: " + ex3.Message);
			int num;
			if (ex3 is AgentBackendException ex4)
			{
				string errorCode = ex4.ErrorCode;
				num = (IntegrationLimits.IsFreeAppLimitReached(errorCode) ? 1 : 0);
			}
			else
			{
				num = 0;
			}
			bool reachedFreeAppLimit = (byte)num != 0;
			dq.TryEnqueue(delegate
			{
				integrationBusy.Remove(i.Id);
				if (!reachedFreeAppLimit || !IntegrationUpgradePaywall.PresentAppLimit(host.Billing, i.Id))
				{
					integrationError = ((ex3 is AgentBackendException ex5) ? AgentErrorText(ex5) : ex3.Message);
				}
				Render();
			});
		}
	}

	private static void TrackIntegration(string kind, AgentIntegration i, string source = "agent_space_settings", int? deletedAccountCount = null)
	{
		List<string> toolkitSlugs = i.Toolkits.Select((AgentIntegrationToolkit t) => t.Slug).ToList();
		if (!(kind == "initiated"))
		{
			if (kind == "connected")
			{
				ClickyAnalytics.TrackIntegrationConnected(i.Id, i.DisplayName, toolkitSlugs, source, i.Status, i.ConnectedCount, i.TotalCount);
			}
			else
			{
				ClickyAnalytics.TrackIntegrationDisconnected(i.Id, i.DisplayName, toolkitSlugs, source, i.Status, i.ConnectedCount, i.TotalCount, deletedAccountCount);
			}
		}
		else
		{
			ClickyAnalytics.TrackIntegrationInitiated(i.Id, i.DisplayName, toolkitSlugs, source, i.Status, i.ConnectedCount, i.TotalCount);
		}
	}

	private static string AgentErrorText(AgentBackendException ex)
	{
		try
		{
			if (JsonNode.Parse(ex.Body) is JsonObject jsonObject)
			{
				string text = jsonObject["error"]?.ToString();
				if (text != null && text.Length > 0)
				{
					return text;
				}
			}
		}
		catch
		{
		}
		int length = ex.Body.Length;
		if (length <= 0 || length >= 300 || ex.Body.TrimStart().StartsWith('{'))
		{
			return Strings.Integrations.SomethingWentWrongTry;
		}
		return ex.Body;
	}

	private async Task DisconnectAsync(AgentIntegration i, AgentIntegrationAccount? account)
	{
		if (i.IsLocalIntegration)
		{
			confirmDisconnectIntegration = null;
			TrackIntegration("disconnected", i, "agent_space_settings", 1);
			ObsidianVault.Unset();
			if (justConnected == i.Id)
			{
				justConnected = null;
			}
			FillIntegrationList();
			return;
		}
		AgentService agents = host.Agents;
		if (agents == null)
		{
			return;
		}
		confirmDisconnectIntegration = null;
		confirmDisconnectAccount = null;
		if ((object)account == null)
		{
			integrationBusy.Add(i.Id);
		}
		else
		{
			accountBusy.Add(account.ConnectedAccountId);
		}
		Render();
		try
		{
			await agents.DisconnectIntegrationAsync(i.PrimaryToolkitSlug, account?.ConnectedAccountId);
			Log.Info("settings", "integration disconnected: " + i.Id + (((object)account == null) ? "" : (" account " + account.ConnectedAccountId)));
			TrackIntegration("disconnected", i, "settings", ((object)account != null) ? 1 : Math.Max(1, i.ActiveAccounts.Count));
		}
		catch (Exception ex)
		{
			Exception ex2 = ex;
			Exception ex3 = ex2;
			Log.Warn("settings", "integration disconnect " + i.Id + " failed: " + ex3.Message);
			dq.TryEnqueue(delegate
			{
				integrationError = ((ex3 is AgentBackendException ex4) ? AgentErrorText(ex4) : ex3.Message);
			});
		}
		dq.TryEnqueue(delegate
		{
			integrationBusy.Remove(i.Id);
			if ((object)account != null)
			{
				accountBusy.Remove(account.ConnectedAccountId);
			}
		});
		await RefreshIntegrationsAsync();
	}

	private async Task SaveLabelAsync(AgentIntegration i, AgentIntegrationAccount a, string label)
	{
		editingLabelAccount = null;
		string trimmed = label.Trim();
		if (!(trimmed == (a.TrimmedLabel ?? "")))
		{
			AgentService agents = host.Agents;
			if (agents != null)
			{
				accountBusy.Add(a.ConnectedAccountId);
				Render();
				try
				{
					await agents.LabelIntegrationAccountAsync(i.PrimaryToolkitSlug, a.ConnectedAccountId, trimmed);
					Log.Info("settings", $"integration label: {i.Id} {a.ConnectedAccountId} = \"{trimmed}\"");
				}
				catch (Exception ex)
				{
					Log.Warn("settings", "label save failed: " + ex.Message);
					dq.TryEnqueue(delegate
					{
						integrationError = Strings.Integrations.CouldntSaveThatLabel;
					});
				}
				dq.TryEnqueue(delegate
				{
					accountBusy.Remove(a.ConnectedAccountId);
				});
				await RefreshIntegrationsAsync();
				return;
			}
		}
		Render();
	}

	private static FrameworkElement IntegrationsLoadingShimmer()
	{
		Border item = new Border
		{
			Width = 128.0,
			Height = 8.0,
			CornerRadius = new CornerRadius(4.0),
			Background = Ui.Brush(DS.WithAlpha(SK.Ink, 0.08)),
			HorizontalAlignment = HorizontalAlignment.Left,
			Margin = new Thickness(4.0, 2.0, 4.0, 2.0)
		};
		StackPanel stackPanel = new StackPanel();
		for (int i = 0; i < ShimmerNameWidths.Length; i++)
		{
			if (i > 0)
			{
				stackPanel.Children.Add(SK.Divider(52.0));
			}
			stackPanel.Children.Add(ShimmerRow(ShimmerNameWidths[i], ShimmerDescriptionFractions[i]));
		}
		Grid grid = new Grid
		{
			CornerRadius = new CornerRadius(16.0)
		};
		grid.Children.Add(SK.DottedCardBorder());
		grid.Children.Add(stackPanel);
		SK.AddShimmerSweep(grid, 16.0, DS.WithAlpha(SK.Ink, 0.06));
		StackPanel obj = new StackPanel
		{
			Spacing = 7.0,
			IsHitTestVisible = false,
			Children = 
			{
				(UIElement)item,
				(UIElement)SK.MarkDottedCard(grid)
			}
		};
		AutomationProperties.SetName(obj, Strings.Common.LoadingIntegrations);
		return obj;
	}

	private static FrameworkElement ShimmerRow(double nameWidth, double descriptionFraction)
	{
		Grid grid = new Grid
		{
			ColumnSpacing = 12.0
		}.AsSettingsRow();
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition());
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		grid.Children.Add(new Border
		{
			Width = 26.0,
			Height = 26.0,
			CornerRadius = new CornerRadius(7.0),
			Background = Ui.Brush(DS.WithAlpha(SK.Ink, 0.09))
		});
		Border description = new Border
		{
			Height = 7.0,
			CornerRadius = new CornerRadius(3.5),
			Background = Ui.Brush(DS.WithAlpha(SK.Ink, 0.07)),
			HorizontalAlignment = HorizontalAlignment.Left
		};
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 6.0,
			VerticalAlignment = VerticalAlignment.Center,
			Children = 
			{
				(UIElement)new Border
				{
					Width = nameWidth,
					Height = 9.0,
					CornerRadius = new CornerRadius(4.5),
					Background = Ui.Brush(DS.WithAlpha(SK.Ink, 0.1)),
					HorizontalAlignment = HorizontalAlignment.Left
				},
				(UIElement)description
			}
		};
		stackPanel.SizeChanged += delegate(object _, SizeChangedEventArgs e)
		{
			description.Width = Math.Max(0.0, e.NewSize.Width * descriptionFraction);
		};
		Grid.SetColumn(stackPanel, 1);
		grid.Children.Add(stackPanel);
		Border border = new Border
		{
			Width = 64.0,
			Height = 24.0,
			CornerRadius = new CornerRadius(12.0),
			Background = Ui.Brush(DS.WithAlpha(SK.Ink, 0.08)),
			VerticalAlignment = VerticalAlignment.Center
		};
		Grid.SetColumn(border, 2);
		grid.Children.Add(border);
		return grid;
	}

	private static string VoiceLanguageSummary(AppSettings settings)
	{
		IReadOnlyList<string> readOnlyList = VoiceCatalog.PickedLanguages(settings.VoiceLanguageCode);
		if (readOnlyList == null || readOnlyList.Count <= 0)
		{
			return Strings.Settings.AutoDetect;
		}
		return string.Join(", ", from language in readOnlyList.Select(VoiceCatalog.Language).OfType<VoiceLanguage>()
			select language.NativeName ?? language.Name);
	}

	private FrameworkElement LanguagePage()
	{
		AppSettings current = host.Current;
		string languagePageTitle = LanguagePageTitle;
		string theLanguageHeyclickyShowsAnd = Strings.Settings.TheLanguageHeyclickyShowsAnd;
		string languages = Strings.Settings.Languages;
		List<FrameworkElement?> list = AppLanguageRows(current);
		List<FrameworkElement> list2 = VoiceLanguageRows(current);
		int num = 0;
		FrameworkElement[] array = new FrameworkElement[list.Count + list2.Count];
		Span<FrameworkElement> span = CollectionsMarshal.AsSpan(list);
		span.CopyTo(new Span<FrameworkElement>(array).Slice(num, span.Length));
		num += span.Length;
		Span<FrameworkElement> span2 = CollectionsMarshal.AsSpan(list2);
		span2.CopyTo(new Span<FrameworkElement>(array).Slice(num, span2.Length));
		num += span2.Length;
		return SK.Scaffold(languagePageTitle, theLanguageHeyclickyShowsAnd, new global::_003C_003Ez__ReadOnlySingleElementList<FrameworkElement>(SK.Group(languages, null, new global::_003C_003Ez__ReadOnlyArray<FrameworkElement>(array))));
	}

	private List<FrameworkElement?> LanguageDisclosure(LanguageList list, string title, string value, string? searchPlaceholder, Func<IReadOnlyList<LanguageItem>> items, bool autoDetectSelected, Func<string, bool> isSelected, Action onAutoDetect, Action<string> onPick, string? note = null)
	{
		bool open = openLanguageList == list;
		TextBlock textBlock = Icons.Glyph(open ? "\ue70e" : "\ue70d", 10.0, SK.TextTertiary);
		textBlock.FontWeight = FontWeights.SemiBold;
		textBlock.VerticalAlignment = VerticalAlignment.Center;
		StackPanel stackPanel = Ui.H(5.0, Ui.Text(value, 12.5, FontWeights.Medium, SK.TextSecondary, TextAlignment.Left, 1), textBlock);
		stackPanel.VerticalAlignment = VerticalAlignment.Center;
		TextBlock textBlock2 = Ui.Text(title, 13.0, FontWeights.Medium, SK.TextPrimary, TextAlignment.Left, 1);
		textBlock2.VerticalAlignment = VerticalAlignment.Center;
		Grid grid = new Grid
		{
			Padding = new Thickness(14.0, 0.0, 14.0, 0.0),
			MinHeight = 56.0,
			ColumnSpacing = 12.0
		};
		grid.ColumnDefinitions.Add(new ColumnDefinition());
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		Grid.SetColumn(stackPanel, 1);
		grid.Children.Add(textBlock2);
		grid.Children.Add(stackPanel);
		Pressable pressable = new Pressable
		{
			Children = { (UIElement)grid }
		};
		pressable.HoverChanged += delegate
		{
		};
		pressable.Click += delegate
		{
			openLanguageList = ((!open) ? list : LanguageList.None);
			languagePageSearch = "";
			voiceLanguageLimitReached = false;
			Render();
		};
		List<FrameworkElement> list2 = new List<FrameworkElement> { pressable };
		if (!open)
		{
			return list2;
		}
		Grid gridHost = new Grid();
		Fill();
		StackPanel stackPanel2 = new StackPanel
		{
			Spacing = 10.0,
			Padding = new Thickness(14.0)
		};
		if (searchPlaceholder != null)
		{
			Grid item = SK.SearchField(searchPlaceholder, languagePageSearch, delegate(string t)
			{
				languagePageSearch = t;
				Fill();
			}).Box;
			stackPanel2.Children.Add(item);
		}
		if (note != null)
		{
			stackPanel2.Children.Add(Ui.Text(note, 11.5, FontWeights.Medium, SK.TextTertiary));
		}
		stackPanel2.Children.Add((searchPlaceholder == null) ? ((FrameworkElement)gridHost) : ((FrameworkElement)new ScrollViewer
		{
			Height = 260.0,
			Content = gridHost,
			HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled
		}));
		list2.Add(stackPanel2);
		return list2;
		void Fill()
		{
			FillLanguagePageGrid(gridHost, items(), autoDetectSelected, isSelected, onAutoDetect, onPick);
		}
	}

	private void FillLanguagePageGrid(Grid grid, IReadOnlyList<LanguageItem> items, bool autoDetectSelected, Func<string, bool> isSelected, Action onAutoDetect, Action<string> onPick)
	{
		using (MessagesPalette.Use(look))
		{
			grid.Children.Clear();
			grid.RowDefinitions.Clear();
			grid.ColumnDefinitions.Clear();
			bool num = languagePageSearch.Trim().Length > 0;
			List<(string, string, bool, Action)> list = new List<(string, string, bool, Action)>();
			if (!num)
			{
				list.Add((Strings.Settings.AutoDetect, null, autoDetectSelected, onAutoDetect));
			}
			foreach (LanguageItem item5 in items)
			{
				string code = item5.Code;
				list.Add((item5.Name, item5.EnglishName, isSelected(code), delegate
				{
					onPick(code);
				}));
			}
			if (list.Count == 0)
			{
				grid.Children.Add(Ui.Text(Strings.Settings.NoLanguagesMatch(languagePageSearch), 11.5, FontWeights.Medium, SK.TextTertiary));
				return;
			}
			grid.ColumnSpacing = 8.0;
			grid.RowSpacing = 8.0;
			for (int num2 = 0; num2 < 3; num2++)
			{
				grid.ColumnDefinitions.Add(new ColumnDefinition());
			}
			for (int num3 = 0; num3 < (list.Count + 3 - 1) / 3; num3++)
			{
				grid.RowDefinitions.Add(new RowDefinition
				{
					Height = GridLength.Auto
				});
			}
			for (int num4 = 0; num4 < list.Count; num4++)
			{
				(string, string, bool, Action) tuple = list[num4];
				string item = tuple.Item1;
				string item2 = tuple.Item2;
				bool item3 = tuple.Item3;
				Action item4 = tuple.Item4;
				TextBlock textBlock = Ui.Text(item, 11.5, item3 ? FontWeights.SemiBold : FontWeights.Medium, item3 ? SK.TextPrimary : SK.TextSecondary, TextAlignment.Left, 1);
				textBlock.VerticalAlignment = VerticalAlignment.Center;
				Grid grid2 = new Grid
				{
					Padding = new Thickness(13.0, 12.0, 13.0, 12.0),
					MinHeight = 54.0,
					ColumnSpacing = 6.0
				};
				grid2.ColumnDefinitions.Add(new ColumnDefinition());
				grid2.ColumnDefinitions.Add(new ColumnDefinition
				{
					Width = new GridLength(18.0)
				});
				grid2.Children.Add(textBlock);
				if (item3)
				{
					FrameworkElement frameworkElement = IntroWindow.GelCheckmark(18.0);
					frameworkElement.VerticalAlignment = VerticalAlignment.Center;
					Grid.SetColumn(frameworkElement, 1);
					grid2.Children.Add(frameworkElement);
				}
				Pressable pressable = SK.Tile(grid2, item3, 9.0, item4, 20.0, topRightCheck: false);
				if (item2 != null && item2 != item)
				{
					ToolTipService.SetToolTip(pressable, item2);
				}
				Grid.SetColumn(pressable, num4 % 3);
				Grid.SetRow(pressable, num4 / 3);
				grid.Children.Add(pressable);
			}
		}
	}

	private void TrackLanguagePick(string setting, string value)
	{
		ClickyAnalytics.TrackProductEvent("setting_changed", null, null, new JsonObject
		{
			["setting"] = setting,
			["action"] = "pick",
			["value"] = value,
			["surface"] = "home_space_settings"
		});
	}

	private List<FrameworkElement?> AppLanguageRows(AppSettings c)
	{
		bool followsSystem = c.AppLanguageCode == null;
		string shownCode = Loc.CurrentCode;
		AppLanguage appLanguage = AppLanguageCatalog.Language(shownCode);
		return LanguageDisclosure(LanguageList.App, Strings.Settings.LanguageForTheApp, followsSystem ? Strings.Settings.AutoDetect : (appLanguage?.Native ?? "English"), null, delegate
		{
			IReadOnlyList<AppLanguage> languages = AppLanguageCatalog.Languages;
			IReadOnlyList<string> suggested = AppLanguageCatalog.SuggestedCodes(AppLanguageStartup.SystemLanguageTags(), AppLanguageStartup.DeviceRegion());
			return (from language in suggested.Select(AppLanguageCatalog.Language).OfType<AppLanguage>().Concat(languages.Where((AppLanguage language) => !suggested.Contains(language.Code)))
				select new LanguageItem(language.Code, language.Native, null)).ToList();
		}, followsSystem, (string code) => !followsSystem && code == shownCode, delegate
		{
			TrackLanguagePick("app_language", "auto_detect");
			FollowSystemAppLanguage();
		}, delegate(string code)
		{
			TrackLanguagePick("app_language", code);
			ChangeAppLanguage(code);
		});
	}

	private void ChangeAppLanguage(string code)
	{
		host.Set("app_language", code, delegate(AppSettings x)
		{
			AppLanguageSettings.ApplySettingsChange(x, code);
		});
		host.Store.Flush();
		if (code != Loc.CurrentCode)
		{
			AppLanguageStartup.SwitchTo(code);
		}
		Render();
	}

	private void FollowSystemAppLanguage()
	{
		host.Set("app_language", "auto_detect", delegate(AppSettings x)
		{
			x.AppLanguageCode = null;
		});
		host.Store.Flush();
		string text = AppLanguageSettings.ResolveCode(null, AppLanguageStartup.SystemLanguageTags());
		if (text != Loc.CurrentCode)
		{
			AppLanguageStartup.SwitchTo(text);
		}
		Render();
	}

	private List<FrameworkElement?> VoiceLanguageRows(AppSettings c)
	{
		IReadOnlyList<string> readOnlyList = VoiceCatalog.PickedLanguages(c.VoiceLanguageCode);
		return LanguageDisclosure(LanguageList.Voice, Strings.Settings.VoiceLanguageYouSpeakIn, VoiceLanguageSummary(c), Strings.Settings.SearchLanguages(VoiceCatalog.Languages.Count), () => (from language in VoiceCatalog.PickerList(languagePageSearch)
			select new LanguageItem(language.Code, language.NativeName ?? language.Name, language.Name)).ToList(), readOnlyList.Count == 0, ((IEnumerable<string>)readOnlyList).Contains<string>, delegate
		{
			TrackLanguagePick("voice_language", "auto_detect");
			voiceLanguageLimitReached = false;
			host.Store.Update(delegate(AppSettings x)
			{
				AppLanguageSettings.SetVoiceLanguageMode(x, VoiceLanguageMode.Automatic, Loc.CurrentCode);
			});
			Render();
		}, ToggleVoiceLanguage, voiceLanguageLimitReached ? Strings.Settings.UpToLanguagesTake(5L) : Strings.Settings.PickUpToLanguages(5L));
	}

	private List<FrameworkElement?> DictationLanguageRows(AppSettings c)
	{
		bool auto = c.DictationLanguageCode == "multi";
		IReadOnlyList<DictationLanguage> languages = DictationLanguageCatalog.ForPicker();
		DictationLanguage pinned = languages.FirstOrDefault((DictationLanguage l) => l.Code == c.DictationSpecificLanguageCode) ?? languages.FirstOrDefault((DictationLanguage l) => l.Code == "en");
		return LanguageDisclosure(LanguageList.Dictation, Strings.Settings.DictationLanguage, auto ? Strings.Settings.AutoDetect : (pinned?.NativeName ?? pinned?.DisplayName ?? "English"), Strings.Settings.SearchLanguages(languages.Count), delegate
		{
			string query = languagePageSearch.Trim();
			return (from l in languages.Where(delegate(DictationLanguage l)
				{
					if (query.Length != 0 && !l.DisplayName.Contains(query, StringComparison.OrdinalIgnoreCase))
					{
						string? nativeName = l.NativeName;
						if (nativeName == null || !nativeName.Contains(query, StringComparison.OrdinalIgnoreCase))
						{
							return l.Code.Equals(query, StringComparison.OrdinalIgnoreCase);
						}
					}
					return true;
				})
				select new LanguageItem(l.Code, l.NativeName ?? l.DisplayName, l.DisplayName)).ToList();
		}, auto, (string code) => !auto && code == pinned?.Code, delegate
		{
			TrackLanguagePick("dictation_language", "auto_detect");
			host.Set("auto_detect_language", true, delegate(AppSettings x)
			{
				x.DictationLanguageCode = "multi";
			});
			Render();
		}, delegate(string code)
		{
			TrackLanguagePick("dictation_language", code);
			host.Set("dictation_language", code, delegate(AppSettings x)
			{
				x.DictationSpecificLanguageCode = code;
				x.DictationLanguageCode = code;
			});
			Render();
		});
	}

	private void ToggleVoiceLanguage(string code)
	{
		List<string> list = VoiceCatalog.PickedLanguages(host.Read((AppSettings x) => x.VoiceLanguageCode)).ToList();
		string text;
		if (list.Remove(code))
		{
			voiceLanguageLimitReached = false;
			text = "remove";
		}
		else
		{
			if (list.Count >= 5)
			{
				voiceLanguageLimitReached = true;
				Render();
				return;
			}
			list.Add(code);
			text = "add";
		}
		ClickyAnalytics.TrackProductEvent("setting_changed", null, null, new JsonObject
		{
			["setting"] = "voice_language",
			["action"] = text,
			["value"] = code,
			["surface"] = "home_space_settings"
		});
		string stored = VoiceCatalog.StoredLanguages(list);
		Log.Info("settings", "voice_language = " + (stored ?? "automatic"));
		host.Store.Update(delegate(AppSettings x)
		{
			x.VoiceLanguageFollowsApp = false;
			AppLanguageSettings.SetVoiceLanguages(x, stored);
		});
		Render();
	}

	private IEnumerable<FrameworkElement> ProactiveDeveloperGroups()
	{
		ProactiveCoordinator p = ProactiveCoordinator.Current;
		if (p == null)
		{
			List<FrameworkElement> list = new List<FrameworkElement>();
			list.AddRange(DemoAgentMomentRows());
			yield return SK.Group("Moments", null, new global::_003C_003Ez__ReadOnlyList<FrameworkElement>(list));
			yield break;
		}
		SettingsStore coreSettings = p.CoreSettings;
		yield return SK.Group("Previews", null, new global::_003C_003Ez__ReadOnlyArray<FrameworkElement>(new FrameworkElement[2]
		{
			SK.ToggleRow("Upcoming meetings", "A meeting countdown notch before each Google Calendar event.", coreSettings.Read((AppSettings x) => x.UpcomingMeetingsEnabled), delegate(bool v)
			{
				Quiet("upcoming_meetings", v, delegate(AppSettings x)
				{
					x.UpcomingMeetingsEnabled = v;
				});
			}),
			SK.ToggleRow("Remote Tasks", "Reports from scheduled tasks in the agent bubbles, with Fix Task.", coreSettings.Read((AppSettings x) => x.RemoteTasksEnabled), delegate(bool v)
			{
				Quiet("remote_tasks", v, delegate(AppSettings x)
				{
					x.RemoteTasksEnabled = v;
				});
			})
		}));
		List<FrameworkElement> list2 = new List<FrameworkElement>();
		list2.Add(SK.ActionRow("Fetch suggestions now", "Finds real tasks in your connected apps, then invites you through the morning notch. Takes a few minutes.", p.DebugFetchNow, null, null));
		list2.Add(SK.ActionRow("Reset suggestions", "Clears the queued cards, the yes/no history, today's automatic check, and the morning notch.", p.DebugReset, null, null));
		list2.AddRange(DemoAgentMomentRows());
		yield return SK.Group("Moments", null, new global::_003C_003Ez__ReadOnlyList<FrameworkElement>(list2));
	}

	public void RefreshReferralIfStale(double maximumAgeSeconds = 30.0)
	{
		if (referral != null)
		{
			DateTimeOffset? dateTimeOffset = referralLoadedAt;
			if (dateTimeOffset.HasValue)
			{
				DateTimeOffset valueOrDefault = dateTimeOffset.GetValueOrDefault();
				if (referralLoadedFor == s.Auth.User?.UserId && DateTimeOffset.UtcNow - valueOrDefault < TimeSpan.FromSeconds(maximumAgeSeconds))
				{
					return;
				}
			}
		}
		RefreshReferralAsync();
	}

	private async Task RefreshReferralAsync()
	{
		WorkerClient worker = host.Worker;
		if (worker == null || !host.IsSignedIn || referralLoading)
		{
			return;
		}
		referralLoading = true;
		ReferralRequestsForTests++;
		string account = s.Auth.User?.UserId;
		try
		{
			JsonObject r = await worker.GetReferralAsync();
			dq.TryEnqueue(delegate
			{
				referralLoading = false;
				if (!(s.Auth.User?.UserId != account))
				{
					bool flag = !JsonNode.DeepEquals(referral, r) || referralFailed != (r == null);
					if (r != null)
					{
						referralLoadedAt = DateTimeOffset.UtcNow;
						referralLoadedFor = account;
					}
					referral = r;
					referralFailed = r == null;
					Log.Info("settings", $"referral: enabled={r?["enabled"]}, code={r?["code"]}{(flag ? "" : " (unchanged)")}");
					if (flag && page == SettingsWindow.Page.Referral)
					{
						Render();
					}
				}
			});
		}
		catch (Exception ex)
		{
			Log.Warn("settings", "/me/referral failed: " + ex.Message);
			dq.TryEnqueue(delegate
			{
				referralLoading = false;
				if (!(s.Auth.User?.UserId != account))
				{
					bool num = !referralFailed;
					referralFailed = true;
					if (num && page == SettingsWindow.Page.Referral)
					{
						Render();
					}
				}
			});
		}
	}

	private void ResetReferralIfAccountChanged()
	{
		if (referralLoadedFor != null && !(referralLoadedFor == s.Auth.User?.UserId))
		{
			referral = null;
			referralFailed = false;
			referralLoadedAt = null;
			referralLoadedFor = null;
		}
	}

	private void NoteReferralPageAppeared()
	{
		referralPageSettled = false;
		int generation = ++referralSettleGeneration;
		Microsoft.UI.Dispatching.DispatcherQueueTimer dispatcherQueueTimer = dq.CreateTimer().Rooted();
		dispatcherQueueTimer.Interval = TimeSpan.FromMilliseconds(150L, 0L);
		dispatcherQueueTimer.IsRepeating = false;
		dispatcherQueueTimer.Tick += delegate
		{
			if (generation == referralSettleGeneration)
			{
				referralPageSettled = true;
				if (page == SettingsWindow.Page.Referral)
				{
					Render();
				}
			}
		};
		dispatcherQueueTimer.Start();
	}

	public void SetReferralForTests(JsonObject body)
	{
		referral = body;
		referralFailed = false;
		if (page == SettingsWindow.Page.Referral)
		{
			Render();
		}
	}

	public void ShowReferralStateForTests(bool failed)
	{
		referral = null;
		referralFailed = failed;
		if (page == SettingsWindow.Page.Referral)
		{
			Render();
		}
	}

	public void ScrollReferralForTests(double offset)
	{
		scroller.ChangeView(null, offset, null, disableAnimation: true);
	}

	private static string? Str(JsonNode? n)
	{
		if (!(n is JsonValue jsonValue) || !jsonValue.TryGetValue<string>(out string value))
		{
			return null;
		}
		return value;
	}

	private static int Int(JsonNode? n)
	{
		if (!(n is JsonValue jsonValue) || !jsonValue.TryGetValue<int>(out var value))
		{
			if (!(n is JsonValue jsonValue2) || !jsonValue2.TryGetValue<double>(out var value2))
			{
				return 0;
			}
			return (int)value2;
		}
		return value;
	}

	private static double Dbl(JsonNode? n)
	{
		if (n is JsonValue jsonValue)
		{
			long value2;
			int value3;
			if (!jsonValue.TryGetValue<double>(out var value))
			{
				return jsonValue.TryGetValue<long>(out value2) ? value2 : (jsonValue.TryGetValue<int>(out value3) ? value3 : 0);
			}
			return value;
		}
		return 0.0;
	}

	private static bool Bool(JsonNode? n)
	{
		bool value = default(bool);
		return n is JsonValue jsonValue && jsonValue.TryGetValue<bool>(out value) && value;
	}

	private static string Dollars(int cents)
	{
		if (cents % 100 != 0)
		{
			return ((double)cents / 100.0).ToString("$#,0.00", CultureInfo.InvariantCulture);
		}
		return $"${cents / 100:N0}";
	}

	private FrameworkElement ReferralPage()
	{
		var (title, description) = ReferralPageHeader();
		if (!host.IsSignedIn)
		{
			return SK.Scaffold(title, description, new global::_003C_003Ez__ReadOnlySingleElementList<FrameworkElement>(ReferralColumn(new global::_003C_003Ez__ReadOnlySingleElementList<FrameworkElement>(ReferralMessage(null, Strings.Referral.SignInToGetYourReferral)))));
		}
		if (ReferralShowsSkeleton)
		{
			referralSkeletonShown = true;
			return SK.Scaffold(title, description, new global::_003C_003Ez__ReadOnlySingleElementList<FrameworkElement>(ReferralLoadingSkeleton()));
		}
		bool num = referralSkeletonShown && !Anim.ReduceMotion;
		referralSkeletonShown = false;
		StackPanel built = ReferralColumn(BuildReferralSections());
		if (num)
		{
			built.Opacity = 0.0;
			built.Loaded += delegate
			{
				Anim.Opacity(built, 1f, 0.2);
			};
		}
		return SK.Scaffold(title, description, new global::_003C_003Ez__ReadOnlySingleElementList<FrameworkElement>(built));
	}

	private static StackPanel ReferralColumn(IEnumerable<FrameworkElement?> sections)
	{
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 24.0
		};
		foreach (FrameworkElement section in sections)
		{
			if ((object)section != null)
			{
				stackPanel.Children.Add(section);
			}
		}
		return stackPanel;
	}

	private (string Title, string Description) ReferralPageHeader()
	{
		if (!host.IsSignedIn || !(referral?["terms"] is JsonObject jsonObject))
		{
			return (Title: Strings.Common.InviteFriends, Description: Strings.Settings.YourInviteLinkAnd);
		}
		return (Title: InviteRewards.PitchTitle(InviteRewards.EarnsCommission(jsonObject), InviterRewardForPlan, Dbl(jsonObject["customer_discount_percent"])), Description: PitchSubtitle(jsonObject) ?? Strings.Settings.YourInviteLinkAnd);
	}

	private IEnumerable<FrameworkElement?> BuildReferralSections()
	{
		if (referral == null)
		{
			return new global::_003C_003Ez__ReadOnlyArray<FrameworkElement>(new FrameworkElement[2]
			{
				ReferralMessage(null, Strings.Referral.HeyclickyCouldntLoadYour),
				PageTryAgain(SK.PillButton(Strings.Common.TryAgain, delegate
				{
					RefreshReferralAsync();
				}))
			});
		}
		if (!Bool(referral["enabled"]))
		{
			return new global::_003C_003Ez__ReadOnlySingleElementList<FrameworkElement>(ReferralMessage(Strings.Referral.ReferralsArePaused, Strings.Referral.WereNotTakingNew));
		}
		JsonObject terms = (referral["terms"] as JsonObject) ?? new JsonObject();
		JsonObject jsonObject = (referral["stats"] as JsonObject) ?? new JsonObject();
		bool flag = Int(jsonObject["referred_count"]) > 0;
		if (!InviteRewards.EarnsCommission(terms))
		{
			return new global::_003C_003Ez__ReadOnlyArray<FrameworkElement>(new FrameworkElement[6]
			{
				HeldCodeCard(terms, jsonObject),
				NegativeBalanceNote(jsonObject),
				ReferralTermsTiles(terms),
				FriendsGroup(jsonObject, earnsCommission: false),
				EarningsSoFarGroup(jsonObject, terms),
				TermsLinkGroup(terms)
			});
		}
		return new global::_003C_003Ez__ReadOnlyArray<FrameworkElement>(new FrameworkElement[7]
		{
			HeldCodeCard(terms, jsonObject),
			NegativeBalanceNote(jsonObject),
			ReferralTermsTiles(terms),
			flag ? EarningsGroup(jsonObject, terms) : null,
			FriendsGroup(jsonObject),
			EstimatorGroup(terms),
			PayoutGroup(jsonObject, terms)
		});
	}

	private static FrameworkElement PageTryAgain(FrameworkElement pill)
	{
		pill.HorizontalAlignment = HorizontalAlignment.Left;
		return pill;
	}

	private FrameworkElement? ReferralTermsTiles(JsonObject terms)
	{
		PaywallPalette pal = PaywallPalette.Current();
		List<(PaywallPaperGlyph, string, string, string, string)> list = new List<(PaywallPaperGlyph, string, string, string, string)>();
		bool flag = InviteRewards.EarnsCommission(terms);
		if (flag)
		{
			JsonObject jsonObject = (referral?["estimator"]?["plans"] as JsonArray)?.OfType<JsonObject>().FirstOrDefault();
			int? firstPlanMonthlyPriceUsdCents = ((jsonObject != null) ? new int?(Int(jsonObject["monthly_price_usd_cents"])) : ((int?)null));
			list.Add((PaywallPaperGlyph.Up, Strings.Referral.ForEveryFriend, Strings.Referral.Earn(ReferralFormatting.Percent(Dbl(terms["commission_percent"]))), InviteRewards.CommissionExample(firstPlanMonthlyPriceUsdCents, Dbl(terms["commission_percent"]), Int(terms["commission_months"])), null));
		}
		JsonObject jsonObject2 = referral?["invite_rewards"] as JsonObject;
		int? limit = ((jsonObject2?["limit"] is JsonValue) ? new int?(Int(jsonObject2["limit"])) : ((int?)null));
		if (InviterRewardForPlan != InviterReward.None)
		{
			string text = InviteRewards.YouGetDetail(limit, Int(jsonObject2?["earned_count"]));
			if (text != null)
			{
				list.Add((EarnsFreeResets ? PaywallPaperGlyph.Reset : PaywallPaperGlyph.Gift, flag ? Strings.Referral.Plus : Strings.Common.YouGet, EarnsFreeResets ? Strings.Referral.N1FreeReset : Strings.Billing.N1MonthOfPro, text, EarnsFreeResets ? null : Strings.Billing.FreeProTag));
			}
		}
		list.Add((PaywallPaperGlyph.Tag, Strings.Billing.YourFriendGets, Strings.Common.CustomerDiscountPercentOff(ReferralFormatting.Percent(Dbl(terms["customer_discount_percent"]))), InviteRewards.FriendDiscountDetail(Math.Max(1, Int(terms["customer_discount_months"])), Bool(terms["customer_discount_applies_to_yearly_plans"])), null));
		if (list.Count < 2)
		{
			return null;
		}
		double[] array = new double[3] { -3.0, 2.0, -2.0 };
		Grid grid = new Grid
		{
			ColumnSpacing = 14.0,
			Margin = new Thickness(2.0, 14.0, 2.0, 0.0)
		};
		for (int i = 0; i < list.Count; i++)
		{
			var (glyph, label, figure, detail, tag) = list[i];
			grid.ColumnDefinitions.Add(new ColumnDefinition());
			FrameworkElement frameworkElement = InviteOfferCard.PlanCard(pal, glyph, array[i % 3], label, figure, detail, tag, BillingAndReferralParts.PageCard(null), (SK.TextPrimary, SK.TextSecondary));
			Grid.SetColumn(frameworkElement, i);
			grid.Children.Add(frameworkElement);
		}
		return grid;
	}

	private FrameworkElement? EarningsSoFarGroup(JsonObject stats, JsonObject terms)
	{
		int num = Int(stats["earned_usd_cents"]);
		int num2 = Int(stats["paid_out_usd_cents"]);
		if (!InviteRewards.ShowsEarningsSoFar(earnsCommission: false, num, num2))
		{
			return null;
		}
		int num3 = InviteRewards.LeftToCashOut(Int(stats["available_usd_cents"]), Int(stats["on_hold_usd_cents"]));
		Grid grid = new Grid
		{
			Padding = new Thickness(14.0, 12.0, 14.0, 10.0)
		};
		(string, int, bool)[] array = new(string, int, bool)[3]
		{
			(Strings.Referral.Earned, num, false),
			(Strings.Referral.PaidOut, num2, false),
			(Strings.Referral.LeftToCashOut, num3, num3 > 0)
		};
		for (int i = 0; i < array.Length; i++)
		{
			grid.ColumnDefinitions.Add(new ColumnDefinition());
			StackPanel stackPanel = new StackPanel
			{
				Spacing = 3.0,
				Children = 
				{
					(UIElement)Ui.Text(array[i].Item1, 11.0, FontWeights.Medium, SK.TextTertiary),
					(UIElement)Ui.Text(ReferralFormatting.Dollars(array[i].Item2), 18.0, FontWeights.SemiBold, array[i].Item3 ? SK.Positive : SK.TextPrimary)
				}
			};
			Grid.SetColumn(stackPanel, i);
			grid.Children.Add(stackPanel);
		}
		TextBlock textBlock = Ui.Text(InviteRewards.EarningsStoppedLine, 12.0, FontWeights.Normal, SK.TextSecondary, TextAlignment.Left, 0, wrap: true);
		int num4 = InviteRewards.LegacyFriendsStillEarning(referral);
		textBlock.Margin = new Thickness(14.0, 0.0, 14.0, (num4 > 0) ? 6 : 12);
		StackPanel stackPanel2 = new StackPanel
		{
			Children = 
			{
				(UIElement)grid,
				(UIElement)textBlock
			}
		};
		if (num4 > 0)
		{
			TextBlock textBlock2 = Ui.Text(InviteRewards.LegacyCommissionsLine(num4, Int(terms["commission_months"])), 12.0, FontWeights.Normal, SK.TextSecondary, TextAlignment.Left, 0, wrap: true);
			textBlock2.Margin = new Thickness(14.0, 0.0, 14.0, 12.0);
			stackPanel2.Children.Add(textBlock2);
		}
		string email = Str(terms["payout_contact_email"]) ?? "hi@heyclicky.com";
		string code = Str(referral["code"]) ?? "";
		FrameworkElement frameworkElement = ((num3 > 0) ? SK.Row(Strings.Referral.CashOutYourEarnings, Strings.Referral.EmailAndWellSend(email, ReferralFormatting.Dollars(num3)), SK.PillButton(Strings.Common.EmailUs, delegate
		{
			ClickyAnalytics.TrackReferralPayoutRequested("earnings_so_far", isAboveMinimum: true);
			host.OpenUrl(InviteRewards.PayoutEmailUrl(email, code));
		}, prominent: true)) : SK.Row(Strings.Referral.AllPaidOut, Strings.Referral.EverythingYouEarnedHas, null));
		return SK.Group(Strings.Referral.YourEarningsSoFar, null, new global::_003C_003Ez__ReadOnlyArray<FrameworkElement>(new FrameworkElement[2] { stackPanel2, frameworkElement }));
	}

	private FrameworkElement? TermsLinkGroup(JsonObject terms)
	{
		string termsUrl = Str(terms["terms_url"]);
		if (termsUrl == null)
		{
			return null;
		}
		return SK.Group(Strings.Referral.TheFinePrint, null, new global::_003C_003Ez__ReadOnlySingleElementList<FrameworkElement>(SK.ActionRow(Strings.Referral.ReferralTerms, Strings.Referral.WhatCountsAndWhat, delegate
		{
			host.OpenUrl(termsUrl);
		}, null, "arrow.up.right")));
	}

	private static FrameworkElement ReferralMessage(string? title, string detail)
	{
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 5.0
		};
		if (title != null)
		{
			stackPanel.Children.Add(Ui.Text(title, 15.0, FontWeights.SemiBold, SK.TextPrimary, TextAlignment.Left, 0, wrap: true));
		}
		stackPanel.Children.Add(Ui.Text(detail, 12.0, FontWeights.Medium, SK.TextTertiary, TextAlignment.Left, 0, wrap: true));
		return stackPanel;
	}

	private static TextBlock CardLabel(string text)
	{
		TextBlock textBlock = Ui.Text(text.ToUpperInvariant(), 9.5, FontWeights.Bold, MessagesPalette.Current.TertiaryText);
		textBlock.CharacterSpacing = 84;
		return textBlock;
	}

	private FrameworkElement HeldCodeCard(JsonObject terms, JsonObject stats)
	{
		double? num = base.XamlRoot?.Size.Width;
		double w;
		if (num.HasValue)
		{
			double valueOrDefault = num.GetValueOrDefault();
			if (valueOrDefault > 0.0)
			{
				w = valueOrDefault;
				goto IL_0054;
			}
		}
		w = 940.0;
		goto IL_0054;
		IL_00a8:
		double h;
		HomeMetrics homeMetrics = HomeMetrics.For(w, h);
		referralCelebrate = false;
		StackPanel stackPanel = new StackPanel
		{
			Spacing = homeMetrics.SectionSpacing * 0.7,
			Padding = new Thickness(16.0),
			Tag = "referral-held-card"
		};
		int num2 = Int(stats["earned_usd_cents"]);
		int num3 = Int(stats["paid_out_usd_cents"]);
		int num4 = Int(stats["available_usd_cents"]);
		bool flag = InviteRewards.EarnsCommission(terms);
		if (flag && (num2 > 0 || num3 > 0 || num4 < 0))
		{
			stackPanel.Children.Add(EarnedMoneyBlock(stats, terms));
			stackPanel.Children.Add(new Border
			{
				Height = 1.0,
				Background = Ui.Brush(DS.WithAlpha(SK.Ink, 0.07))
			});
		}
		foreach (FrameworkElement item in LinkParts(terms))
		{
			stackPanel.Children.Add(item);
		}
		StackPanel stackPanel2 = SK.Group(Bool(referral["is_code_disabled"]) ? null : (editingReferralCode ? Strings.Referral.PickYourLink : (flag ? Strings.Referral.ShareThisToEarn : Strings.Referral.YourInviteLink)), null, new global::_003C_003Ez__ReadOnlySingleElementList<FrameworkElement>(stackPanel));
		stackPanel2.Tag = "referral-hero";
		return stackPanel2;
		IL_0054:
		num = base.XamlRoot?.Size.Height;
		if (num.HasValue)
		{
			double valueOrDefault2 = num.GetValueOrDefault();
			if (valueOrDefault2 > 0.0)
			{
				h = valueOrDefault2;
				goto IL_00a8;
			}
		}
		h = 595.0;
		goto IL_00a8;
	}

	private string? PitchSubtitle(JsonObject terms)
	{
		if (!InviteRewards.EarnsCommission(terms))
		{
			return InviteRewards.PageLineWithoutCommission(InviterRewardForPlan, Dbl(terms["customer_discount_percent"]), Math.Max(1, Int(terms["customer_discount_months"])), Bool(terms["customer_discount_applies_to_yearly_plans"]));
		}
		List<int> list = (from p in ((referral?["estimator"]?["plans"] as JsonArray) ?? new JsonArray()).OfType<JsonObject>()
			select Int(p["monthly_price_usd_cents"]) into p
			where p > 0
			select p).ToList();
		if (list.Count == 0)
		{
			return null;
		}
		double commission = Dbl(terms["commission_percent"]);
		int commissionMonths = Int(terms["commission_months"]);
		int yearMonths = ((commissionMonths > 0) ? Math.Min(12, commissionMonths) : 12);
		int num = list.Min((int price) => ReferralEarningsEstimator.Estimate(1, 1, price, commission, commissionMonths).PerReferralUsdCents);
		int num2 = list.Max((int price) => ReferralEarningsEstimator.Estimate(1, yearMonths, price, commission, commissionMonths).PerReferralUsdCents);
		int num3 = num - num % 100;
		int num4 = num2 - num2 % 100;
		string low = ReferralFormatting.WholeDollars(num3);
		string range = ((num4 > num3) ? Strings.Referral.LowToHighFloor(low, ReferralFormatting.WholeDollars(num4)) : Strings.Referral.UpTo(low));
		string discount = Strings.Referral.Off(ReferralFormatting.Percent(Dbl(terms["customer_discount_percent"])));
		string text = InviterRewardForPlan switch
		{
			InviterReward.ProMonth => Strings.Referral.AMonthOfPro, 
			InviterReward.FreeReset => Strings.Referral.AFreeUsageReset, 
			_ => null, 
		};
		if (text != null)
		{
			return Strings.Referral.EarnRangePerFriendOnPro(range, text, discount);
		}
		return Strings.Referral.EarnPerFriendOnProOr(range, discount);
	}

	private FrameworkElement EarnedMoneyBlock(JsonObject stats, JsonObject terms)
	{
		int usdCents = Int(stats["earned_usd_cents"]);
		int num = Int(stats["available_usd_cents"]);
		int num2 = Int(stats["on_hold_usd_cents"]);
		int num3 = Int(terms["minimum_payout_usd_cents"]);
		int num4 = Int(terms["commission_hold_days"]);
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 2.0,
			VerticalAlignment = VerticalAlignment.Center
		};
		stackPanel.Children.Add(CardLabel(Strings.Referral.TotalEarned2));
		stackPanel.Children.Add(Ui.Text(ReferralFormatting.CompactDollars(usdCents), 40.0, FontWeights.Black, MessagesPalette.Current.PrimaryText, TextAlignment.Left, 1));
		StackPanel stackPanel2 = Ui.H(12.0);
		stackPanel2.VerticalAlignment = VerticalAlignment.Center;
		string text = ReferralFormatting.NegativeBalanceExplanation(num, Int(stats["reversed_payment_count"]), Int(stats["reversed_usd_cents"]));
		stackPanel2.Children.Add(BalancePill(ReferralFormatting.CompactDollars(num), (num < 0) ? Strings.Referral.ToCoverFirst2 : Strings.Referral.ReadyToPayOut2, (num < 0) ? GelAppearance.Peach : GelAppearance.Mint, text ?? Strings.Referral.DoneWaitingAndAll(ReferralFormatting.CompactDollars(num3))));
		if (num2 > 0)
		{
			stackPanel2.Children.Add(BalancePill(ReferralFormatting.CompactDollars(num2), Strings.Notes.OnItsWay, GelAppearance.SecondaryWhite, Strings.Referral.YourFriendsPaidSo(num4)));
		}
		Grid grid = new Grid
		{
			ColumnSpacing = 16.0
		};
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, GridUnitType.Star)
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		Grid.SetColumn(stackPanel2, 1);
		grid.Children.Add(stackPanel);
		grid.Children.Add(stackPanel2);
		StackPanel stackPanel3 = new StackPanel
		{
			Spacing = 12.0,
			Children = { (UIElement)grid }
		};
		if (num > 0 && num >= num3)
		{
			GelButton gelButton = new GelButton(Strings.Referral.GetPaid, GelAppearance.PrimaryBlue, GelButton.Sizing.Normal, 100.0)
			{
				HorizontalAlignment = HorizontalAlignment.Right
			};
			string email = Str(terms["payout_contact_email"]) ?? "hi@heyclicky.com";
			string code = Str(referral["code"]) ?? "";
			gelButton.Click += delegate
			{
				ClickyAnalytics.TrackReferralPayoutRequested("earnings_card", isAboveMinimum: true);
				host.OpenUrl(InviteRewards.PayoutEmailUrl(email, code));
			};
			stackPanel3.Children.Add(gelButton);
		}
		return stackPanel3;
	}

	private static FrameworkElement BalancePill(string amount, string label, GelAppearance gel, string help)
	{
		Grid grid = new Grid
		{
			Tag = "referral-balance"
		};
		grid.Children.Add(new GelSurface(gel, 13.0));
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 1.0,
			Margin = new Thickness(13.0, 8.0, 13.0, 8.0)
		};
		stackPanel.Children.Add(Ui.Text(amount, 17.0, FontWeights.Bold, Colors.Black));
		stackPanel.Children.Add(Ui.H(6.0, Ui.Text(label, 10.5, FontWeights.SemiBold, DS.WithAlpha(Colors.Black, 0.6)), Icons.Glyph("\ue946", 10.0, DS.WithAlpha(Colors.Black, 0.45))));
		grid.Children.Add(stackPanel);
		ToolTipService.SetToolTip(grid, help);
		return grid;
	}

	private IEnumerable<FrameworkElement> LinkParts(JsonObject terms)
	{
		string code = Str(referral["code"]) ?? "";
		string shareUrl = Str(referral["share_url"]) ?? "";
		string text = Str(referral["share_display_text"]) ?? shareUrl;
		string text2 = Str(referral["share_display_prefix"]) ?? "";
		if (Bool(referral["is_code_disabled"]))
		{
			TextBlock textBlock = Ui.Text(Strings.Referral.NewPeopleCantJoin(Str(terms["payout_contact_email"]) ?? "hi@heyclicky.com"), 12.5, FontWeights.Normal, MessagesPalette.Current.SecondaryText, TextAlignment.Left, 0, wrap: true);
			textBlock.IsTextSelectionEnabled = true;
			yield return new StackPanel
			{
				Spacing = 5.0,
				Children = 
				{
					(UIElement)Ui.Text(Strings.Referral.YourLinkIsPaused, 13.0, FontWeights.SemiBold, MessagesPalette.Current.PrimaryText),
					(UIElement)textBlock
				}
			};
			yield break;
		}
		if (editingReferralCode)
		{
			var (grid, input) = SK.SearchField("yourname", referralCodeDraft, delegate(string t)
			{
				referralCodeDraft = t;
			}, magnifier: false, 15.0);
			input.Loaded += delegate
			{
				input.Focus(FocusState.Programmatic);
			};
			input.KeyDown += delegate(object _, KeyRoutedEventArgs e)
			{
				if (e.Key == VirtualKey.Enter)
				{
					e.Handled = true;
					_ = SaveReferralCodeAsync();
				}
			};
			Grid grid2 = new Grid
			{
				ColumnSpacing = 6.0
			};
			grid2.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = GridLength.Auto
			});
			grid2.ColumnDefinitions.Add(new ColumnDefinition());
			TextBlock textBlock2 = Ui.Text((text2.Length > 0) ? text2 : "heyclicky.com/", 15.0, FontWeights.SemiBold, SK.TextTertiary);
			textBlock2.VerticalAlignment = VerticalAlignment.Center;
			Grid.SetColumn(grid, 1);
			grid2.Children.Add(textBlock2);
			grid2.Children.Add(grid);
			StackPanel stackPanel = new StackPanel
			{
				Spacing = 9.0,
				Children = { (UIElement)grid2 }
			};
			stackPanel.Children.Add(Ui.Text((referralCodeProblem.Length > 0) ? referralCodeProblem : Strings.Referral.LettersNumbersAndHyphens, 11.0, (referralCodeProblem.Length > 0) ? FontWeights.SemiBold : FontWeights.Medium, (referralCodeProblem.Length > 0) ? SK.Destructive : SK.TextTertiary, TextAlignment.Left, 0, wrap: true));
			GelButton gelButton = new GelButton(Strings.Common.Save, GelAppearance.PrimaryBlue, GelButton.Sizing.Normal, 100.0);
			gelButton.Click += delegate
			{
				SaveReferralCodeAsync();
			};
			GelButton gelButton2 = new GelButton(Strings.Common.Cancel, GelAppearance.SecondaryOutline, GelButton.Sizing.Normal, 100.0);
			gelButton2.Click += delegate
			{
				editingReferralCode = false;
				referralCodeProblem = "";
				Render();
			};
			stackPanel.Children.Add(Ui.H(10.0, gelButton, gelButton2));
			yield return stackPanel;
			yield break;
		}
		Color primary = SK.TextPrimary;
		Color secondary = SK.TextSecondary;
		Color ink = SK.Ink;
		TextBlock textBlock3 = new TextBlock
		{
			FontSize = 21.0,
			FontWeight = FontWeights.Bold,
			FontFamily = DS.Fonts.For(21.0),
			TextTrimming = TextTrimming.CharacterEllipsis,
			MaxLines = 1,
			VerticalAlignment = VerticalAlignment.Center,
			IsTextSelectionEnabled = true,
			IsTextScaleFactorEnabled = false
		};
		if (text2.Length > 0 && text.StartsWith(text2, StringComparison.OrdinalIgnoreCase))
		{
			textBlock3.Inlines.Add(new Run
			{
				Text = text.Substring(0, text2.Length),
				Foreground = Ui.Brush(secondary)
			});
			InlineCollection inlines = textBlock3.Inlines;
			Run run = new Run();
			string text3 = text;
			int length = text2.Length;
			run.Text = text3.Substring(length, text3.Length - length);
			run.Foreground = Ui.Brush(primary);
			inlines.Add(run);
		}
		else
		{
			textBlock3.Inlines.Add(new Run
			{
				Text = text,
				Foreground = Ui.Brush(primary)
			});
		}
		Pressable edit = new Pressable
		{
			CornerRadius = new CornerRadius(12.0),
			Padding = new Thickness(10.0, 5.0, 10.0, 5.0),
			Background = Ui.Brush(DS.WithAlpha(ink, 0.06)),
			VerticalAlignment = VerticalAlignment.Center,
			Tag = "referral-edit-link",
			ShowsDefaultHover = false
		}.Capsule();
		TextBlock pencil = Icons.Glyph("\ue70f", 10.0, secondary);
		TextBlock editWord = Ui.Text(Strings.Common.Edit, 11.0, FontWeights.Bold, secondary);
		edit.Children.Add(Ui.H(4.0, pencil, editWord));
		edit.HoverChanged += delegate(bool h)
		{
			edit.Background = Ui.Brush(DS.WithAlpha(ink, h ? 0.12 : 0.06));
			TextBlock textBlock4 = pencil;
			Brush foreground = (editWord.Foreground = Ui.Brush(h ? primary : secondary));
			textBlock4.Foreground = foreground;
		};
		edit.Click += delegate
		{
			editingReferralCode = true;
			referralCodeDraft = code;
			referralCodeProblem = "";
			Render();
		};
		edit.Tip(Strings.Referral.PickYourOwnLink);
		Grid grid3 = new Grid
		{
			ColumnSpacing = 8.0,
			Padding = new Thickness(15.0, 9.0, 9.0, 9.0)
		};
		grid3.ColumnDefinitions.Add(new ColumnDefinition());
		grid3.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		Grid.SetColumn(edit, 1);
		grid3.Children.Add(Ui.Shrink(textBlock3, HorizontalAlignment.Left, 0.55));
		grid3.Children.Add(edit);
		Border border = new Border
		{
			Child = grid3,
			CornerRadius = new CornerRadius(14.0),
			Background = Ui.Brush(DS.WithAlpha(ink, 0.05)),
			BorderBrush = Ui.Brush(DS.WithAlpha(ink, 0.1)),
			BorderThickness = new Thickness(1.0)
		};
		AutomationProperties.SetName(border, Strings.Referral.YourReferralLinkDisplay(text));
		yield return border;
		GelButton gelButton3 = new GelButton((referralCopied == "link") ? Strings.Referral.LinkCopied : Strings.Referral.CopyLink, GelAppearance.PrimaryBlue, GelButton.Sizing.Normal, 100.0, (referralCopied == "link") ? "\ue73e" : "\ue71b");
		gelButton3.Click += delegate
		{
			CopyReferral("link", shareUrl);
		};
		GelButton gelButton4;
		using (GelButton.UseQuietSecondary(on: false))
		{
			gelButton4 = new GelButton((referralCopied == "code") ? Strings.Referral.CodeCopied : Strings.Referral.CopyCode, GelAppearance.SecondaryWhite, GelButton.Sizing.Normal, 100.0, (referralCopied == "code") ? "\ue73e" : "\ue8c8");
		}
		gelButton4.Click += delegate
		{
			CopyReferral("code", code.ToUpperInvariant());
		};
		yield return new HeyClicky.App.Home.WrapPanel
		{
			HorizontalSpacing = 8.0,
			VerticalSpacing = 8.0,
			Children = 
			{
				(UIElement)gelButton3,
				(UIElement)gelButton4
			}
		};
	}

	private void CopyReferral(string what, string text)
	{
		DataPackage dataPackage = new DataPackage();
		dataPackage.SetText(text);
		Clipboard.SetContent(dataPackage);
		referralCopied = what;
		referralCelebrate = true;
		Log.Info("settings", "referral " + what + " copied");
		ClickyAnalytics.TrackReferralShareCopied(what);
		host.Billing?.NoteInviteLinkCopied();
		Render();
		Microsoft.UI.Dispatching.DispatcherQueueTimer dispatcherQueueTimer = dq.CreateTimer().Rooted();
		dispatcherQueueTimer.Interval = TimeSpan.FromSeconds(1.6);
		dispatcherQueueTimer.IsRepeating = false;
		dispatcherQueueTimer.Tick += delegate
		{
			if (referralCopied == what)
			{
				referralCopied = null;
				if (page == SettingsWindow.Page.Referral)
				{
					Render();
				}
			}
		};
		dispatcherQueueTimer.Start();
	}

	private async Task SaveReferralCodeAsync()
	{
		WorkerClient worker = host.Worker;
		if (worker == null)
		{
			return;
		}
		string draft = referralCodeDraft.Trim();
		try
		{
			ReferralOutcomeResponse result = await worker.ChangeReferralCodeAsync(draft);
			ClickyAnalytics.TrackReferralUsernameChanged(result?.Outcome ?? "request_failed");
			dq.TryEnqueue(delegate
			{
				bool flag;
				if ((object)result != null)
				{
					string outcome = result.Outcome;
					if (outcome == "changed" || outcome == "unchanged")
					{
						flag = true;
						goto IL_0034;
					}
				}
				flag = false;
				goto IL_0034;
				IL_0034:
				if (flag)
				{
					editingReferralCode = false;
					referralCodeProblem = "";
					referralCelebrate = true;
					Log.Info("settings", "referral code = " + draft);
					RefreshReferralAsync();
				}
				else
				{
					referralCodeProblem = result?.Message ?? Strings.Referral.ThatNameIsntAvailable;
				}
				Render();
			});
		}
		catch (Exception ex)
		{
			Log.Warn("settings", "referral code change failed: " + ex.Message);
			ClickyAnalytics.TrackReferralUsernameChanged("request_failed");
			dq.TryEnqueue(delegate
			{
				referralCodeProblem = Strings.Referral.CouldntSaveThatTry;
				Render();
			});
		}
	}

	private FrameworkElement EarningsGroup(JsonObject stats, JsonObject terms)
	{
		int num = Int(terms["commission_hold_days"]);
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 14.0,
			Padding = new Thickness(14.0)
		};
		List<JsonObject> list = ((referral["monthly_earnings"] as JsonArray) ?? new JsonArray()).OfType<JsonObject>().ToList();
		if (list.Any((JsonObject m) => Int(m["earned_usd_cents"]) > 0))
		{
			stackPanel.Children.Add(new MoneyBarChart(list.Select((JsonObject m) => Int(m["earned_usd_cents"])).ToList(), list.Select((JsonObject m) => ReferralFormatting.ShortMonthLabel(Str(m["month"]) ?? "")).ToList(), Enumerable.Range(0, list.Count)));
		}
		Grid grid = new Grid();
		for (int num2 = 0; num2 < 4; num2++)
		{
			grid.ColumnDefinitions.Add(new ColumnDefinition());
		}
		FrameworkElement item = StatCell(Strings.Referral.FriendsJoined, Int(stats["referred_count"]).ToString(CultureInfo.InvariantCulture), null);
		FrameworkElement frameworkElement = StatCell(Strings.Referral.PayingYou, Int(stats["paying_count"]).ToString(CultureInfo.InvariantCulture), null);
		FrameworkElement frameworkElement2 = StatCell(Strings.Referral.Last30Days, ReferralFormatting.CompactDollars(Int(stats["earned_last_30_days_usd_cents"])), null);
		FrameworkElement frameworkElement3 = StatCell(Strings.Referral.TotalPaidOut, ReferralFormatting.CompactDollars(Int(stats["paid_out_usd_cents"])), null);
		Grid.SetColumn(frameworkElement, 1);
		Grid.SetColumn(frameworkElement2, 2);
		Grid.SetColumn(frameworkElement3, 3);
		grid.Children.Add(item);
		grid.Children.Add(frameworkElement);
		grid.Children.Add(frameworkElement2);
		grid.Children.Add(frameworkElement3);
		stackPanel.Children.Add(grid);
		return SK.Group(Strings.Referral.YourEarnings, (num > 0) ? Strings.Referral.YourShareOfEach(num) : null, new global::_003C_003Ez__ReadOnlySingleElementList<FrameworkElement>(stackPanel));
	}

	private FrameworkElement? NegativeBalanceNote(JsonObject stats)
	{
		string text = ReferralFormatting.NegativeBalanceExplanation(Int(stats["available_usd_cents"]), Int(stats["reversed_payment_count"]), Int(stats["reversed_usd_cents"]));
		if (text == null)
		{
			return null;
		}
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 3.0,
			Children = 
			{
				(UIElement)Ui.Text(Strings.Referral.WhyYourBalanceIs, 12.5, FontWeights.Bold, SK.TextPrimary),
				(UIElement)Ui.Text(text, 12.0, FontWeights.Normal, SK.TextSecondary, TextAlignment.Left, 0, wrap: true)
			}
		};
		Grid grid = new Grid
		{
			ColumnSpacing = 10.0
		};
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition());
		TextBlock textBlock = Icons.Glyph("\ue946", 14.0, SK.Warning);
		textBlock.VerticalAlignment = VerticalAlignment.Top;
		Grid.SetColumn(stackPanel, 1);
		grid.Children.Add(textBlock);
		grid.Children.Add(stackPanel);
		return new Border
		{
			CornerRadius = new CornerRadius(16.0),
			Padding = new Thickness(14.0),
			Background = Ui.Brush(MessagesPalette.Current.IncomingBubble),
			BorderBrush = Ui.Brush(DS.WithAlpha(SK.Warning, 0.25)),
			BorderThickness = new Thickness(1.0),
			Child = grid
		};
	}

	private FrameworkElement? EstimatorGroup(JsonObject terms)
	{
		if (!(referral["estimator"] is JsonObject jsonObject))
		{
			return null;
		}
		List<ReferralEstimatorCard.Plan> list = (from p in ((jsonObject["plans"] as JsonArray) ?? new JsonArray()).OfType<JsonObject>()
			select new ReferralEstimatorCard.Plan(Str(p["key"]) ?? "", Str(p["name"]) ?? "", Int(p["monthly_price_usd_cents"]), Int(p["default_referrals_per_month"])) into p
			where p.Key.Length > 0 && p.MonthlyPriceUsdCents > 0
			select p).ToList();
		if (list.Count == 0)
		{
			return null;
		}
		ReferralEstimatorCard referralEstimatorCard = new ReferralEstimatorCard(list, Int(jsonObject["max_referrals_per_month"]), Int(jsonObject["default_months_retained"]), Dbl(terms["commission_percent"]), Int(terms["commission_months"]), estimatorState)
		{
			Tag = "referral-estimator"
		};
		return SK.Group(Strings.Referral.WhatYouCouldMake, referralEstimatorCard);
	}

	private static FrameworkElement StatCell(string title, string value, string? detail)
	{
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 4.0,
			Children = 
			{
				(UIElement)Ui.Shrink(Ui.Text(value, 17.0, FontWeights.Bold, SK.TextPrimary)),
				(UIElement)Ui.Text(title, 10.5, FontWeights.Medium, SK.TextTertiary, TextAlignment.Left, 2)
			}
		};
		if (detail != null)
		{
			stackPanel.Children.Add(Ui.Text(detail, 10.5, FontWeights.Normal, SK.TextTertiary, TextAlignment.Left, 0, wrap: true));
		}
		return stackPanel;
	}

	private FrameworkElement FriendsGroup(JsonObject stats, bool earnsCommission = true)
	{
		List<JsonObject> friends = ((referral["invited_friends"] as JsonArray) ?? new JsonArray()).OfType<JsonObject>().ToList();
		int num = Int(stats["referred_count"]);
		List<FrameworkElement> list = new List<FrameworkElement>();
		if (friends.Count == 0)
		{
			Grid grid = new Grid
			{
				VerticalAlignment = VerticalAlignment.Center
			};
			grid.Children.Add(new GelSurface(GelAppearance.Peach, 100.0));
			TextBlock textBlock = Ui.Text("EXAMPLE", 9.0, FontWeights.Black, DS.WithAlpha(Colors.Black, 0.75));
			textBlock.CharacterSpacing = 80;
			textBlock.Margin = new Thickness(7.0, 3.0, 7.0, 3.0);
			grid.Children.Add(textBlock);
			TextBlock textBlock2 = Ui.Text(Strings.Referral.NobodyHasJoinedYet, 12.0, FontWeights.Medium, SK.TextSecondary, TextAlignment.Left, 0, wrap: true);
			textBlock2.VerticalAlignment = VerticalAlignment.Center;
			Grid grid2 = new Grid
			{
				ColumnSpacing = 6.0,
				Padding = new Thickness(14.0, 11.0, 14.0, 11.0),
				Tag = "referral-example"
			};
			grid2.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = GridLength.Auto
			});
			grid2.ColumnDefinitions.Add(new ColumnDefinition());
			Grid.SetColumn(textBlock2, 1);
			grid2.Children.Add(grid);
			grid2.Children.Add(textBlock2);
			list.Add(grid2);
			if (earnsCommission)
			{
				(string, string, string, string, string)[] sampleFriends = SampleFriends;
				for (int i = 0; i < sampleFriends.Length; i++)
				{
					(string, string, string, string, string) tuple = sampleFriends[i];
					list.Add(FriendRow(tuple.Item1, SampleFriendPhoto(tuple.Item2), tuple.Item3, tuple.Item4, tuple.Item5, Strings.Referral.ExampleNameLabel(tuple.Item1, PlanLabel(tuple.Item3))));
				}
			}
			else
			{
				InviteRewardKind? item = InviterRewardForPlan switch
				{
					InviterReward.FreeReset => InviteRewardKind.FreeReset, 
					InviterReward.ProMonth => InviteRewardKind.ProMonth, 
					_ => null, 
				};
				(string, string, InviteRewardKind?)[] array = new(string, string, InviteRewardKind?)[3]
				{
					("Farza", "referral-sample-farza", item),
					("demo-user", "referral-sample-demo-user", item),
					("Kelli", "referral-sample-kelli", InviteRewardKind.Waiting)
				};
				for (int i = 0; i < array.Length; i++)
				{
					var (name, asset, reward) = array[i];
					list.Add(RewardFriendRow(name, SampleFriendPhoto(asset), Strings.Referral.JoinedThroughYourLink, reward, Strings.Referral.Example(name)));
				}
			}
		}
		foreach (JsonObject item2 in friends.Take(referralVisibleFriends))
		{
			if (!earnsCommission)
			{
				string name2 = Str(item2["display_name"]) ?? Strings.Common.AFriend;
				list.Add(RewardFriendRow(name2, Str(item2["avatar_url"]), InviteRewards.JoinedLine(Str(item2["joined_at"])) ?? "", InviteRewards.FromFriend(item2), null));
				continue;
			}
			string name3 = Str(item2["display_name"]) ?? Strings.Common.AFriend;
			string plan = Str(item2["plan_detail"]) ?? Str(item2["plan"]) ?? "free";
			int? num2 = ((item2["subscribed_months"] == null) ? ((int?)null) : new int?(Int(item2["subscribed_months"])));
			DateTimeOffset result;
			DateTimeOffset? dateTimeOffset = (DateTimeOffset.TryParse(Str(item2["joined_at"]), CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out result) ? new DateTimeOffset?(result) : ((DateTimeOffset?)null));
			string detail = string.Join(" · ", new string[2]
			{
				(!dateTimeOffset.HasValue) ? null : Strings.Referral.Joined(dateTimeOffset.GetValueOrDefault().ToLocalTime().ToString("d MMM yyyy", Loc.Culture)),
				(num2.HasValue && num2.GetValueOrDefault() > 0) ? Strings.Referral.SubscribedForMonths(num2.Value) : Strings.Referral.JoinedThroughYourLink
			}.Where((string x) => x != null));
			int num3 = Int(item2["earned_usd_cents"]);
			list.Add(FriendRow(name3, Str(item2["avatar_url"]), plan, detail, (num3 > 0) ? ("+" + Dollars(num3)) : null, null, InviteRewards.FromFriend(item2)));
		}
		string label = ((friends.Count > 0) ? Strings.Referral.PeopleYouveInvitedTotal(num) : Strings.Referral.PeopleYouveInvited);
		int num4 = Math.Max(0, friends.Count - referralVisibleFriends);
		StackPanel stackPanel = SK.Group(label, (num4 == 0 && friends.Count > 0 && friends.Count < num) ? Strings.Referral.ShowingYourLatestOf(friends.Count, num) : null, list, 56.0);
		FrameworkElement frameworkElement = null;
		if (num4 > 0)
		{
			Pressable pressable = SK.PillButton(Strings.Referral.ShowMore(Math.Min(10, num4)), delegate
			{
				referralVisibleFriends += 10;
				Render();
			});
			frameworkElement = Ui.H(8.0, pressable);
			if (num4 > 10)
			{
				((StackPanel)frameworkElement).Children.Add(SK.PillButton(Strings.Common.ShowAll(friends.Count), delegate
				{
					referralVisibleFriends = friends.Count;
					Render();
				}));
			}
		}
		else if (referralVisibleFriends > 10 && friends.Count > 10)
		{
			frameworkElement = Ui.H(8.0, SK.PillButton(Strings.Common.ShowLess, delegate
			{
				referralVisibleFriends = 10;
				Render();
			}));
		}
		if ((object)frameworkElement != null && stackPanel.Children.OfType<Border>().FirstOrDefault()?.Child is StackPanel stackPanel2)
		{
			frameworkElement.Margin = new Thickness(14.0, 10.0, 14.0, 10.0);
			stackPanel2.Children.Add(SK.Divider());
			stackPanel2.Children.Add(frameworkElement);
		}
		return stackPanel;
	}

	private FrameworkElement RewardFriendRow(string name, string? avatarUrl, string detail, InviteRewardKind? reward, string? accessibleName)
	{
		Grid grid = HomeParts.AccountAvatar(30.0, name.Substring(0, 1).ToUpperInvariant(), avatarUrl);
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 2.5,
			VerticalAlignment = VerticalAlignment.Center,
			Children = { (UIElement)Ui.Text(name, 13.0, FontWeights.Medium, SK.TextPrimary, TextAlignment.Left, 1) }
		};
		if (detail.Length > 0)
		{
			stackPanel.Children.Add(Ui.Text(detail, 11.0, FontWeights.Normal, SK.TextTertiary, TextAlignment.Left, 1));
		}
		Grid grid2 = BillingAndReferralParts.Row();
		grid2.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		grid2.ColumnDefinitions.Add(new ColumnDefinition());
		grid2.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		grid.VerticalAlignment = VerticalAlignment.Center;
		Grid.SetColumn(stackPanel, 1);
		grid2.Children.Add(grid);
		grid2.Children.Add(stackPanel);
		InviteRewardKind valueOrDefault = default(InviteRewardKind);
		int num;
		if (reward.HasValue)
		{
			valueOrDefault = reward.GetValueOrDefault();
			num = 1;
		}
		else
		{
			num = 0;
		}
		bool flag = (byte)num != 0;
		if (flag)
		{
			bool flag2 = InviterRewardForPlan != InviterReward.None;
			if (!flag2)
			{
				bool flag3 = (uint)valueOrDefault <= 1u;
				flag2 = flag3;
			}
			flag = flag2;
		}
		if (flag)
		{
			(string Label, bool IsEarned) tuple = InviteRewards.Pill(valueOrDefault);
			string item = tuple.Label;
			bool item2 = tuple.IsEarned;
			Color color = (item2 ? SK.Positive : SK.TextTertiary);
			StackPanel stackPanel2 = Ui.H(5.0);
			if (item2)
			{
				stackPanel2.Children.Add(Icons.PathIcon("M3,8 h18 v4 h-18 z M4,13 h7 v8 h-7 z M13,13 h7 v8 h-7 z M11,8 h2 v13 h-2 z M12,7.5 C10.5,4 7.5,3 6.6,4.6 C5.7,6.2 8,7.6 12,7.5 Z M12,7.5 C13.5,4 16.5,3 17.4,4.6 C18.3,6.2 16,7.6 12,7.5 Z", 10.0, color));
			}
			stackPanel2.Children.Add(Ui.Text(item, 12.0, item2 ? FontWeights.SemiBold : FontWeights.Medium, color, TextAlignment.Left, 1));
			stackPanel2.VerticalAlignment = VerticalAlignment.Center;
			Pressable pressable = new Pressable
			{
				VerticalAlignment = VerticalAlignment.Center,
				Background = Ui.Transparent,
				ShowsDefaultHover = false,
				Margin = new Thickness(12.0, 0.0, 0.0, 0.0)
			};
			pressable.Children.Add(stackPanel2);
			if (valueOrDefault == InviteRewardKind.FreeReset && accessibleName == null)
			{
				pressable.Click += delegate
				{
					ClickyAnalytics.TrackReferralRewardLinkClicked("free_reset");
					GoToPage(SettingsWindow.Page.Account);
				};
				pressable.Tip(Strings.Referral.UseItFromSettings);
			}
			Grid.SetColumn(pressable, 2);
			grid2.Children.Add(pressable);
		}
		if (accessibleName != null)
		{
			AutomationProperties.SetName(grid2, accessibleName);
		}
		return grid2;
	}

	private static string? SampleFriendPhoto(string asset)
	{
		string text = System.IO.Path.Combine(AppContext.BaseDirectory, "Assets", "Referral", asset + ".png");
		if (!File.Exists(text))
		{
			return null;
		}
		return new Uri(text).AbsoluteUri;
	}

	private static string PlanLabel(string plan)
	{
		return plan switch
		{
			"max" => "Max", 
			"pro" => "Pro", 
			"mini" => "Mini", 
			"canceled" => Strings.Common.Canceled, 
			_ => Strings.Common.Free, 
		};
	}

	private FrameworkElement FriendRow(string name, string? avatarUrl, string plan, string detail, string? earnedText, string? accessibleName, InviteRewardKind? reward = null)
	{
		Grid grid = HomeParts.AccountAvatar(30.0, name.Substring(0, 1).ToUpperInvariant(), avatarUrl);
		grid.VerticalAlignment = VerticalAlignment.Center;
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 2.5,
			VerticalAlignment = VerticalAlignment.Center,
			Children = 
			{
				(UIElement)Ui.Text(name, 13.0, FontWeights.Medium, SK.TextPrimary, TextAlignment.Left, 1),
				(UIElement)Ui.Text(detail, 11.0, FontWeights.Normal, SK.TextTertiary, TextAlignment.Left, 1)
			}
		};
		if (reward.HasValue)
		{
			InviteRewardKind valueOrDefault = reward.GetValueOrDefault();
			stackPanel.Children.Add(FriendRewardLine(valueOrDefault));
		}
		StackPanel stackPanel2 = Ui.H(12.0);
		stackPanel2.VerticalAlignment = VerticalAlignment.Center;
		if (earnedText != null)
		{
			StackPanel stackPanel3 = Ui.H(4.0, Ui.Text(Strings.Referral.YouEarned, 11.0, FontWeights.Normal, SK.TextTertiary), Ui.Text(earnedText, 13.0, FontWeights.Medium, SK.TextPrimary));
			stackPanel3.VerticalAlignment = VerticalAlignment.Center;
			stackPanel2.Children.Add(stackPanel3);
		}
		stackPanel2.Children.Add(PlanChip(plan));
		Grid grid2 = BillingAndReferralParts.Row();
		grid2.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		grid2.ColumnDefinitions.Add(new ColumnDefinition());
		grid2.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		stackPanel2.Margin = new Thickness(12.0, 0.0, 0.0, 0.0);
		Grid.SetColumn(stackPanel, 1);
		Grid.SetColumn(stackPanel2, 2);
		grid2.Children.Add(grid);
		grid2.Children.Add(stackPanel);
		grid2.Children.Add(stackPanel2);
		if (accessibleName != null)
		{
			AutomationProperties.SetName(grid2, accessibleName);
		}
		return grid2;
	}

	private FrameworkElement FriendRewardLine(InviteRewardKind reward)
	{
		bool flag = (uint)reward <= 1u;
		Color color = (flag ? SK.Positive : SK.TextTertiary);
		TextBlock words = Ui.Text(InviteRewards.Line(reward), 11.0, FontWeights.SemiBold, color, TextAlignment.Left, 1);
		if (reward != InviteRewardKind.FreeReset)
		{
			return words;
		}
		Viewbox viewbox = Icons.Vector(9.0, color, null, "M4,12 L20,12 M13,5 L20,12 L13,19", 3.6);
		Pressable pressable = new Pressable
		{
			Background = Ui.Transparent,
			ShowsDefaultHover = false,
			HorizontalAlignment = HorizontalAlignment.Left
		};
		pressable.Children.Add(Ui.H(3.0, words, viewbox));
		pressable.HoverChanged += delegate(bool hovered)
		{
			words.TextDecorations = (hovered ? TextDecorations.Underline : TextDecorations.None);
		};
		pressable.Click += delegate
		{
			ClickyAnalytics.TrackReferralRewardLinkClicked("free_reset");
			GoToPage(SettingsWindow.Page.Account);
		};
		AutomationProperties.SetName(pressable, words.Text);
		return pressable;
	}

	private static FrameworkElement PlanChip(string plan)
	{
		GelAppearance gelAppearance;
		switch (plan)
		{
		case "pro":
		case "mini":
			gelAppearance = GelAppearance.PrimaryBlue;
			break;
		case "max":
			gelAppearance = GelAppearance.Peach;
			break;
		default:
			gelAppearance = GelAppearance.SecondaryOutline;
			break;
		}
		GelAppearance gelAppearance2 = gelAppearance;
		bool flag = gelAppearance2 == GelAppearance.SecondaryOutline;
		TextBlock textBlock = Ui.Text(PlanLabel(plan), 10.5, FontWeights.Bold, flag ? DS.WithAlpha(Colors.White, (plan == "canceled") ? 0.55 : 0.82) : DS.WithAlpha(Colors.Black, 0.85), TextAlignment.Center);
		textBlock.MinWidth = 34.0;
		Grid obj = new Grid
		{
			VerticalAlignment = VerticalAlignment.Center,
			Children = { (UIElement)new GelSurface(gelAppearance2, 100.0) }
		};
		FrameworkElement frameworkElement = (flag ? ((FrameworkElement)textBlock) : ((FrameworkElement)Ui.Embossed(textBlock, 0.7, 1.0)));
		frameworkElement.Margin = new Thickness(9.0, 4.0, 9.0, 4.0);
		obj.Children.Add(frameworkElement);
		return obj;
	}

	private FrameworkElement PayoutGroup(JsonObject stats, JsonObject terms)
	{
		int num = Int(stats["available_usd_cents"]);
		int num2 = Int(terms["minimum_payout_usd_cents"]);
		bool canRequest = num >= num2 && num2 > 0;
		string email = Str(terms["payout_contact_email"]) ?? "hi@heyclicky.com";
		string code = Str(referral["code"]) ?? "";
		string subtitle = ((num < 0) ? Strings.Referral.YourNextEarningsCover(Dollars(-num), Dollars(num2)) : Strings.Referral.RealMoneyNotCredits(Dollars(num2)));
		Pressable trailing = SK.PillButton(canRequest ? Strings.Referral.RequestPayout : Strings.Common.EmailUs, delegate
		{
			OpenPayoutMail(canRequest, InviteRewards.PayoutEmailUrl(email, code));
		}, canRequest);
		List<FrameworkElement> list = new List<FrameworkElement> { SK.Row(Strings.Referral.GetPaid, subtitle, trailing) };
		string termsUrl = Str(terms["terms_url"]);
		if (termsUrl != null)
		{
			list.Add(SK.ActionRow(Strings.Referral.ReferralTerms, Strings.Referral.WhatCountsWhatDoesnt, delegate
			{
				host.OpenUrl(termsUrl);
			}, null, "arrow.up.right"));
		}
		return SK.Group(Strings.Referral.GettingPaid, null, list);
	}

	private void OpenPayoutMail(bool isAboveMinimum, string draftUrl)
	{
		ClickyAnalytics.TrackReferralPayoutRequested("getting_paid_row", isAboveMinimum);
		host.OpenUrl(draftUrl);
	}

	private FrameworkElement FriendCodeGroup()
	{
		(Grid Box, TextBox Input) tuple = SK.SearchField(Strings.Referral.FriendsCode, friendCodeDraft, delegate(string t)
		{
			friendCodeDraft = t;
		}, magnifier: false, 12.5);
		Grid item = tuple.Box;
		TextBox item2 = tuple.Input;
		GelButton gelButton = new GelButton(Strings.Referral.Apply, GelAppearance.PrimaryBlue, GelButton.Sizing.Normal, 100.0);
		gelButton.Click += delegate
		{
			ClaimFriendCodeAsync();
		};
		item2.KeyDown += delegate(object _, KeyRoutedEventArgs e)
		{
			if (e.Key == VirtualKey.Enter)
			{
				e.Handled = true;
				_ = ClaimFriendCodeAsync();
			}
		};
		Grid grid = new Grid
		{
			ColumnSpacing = 8.0
		};
		grid.ColumnDefinitions.Add(new ColumnDefinition());
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		Grid.SetColumn(gelButton, 1);
		grid.Children.Add(item);
		grid.Children.Add(gelButton);
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 10.0,
			Padding = new Thickness(14.0),
			Children = 
			{
				(UIElement)Ui.Text(Strings.Referral.EnterTheirCodeTo, 11.5, FontWeights.Medium, SK.TextSecondary, TextAlignment.Left, 0, wrap: true),
				(UIElement)grid
			}
		};
		if (friendCodeMessage.Length > 0)
		{
			stackPanel.Children.Add(Ui.Text(friendCodeMessage, 11.0, FontWeights.SemiBold, SK.TextSecondary, TextAlignment.Left, 0, wrap: true));
		}
		return SK.Group(Strings.Referral.WereYouInvitedBy, stackPanel);
	}

	private async Task ClaimFriendCodeAsync()
	{
		WorkerClient worker = host.Worker;
		if (worker == null || friendCodeDraft.Trim().Length == 0)
		{
			return;
		}
		try
		{
			ReferralOutcomeResponse result = await worker.ClaimReferralAsync(friendCodeDraft.Trim(), "code");
			ClickyAnalytics.TrackReferralFriendCodeClaimResult("code", result?.Outcome ?? "request_failed");
			dq.TryEnqueue(delegate
			{
				friendCodeMessage = ((result?.Outcome == "claimed") ? Strings.Referral.DoneYourDiscountIs : (result?.Message ?? Strings.Referral.ThatCodeDidntWork));
				Log.Info("settings", "referral claim: " + result?.Outcome);
				RefreshReferralAsync();
				Render();
			});
		}
		catch (Exception ex)
		{
			Log.Warn("settings", "referral claim failed: " + ex.Message);
			ClickyAnalytics.TrackReferralFriendCodeClaimResult("code", "request_failed");
			dq.TryEnqueue(delegate
			{
				friendCodeMessage = Strings.Referral.CouldntCheckThatCode;
				Render();
			});
		}
	}

	private static FrameworkElement ReferralLoadingSkeleton()
	{
		StackPanel item = Ui.H(10.0, BillingAndReferralParts.SkeletonCapsule(132.0, 42.0), BillingAndReferralParts.SkeletonCapsule(140.0, 42.0, 0.06));
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 14.0,
			Padding = new Thickness(16.0),
			Children = 
			{
				(UIElement)BillingAndReferralParts.SkeletonCapsule(null, 44.0),
				(UIElement)item
			}
		};
		Grid grid = new Grid
		{
			ColumnSpacing = 18.0
		};
		for (int i = 0; i < 2; i++)
		{
			grid.ColumnDefinitions.Add(new ColumnDefinition());
			FrameworkElement frameworkElement = SK.MarkDottedCard(BillingAndReferralParts.Shimmering(new Border
			{
				MinHeight = 140.0,
				CornerRadius = new CornerRadius(12.0),
				Background = Ui.Brush(DS.WithAlpha(SK.Ink, 0.06)),
				Padding = new Thickness(18.0),
				Child = new StackPanel
				{
					Spacing = 10.0,
					Children = 
					{
						(UIElement)BillingAndReferralParts.SkeletonBar(70.0),
						(UIElement)BillingAndReferralParts.SkeletonBar(150.0, 22.0),
						(UIElement)BillingAndReferralParts.SkeletonBar(190.0, 8.0)
					}
				}
			}, 12.0));
			Grid.SetColumn(frameworkElement, i);
			grid.Children.Add(frameworkElement);
		}
		List<FrameworkElement> list = new List<FrameworkElement>();
		for (int j = 0; j < ReferralSkeletonNameWidths.Length; j++)
		{
			if (j > 0)
			{
				list.Add(SK.Divider());
			}
			list.Add(BillingAndReferralParts.SkeletonRow(showsAvatar: true, ReferralSkeletonNameWidths[j], 110.0));
		}
		StackPanel stackPanel2 = new StackPanel();
		stackPanel2.Spacing = 24.0;
		stackPanel2.IsHitTestVisible = false;
		stackPanel2.Tag = "referral-skeleton";
		stackPanel2.Children.Add(BillingAndReferralParts.SkeletonGroup(96.0, stackPanel));
		stackPanel2.Children.Add(grid);
		stackPanel2.Children.Add(BillingAndReferralParts.SkeletonGroup(140.0, list.ToArray()));
		AutomationProperties.SetName(stackPanel2, Strings.Referral.LoadingInviteFriends);
		return stackPanel2;
	}

	private FrameworkElement RoutinesPage()
	{
		AgentService agents = host.Agents;
		if (agents != null && !routinesHooked)
		{
			routinesHooked = true;
			agents.RoutinesChanged += delegate
			{
				dq.TryEnqueue(delegate
				{
					if (page == SettingsWindow.Page.Routines && isShown)
					{
						RenderSoon();
					}
				});
			};
		}
		List<ClickyRoutine> list = (agents?.Routines.Routines ?? Array.Empty<ClickyRoutine>()).OrderBy((ClickyRoutine r) => r.CreatedAt).ToList();
		List<FrameworkElement> list2 = new List<FrameworkElement> { RoutineVoiceHint(list.Count > 0) };
		List<FrameworkElement> list3 = new List<FrameworkElement>();
		foreach (ClickyRoutine item in list)
		{
			if (!routineRows.TryGetValue(item.Id, out RoutineSettingsRow value))
			{
				value = (routineRows[item.Id] = new RoutineSettingsRow(this, item.Id));
			}
			value.Update(item);
			if (value.Parent is Panel panel)
			{
				panel.Children.Remove(value);
			}
			list3.Add(value);
		}
		HashSet<string> live = list.Select((ClickyRoutine r) => r.Id).ToHashSet();
		foreach (string item2 in routineRows.Keys.Where((string k) => !live.Contains(k)).ToList())
		{
			routineRows.Remove(item2);
		}
		if (list3.Count > 0)
		{
			list2.Add(SK.Group(null, Strings.Settings.RoutinesRunOnThis, list3));
		}
		return SK.Scaffold(Strings.Settings.Routines, Strings.Settings.ThingsHeyclickyDoesOn, list2);
	}

	private FrameworkElement RoutineVoiceHint(bool hasRoutines)
	{
		TextBlock textBlock = Ui.Text(Strings.Common.Hold, 12.0, FontWeights.Normal, SK.TextTertiary);
		StackPanel stackPanel = SK.KeyCaps(host.Current.EffectiveHotkeys.PushToTalk, rendersDoubleTapAsPair: true, settingsStyle: true);
		TextBlock textBlock2 = Ui.Text(hasRoutines ? Strings.Settings.AndTellHeyclickyTo : Strings.Settings.AndTellHeyclickyWhat, 12.0, FontWeights.Normal, SK.TextTertiary, TextAlignment.Left, 0, wrap: true);
		Grid grid = new Grid
		{
			ColumnSpacing = 6.0
		};
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition());
		Grid.SetColumn(stackPanel, 1);
		Grid.SetColumn(textBlock2, 2);
		FrameworkElement[] array = new FrameworkElement[3] { textBlock, stackPanel, textBlock2 };
		foreach (FrameworkElement frameworkElement in array)
		{
			frameworkElement.VerticalAlignment = VerticalAlignment.Center;
			grid.Children.Add(frameworkElement);
		}
		StackPanel stackPanel2 = new StackPanel
		{
			Spacing = 6.0,
			Margin = new Thickness(4.0, 0.0, 4.0, 0.0),
			Children = { (UIElement)grid }
		};
		if (!hasRoutines)
		{
			stackPanel2.Children.Add(Ui.Text(Strings.Settings.EveryMorningAt9, 12.0, FontWeights.Medium, SK.TextSecondary, TextAlignment.Left, 0, wrap: true));
		}
		return stackPanel2;
	}

	private void SetMonitorRecording(bool on)
	{
		ShortcutMonitor monitor = host.Monitor;
		if (monitor != null)
		{
			if (on && !recordingHooked)
			{
				monitor.RecordingModifiersChanged += OnRecordingModifiers;
				monitor.RecordingKeyPressed += OnRecordingKey;
				recordingHooked = true;
			}
			else if (!on && recordingHooked)
			{
				monitor.RecordingModifiersChanged -= OnRecordingModifiers;
				monitor.RecordingKeyPressed -= OnRecordingKey;
				recordingHooked = false;
			}
			monitor.IsRecording = on;
		}
	}

	private void OnRecordingModifiers(HotkeyModifiers held, uint _)
	{
		dq.TryEnqueue(delegate
		{
			recorder?.IngestModifiers(held);
		});
	}

	private void OnRecordingKey()
	{
		dq.TryEnqueue(delegate
		{
			recorder?.IngestKey();
		});
	}

	private void CancelShortcutRecording()
	{
		recorder?.Cancel();
		conflictRow = null;
		SetMonitorRecording(on: false);
	}

	private FrameworkElement ShortcutsPage()
	{
		HotkeyBindings bindings = host.Read((AppSettings x) => x.EffectiveHotkeys);
		return SK.Scaffold(Strings.Settings.Shortcuts, Strings.Settings.TheKeysThatSummon, new global::_003C_003Ez__ReadOnlyArray<FrameworkElement>(new FrameworkElement[3]
		{
			SK.Group(Strings.Common.TalkToHeyclicky, null, new global::_003C_003Ez__ReadOnlyArray<FrameworkElement>(new FrameworkElement[2]
			{
				RecorderRow(bindings, ShortcutRecorder.Slot.PushToTalk, Strings.Settings.PushToTalk, Strings.Settings.HoldToTalkTo),
				RecorderRow(bindings, ShortcutRecorder.Slot.TextMode, Strings.Common.TextMode, Strings.Settings.PressToTypeTo)
			})),
			SK.Group(Strings.Common.Dictation, null, new global::_003C_003Ez__ReadOnlyArray<FrameworkElement>(new FrameworkElement[2]
			{
				RecorderRow(bindings, ShortcutRecorder.Slot.Dictation, Strings.Common.Dictate, Strings.Settings.HoldAndSpeakRelease),
				RecorderRow(bindings, ShortcutRecorder.Slot.HandsFreeDictation, Strings.Settings.HandsFreeDictation, Strings.Settings.DictateWithoutHoldingA)
			})),
			SettingsPageLook.UsesDefaultShortcuts(bindings) ? null : ShortcutsResetLink(delegate
			{
				CancelShortcutRecording();
				host.Set("shortcuts", "reset_defaults", delegate(AppSettings x)
				{
					x.Hotkeys = null;
				});
			})
		}));
	}

	private static FrameworkElement ShortcutsResetLink(Action onClick)
	{
		Color secondary = SK.TextSecondary;
		Color primary = SK.TextPrimary;
		TextBlock glyph = Icons.Glyph(ClickyInkIcon.Resolve("arrow.counterclockwise")?.ToString() ?? "\ue72c", 10.5, secondary);
		glyph.FontWeight = FontWeights.SemiBold;
		glyph.VerticalAlignment = VerticalAlignment.Center;
		TextBlock label = Ui.Text(Strings.Settings.ResetToDefaults, 12.0, FontWeights.Medium, secondary);
		label.VerticalAlignment = VerticalAlignment.Center;
		Pressable pressable = new Pressable
		{
			HorizontalAlignment = HorizontalAlignment.Left,
			Padding = new Thickness(4.0, 0.0, 4.0, 0.0),
			Background = Ui.Transparent
		};
		pressable.Children.Add(Ui.H(5.0, glyph, label));
		pressable.HoverChanged += delegate(bool h)
		{
			TextBlock textBlock = glyph;
			Brush foreground = (label.Foreground = Ui.Brush(h ? primary : secondary));
			textBlock.Foreground = foreground;
		};
		pressable.Click += onClick;
		AutomationProperties.SetName(pressable, Strings.Settings.ResetToDefaults);
		return pressable;
	}

	private FrameworkElement RecorderRow(HotkeyBindings bindings, ShortcutRecorder.Slot slot, string title, string subtitle)
	{
		HotkeyBinding binding = HotkeyRules.Get(bindings, slot);
		ShortcutRecorder shortcutRecorder = recorder;
		bool flag = shortcutRecorder != null && shortcutRecorder.Mode == slot;
		StackPanel stackPanel = Ui.H(flag ? 8 : 12);
		using (GelButton.UseQuietSecondary(on: false))
		{
			if (flag)
			{
				HotkeyBinding captured = shortcutRecorder.Captured;
				if ((object)captured != null)
				{
					stackPanel.Children.Add(SK.KeyCaps(captured, shortcutRecorder.IsLocked, settingsStyle: true));
				}
				else
				{
					stackPanel.Children.Add(Ui.Text(Strings.Settings.PressYourKeys, 11.5, FontWeights.Medium, SK.TextTertiary).Align(HorizontalAlignment.Left, VerticalAlignment.Center));
				}
				if ((object)shortcutRecorder.Captured != null && shortcutRecorder.IsLocked)
				{
					GelButton gelButton = new GelButton(Strings.Common.Save, GelAppearance.PrimaryBlue, GelButton.Sizing.Compact);
					gelButton.Click += delegate
					{
						SaveRecorded(slot);
					};
					stackPanel.Children.Add(gelButton);
				}
				GelButton gelButton2 = new GelButton(Strings.Common.Cancel, GelAppearance.SecondaryWhite, GelButton.Sizing.Compact);
				gelButton2.Click += delegate
				{
					conflictRow = null;
					CancelShortcutRecording();
					Render();
				};
				stackPanel.Children.Add(gelButton2);
			}
			else
			{
				stackPanel.Children.Add(SK.KeyCaps(binding, rendersDoubleTapAsPair: true, settingsStyle: true));
				GelButton gelButton3 = new GelButton(Strings.Common.Change, GelAppearance.SecondaryWhite, GelButton.Sizing.Compact);
				gelButton3.Click += delegate
				{
					conflictRow = null;
					Recorder.Begin(slot);
				};
				stackPanel.Children.Add(gelButton3);
			}
			foreach (FrameworkElement item2 in stackPanel.Children.OfType<FrameworkElement>())
			{
				item2.VerticalAlignment = VerticalAlignment.Center;
			}
			StackPanel item = new StackPanel
			{
				Spacing = 2.5,
				VerticalAlignment = VerticalAlignment.Center,
				Children = 
				{
					(UIElement)Ui.Text(title, 13.0, FontWeights.Medium, SK.TextPrimary, TextAlignment.Left, 0, wrap: true),
					(UIElement)Ui.Text(subtitle, 11.5, FontWeights.Normal, SK.TextSecondary, TextAlignment.Left, 0, wrap: true)
				}
			};
			stackPanel.VerticalAlignment = VerticalAlignment.Center;
			Grid.SetColumn(stackPanel, 1);
			Grid grid = new Grid
			{
				ColumnSpacing = 24.0,
				Tag = "shortcut-row",
				Children = 
				{
					(UIElement)item,
					(UIElement)stackPanel
				}
			};
			grid.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = new GridLength(1.0, GridUnitType.Star)
			});
			grid.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = GridLength.Auto
			});
			object obj;
			if (flag)
			{
				string hint = shortcutRecorder.Hint;
				if (hint != null)
				{
					obj = hint;
					goto IL_03ad;
				}
			}
			if (conflictRow == slot)
			{
				ShortcutRecorder.Slot? slot2 = conflictWith;
				if (slot2.HasValue)
				{
					ShortcutRecorder.Slot valueOrDefault = slot2.GetValueOrDefault();
					HotkeyBinding hotkeyBinding = shortcutRecorder?.Captured;
					if ((object)hotkeyBinding != null)
					{
						obj = ShortcutCaptureRules.ConflictLine(hotkeyBinding, HotkeyRules.Title(valueOrDefault), HotkeyRules.Get(bindings, valueOrDefault));
						goto IL_03ad;
					}
				}
			}
			obj = null;
			goto IL_03ad;
			IL_03ad:
			string text = (string)obj;
			StackPanel stackPanel2 = new StackPanel
			{
				Spacing = 6.0,
				VerticalAlignment = VerticalAlignment.Center,
				Children = { (UIElement)grid }
			};
			if (text != null)
			{
				stackPanel2.Children.Add(Ui.Text(text, 10.5, FontWeights.SemiBold, SK.Destructive, TextAlignment.Left, 0, wrap: true));
			}
			return new Grid
			{
				Children = { (UIElement)stackPanel2 }
			}.AsSettingsRow();
		}
	}

	private void SaveRecorded(ShortcutRecorder.Slot slot)
	{
		HotkeyBinding hotkeyBinding = recorder?.Captured;
		if ((object)hotkeyBinding == null)
		{
			return;
		}
		HotkeyBindings b = host.Read((AppSettings x) => x.EffectiveHotkeys);
		ShortcutRecorder.Slot? slot2 = HotkeyRules.Conflict(b, slot, hotkeyBinding);
		if (slot2.HasValue)
		{
			ShortcutRecorder.Slot valueOrDefault = slot2.GetValueOrDefault();
			conflictRow = slot;
			conflictWith = valueOrDefault;
			Log.Info("settings", $"shortcut {slot} = {hotkeyBinding.DisplayText} rejected: used by {valueOrDefault}");
			Render();
		}
		else
		{
			conflictRow = null;
			CancelShortcutRecording();
			HotkeyBindings updated = HotkeyRules.With(b, slot, hotkeyBinding);
			host.Set($"shortcut_{slot}", hotkeyBinding.DisplayText, delegate(AppSettings x)
			{
				x.Hotkeys = updated;
			});
		}
	}

	private FrameworkElement UpdatesGroup()
	{
		IUpdateService updates = s.Updates;
		ContentControl rowHost = new ContentControl
		{
			HorizontalContentAlignment = HorizontalAlignment.Stretch,
			IsTabStop = false
		};
		Fill();
		Microsoft.UI.Dispatching.DispatcherQueue dq = Microsoft.UI.Dispatching.DispatcherQueue.GetForCurrentThread();
		rowHost.Loaded += delegate
		{
			updates.Changed -= OnChanged;
			updates.Changed += OnChanged;
			Fill();
		};
		rowHost.Unloaded += delegate
		{
			updates.Changed -= OnChanged;
		};
		Pressable pressable = SK.ActionRow(Strings.Settings.WhatsNew, null, delegate
		{
			ClickyAnalytics.TrackChangelogOpened("agent_space_settings");
			host.OpenUrl(SettingsHost.Links.Changelog ?? AppHost.ChangelogUrl);
		}, null, "arrow.up.right");
		return SK.Group(Strings.Settings.Updates, rowHost, pressable);
		void Fill()
		{
			using (MessagesPalette.Use(look))
			{
				using (GelButton.UseQuietSecondary(on: false))
				{
					GelButton gelButton = new GelButton(updates.ButtonTitle, (!updates.ButtonIsPrimary) ? GelAppearance.SecondaryWhite : GelAppearance.PrimaryBlue);
					AutomationProperties.SetName(gelButton, updates.ButtonTitle);
					GelButton gelButton2 = gelButton;
					bool flag;
					switch (updates.State)
					{
					case UpdateState.Unavailable:
					case UpdateState.Checking:
					case UpdateState.Downloading:
						flag = true;
						break;
					default:
						flag = false;
						break;
					}
					gelButton2.Enabled = !flag;
					gelButton.Click += delegate
					{
						updates.PerformRowAction("agent_space_settings");
					};
					rowHost.Content = SK.Row(updates.RowTitle, updates.RowSubtitle, gelButton);
				}
			}
		}
		void OnChanged(object? sender, EventArgs e)
		{
			dq.TryEnqueue(Fill);
		}
	}

	internal static (string? Fill, string? Stroke, Color Color)? ExpressiveGlyph(string voiceId)
	{
		int num = VoiceCatalog.ExpressiveVoices.ToList().FindIndex((ExpressiveVoice v) => v.Id == voiceId);
		if (num >= 0)
		{
			return ExpressiveGlyphs[num];
		}
		return null;
	}

	internal static string BundledVoicePreviewPath(string id)
	{
		return System.IO.Path.Combine(AppContext.BaseDirectory, "Assets", "VoicePreviews", VoiceCatalog.IsGemini(id) ? ("gemini-voice-preview-" + VoiceCatalog.GeminiName(id).ToLowerInvariant() + ".mp3") : ("realtime-voice-preview-" + id + ".mp3"));
	}

	private static VoiceLanguage? LanguageForPreviews(string? stored)
	{
		return VoiceCatalog.LanguageForPreviews(stored);
	}

	private FrameworkElement VoicePage()
	{
		HookAudioDeviceChanges();
		AppSettings current = host.Current;
		StackPanel stackPanel = Ui.H(6.0);
		(double, string)[] speeds = Speeds;
		for (int i = 0; i < speeds.Length; i++)
		{
			var (multiplier, label) = speeds[i];
			stackPanel.Children.Add(SK.Chip(label, Math.Abs(current.SpeechSpeed - multiplier) < 0.001, gelSelection: true, delegate
			{
				try
				{
					if ((object)voicePreview != null)
					{
						voicePreview.PlaybackSession.PlaybackRate = multiplier;
					}
				}
				catch
				{
				}
				host.Set("voice_speed", multiplier, delegate(AppSettings x)
				{
					x.SpeechSpeed = multiplier;
				});
			}));
		}
		stackPanel.Margin = new Thickness(14.0);
		previewSpinners.Clear();
		IEnumerable<(string, string, string, string, string, Color)> voices = Voices.Select(((string Id, string Name, string Subtitle, string Fill, string Stroke, Color Color) v) => (Id: v.Id, Name: v.Name, Subtitle: v.Subtitle, Fill: v.Fill, Stroke: v.Stroke, Color: v.Color));
		IEnumerable<(string, string, string, string, string, Color)> voices2 = VoiceCatalog.ExpressiveVoices.Select((ExpressiveVoice v, int num) => (Id: v.Id, Name: v.Name, Subtitle: v.Subtitle, Fill: ExpressiveGlyphs[num].Fill, Stroke: ExpressiveGlyphs[num].Stroke, Color: ExpressiveGlyphs[num].Color));
		FrameworkElement frameworkElement = VoiceSection(Strings.Settings.MoreVoices, Strings.Settings.GoodAtEnglish, voices, current.VoiceIdentifier);
		FrameworkElement frameworkElement2 = VoiceSection(Strings.Settings.Voices, Strings.Settings.ExpressiveWithANative, voices2, current.VoiceIdentifier);
		StartPreviewSpinnerTimer();
		PrefetchExpressivePreviews();
		return SK.Scaffold(Strings.Settings.Voice, Strings.Settings.HowHeyclickySpeaksChanges, new global::_003C_003Ez__ReadOnlyArray<FrameworkElement>(new FrameworkElement[5]
		{
			SK.Group(Strings.Settings.Captions, null, new global::_003C_003Ez__ReadOnlySingleElementList<FrameworkElement>(SK.ToggleRow(Strings.Settings.CaptionsWhileHeyclickyTalks, Strings.Settings.ShowWhatHeyclickySays, current.DrawingVoiceCaptions, delegate(bool v)
			{
				Quiet("screen_drawing_voice_captions", v, delegate(AppSettings x)
				{
					x.DrawingVoiceCaptions = v;
				});
			}))),
			SK.Group(Strings.Settings.SpeechSpeed, null, new global::_003C_003Ez__ReadOnlySingleElementList<FrameworkElement>(stackPanel)),
			frameworkElement2,
			frameworkElement,
			OutputDeviceGroup(current.OutputDeviceId)
		}));
	}

	private FrameworkElement VoiceSection(string label, string caption, IEnumerable<(string Id, string Name, string Subtitle, string? Fill, string? Stroke, Color Color)> voices, string selectedId)
	{
		List<(string, string, string, string, string, Color)> list = voices.ToList();
		Grid grid = new Grid
		{
			ColumnSpacing = 12.0,
			RowSpacing = 12.0,
			MaxWidth = 650.0,
			HorizontalAlignment = HorizontalAlignment.Stretch
		};
		for (int i = 0; i < 5; i++)
		{
			grid.ColumnDefinitions.Add(new ColumnDefinition());
		}
		for (int j = 0; j < (list.Count + 4) / 5; j++)
		{
			grid.RowDefinitions.Add(new RowDefinition());
		}
		for (int k = 0; k < list.Count; k++)
		{
			(string, string, string, string, string, Color) tuple = list[k];
			bool flag = string.Equals(selectedId, tuple.Item1, StringComparison.OrdinalIgnoreCase);
			Grid grid2 = new Grid
			{
				Height = 28.0,
				Width = 28.0,
				HorizontalAlignment = HorizontalAlignment.Center
			};
			grid2.Children.Add(Icons.Vector(23.833333333333332, SK.TextSecondary, tuple.Item4, tuple.Item5, 1.9).Center());
			Viewbox colored = Icons.Vector(23.833333333333332, tuple.Item6, tuple.Item4, tuple.Item5, 1.9).Center();
			colored.Opacity = (flag ? 1 : 0);
			grid2.Children.Add(colored);
			StackPanel item = new StackPanel
			{
				Spacing = 8.0,
				VerticalAlignment = VerticalAlignment.Center,
				HorizontalAlignment = HorizontalAlignment.Center,
				Padding = new Thickness(10.0),
				Children = 
				{
					(UIElement)grid2,
					(UIElement)new StackPanel
					{
						Spacing = 3.0,
						Children = 
						{
							(UIElement)Ui.Text(tuple.Item2, 12.5, FontWeights.SemiBold, SK.TextPrimary, TextAlignment.Center, 1),
							(UIElement)Ui.Text(tuple.Item3, 10.5, FontWeights.Medium, SK.TextTertiary, TextAlignment.Center, 2)
						}
					}
				}
			};
			string id = tuple.Item1;
			Grid grid3 = new Grid
			{
				Children = { (UIElement)item }
			};
			if (VoiceCatalog.IsGemini(id))
			{
				ProgressRing progressRing = new ProgressRing
				{
					Width = 12.0,
					Height = 12.0,
					MinWidth = 0.0,
					MinHeight = 0.0,
					IsActive = true,
					Foreground = Ui.Brush(SK.TextTertiary),
					HorizontalAlignment = HorizontalAlignment.Left,
					VerticalAlignment = VerticalAlignment.Top,
					Margin = new Thickness(9.0, 9.0, 0.0, 0.0),
					IsHitTestVisible = false,
					Visibility = Visibility.Collapsed
				};
				grid3.Children.Add(progressRing);
				previewSpinners[id] = progressRing;
			}
			Pressable tile = SK.Tile(grid3, flag, 20.0, delegate
			{
				host.Set("voice", id, delegate(AppSettings x)
				{
					x.VoiceIdentifier = id;
					x.VoicePickedByUser = true;
				});
				PlayVoicePreview(id);
			});
			tile.SizeChanged += delegate(object _, SizeChangedEventArgs e)
			{
				if (double.IsNaN(tile.Height) || Math.Abs(tile.Height - e.NewSize.Width) > 0.5)
				{
					tile.Height = e.NewSize.Width;
				}
			};
			if (!flag)
			{
				tile.HoverChanged += delegate(bool h)
				{
					Anim.Opacity(colored, h ? 1 : 0, 0.15, Easing.EaseOut(Ui.Compositor));
				};
			}
			ToolTipService.SetToolTip(tile, tuple.Item2 + ", " + tuple.Item3);
			Grid.SetColumn(tile, k % 5);
			Grid.SetRow(tile, k / 5);
			grid.Children.Add(tile);
		}
		return new StackPanel
		{
			Spacing = 10.0,
			Children = 
			{
				(UIElement)SK.GroupHeading(label, caption),
				(UIElement)grid
			}
		};
	}

	private void PrefetchExpressivePreviews()
	{
		VoicePreviewStore shared = VoicePreviewStore.Shared;
		if (shared == null)
		{
			return;
		}
		AppSettings c = host.Current;
		VoiceLanguage voiceLanguage = LanguageForPreviews(c.VoiceLanguageCode);
		if ((object)voiceLanguage != null)
		{
			List<string> voiceIds = (from v in VoiceCatalog.ExpressiveVoices
				select v.Id into id
				orderby (!(id == c.VoiceIdentifier)) ? 1 : 0
				select id).ToList();
			shared.PrefetchAsync(voiceIds, voiceLanguage.Code);
		}
	}

	private void StartPreviewSpinnerTimer()
	{
		if ((object)previewSpinnerTimer == null)
		{
			previewSpinnerTimer = new DispatcherTimer
			{
				Interval = TimeSpan.FromMilliseconds(400L, 0L)
			};
			previewSpinnerTimer.Tick += delegate
			{
				RefreshPreviewSpinners();
			};
			base.Unloaded += delegate
			{
				previewSpinnerTimer?.Stop();
			};
		}
		RefreshPreviewSpinners();
		previewSpinnerTimer.Start();
	}

	private void RefreshPreviewSpinners()
	{
		using (MessagesPalette.Use(look))
		{
			if (!isShown || page != SettingsWindow.Page.Voice)
			{
				previewSpinnerTimer?.Stop();
				return;
			}
			VoiceLanguage voiceLanguage = LanguageForPreviews(host.Read((AppSettings x) => x.VoiceLanguageCode));
			VoicePreviewStore shared = VoicePreviewStore.Shared;
			foreach (KeyValuePair<string, FrameworkElement> previewSpinner in previewSpinners)
			{
				previewSpinner.Deconstruct(out var key, out var value);
				string voiceId = key;
				FrameworkElement frameworkElement = value;
				Visibility visibility = (((object)voiceLanguage == null || shared == null || !shared.IsMaking(voiceId, voiceLanguage.Code)) ? Visibility.Collapsed : Visibility.Visible);
				if (frameworkElement.Visibility != visibility)
				{
					frameworkElement.Visibility = visibility;
				}
			}
		}
	}

	private FrameworkElement OutputDeviceGroup(string? picked)
	{
		List<FrameworkElement> list = new List<FrameworkElement> { DeviceRow(Strings.Common.SystemDefault, DefaultName(renderDevices), picked == null, available: true, delegate
		{
			PickOutput(null);
		}) };
		foreach (AudioDeviceInfo d in renderDevices)
		{
			list.Add(DeviceRow(d.Name, null, string.Equals(d.Id, picked, StringComparison.OrdinalIgnoreCase), available: true, delegate
			{
				PickOutput(d.Id);
			}));
		}
		if (picked != null && !renderDevices.Any((AudioDeviceInfo audioDeviceInfo) => string.Equals(audioDeviceInfo.Id, picked, StringComparison.OrdinalIgnoreCase)) && renderDevices.Count > 0)
		{
			list.Add(DeviceRow(Strings.Settings.UnavailableOutput, Strings.Common.Disconnected, selected: true, available: false, delegate
			{
			}));
		}
		Pressable trailing = SK.PillButton(Strings.Settings.PlayATestSound, delegate
		{
			Log.Info("settings", "output test sound");
			WasapiAudioOutput wasapiAudioOutput = host.App?.Real?.Audio;
			if (wasapiAudioOutput != null)
			{
				wasapiAudioOutput.PlayEarcon("textOpen", 0.8f);
			}
			else
			{
				s.Audio?.PlayEarcon("textOpen");
			}
		});
		list.Add(SK.Row(Strings.Settings.Test, Strings.Settings.PlaysAChimeThrough, trailing));
		return SK.Group(Strings.Settings.OutputDevice, Strings.Settings.HeyclickysVoiceAndSounds, list);
	}

	private static string? DefaultName(IReadOnlyList<AudioDeviceInfo> devices)
	{
		return devices.FirstOrDefault((AudioDeviceInfo d) => d.IsDefault)?.Name;
	}

	private void PickOutput(string? id)
	{
		host.Set("output_device", id ?? "system_default", delegate(AppSettings x)
		{
			x.OutputDeviceId = id;
		});
	}

	private void PlayVoicePreview(string id)
	{
		StopVoicePreview();
		int request = ++voicePreviewRequest;
		if (Environment.GetEnvironmentVariable("HEYCLICKY_MUTE_AUDIO") == "1")
		{
			return;
		}
		string bundled = BundledVoicePreviewPath(id);
		VoiceLanguage language;
		VoicePreviewStore store;
		if (VoiceCatalog.IsGemini(id))
		{
			language = LanguageForPreviews(host.Read((AppSettings x) => x.VoiceLanguageCode));
			if ((object)language != null)
			{
				store = VoicePreviewStore.Shared;
				if (store != null)
				{
					string text = store.Cached(id, language.Code);
					if (text != null)
					{
						PlayPreviewClip(text, id);
						return;
					}
					RefreshPreviewSpinners();
					MakeAndPlayAsync();
					return;
				}
			}
		}
		PlayPreviewClip(bundled, id);
		async Task MakeAndPlayAsync()
		{
			string made = await store.PreviewAsync(id, language.Code);
			dq.TryEnqueue(delegate
			{
				RefreshPreviewSpinners();
				if (request == voicePreviewRequest && isShown && page == SettingsWindow.Page.Voice)
				{
					PlayPreviewClip(made ?? bundled, id);
				}
			});
		}
	}

	private void PlayPreviewClip(string path, string id)
	{
		if (!File.Exists(path))
		{
			Log.Warn("settings", "voice preview missing: " + path);
			return;
		}
		voicePreview = new MediaPlayer
		{
			Source = MediaSource.CreateFromUri(new Uri(path)),
			Volume = 0.95,
			AudioCategory = MediaPlayerAudioCategory.Speech
		};
		double rate = host.Read((AppSettings x) => x.SpeechSpeed);
		try
		{
			voicePreview.PlaybackSession.PlaybackRate = rate;
		}
		catch
		{
		}
		voicePreview.MediaOpened += delegate(MediaPlayer player, object _)
		{
			try
			{
				player.PlaybackSession.PlaybackRate = rate;
			}
			catch
			{
			}
		};
		voicePreview.Play();
		Log.Info("settings", "voice preview " + id);
	}

	private void StopVoicePreview()
	{
		if ((object)voicePreview != null)
		{
			try
			{
				voicePreview.Pause();
				voicePreview.Dispose();
			}
			catch
			{
			}
			voicePreview = null;
		}
	}

	private FrameworkElement MicrophonePage()
	{
		HookAudioDeviceChanges();
		string picked = host.Read((AppSettings x) => x.MicrophoneDeviceId);
		List<FrameworkElement> list = new List<FrameworkElement> { DeviceRow(Strings.Common.SystemDefault, DefaultName(captureDevices), picked == null, available: true, delegate
		{
			PickMicrophone(null);
		}) };
		foreach (AudioDeviceInfo d in captureDevices)
		{
			list.Add(DeviceRow(d.Name, null, string.Equals(d.Id, picked, StringComparison.OrdinalIgnoreCase), available: true, delegate
			{
				PickMicrophone(d.Id);
			}));
		}
		if (picked != null && captureDevices.Count > 0 && !captureDevices.Any((AudioDeviceInfo audioDeviceInfo) => string.Equals(audioDeviceInfo.Id, picked, StringComparison.OrdinalIgnoreCase)))
		{
			list.Add(DeviceRow(Strings.Common.UnavailableMicrophone, Strings.Common.Disconnected, selected: true, available: false, delegate
			{
			}));
		}
		micTestButton = new GelButton((micTest == null) ? Strings.Settings.TestMicrophone : Strings.Common.Stop, GelAppearance.SecondaryWhite, GelButton.Sizing.Normal, 100.0);
		micTestButton.Click += delegate
		{
			if (micTest == null)
			{
				StartMicrophoneTest();
			}
			else
			{
				StopMicrophoneTest();
			}
		};
		micBars = Ui.H(3.0);
		for (int num = 0; num < 16; num++)
		{
			micBars.Children.Add(new Rectangle
			{
				Width = 6.0,
				Height = 16.0,
				RadiusX = 2.0,
				RadiusY = 2.0,
				Fill = Ui.Brush(DS.WithAlpha(SK.Ink, 0.12))
			});
		}
		micStatusText = Ui.Text(micTestStatus, 11.5, FontWeights.Medium, SK.TextSecondary);
		micStatusText.Visibility = ((micTestStatus == Strings.Voice.TapToTestSelected) ? Visibility.Collapsed : Visibility.Visible);
		StackPanel stackPanel = new StackPanel();
		stackPanel.Spacing = 10.0;
		stackPanel.Padding = new Thickness(14.0);
		stackPanel.Children.Add(Ui.H(14.0, micTestButton, micBars));
		stackPanel.Children.Add(micStatusText);
		StackPanel item = stackPanel;
		UpdateMicBars();
		return SK.Scaffold(Strings.Common.Microphone, Strings.Settings.WhichMicrophoneHeyclickyListens, new global::_003C_003Ez__ReadOnlyArray<FrameworkElement>(new FrameworkElement[2]
		{
			SK.Group(Strings.Settings.InputDevice, null, list),
			SK.Group(Strings.Settings.Test, Strings.Settings.SpeakNormallyTheBars, new global::_003C_003Ez__ReadOnlySingleElementList<FrameworkElement>(item))
		}));
	}

	private void PickMicrophone(string? id)
	{
		StopMicrophoneTest();
		host.Set("microphone", id ?? "system_default", delegate(AppSettings x)
		{
			x.MicrophoneDeviceId = id;
		});
	}

	private FrameworkElement DeviceRow(string name, string? subtitle, bool selected, bool available, Action onPick)
	{
		Pressable p = new Pressable
		{
			Opacity = (available ? 1.0 : 0.45)
		};
		FrameworkElement frameworkElement = (selected ? IntroWindow.GelCheckmark(18.0) : new Ellipse
		{
			Width = 18.0,
			Height = 18.0,
			Stroke = Ui.Brush(SK.TextTertiary),
			StrokeThickness = 1.0
		});
		frameworkElement.VerticalAlignment = VerticalAlignment.Center;
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 1.5,
			VerticalAlignment = VerticalAlignment.Center,
			Children = { (UIElement)Ui.Text(name, 13.0, FontWeights.Medium, SK.TextPrimary, TextAlignment.Left, 1) }
		};
		if (subtitle != null)
		{
			stackPanel.Children.Add(Ui.Text(subtitle, 11.5, FontWeights.Normal, SK.TextSecondary, TextAlignment.Left, 1));
		}
		Grid grid = new Grid
		{
			ColumnSpacing = 12.0
		}.AsSettingsRow();
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition());
		Grid.SetColumn(stackPanel, 1);
		grid.Children.Add(frameworkElement);
		grid.Children.Add(stackPanel);
		p.Children.Add(grid);
		p.HoverChanged += delegate(bool h)
		{
			if (available)
			{
				p.Background = Ui.Brush(DS.WithAlpha(look.Ink, h ? 0.05 : 0.0));
			}
		};
		if (available)
		{
			p.Click += onPick;
		}
		return p;
	}

	private void HookAudioDeviceChanges()
	{
		if (audioDeviceChangesHooked)
		{
			return;
		}
		audioDeviceChangesHooked = true;
		AudioTopologyMonitor.Shared.Changed += OnAudioTopologyChanged;
		if (!audioDeviceUnloadHooked)
		{
			audioDeviceUnloadHooked = true;
			base.Unloaded += delegate
			{
				AudioTopologyMonitor.Shared.Changed -= OnAudioTopologyChanged;
				audioDeviceChangesHooked = false;
			};
		}
	}

	private void OnAudioTopologyChanged(AudioTopologySnapshot snapshot)
	{
		dq.TryEnqueue(delegate
		{
			bool flag = !isShown;
			if (!flag)
			{
				SettingsWindow.Page page = this.page;
				bool flag2 = (uint)(page - 5) <= 1u;
				flag = !flag2;
			}
			if (!flag)
			{
				Log.Info("settings", "audio devices changed: re-listing");
				RefreshAudioDevicesAsync();
			}
		});
	}

	private async Task RefreshAudioDevicesAsync()
	{
		var (capture, render) = await Task.Run(() => (AudioDevices.List(capture: true), AudioDevices.List(capture: false)));
		dq.TryEnqueue(delegate
		{
			captureDevices = capture;
			renderDevices = render;
			Log.Info("settings", $"audio devices: {capture.Count} microphones, {render.Count} outputs");
			SettingsWindow.Page page = this.page;
			if ((uint)(page - 5) <= 1u)
			{
				Render();
			}
		});
	}

	private void StartMicrophoneTest()
	{
		using (MessagesPalette.Use(look))
		{
			StopMicrophoneTest();
			try
			{
				micTest = new WasapiMicrophoneCapture();
				micTest.Start();
			}
			catch (Exception ex)
			{
				Log.Warn("settings", "mic test failed: " + ex.Message);
				micTest = null;
				SetMicStatus(Strings.Voice.CouldNotStartMicrophone, SK.Warning);
				return;
			}
			micTestHeard = false;
			micTestLevel = 0.0;
			micTestStarted = DateTime.UtcNow;
			SetMicStatus("Listening...", SK.TextSecondary);
			if ((object)micTestButton != null)
			{
				micTestButton.Title = Strings.Common.Stop;
			}
			micTestTimer = new DispatcherTimer
			{
				Interval = TimeSpan.FromMilliseconds(60L, 0L)
			};
			micTestTimer.Tick += delegate
			{
				using (MessagesPalette.Use(look))
				{
					if (micTest != null)
					{
						micTestLevel = Math.Clamp(Math.Max(micTest.Level, micTestLevel * 0.68), 0.0, 1.0);
						if (micTestLevel >= 0.045 && !micTestHeard)
						{
							micTestHeard = true;
							SetMicStatus(Strings.Common.ReceivingAudio, MessagesPalette.Current.SelectionBlue);
							Log.Info("settings", "mic test: receiving audio (" + micTest.CurrentDeviceId + ")");
						}
						else if (!micTestHeard && DateTime.UtcNow - micTestStarted > TimeSpan.FromSeconds(2.2) && micTestStatus != Strings.Voice.HeyclickyCantHearYou)
						{
							SetMicStatus(Strings.Voice.HeyclickyCantHearYou, SK.Warning);
						}
						UpdateMicBars();
					}
				}
			};
			micTestTimer.Start();
			Log.Info("settings", "mic test: started");
		}
	}

	private void StopMicrophoneTest()
	{
		using (MessagesPalette.Use(look))
		{
			micTestTimer?.Stop();
			micTestTimer = null;
			WasapiMicrophoneCapture wasapiMicrophoneCapture = micTest;
			if (wasapiMicrophoneCapture != null)
			{
				micTest = null;
				Task.Run((Action)wasapiMicrophoneCapture.Dispose);
				Log.Info("settings", "mic test: stopped");
			}
			micTestLevel = 0.0;
			SetMicStatus(Strings.Voice.TapToTestSelected, default(Color));
			if ((object)micTestButton != null)
			{
				micTestButton.Title = Strings.Settings.TestMicrophone;
			}
			UpdateMicBars();
		}
	}

	private void SetMicStatus(string text, Color color)
	{
		micTestStatus = text;
		micTestStatusColor = color;
		if ((object)micStatusText != null)
		{
			micStatusText.Text = text;
			micStatusText.Visibility = ((text == Strings.Voice.TapToTestSelected) ? Visibility.Collapsed : Visibility.Visible);
		}
	}

	private void UpdateMicBars()
	{
		using (MessagesPalette.Use(look))
		{
			if ((object)micBars != null)
			{
				for (int i = 0; i < micBars.Children.Count; i++)
				{
					bool flag = micTestLevel * 16.0 > (double)i;
					((Rectangle)micBars.Children[i]).Fill = Ui.Brush((!flag) ? DS.WithAlpha(SK.Ink, 0.12) : ((i >= 13) ? SK.Destructive : ((i >= 10) ? SK.Warning : SK.Positive)));
				}
			}
		}
	}

	public SettingsContent(AppServices services, IAppActions actions, Action? close = null)
	{
		s = services;
		this.actions = actions;
		host = new SettingsHost(services, actions);
		dq = Microsoft.UI.Dispatching.DispatcherQueue.GetForCurrentThread();
		base.ColumnDefinitions.Add(sidebarColumn);
		base.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0)
		});
		base.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, GridUnitType.Star)
		});
		sidebar = new Grid
		{
			Padding = new Thickness(14.0, 6.0, 16.0, 14.0)
		};
		sidebar.RowDefinitions.Add(new RowDefinition
		{
			Height = new GridLength((close != null) ? 40 : 0)
		});
		sidebar.RowDefinitions.Add(new RowDefinition
		{
			Height = new GridLength(1.0, GridUnitType.Star)
		});
		sidebar.RowDefinitions.Add(new RowDefinition
		{
			Height = GridLength.Auto
		});
		if (close != null)
		{
			Pressable pressable = new Pressable
			{
				Width = 24.0,
				Height = 24.0,
				HorizontalAlignment = HorizontalAlignment.Left,
				VerticalAlignment = VerticalAlignment.Center,
				Margin = new Thickness(2.0, 0.0, 0.0, 0.0)
			};
			pressable.Children.Add(new Ellipse
			{
				Fill = Ui.Brush(DS.White(0.1))
			});
			TextBlock textBlock = Icons.Glyph("\ue711", 9.0, DS.White(0.75));
			textBlock.FontWeight = FontWeights.Bold;
			pressable.Children.Add(textBlock);
			pressable.Click += close;
			pressable.Tip(Strings.Common.Close);
			sidebar.Children.Add(pressable);
		}
		ScrollViewer scrollViewer = new ScrollViewer
		{
			Content = sidebarItems,
			VerticalScrollBarVisibility = ScrollBarVisibility.Hidden,
			Padding = new Thickness(0.0, 0.0, 0.0, 16.0)
		};
		Grid.SetRow(scrollViewer, 1);
		sidebar.Children.Add(scrollViewer);
		TextBlock textBlock2 = Ui.Text(host.BuildInfoLine, 9.5, FontWeights.Medium, DS.WithAlpha(SK.TextTertiary, 0.8));
		textBlock2.Margin = new Thickness(10.0, 12.0, 10.0, 0.0);
		Grid.SetRow(textBlock2, 2);
		sidebar.Children.Add(textBlock2);
		Border border = new Border
		{
			Background = Ui.Brush(DS.WithAlpha(SK.Ink, 0.07))
		};
		Grid.SetColumn(border, 1);
		scroller = new ScrollViewer
		{
			Content = content,
			VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
			HorizontalScrollMode = ScrollMode.Disabled
		};
		scroller.SizeChanged += delegate(object _, SizeChangedEventArgs e)
		{
			content.MinHeight = e.NewSize.Height;
		};
		Grid.SetColumn(scroller, 2);
		Grid.SetColumn(overlayLayer, 0);
		Grid.SetColumnSpan(overlayLayer, 3);
		base.Children.Add(sidebar);
		base.Children.Add(border);
		base.Children.Add(scroller);
		base.Children.Add(overlayLayer);
		base.Loaded += delegate
		{
			Subscribe();
		};
		base.Unloaded += delegate
		{
			Unsubscribe();
			OnPageLeft();
		};
	}

	private void Subscribe()
	{
		if (!subscribed)
		{
			subscribed = true;
			if (!(s.Settings is CoreAppSettings))
			{
				s.Settings.Changed += OnSettingsChanged;
			}
			host.Store.Changed += OnSettingsChanged;
			s.Auth.Changed += OnAuthChanged;
			HookBilling();
			if (loadedBefore)
			{
				RenderWhenShown();
			}
			loadedBefore = true;
		}
	}

	private void Unsubscribe()
	{
		if (!subscribed)
		{
			return;
		}
		subscribed = false;
		if (!(s.Settings is CoreAppSettings))
		{
			s.Settings.Changed -= OnSettingsChanged;
		}
		host.Store.Changed -= OnSettingsChanged;
		s.Auth.Changed -= OnAuthChanged;
		if (billingHooked)
		{
			BillingUi billing = host.Billing;
			if (billing != null)
			{
				billing.Changed -= OnBillingChanged;
				billing.PlanChangeFinished -= OnPlanChangeFinished;
			}
		}
		billingHooked = false;
	}

	private void OnSettingsChanged(object? sender, EventArgs e)
	{
		if (quietWrites == 0)
		{
			dq.TryEnqueue(RenderWhenShown);
		}
	}

	private void OnAuthChanged(object? sender, EventArgs e)
	{
		dq.TryEnqueue(delegate
		{
			ResetReferralIfAccountChanged();
			ResetBillingIfAccountChanged();
			RenderWhenShown();
		});
	}

	private void RenderWhenShown()
	{
		if (isShown)
		{
			RenderSoon();
		}
	}

	internal static GelButton.QuietSecondaryScope InPageLook()
	{
		return GelButton.UseQuietSecondary(on: true);
	}

	public void UseNotchGrid(double sidebarLeadingInset, double footerBottomInset)
	{
		sidebar.Padding = new Thickness(sidebarLeadingInset, 6.0, 16.0, footerBottomInset);
	}

	private void OpenPage(SettingsWindow.Page p)
	{
		if (page != p)
		{
			OnPageLeft();
			page = p;
			Log.Info("settings", $"page {p}");
			Render(resetScroll: true);
			OnPageShown();
			this.PageChanged?.Invoke(p);
		}
	}

	public void Show(SettingsWindow.Page? at = null)
	{
		if (at.HasValue)
		{
			SettingsWindow.Page valueOrDefault = at.GetValueOrDefault();
			if (valueOrDefault != page)
			{
				OnPageLeft();
				page = valueOrDefault;
			}
		}
		isShown = true;
		Render(resetScroll: true);
		OnPageShown();
	}

	public void Hidden()
	{
		isShown = false;
		lastBuiltPage = null;
		OnPageLeft();
	}

	private void Quiet(string key, object? value, Action<AppSettings> change)
	{
		quietWrites++;
		try
		{
			host.Set(key, value, change);
		}
		finally
		{
			quietWrites--;
		}
	}

	private void Render()
	{
		Render(resetScroll: false);
	}

	private void RenderSoon()
	{
		if (!renderQueued)
		{
			renderQueued = true;
			dq.TryEnqueue(Microsoft.UI.Dispatching.DispatcherQueuePriority.Low, delegate
			{
				renderQueued = false;
				Render();
			});
		}
	}

	private void Render(bool resetScroll)
	{
		using (MessagesPalette.Use(look))
		{
			SyncSidebar();
			double num = (resetScroll ? 0.0 : scroller.VerticalOffset);
			using (SK.UsePage((page != SettingsWindow.Page.Billing || ShowsBillingSettings) ? page : SettingsWindow.Page.Account))
			{
				using (InPageLook())
				{
					content.Content = BuildPage(page);
				}
			}
			if (page == SettingsWindow.Page.Account)
			{
				shownPlanSignature = PlanSignature();
			}
			if (num > 0.0)
			{
				scroller.UpdateLayout();
				scroller.ChangeView(null, num, null, disableAnimation: true);
			}
			else if (resetScroll)
			{
				scroller.ChangeView(null, 0.0, null, disableAnimation: true);
			}
		}
	}

	private FrameworkElement BuildPage(SettingsWindow.Page p)
	{
		if (p == SettingsWindow.Page.Referral && lastBuiltPage != SettingsWindow.Page.Referral)
		{
			NoteReferralPageAppeared();
		}
		lastBuiltPage = p;
		try
		{
			return p switch
			{
				SettingsWindow.Page.Account => AccountPage(), 
				SettingsWindow.Page.Billing => ShowsBillingSettings ? BillingPage() : AccountPage(), 
				SettingsWindow.Page.General => GeneralPage(), 
				SettingsWindow.Page.Language => LanguagePage(), 
				SettingsWindow.Page.Referral => ReferralPage(), 
				SettingsWindow.Page.Voice => VoicePage(), 
				SettingsWindow.Page.Microphone => MicrophonePage(), 
				SettingsWindow.Page.Dictation => DictationPage(), 
				SettingsWindow.Page.Shortcuts => ShortcutsPage(), 
				SettingsWindow.Page.Cursor => CursorPage(), 
				SettingsWindow.Page.Agents => AgentsPage(), 
				SettingsWindow.Page.Routines => RoutinesPage(), 
				SettingsWindow.Page.Integrations => IntegrationsPage(), 
				SettingsWindow.Page.Developer => DeveloperPage(), 
				_ => AccountPage(), 
			};
		}
		catch (Exception ex)
		{
			Log.Error("settings", $"{p} page failed to build", ex);
			return SK.Scaffold(p.ToString(), Strings.Settings.ThisPageCouldntLoad, new global::_003C_003Ez__ReadOnlySingleElementList<FrameworkElement>(Ui.Text(ex.Message, 11.0, FontWeights.Normal, SK.TextTertiary, TextAlignment.Left, 0, wrap: true)));
		}
	}

	private string SidebarSignature()
	{
		return $"{host.ShowsDeveloperSection}|{s.Auth.User?.AvatarUrl}|{ShowsBillingSettings}";
	}

	private void SyncSidebar()
	{
		string text = SidebarSignature();
		if (text != sidebarSignature)
		{
			sidebarSignature = text;
			sidebarRows.Clear();
			sidebarRowSelected.Clear();
			sidebarItems.Children.Clear();
			if (ShowsBillingSettings)
			{
				AddSidebarGroup(null, (SettingsWindow.Page.Account, Strings.Common.Account), (SettingsWindow.Page.Billing, Strings.Common.Billing), (SettingsWindow.Page.General, Strings.Settings.General), (SettingsWindow.Page.Language, LanguagePageTitle), (SettingsWindow.Page.Referral, Strings.Common.InviteFriends));
			}
			else
			{
				AddSidebarGroup(null, (SettingsWindow.Page.Account, Strings.Common.Account), (SettingsWindow.Page.General, Strings.Settings.General), (SettingsWindow.Page.Language, LanguagePageTitle), (SettingsWindow.Page.Referral, Strings.Common.InviteFriends));
			}
			AddSidebarGroup("HEYCLICKY", (SettingsWindow.Page.Voice, Strings.Settings.Voice), (SettingsWindow.Page.Microphone, Strings.Common.Microphone), (SettingsWindow.Page.Dictation, Strings.Common.Dictation), (SettingsWindow.Page.Shortcuts, Strings.Settings.Shortcuts), (SettingsWindow.Page.Cursor, Strings.Settings.Cursor));
			AddSidebarGroup(Strings.Settings.Work, (SettingsWindow.Page.Integrations, Strings.Common.Integrations), (SettingsWindow.Page.Agents, Strings.Common.Agents), (SettingsWindow.Page.Routines, Strings.Settings.Routines));
			if (host.ShowsDeveloperSection)
			{
				AddSidebarGroup("INTERNAL", (SettingsWindow.Page.Developer, "Developer"));
			}
		}
		foreach (var (p, parts) in sidebarRows)
		{
			StyleSidebarRow(p, parts);
		}
	}

	private void StyleSidebarRow(SettingsWindow.Page p, (Pressable Row, FrameworkElement Chip, TextBlock Text) parts)
	{
		bool flag = p == page;
		if (sidebarRowSelected.TryGetValue(p, out var value) && value == flag)
		{
			return;
		}
		sidebarRowSelected[p] = flag;
		parts.Text.FontWeight = (flag ? FontWeights.SemiBold : FontWeights.Medium);
		parts.Text.Foreground = Ui.Brush(flag ? SK.TextPrimary : SK.TextSecondary);
		parts.Row.Background = Ui.Brush(DS.WithAlpha(SK.Ink, flag ? 0.045 : (parts.Row.IsHovered ? 0.06 : 0.0)));
		parts.Row.BorderBrush = (flag ? Ui.Brush(DS.WithAlpha(SK.Ink, 0.08)) : Ui.Transparent);
		parts.Chip.Opacity = ((flag || parts.Row.IsHovered) ? 1.0 : 0.88);
		if (flag)
		{
			if (parts.Row.IsLoaded)
			{
				parts.Row.StartBringIntoView(new BringIntoViewOptions
				{
					AnimationDesired = false
				});
			}
			else
			{
				parts.Row.Loaded += BringIntoViewOnce;
			}
		}
		void BringIntoViewOnce(object sender, RoutedEventArgs e)
		{
			parts.Row.Loaded -= BringIntoViewOnce;
			if (p == page)
			{
				parts.Row.StartBringIntoView(new BringIntoViewOptions
				{
					AnimationDesired = false
				});
			}
		}
	}

	private static BitmapImage AvatarImage(Uri uri)
	{
		if (!AvatarImages.TryGetValue(uri.AbsoluteUri, out BitmapImage value))
		{
			Dictionary<string, BitmapImage> avatarImages = AvatarImages;
			string absoluteUri = uri.AbsoluteUri;
			BitmapImage obj = new BitmapImage
			{
				DecodePixelType = DecodePixelType.Logical,
				DecodePixelWidth = 21,
				UriSource = uri
			};
			value = obj;
			avatarImages[absoluteUri] = obj;
		}
		return value;
	}

	private void AddSidebarGroup(string? header, params (SettingsWindow.Page Page, string Title)[] rows)
	{
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 2.0
		};
		if (header != null)
		{
			TextBlock textBlock = Ui.Text(header, 9.5, FontWeights.Bold, SK.TextTertiary);
			textBlock.CharacterSpacing = 100;
			textBlock.Margin = new Thickness(10.0, 0.0, 0.0, 4.0);
			stackPanel.Children.Add(textBlock);
		}
		for (int i = 0; i < rows.Length; i++)
		{
			var (p, title) = rows[i];
			stackPanel.Children.Add(SidebarRow(p, title));
		}
		sidebarItems.Children.Add(stackPanel);
	}

	private FrameworkElement SidebarRow(SettingsWindow.Page p, string title)
	{
		Pressable row = new Pressable
		{
			CornerRadius = new CornerRadius(10.0),
			Padding = new Thickness(9.0, 7.0, 9.0, 7.0),
			BorderThickness = new Thickness(1.0),
			BorderBrush = Ui.Transparent
		};
		FrameworkElement chip = SK.PageChip(p, 26.0);
		chip.Opacity = 0.88;
		Grid grid = new Grid
		{
			Width = 26.0,
			Height = 26.0,
			Children = { (UIElement)chip }
		};
		if (p == SettingsWindow.Page.Account)
		{
			string text = s.Auth.User?.AvatarUrl;
			if (text != null && text.Length > 0 && Uri.TryCreate(text, UriKind.Absolute, out Uri result))
			{
				grid.Children.Add(SK.PageChipPhoto(p, AvatarImage(result)));
			}
		}
		AutomationProperties.SetAccessibilityView(grid, AccessibilityView.Raw);
		TextBlock textBlock = Ui.Text(title, 12.5, FontWeights.Medium, SK.TextSecondary);
		textBlock.VerticalAlignment = VerticalAlignment.Center;
		row.Children.Add(Ui.H(10.0, grid, textBlock));
		sidebarRows[p] = (row, chip, textBlock);
		row.HoverChanged += delegate(bool h)
		{
			if (p != page)
			{
				row.Background = Ui.Brush(DS.WithAlpha(look.Ink, h ? 0.06 : 0.0));
			}
			chip.Opacity = ((p == page || h) ? 1.0 : 0.88);
		};
		row.Click += delegate
		{
			if (page != p)
			{
				ClickyAnalytics.TrackProductEvent("notch_peek_action", null, null, new JsonObject
				{
					["action"] = "settings_" + SidebarSectionRawValue(p),
					["via"] = "sidebar"
				});
				if (p == SettingsWindow.Page.Referral)
				{
					ClickyAnalytics.NoteReferralPageEntryPoint("settings_sidebar");
				}
				OnPageLeft();
				page = p;
				Log.Info("settings", $"page {p}");
				Render(resetScroll: true);
				OnPageShown();
				this.PageChanged?.Invoke(p);
			}
		};
		return row;
	}

	private static string SidebarSectionRawValue(SettingsWindow.Page p)
	{
		return Enum.Parse<NotchSettingsSection>(p.ToString()).RawValue();
	}

	public static FrameworkElement Switch(bool on, Action<bool> changed)
	{
		return SK.Switch(on, changed);
	}

	private void ShowOverlay(FrameworkElement card)
	{
		overlayLayer.Children.Clear();
		Border item = new Border
		{
			Background = Ui.Brush(DS.Black(0.55))
		};
		overlayLayer.Children.Add(item);
		card.HorizontalAlignment = HorizontalAlignment.Center;
		card.VerticalAlignment = VerticalAlignment.Center;
		overlayLayer.Children.Add(card);
	}

	private void HideOverlay()
	{
		overlayLayer.Children.Clear();
	}

	private void HookBilling()
	{
		if (!billingHooked && subscribed)
		{
			BillingUi billing = host.Billing;
			if (billing != null)
			{
				billingHooked = true;
				billing.Changed += OnBillingChanged;
				billing.PlanChangeFinished += OnPlanChangeFinished;
			}
		}
	}

	private void OnBillingChanged()
	{
		dq.TryEnqueue(delegate
		{
			OnBillingChangedForBillingPage();
			if (SidebarSignature() != sidebarSignature)
			{
				using (MessagesPalette.Use(look))
				{
					SyncSidebar();
				}
				if (page == SettingsWindow.Page.Billing)
				{
					RenderWhenShown();
				}
			}
			if (page == SettingsWindow.Page.Account && !(PlanSignature() == shownPlanSignature))
			{
				RenderWhenShown();
			}
		});
	}

	private string? PlanSignature()
	{
		BillingPlanCard billingPlanCard = host.Billing?.PlanCard;
		if ((object)billingPlanCard == null)
		{
			return null;
		}
		global::_003C_003Ey__InlineArray8<string> buffer = default(global::_003C_003Ey__InlineArray8<string>);
		global::_003CPrivateImplementationDetails_003E.InlineArrayElementRef<global::_003C_003Ey__InlineArray8<string>, string>(ref buffer, 0) = billingPlanCard.Title;
		global::_003CPrivateImplementationDetails_003E.InlineArrayElementRef<global::_003C_003Ey__InlineArray8<string>, string>(ref buffer, 1) = billingPlanCard.Description;
		global::_003CPrivateImplementationDetails_003E.InlineArrayElementRef<global::_003C_003Ey__InlineArray8<string>, string>(ref buffer, 2) = billingPlanCard.TeamLabel;
		global::_003CPrivateImplementationDetails_003E.InlineArrayElementRef<global::_003C_003Ey__InlineArray8<string>, string>(ref buffer, 3) = billingPlanCard.ErrorText;
		global::_003CPrivateImplementationDetails_003E.InlineArrayElementRef<global::_003C_003Ey__InlineArray8<string>, string>(ref buffer, 4) = billingPlanCard.CancellationLabel;
		global::_003CPrivateImplementationDetails_003E.InlineArrayElementRef<global::_003C_003Ey__InlineArray8<string>, string>(ref buffer, 5) = billingPlanCard.ReferralProLabel;
		global::_003CPrivateImplementationDetails_003E.InlineArrayElementRef<global::_003C_003Ey__InlineArray8<string>, string>(ref buffer, 6) = string.Join(",", billingPlanCard.Meters);
		global::_003CPrivateImplementationDetails_003E.InlineArrayElementRef<global::_003C_003Ey__InlineArray8<string>, string>(ref buffer, 7) = string.Join(",", billingPlanCard.Actions);
		return string.Join("|", global::_003CPrivateImplementationDetails_003E.InlineArrayAsReadOnlySpan<global::_003C_003Ey__InlineArray8<string>, string>(in buffer, 8));
	}

	private void OnPageShown()
	{
		switch (page)
		{
		case SettingsWindow.Page.Account:
			HookBilling();
			if (host.IsSignedIn && PlanFixtures.Current == null)
			{
				host.Billing?.RefreshAsync();
			}
			break;
		case SettingsWindow.Page.Billing:
			HookBilling();
			BillingPageShownAsync();
			break;
		case SettingsWindow.Page.General:
			RefreshLinksThenRender();
			break;
		case SettingsWindow.Page.Integrations:
			ResetDepartures();
			RefreshIntegrationsAsync();
			ScheduleConnectorStateRefresh();
			break;
		case SettingsWindow.Page.Referral:
			RefreshReferralIfStale();
			ClickyAnalytics.TrackReferralPageOpened(null);
			break;
		case SettingsWindow.Page.Microphone:
			RefreshAudioDevicesAsync();
			break;
		case SettingsWindow.Page.Voice:
			RefreshAudioDevicesAsync();
			break;
		case SettingsWindow.Page.Language:
		case SettingsWindow.Page.Dictation:
		case SettingsWindow.Page.Shortcuts:
		case SettingsWindow.Page.Cursor:
		case SettingsWindow.Page.Agents:
		case SettingsWindow.Page.Routines:
			break;
		}
	}

	private void OnPageLeft()
	{
		StopMicrophoneTest();
		StopVoicePreview();
		CancelShortcutRecording();
		ParkConnectorDraft();
	}

	private async Task RefreshLinksThenRender()
	{
		await host.RefreshLinksAsync();
		dq.TryEnqueue(delegate
		{
			if (page == SettingsWindow.Page.General)
			{
				Render();
			}
		});
	}
}
