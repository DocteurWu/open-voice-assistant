using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Threading.Tasks;
using HeyClicky.App.Design;
using HeyClicky.App.Interop;
using HeyClicky.App.Services;
using HeyClicky.App.Settings;
using HeyClicky.App.Shell;
using HeyClicky.App.UI;
using HeyClicky.Contracts;
using HeyClicky.Core.Onboarding;
using HeyClicky.Core.Telemetry;
using HeyClicky.Core.Voice;
using Microsoft.UI;
using Microsoft.UI.Composition;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Hosting;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Microsoft.UI.Xaml.Shapes;
using Windows.Foundation;
using Windows.System;
using Windows.UI;

namespace HeyClicky.App.Onboarding;

public sealed class IntroWindow
{
	public enum Step
	{
		PickLanguage,
		PickVoiceLanguage,
		WhatIsClicky,
		WhereHeardAbout,
		OpenClicky,
		Hatched
	}

	public readonly record struct Point2(double X, double Y);

	private static class SolidFill
	{
		public static readonly Color Rest = DS.Hex(2961723u);

		public static readonly Color Hover = DS.Hex(3751239u);

		public static readonly Color Field = DS.Hex(2830137u);
	}

	private enum CompositionEasingFunctionKind
	{
		InOut,
		In
	}

	private readonly AppServices s;

	private readonly IAppActions actions;

	private readonly PanelWindow window;

	private readonly IntroStageLayout layout = new IntroStageLayout();

	private readonly Microsoft.UI.Dispatching.DispatcherQueue dq;

	private Step step = Step.WhatIsClicky;

	private string? pickedChannel;

	private bool otherPicked;

	private Color pickedColor = DS.Colors.CursorBlue;

	private double grownHeight;

	private bool? lastSignedIn;

	private FrameworkElement? hatchGlyphHost;

	private static readonly SwiftSpring StepSpring = new SwiftSpring(0.38, 0.86);

	private const double ContentWidth = 392.0;

	private bool didShowLanguageStep;

	private const bool ShowsVoiceLanguageStep = true;

	private const bool ShowsAppLanguageStep = false;

	private TextBlock? titleText;

	private TextBlock? subtitleText;

	private FrameworkElement? footerHost;

	private FrameworkElement? welcomeMark;

	private long lastShake;

	private static readonly (string label, string? logo, string? glyph)[] Channels = new(string, string, string)[14]
	{
		("Instagram Ad", "instagram-logo", null),
		("Instagram", "instagram-logo", null),
		("YouTube Ad", "youtube-logo", null),
		("YouTube", "youtube-logo", null),
		("TikTok", "tiktok-logo", null),
		("X Ad", "x-logo-tinted", null),
		("X", "x-logo-tinted", null),
		("LinkedIn", "linkedin-logo", null),
		("Reddit", "reddit-logo", null),
		("ChatGPT", "chatgpt-logo-tinted", null),
		("Claude", "claude-logo", null),
		("Google", "google-logo", null),
		("A friend", null, "\ue716"),
		("Other", null, "\ue712")
	};

	private TextBox? otherBox;

	private string? pickedAppLanguage;

	private IReadOnlyList<string> suggestedAppLanguages = Array.Empty<string>();

	private StackPanel? appLanguageRows;

	private const double ScrollBarGutter = 16.0;

	private const double AppLanguageRowHeight = 40.0;

	private const double AppLanguageRowSpacing = 6.0;

	private const double LanguageListEdgeInset = 4.0;

	private const double LanguageListMaxWidth = 392.0;

	private const double AppLanguageLabelHeight = 24.0;

	private string? pickedVoiceLanguage;

	private string? defaultVoiceLanguage;

	private string voiceLanguageSearch = "";

	private StackPanel? voiceLanguageRows;

	private Grid? hatchGlow;

	private FrameworkElement? hatchMark;

	private IntroHatchMorphMark? hatchMorph;

	private int hatchGeneration;

	public PanelWindow Window => window;

	public PreSignInIntroViewModel? Vm { get; init; }

	public Step CurrentStep => step;

	public Step FirstStep
	{
		get
		{
			if (!s.Auth.IsSignedIn)
			{
				return Step.WhatIsClicky;
			}
			return StepAfterWelcome;
		}
	}

	private Step StepAfterWelcome
	{
		get
		{
			if (Vm == null)
			{
				return Step.WhereHeardAbout;
			}
			didShowLanguageStep = true;
			string text = VoiceCatalog.SystemLanguageCodes(AppLanguageStartup.SystemLanguageTags()).FirstOrDefault();
			pickedVoiceLanguage = ((text == "en") ? null : text);
			defaultVoiceLanguage = pickedVoiceLanguage;
			voiceLanguageSearch = "";
			return Step.PickVoiceLanguage;
		}
	}

	public bool IsShowing => Native.IsWindowVisible(window.Hwnd);

	private Step? Previous => step switch
	{
		Step.WhereHeardAbout => didShowLanguageStep ? Step.PickVoiceLanguage : Step.WhatIsClicky, 
		Step.PickLanguage => Step.WhatIsClicky, 
		Step.OpenClicky => Step.WhereHeardAbout, 
		Step.PickVoiceLanguage => Step.WhatIsClicky, 
		_ => null, 
	};

	public bool IsLanguageStepPreview { get; set; }

	public event Action<Point2>? FlightRequested;

	public event Action? ReducedMotionHandOff;

	public event Action? Finished;

	public void OnSignedInChanged(bool signedIn)
	{
		bool flag = lastSignedIn != signedIn;
		lastSignedIn = signedIn;
		if (signedIn && flag && IsShowing)
		{
			window.BringToFrontRecentered();
			ClickyAnalytics.TrackPreSignInIntroAttentionRequested(AnalyticsName(this.step));
			Log.Info("intro", "signed in: intro brought to front and re-centered");
		}
		if (this.step == Step.WhatIsClicky && signedIn)
		{
			Go(StepAfterWelcome);
			return;
		}
		Step step = this.step;
		if ((step == Step.WhatIsClicky || step == Step.Hatched) ? true : false)
		{
			Render(animate: false);
		}
	}

	private void OnSignInErrorChanged()
	{
		if (step == Step.WhatIsClicky && !s.Auth.IsSignedIn)
		{
			Render(animate: false);
			if (IsShowing && s.Auth.LastSignInErrorMessage != null)
			{
				window.BringToFrontRecentered();
			}
		}
	}

	public IntroWindow(AppServices services, IAppActions actions, bool excludeFromCapture)
	{
		s = services;
		this.actions = actions;
		dq = Microsoft.UI.Dispatching.DispatcherQueue.GetForCurrentThread();
		lastSignedIn = s.Auth.IsSignedIn;
		window = new PanelWindow("HeyClicky", excludeFromCapture, showInTaskbar: true);
		layout.Margin = new Thickness(24.0);
		layout.Width = 392.0;
		layout.MinimumHeight = 232.0;
		window.Panel.Children.Add(layout);
		layout.SizeChanged += delegate
		{
			Grow();
		};
		s.Auth.Changed += delegate
		{
			dq.TryEnqueue(delegate
			{
				OnSignedInChanged(s.Auth.IsSignedIn);
			});
		};
		s.Auth.SignInErrorChanged += delegate
		{
			dq.TryEnqueue(OnSignInErrorChanged);
		};
		window.Panel.PointerEntered += delegate
		{
			if (step == Step.WhatIsClicky)
			{
				Shake();
			}
		};
		window.SetPanelSize(440.0, 280.0);
		Render(animate: false);
	}

	public void StartOnFirstStep()
	{
		step = FirstStep;
		Render(animate: false);
	}

	public void Show(Step at = Step.WhatIsClicky)
	{
		step = at;
		Render(animate: false);
		window.ShowCentered();
		ClickyAnalytics.TrackPreSignInIntroStepViewed(AnalyticsName(at));
	}

	public static string AnalyticsName(Step st)
	{
		return st switch
		{
			Step.WhatIsClicky => "what_is_clicky", 
			Step.WhereHeardAbout => "where_heard_about", 
			Step.PickLanguage => "pick_language", 
			Step.PickVoiceLanguage => "pick_voice_language", 
			Step.OpenClicky => "open_clicky", 
			_ => "hatched", 
		};
	}

	private void TrackButton(string action, string? value = null)
	{
		ClickyAnalytics.TrackPreSignInIntroButtonTapped(AnalyticsName(step), action, value);
	}

	public void Hide()
	{
		window.HideWindow();
	}

	private void Grow()
	{
		layout.Measure(new Size(392.0, double.PositiveInfinity));
		double num = Math.Max(grownHeight, layout.DesiredSize.Height);
		if (num > grownHeight + 0.5)
		{
			grownHeight = num;
			window.SetPanelSize(440.0, num);
			if (IsShowing && Native.GetWindowRectPublic(window.Hwnd, out var rc))
			{
				Log.Info("intro", $"grew to {num:0} pt on {AnalyticsName(step)}: re-centered at {rc.Left},{rc.Top} {rc.Right - rc.Left}x{rc.Bottom - rc.Top} px");
			}
		}
	}

	public void Go(Step next)
	{
		if (next != step)
		{
			if (IsLanguageStep(step) && !IsLanguageStep(next))
			{
				grownHeight = 0.0;
				window.SetPanelSize(440.0, 280.0);
			}
			step = next;
			ClickyAnalytics.TrackPreSignInIntroStepViewed(AnalyticsName(next));
			Render(animate: true);
			if (next == Step.Hatched)
			{
				RunHatchTimeline();
			}
		}
		static bool IsLanguageStep(Step st)
		{
			if ((uint)st <= 1u)
			{
				return true;
			}
			return false;
		}
	}

	private void Render(bool animate)
	{
		(string, string) tuple = Copy();
		string item = tuple.Item1;
		string item2 = tuple.Item2;
		FrameworkElement header = Header(item, item2);
		FrameworkElement body = Body();
		FrameworkElement frameworkElement = Footer();
		bool hasFooter = (object)frameworkElement != null;
		_ = layout.Body;
		layout.SetParts(header, body, frameworkElement, hasFooter, step == Step.PickVoiceLanguage);
		footerHost = frameworkElement;
		if (step == Step.Hatched)
		{
			titleText.Opacity = 0.0;
			subtitleText.Opacity = 0.0;
			if ((object)frameworkElement != null)
			{
				frameworkElement.Opacity = 0.0;
			}
		}
		if (animate)
		{
			body.Opacity = 0.0;
			body.Translation = new Vector3(0f, 12f, 0f);
			body.Scale = new Vector3(0.985f, 0.985f, 1f);
			body.SizeChanged += delegate
			{
				body.CenterPoint = new Vector3((float)body.ActualWidth / 2f, (float)body.ActualHeight / 2f, 0f);
			};
			Anim.OpacitySpring(body, 1f, StepSpring);
			Anim.TranslationSpring(body, Vector3.Zero, StepSpring);
			Anim.ScaleSpring(body, 1f, StepSpring);
		}
	}

	private (string, string) Copy()
	{
		return step switch
		{
			Step.WhatIsClicky => (Strings.App.WelcomeToHeyclicky, Strings.App.ATinyAiBuddy), 
			Step.WhereHeardAbout => (Strings.App.HowdYouFindThis, Strings.App.WereATinyTeam), 
			Step.PickLanguage => (Strings.App.ChooseYourLanguage, Strings.App.YouCanChangeThis), 
			Step.PickVoiceLanguage => (Strings.Onboarding.ChooseTheLanguageYou, Strings.Onboarding.ThisIsTheLanguage), 
			Step.OpenClicky => (Strings.App.PickAColor, Strings.App.ClickOneToBring), 
			_ => (Strings.Common.Hi(FirstName() ?? "friend"), Strings.Common.ImHeyclicky), 
		};
	}

	private string? FirstName()
	{
		UserProfile user = s.Auth.User;
		if ((object)user == null)
		{
			return null;
		}
		string text = null;
		if (!string.IsNullOrWhiteSpace(user.DisplayName))
		{
			text = user.DisplayName.Trim().Split(' ')[0];
		}
		else if (!string.IsNullOrEmpty(user.Email))
		{
			string text2 = user.Email.Split('@')[0];
			string text3 = text2.Split((ReadOnlySpan<char>)new char[3] { '.', '_', '+' })[0];
			text = ((text3.Length >= 2) ? text3 : text2);
		}
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		ReadOnlySpan<char> readOnlySpan = new ReadOnlySpan<char>(char.ToUpperInvariant(text[0]));
		string text4 = text;
		return string.Concat(readOnlySpan, text4.Substring(1, text4.Length - 1));
	}

	private FrameworkElement Header(string title, string subtitle)
	{
		Grid grid = new Grid
		{
			Height = 28.0,
			Margin = new Thickness(0.0, 0.0, 0.0, 12.0)
		};
		Step? previous = Previous;
		if (previous.HasValue)
		{
			Step prev = previous.GetValueOrDefault();
			Pressable pressable = new Pressable
			{
				HorizontalAlignment = HorizontalAlignment.Left,
				Padding = new Thickness(4.0, 6.0, 4.0, 6.0)
			};
			TextBlock textBlock = Icons.Glyph(Icons.ChevronBack, 10.0, DS.Colors.TextSecondary);
			textBlock.FontWeight = FontWeights.SemiBold;
			pressable.Children.Add(Ui.H(3.0, textBlock, Ui.Medium(Strings.Common.Back, 12.0, DS.Colors.TextSecondary)));
			pressable.WithPressScale();
			pressable.Click += delegate
			{
				Go(prev);
			};
			grid.Children.Add(pressable);
		}
		titleText = Ui.Text(title, 20.0, FontWeights.SemiBold, DS.Colors.TextPrimary, TextAlignment.Center, 0, wrap: true);
		subtitleText = Ui.Text(subtitle, 13.0, FontWeights.Medium, DS.Colors.TextSecondary, TextAlignment.Center, 0, wrap: true);
		subtitleText.LineHeight = 19.29;
		subtitleText.LineStackingStrategy = LineStackingStrategy.BlockLineHeight;
		StackPanel item = new StackPanel
		{
			Spacing = 8.0,
			Margin = new Thickness(0.0, 0.0, 0.0, 22.0),
			Children = 
			{
				(UIElement)titleText,
				(UIElement)subtitleText
			}
		};
		return new StackPanel
		{
			Children = 
			{
				(UIElement)grid,
				(UIElement)item
			}
		};
	}

	private FrameworkElement Body()
	{
		return step switch
		{
			Step.WhatIsClicky => WelcomeGlyph(), 
			Step.WhereHeardAbout => Discovery(), 
			Step.PickLanguage => AppLanguagePicker(), 
			Step.PickVoiceLanguage => VoiceLanguagePicker(), 
			Step.OpenClicky => ColorPicker(), 
			_ => HatchGlyph(), 
		};
	}

	private FrameworkElement? Footer()
	{
		GelButton gelButton = null;
		switch (step)
		{
		case Step.WhatIsClicky:
			if (s.Auth.IsSignedIn)
			{
				gelButton = new GelButton(Strings.Common.Continue, GelAppearance.PrimaryBlue, GelButton.Sizing.Large, 100.0);
				gelButton.Click += ContinueFromWelcome;
			}
			else
			{
				gelButton = new GelButton(Strings.Common.SignInWithGoogle, GelAppearance.PrimaryBlue, GelButton.Sizing.Large, 100.0);
				gelButton.Click += SignInFromWelcome;
			}
			break;
		case Step.WhereHeardAbout:
			if (!otherPicked)
			{
				return null;
			}
			gelButton = new GelButton(Strings.Common.Continue, GelAppearance.PrimaryBlue, GelButton.Sizing.Large, 100.0);
			gelButton.Click += CommitOther;
			break;
		case Step.PickLanguage:
			gelButton = new GelButton(Strings.Common.Continue, GelAppearance.PrimaryBlue, GelButton.Sizing.Large, 100.0);
			gelButton.Click += ContinueAppLanguage;
			break;
		case Step.PickVoiceLanguage:
			gelButton = new GelButton(Strings.Common.Continue, GelAppearance.PrimaryBlue, GelButton.Sizing.Large, 100.0);
			gelButton.Click += ContinueVoiceLanguage;
			break;
		case Step.OpenClicky:
			return null;
		case Step.Hatched:
			gelButton = new GelButton(Strings.App.GiveMeAHome, GelAppearance.PrimaryBlue, GelButton.Sizing.Large, 100.0);
			gelButton.Click += GiveHome;
			break;
		}
		if ((object)gelButton == null)
		{
			return null;
		}
		gelButton.HorizontalAlignment = HorizontalAlignment.Center;
		StackPanel stackPanel = new StackPanel
		{
			Padding = new Thickness(0.0, 22.0, 0.0, 0.0),
			Spacing = 8.0,
			Children = { (UIElement)gelButton }
		};
		if (step == Step.WhatIsClicky && !s.Auth.IsSignedIn)
		{
			string lastSignInErrorMessage = s.Auth.LastSignInErrorMessage;
			if (lastSignInErrorMessage != null)
			{
				TextBlock textBlock = Ui.Text(lastSignInErrorMessage, 12.0, FontWeights.Normal, DS.Hex(16737129u), TextAlignment.Center, 3, wrap: true);
				textBlock.MaxWidth = 320.0;
				stackPanel.Children.Add(textBlock);
			}
		}
		if (step == Step.WhatIsClicky && !s.Auth.IsSignedIn)
		{
			GelButton gelButton2 = DevSignIn.Button(actions, GelButton.Sizing.Compact);
			if ((object)gelButton2 != null)
			{
				stackPanel.Children.Add(gelButton2);
			}
		}
		return stackPanel;
	}

	internal void ContinueFromWelcome()
	{
		TrackButton("continue");
		Go(StepAfterWelcome);
	}

	internal void SignInFromWelcome()
	{
		TrackButton("sign_in_with_google");
		PreSignInIntroViewModel vm = Vm;
		if (vm != null)
		{
			vm.ContinueFromWelcome();
		}
		else
		{
			actions.SignIn();
		}
	}

	private FrameworkElement WelcomeGlyph()
	{
		Color color = DS.Hex(2450411u);
		double num = 41.333333333333336;
		Grid obj = new Grid
		{
			Height = 58.0,
			Width = 120.0,
			HorizontalAlignment = HorizontalAlignment.Center
		};
		BrandMark brandMark = new BrandMark(64.0, Colors.White, 1.15);
		Microsoft.UI.Xaml.Shapes.Path path = BrandMarkSilhouette(64.0, 1.15);
		Grid grid = new Grid
		{
			Width = 64.0,
			Height = num,
			HorizontalAlignment = HorizontalAlignment.Center,
			VerticalAlignment = VerticalAlignment.Center
		};
		grid.Children.Add(path);
		grid.Children.Add(ShapeGlow(path, color, 0.3, 34.0));
		grid.Children.Add(ShapeGlow(path, color, 0.55, 16.0));
		grid.Children.Add(brandMark);
		grid.CenterPoint = new Vector3(32f, (float)num / 2f, 0f);
		obj.Children.Add(grid);
		welcomeMark = grid;
		StartWelcomeBlinks(brandMark);
		return obj;
	}

	private void StartWelcomeBlinks(BrandMark mark)
	{
		Microsoft.UI.Dispatching.DispatcherQueueTimer dispatcherQueueTimer = dq.CreateTimer().Rooted();
		dispatcherQueueTimer.Interval = TimeSpan.FromSeconds(0.5);
		dispatcherQueueTimer.Tick += delegate(Microsoft.UI.Dispatching.DispatcherQueueTimer t, object _)
		{
			if ((object)welcomeMark == null || !mark.IsLoaded || step != Step.WhatIsClicky)
			{
				t.Stop();
			}
			else
			{
				t.Interval = TimeSpan.FromSeconds(3.5);
				mark.BlinkOnce();
			}
		};
		dispatcherQueueTimer.Start();
	}

	private static Microsoft.UI.Xaml.Shapes.Path BrandMarkSilhouette(double markWidth, double strokeWeight)
	{
		double num = markWidth / 48.0;
		double num2 = markWidth * 31.0 / 48.0;
		double num3 = num2 / 31.0;
		PathGeometry pathGeometry = new PathGeometry();
		(double, double)[][] array = new(double, double)[3][]
		{
			new(double, double)[3]
			{
				(9.5, 12.4),
				(14.5, 6.5),
				(24.3, 23.3)
			},
			new(double, double)[3]
			{
				(27.1, 12.4),
				(32.86, 6.5),
				(38.4, 12.4)
			},
			new(double, double)[2]
			{
				(24.3, 23.3),
				(33.4, 23.3)
			}
		};
		foreach ((double, double)[] array2 in array)
		{
			PathFigure pathFigure = new PathFigure
			{
				StartPoint = new Point(array2[0].Item1 * num, array2[0].Item2 * num3),
				IsClosed = false,
				IsFilled = false
			};
			for (int j = 1; j < array2.Length; j++)
			{
				pathFigure.Segments.Add(new LineSegment
				{
					Point = new Point(array2[j].Item1 * num, array2[j].Item2 * num3)
				});
			}
			pathGeometry.Figures.Add(pathFigure);
		}
		Microsoft.UI.Xaml.Shapes.Path obj = new Microsoft.UI.Xaml.Shapes.Path
		{
			FlowDirection = FlowDirection.LeftToRight,
			Data = pathGeometry,
			Width = markWidth,
			Height = num2,
			IsHitTestVisible = false,
			Stroke = Ui.Brush(Colors.White),
			StrokeThickness = markWidth * 3.0 / 48.0 * strokeWeight,
			StrokeStartLineCap = PenLineCap.Round,
			StrokeEndLineCap = PenLineCap.Round,
			StrokeLineJoin = PenLineJoin.Round
		};
		ElementCompositionPreview.GetElementVisual(obj).Opacity = 0f;
		return obj;
	}

	private static Grid ShapeGlow(Shape shape, Color color, double alpha, double swiftRadius)
	{
		Grid obj = new Grid
		{
			Width = shape.Width,
			Height = shape.Height,
			IsHitTestVisible = false,
			HorizontalAlignment = HorizontalAlignment.Center,
			VerticalAlignment = VerticalAlignment.Center
		};
		DropShadow dropShadow = Ui.Compositor.CreateDropShadow();
		dropShadow.Color = color;
		dropShadow.Opacity = (float)alpha;
		dropShadow.BlurRadius = (float)(swiftRadius * 2.0);
		dropShadow.Mask = shape.GetAlphaMask();
		SpriteVisual spriteVisual = Ui.Compositor.CreateSpriteVisual();
		spriteVisual.Size = new Vector2((float)shape.Width, (float)shape.Height);
		spriteVisual.Shadow = dropShadow;
		ElementCompositionPreview.SetElementChildVisual(obj, spriteVisual);
		return obj;
	}

	private void Shake()
	{
		if ((object)welcomeMark != null && !Anim.ReduceMotion && Environment.TickCount64 - lastShake >= 450)
		{
			lastShake = Environment.TickCount64;
			Anim.KeyframesScalar(welcomeMark, "Rotation", new(float, double)[6]
			{
				(0f, 0.04),
				(-12f, 0.07),
				(10f, 0.07),
				(-7f, 0.07),
				(4f, 0.07),
				(0f, 0.07)
			});
		}
	}

	private FrameworkElement Discovery()
	{
		CenteredWrapPanel centeredWrapPanel = new CenteredWrapPanel
		{
			HorizontalSpacing = 8.0,
			VerticalSpacing = 8.0
		};
		(string, string, string)[] channels = Channels;
		for (int i = 0; i < channels.Length; i++)
		{
			var (label, logo, glyph) = channels[i];
			centeredWrapPanel.Children.Add(Chip(label, logo, glyph));
		}
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 14.0,
			Children = { (UIElement)centeredWrapPanel }
		};
		if (otherPicked)
		{
			TextBox box = new TextBox
			{
				TextReadingOrder = TextReadingOrder.DetectFromContent,
				PlaceholderText = Strings.App.WheredYouHearAbout,
				FontSize = 13.0,
				MaxLength = 280,
				MaxWidth = 320.0,
				Padding = new Thickness(14.0, 10.0, 14.0, 10.0),
				CornerRadius = new CornerRadius(12.0),
				HorizontalAlignment = HorizontalAlignment.Stretch,
				Background = Ui.Brush(SolidFill.Field),
				BorderBrush = Ui.Brush(DS.White(0.16)),
				BorderThickness = new Thickness(0.5),
				Foreground = Ui.Brush(DS.Colors.TextPrimary),
				IsTextScaleFactorEnabled = false
			};
			box.Resources["TextControlBorderBrushFocused"] = Ui.Brush(DS.White(0.28));
			box.Resources["TextControlBackgroundFocused"] = Ui.Brush(SolidFill.Field);
			box.Resources["TextControlBackgroundPointerOver"] = Ui.Brush(SolidFill.Field);
			box.Resources["TextControlBorderThemeThicknessFocused"] = new Thickness(0.5);
			box.KeyDown += delegate(object _, KeyRoutedEventArgs e)
			{
				if (e.Key == VirtualKey.Enter)
				{
					CommitOther();
				}
			};
			box.Loaded += delegate
			{
				box.Focus(FocusState.Programmatic);
			};
			otherBox = box;
			stackPanel.Children.Add(box);
		}
		return stackPanel;
	}

	internal void CommitOther()
	{
		string text = otherBox?.Text.Trim() ?? "";
		if (!IsLanguageStepPreview)
		{
			PreSignInIntroViewModel vm = Vm;
			if (vm != null)
			{
				vm.OtherDiscoveryText = otherBox?.Text ?? "";
				vm.CommitOtherDiscoveryChannelAsync();
			}
			else
			{
				s.Settings.DiscoveryChannel = "Other" + ((text.Length == 0) ? "" : (": " + text));
				ClickyAnalytics.TrackDiscoveryChannelSelected("other", (text.Length == 0) ? null : text);
			}
		}
		TrackButton("submit_discovery_channel_other", (text.Length == 0) ? "skipped" : "filled");
		ApplyDefaultOnboardingLook();
		Go(Step.OpenClicky);
	}

	private static async Task PersistDiscovery(PreSignInIntroViewModel vm, string id)
	{
		try
		{
			await vm.PickDiscoveryChannelAsync(id);
		}
		catch (Exception ex)
		{
			Log.Warn("intro", "discovery channel: " + ex.Message);
		}
	}

	private FrameworkElement Chip(string label, string? logo, string? glyph)
	{
		bool picked = pickedChannel == label;
		Pressable p = new Pressable
		{
			CornerRadius = new CornerRadius(100.0),
			Padding = new Thickness(13.0, 9.0, 13.0, 9.0),
			BorderThickness = new Thickness(0.5)
		};
		FrameworkElement frameworkElement;
		if (logo != null)
		{
			frameworkElement = new Image
			{
				FlowDirection = FlowDirection.LeftToRight,
				Source = new SvgImageSource(new Uri(System.IO.Path.Combine(AppContext.BaseDirectory, "Assets", "Logos", (picked ? logo.Replace("-tinted", "") : logo) + ".svg")))
				{
					RasterizePixelWidth = 34.0,
					RasterizePixelHeight = 34.0
				},
				Width = 17.0,
				Height = 17.0,
				Stretch = Stretch.Uniform
			};
		}
		else
		{
			TextBlock textBlock = Icons.Glyph(glyph, 13.0, picked ? DS.Black(0.7) : DS.Colors.TextSecondary);
			textBlock.FontWeight = FontWeights.SemiBold;
			frameworkElement = new Grid
			{
				Width = 17.0,
				Height = 17.0,
				Children = { (UIElement)textBlock }
			};
		}
		TextBlock textBlock2 = Ui.Medium(label switch
		{
			"Instagram Ad" => Strings.Common.InstagramAd, 
			"YouTube Ad" => Strings.Common.YoutubeAd, 
			"X Ad" => Strings.Common.XAd, 
			"A friend" => Strings.Common.AFriend, 
			"Other" => Strings.Common.Other, 
			_ => label, 
		}, 13.0, picked ? DS.Black(0.9) : DS.Colors.TextPrimary);
		p.Children.Add(Ui.H(7.0, frameworkElement, textBlock2));
		Paint(hover: false);
		p.HoverChanged += delegate(bool h)
		{
			Paint(h);
			if (!picked)
			{
				Anim.Scale(p, h ? 1.05f : 1f, 0.14, Easing.EaseOut(Ui.Compositor));
			}
		};
		p.SizeChanged += delegate
		{
			p.CenterPoint = new Vector3((float)p.ActualWidth / 2f, (float)p.ActualHeight / 2f, 0f);
		};
		p.WithPressScale();
		p.Click += delegate
		{
			PickChannel(label);
		};
		return p;
		void Paint(bool hover)
		{
			p.Background = Ui.Brush(picked ? Colors.White : (hover ? SolidFill.Hover : SolidFill.Rest));
			p.BorderBrush = Ui.Brush(picked ? Colors.Transparent : DS.White(hover ? 0.22 : 0.1));
		}
	}

	internal void PickChannel(string label)
	{
		Sounds.Play("skill-up", 0.3);
		pickedChannel = label;
		int num = Array.FindIndex(Channels, ((string label, string logo, string glyph) c) => c.label == label);
		IReadOnlyList<DiscoveryChannelOption> discoveryChannels = OnboardingCatalog.DiscoveryChannels;
		string text = ((num >= 0 && num < discoveryChannels.Count) ? discoveryChannels[num].Id : "other");
		TrackButton("pick_discovery_channel", text);
		if (label == "Other")
		{
			otherPicked = true;
			PreSignInIntroViewModel vm = Vm;
			if (vm != null && !IsLanguageStepPreview)
			{
				vm.PickDiscoveryChannelAsync("other");
			}
			Render(animate: false);
			return;
		}
		otherPicked = false;
		if (!IsLanguageStepPreview)
		{
			PreSignInIntroViewModel vm2 = Vm;
			if (vm2 != null)
			{
				PersistDiscovery(vm2, text);
			}
			else
			{
				s.Settings.DiscoveryChannel = label;
				ClickyAnalytics.TrackDiscoveryChannelSelected(text);
			}
		}
		Render(animate: false);
		After(0.14, delegate
		{
			ApplyDefaultOnboardingLook();
			Go(Step.OpenClicky);
		});
	}

	private FrameworkElement AppLanguagePicker()
	{
		suggestedAppLanguages = AppLanguageCatalog.SuggestedCodes(AppLanguageStartup.SystemLanguageTags(), AppLanguageStartup.DeviceRegion());
		PreSignInIntroViewModel vm = Vm;
		if (vm != null && !vm.NeedsAppLanguage)
		{
			suggestedAppLanguages = new string[1] { Loc.CurrentCode }.Concat(suggestedAppLanguages.Where((string c) => c != Loc.CurrentCode)).ToList();
		}
		if (pickedAppLanguage == null)
		{
			pickedAppLanguage = suggestedAppLanguages.FirstOrDefault() ?? Loc.CurrentCode;
		}
		appLanguageRows = new StackPanel
		{
			Spacing = 6.0,
			Margin = new Thickness(16.0, 4.0, 16.0, 4.0)
		};
		FillAppLanguageRows();
		return WithLanguageListBottomFade(new ScrollViewer
		{
			Content = appLanguageRows,
			Height = AppLanguageListHeight(),
			Margin = new Thickness(-16.0, 0.0, -16.0, 0.0),
			VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
			HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled
		});
	}

	private double AppLanguageListHeight()
	{
		int num = suggestedAppLanguages.Count((string code) => (object)AppLanguageCatalog.Language(code) != null);
		int num2 = AppLanguageCatalog.Languages.Count - num;
		List<double> list = new List<double>();
		double num3 = 30.0;
		int num4 = 0;
		while (num4 < num)
		{
			list.Add(num3 + 20.0);
			num4++;
			num3 += 46.0;
		}
		num3 += 30.0;
		int num5 = 0;
		while (num5 < num2)
		{
			list.Add(num3 + 20.0);
			num5++;
			num3 += 46.0;
		}
		if (list.Count != 0)
		{
			return list.OrderBy((double m) => Math.Abs(m - 264.0)).First();
		}
		return 264.0;
	}

	private void FillAppLanguageRows()
	{
		if ((object)appLanguageRows == null)
		{
			return;
		}
		appLanguageRows.Children.Clear();
		List<AppLanguage> list = suggestedAppLanguages.Select(AppLanguageCatalog.Language).OfType<AppLanguage>().ToList();
		appLanguageRows.Children.Add(AppLanguageSectionLabel(Strings.Onboarding.SuggestedForYou));
		foreach (AppLanguage item in list)
		{
			appLanguageRows.Children.Add(AppLanguageRow(item));
		}
		List<AppLanguage> list2 = AppLanguageCatalog.Languages.Except(list).ToList();
		if (list2.Count == 0)
		{
			return;
		}
		appLanguageRows.Children.Add(AppLanguageSectionLabel(Strings.Onboarding.MoreLanguages));
		foreach (AppLanguage item2 in list2)
		{
			appLanguageRows.Children.Add(AppLanguageRow(item2));
		}
	}

	private static FrameworkElement AppLanguageSectionLabel(string title)
	{
		TextBlock textBlock = Ui.Text(title.ToUpperInvariant(), 10.0, FontWeights.SemiBold, DS.Colors.TextTertiary);
		textBlock.Margin = new Thickness(4.0, 10.0, 4.0, 2.0);
		textBlock.Height = 12.0;
		textBlock.VerticalAlignment = VerticalAlignment.Bottom;
		return textBlock;
	}

	private static FrameworkElement WithLanguageListBottomFade(ScrollViewer list)
	{
		Thickness margin = list.Margin;
		FrameworkElement frameworkElement = OnboardingPanelGround.WithBottomFade(WithoutOwnMargin(list), list.Height);
		frameworkElement.Margin = margin;
		return frameworkElement;
	}

	private static ScrollViewer WithoutOwnMargin(ScrollViewer list)
	{
		list.Margin = new Thickness(0.0);
		return list;
	}

	private FrameworkElement AppLanguageRow(AppLanguage language)
	{
		return LanguageRow(language.Native, null, pickedAppLanguage == language.Code, delegate
		{
			PickAppLanguage(language.Code);
		});
	}

	private FrameworkElement LanguageRow(string title, string? subtitle, bool picked, Action onPick)
	{
		Pressable row = new Pressable
		{
			CornerRadius = new CornerRadius(12.0),
			Padding = new Thickness(14.0, 0.0, 14.0, 0.0),
			Height = 40.0,
			BorderThickness = new Thickness(0.5)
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
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		TextBlock textBlock = Ui.Text(title, 15.0, FontWeights.SemiBold, picked ? DS.Black(0.9) : DS.Colors.TextPrimary);
		textBlock.VerticalAlignment = VerticalAlignment.Center;
		grid.Children.Add(textBlock);
		if (subtitle != null && subtitle != title)
		{
			TextBlock textBlock2 = Ui.Text(subtitle, 12.0, FontWeights.Normal, picked ? DS.Black(0.55) : DS.Colors.TextTertiary);
			textBlock2.VerticalAlignment = VerticalAlignment.Center;
			Grid.SetColumn(textBlock2, 1);
			grid.Children.Add(textBlock2);
		}
		if (picked)
		{
			TextBlock textBlock3 = Icons.Glyph("\ue73e", 12.0, DS.Black(0.85));
			textBlock3.FontWeight = FontWeights.Bold;
			textBlock3.VerticalAlignment = VerticalAlignment.Center;
			Grid.SetColumn(textBlock3, 2);
			grid.Children.Add(textBlock3);
		}
		row.Children.Add(grid);
		Paint(hover: false);
		row.HoverChanged += Paint;
		row.Click += onPick;
		AutomationProperties.SetName(row, title);
		if (picked)
		{
			AutomationProperties.SetItemStatus(row, Strings.Notch.Selected);
		}
		return row;
		void Paint(bool hover)
		{
			row.Background = Ui.Brush(picked ? Colors.White : (hover ? SolidFill.Hover : SolidFill.Rest));
			row.BorderBrush = Ui.Brush(picked ? Colors.Transparent : DS.White(hover ? 0.22 : 0.1));
		}
	}

	internal void PickAppLanguage(string code)
	{
		pickedAppLanguage = code;
		Sounds.Play("skill-up", 0.3);
		TrackButton("pick_app_language", code);
		FillAppLanguageRows();
	}

	internal void ContinueAppLanguage()
	{
		string text = pickedAppLanguage ?? Loc.CurrentCode;
		TrackButton("continue_app_language", text);
		if (IsLanguageStepPreview)
		{
			Vm?.ChangeAppLanguage(text);
		}
		else
		{
			Vm?.PickAppLanguage(text);
		}
		if (text != Loc.CurrentCode && Vm != null)
		{
			AppLanguageStartup.SwitchTo(text);
		}
		pickedVoiceLanguage = ((text == "en") ? null : AppLanguageCatalog.Language(text)?.Voice);
		defaultVoiceLanguage = pickedVoiceLanguage;
		voiceLanguageSearch = "";
		Go(Step.PickVoiceLanguage);
	}

	internal void ContinueVoiceLanguage()
	{
		TrackButton("continue_voice_language", pickedVoiceLanguage ?? "auto_detect");
		List<string> list = (from l in SuggestedVoiceLanguages()
			select l.Code).ToList();
		int num2;
		if (pickedVoiceLanguage != null)
		{
			int num = list.IndexOf(pickedVoiceLanguage);
			num2 = ((num >= 0) ? (num + 1) : (-1));
		}
		else
		{
			num2 = 0;
		}
		int listPosition = num2;
		ClickyAnalytics.TrackOnboardingVoiceLanguageChosen(pickedVoiceLanguage, defaultVoiceLanguage, listPosition, list, IsLanguageStepPreview);
		Vm?.PickVoiceLanguage(pickedVoiceLanguage, IsLanguageStepPreview, AppLanguageStartup.SystemLanguageTags().FirstOrDefault());
		Go(Step.WhereHeardAbout);
	}

	private IReadOnlyList<VoiceLanguage> SuggestedVoiceLanguages()
	{
		IReadOnlyList<string> readOnlyList = ((suggestedAppLanguages.Count > 0) ? suggestedAppLanguages : AppLanguageCatalog.SuggestedCodes(AppLanguageStartup.SystemLanguageTags(), AppLanguageStartup.DeviceRegion()));
		PreSignInIntroViewModel vm = Vm;
		if (vm != null && !vm.NeedsAppLanguage && readOnlyList.FirstOrDefault() != Loc.CurrentCode)
		{
			readOnlyList = new string[1] { Loc.CurrentCode }.Concat(readOnlyList.Where((string c) => c != Loc.CurrentCode)).ToList();
		}
		List<string> second = (from code in new string[1] { pickedAppLanguage ?? Loc.CurrentCode }.Concat(readOnlyList)
			select AppLanguageCatalog.Language(code)?.Voice).OfType<string>().ToList();
		IReadOnlyList<string> second2 = VoiceCatalog.SystemLanguageCodes(AppLanguageStartup.SystemLanguageTags());
		List<string> list = Array.Empty<string>().Concat(second2).Concat(second)
			.Append("en")
			.Distinct()
			.ToList();
		List<string> list2 = list.Where((string c) => c != "en").Take(4).ToList();
		list2.Insert(Math.Min(list.IndexOf("en"), list2.Count), "en");
		return list2.Select(VoiceCatalog.Language).OfType<VoiceLanguage>().ToList();
	}

	private FrameworkElement VoiceLanguagePicker()
	{
		(Grid Box, TextBox Input) tuple = SK.SearchField(Strings.Settings.SearchLanguages(VoiceCatalog.Languages.Count), voiceLanguageSearch, delegate(string text)
		{
			voiceLanguageSearch = text;
			FillVoiceLanguageRows();
		}, magnifier: true, 12.5, DS.Colors.TextTertiary);
		Grid item = tuple.Box;
		TextBox item2 = tuple.Input;
		string[] array = new string[3] { "TextControlBackground", "TextControlBackgroundPointerOver", "TextControlBackgroundFocused" };
		foreach (string key in array)
		{
			item2.Resources[key] = Ui.Brush(SolidFill.Field);
		}
		item2.CornerRadius = new CornerRadius(10.0);
		item2.MinHeight = 32.0;
		item2.Padding = new Thickness(28.0, 7.0, 12.0, 7.0);
		item.Children.Add(new Border
		{
			CornerRadius = new CornerRadius(10.0),
			BorderThickness = new Thickness(0.5),
			BorderBrush = Ui.Brush(DS.White(0.08)),
			IsHitTestVisible = false
		});
		item.MaxWidth = 392.0;
		item.HorizontalAlignment = HorizontalAlignment.Stretch;
		voiceLanguageRows = new StackPanel
		{
			Spacing = 6.0,
			Margin = new Thickness(16.0, 4.0, 16.0, 4.0)
		};
		FillVoiceLanguageRows();
		FrameworkElement item3 = WithLanguageListBottomFade(new ScrollViewer
		{
			Content = voiceLanguageRows,
			Height = VoiceLanguageListHeight(),
			Margin = new Thickness(-16.0, 0.0, -16.0, 0.0),
			VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
			HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled
		});
		return new StackPanel
		{
			Spacing = 10.0,
			Children = 
			{
				(UIElement)item,
				(UIElement)item3
			}
		};
	}

	private double VoiceLanguageListHeight()
	{
		int count = SuggestedVoiceLanguages().Count;
		List<double> list = new List<double>();
		double num = 4.0;
		int num2 = 0;
		while (num2 < 1 + count)
		{
			list.Add(num + 20.0);
			num2++;
			num += 46.0;
		}
		num += 30.0;
		int num3 = 0;
		while (num3 < 8)
		{
			list.Add(num + 20.0);
			num3++;
			num += 46.0;
		}
		return list.OrderBy((double middle) => Math.Abs(middle - 260.0)).First();
	}

	private void FillVoiceLanguageRows()
	{
		if ((object)voiceLanguageRows == null)
		{
			return;
		}
		voiceLanguageRows.Children.Clear();
		bool searching = voiceLanguageSearch.Trim().Length > 0;
		IReadOnlyList<VoiceLanguage> suggested = SuggestedVoiceLanguages();
		if (!searching)
		{
			voiceLanguageRows.Children.Add(LanguageRow(Strings.Settings.AutoDetect, Strings.Onboarding.AnyLanguageYouSpeak, pickedVoiceLanguage == null, delegate
			{
				PickVoiceLanguage(null);
			}));
			foreach (VoiceLanguage item in suggested)
			{
				voiceLanguageRows.Children.Add(VoiceLanguageRow(item));
			}
			voiceLanguageRows.Children.Add(AppLanguageSectionLabel(Strings.Onboarding.MoreLanguages));
		}
		List<VoiceLanguage> list = (from l in VoiceCatalog.PickerList(searching ? voiceLanguageSearch : null)
			where searching || !suggested.Any((VoiceLanguage x) => x.Code == l.Code)
			select l).ToList();
		foreach (VoiceLanguage item2 in list)
		{
			voiceLanguageRows.Children.Add(VoiceLanguageRow(item2));
		}
		if (searching && list.Count == 0)
		{
			TextBlock textBlock = Ui.Text(Strings.Settings.NoLanguagesMatch(voiceLanguageSearch), 12.0, FontWeights.Normal, DS.Colors.TextTertiary);
			textBlock.Margin = new Thickness(4.0, 6.0, 4.0, 6.0);
			voiceLanguageRows.Children.Add(textBlock);
		}
	}

	private FrameworkElement VoiceLanguageRow(VoiceLanguage language)
	{
		return LanguageRow(VoiceCatalog.NativeName(language.Code) ?? language.Name, null, pickedVoiceLanguage == language.Code, delegate
		{
			PickVoiceLanguage(language.Code);
		});
	}

	internal void PickVoiceLanguage(string? code)
	{
		pickedVoiceLanguage = code;
		Sounds.Play("skill-up", 0.3);
		TrackButton("pick_voice_language", code ?? "auto_detect");
		FillVoiceLanguageRows();
	}

	private void ApplyDefaultOnboardingLook()
	{
		if (!IsLanguageStepPreview)
		{
			PreSignInIntroViewModel vm = Vm;
			if (vm != null)
			{
				vm.ApplyDefaultOnboardingLook();
			}
			else
			{
				s.Settings.SquadPack = OnboardingCatalog.DefaultSquadPack.Id;
			}
			StarterCast.Outfit();
		}
	}

	public static FrameworkElement GelCheckmark(double size)
	{
		Grid obj = new Grid
		{
			Width = size,
			Height = size,
			Children = { (UIElement)new GelSurface(GelAppearance.PrimaryBlue, size / 2.0) }
		};
		TextBlock textBlock = Icons.Glyph("\ue73e", size * 0.45, Colors.Black);
		textBlock.FontWeight = FontWeights.Bold;
		obj.Children.Add(textBlock);
		return obj;
	}

	private FrameworkElement ColorPicker()
	{
		StackPanel stackPanel = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Spacing = 20.0,
			HorizontalAlignment = HorizontalAlignment.Center
		};
		List<FrameworkElement> dots = new List<FrameworkElement>();
		(string, Color)[] array = new(string, Color)[4]
		{
			(Strings.Onboarding.Red, DS.Colors.CursorRed),
			(Strings.Onboarding.Blue, DS.Colors.CursorBlue),
			(Strings.Onboarding.Yellow, DS.Colors.CursorYellow),
			(Strings.Onboarding.Green, DS.Colors.CursorGreen)
		};
		for (int i = 0; i < array.Length; i++)
		{
			(string, Color) tuple = array[i];
			string name = tuple.Item1;
			Color color = tuple.Item2;
			Pressable p = new Pressable
			{
				Width = 36.0,
				Height = 36.0,
				ShowsDefaultHover = false
			};
			if (DS.ToHex(color) == DS.ToHex(pickedColor))
			{
				_ = step != Step.OpenClicky;
			}
			else
				_ = 0;
			Ellipse ellipse = new Ellipse
			{
				Width = 26.0,
				Height = 26.0,
				Fill = Ui.Brush(color)
			};
			Grid restGlow = ShapeGlow(ellipse, color, 0.35, 5.0);
			Grid pickedGlow = ShapeGlow(ellipse, color, 0.65, 10.0);
			pickedGlow.Opacity = 0.0;
			p.Children.Add(restGlow);
			p.Children.Add(pickedGlow);
			p.Children.Add(ellipse);
			Ellipse ring = new Ellipse
			{
				Width = 32.0,
				Height = 32.0,
				Stroke = Ui.Brush(DS.White(0.95)),
				StrokeThickness = 1.5,
				Opacity = 0.0
			};
			p.Children.Add(ring);
			p.CenterPoint = new Vector3(18f, 18f, 0f);
			p.WithPressScale();
			p.Click += delegate
			{
				ring.Opacity = 1.0;
				Anim.Opacity(pickedGlow, 1f, 0.16, Easing.Expressive(Ui.Compositor));
				Anim.Opacity(restGlow, 0f, 0.16, Easing.Expressive(Ui.Compositor));
				Anim.Scale(p, 1.1f, 0.16, Easing.Expressive(Ui.Compositor));
				PickColor(name, color);
			};
			AutomationProperties.SetName(p, name);
			p.Opacity = 0.0;
			p.Translation = new Vector3(0f, 10f, 0f);
			p.Scale = new Vector3(0.78f, 0.78f, 1f);
			dots.Add(p);
			stackPanel.Children.Add(p);
		}
		After(Anim.ReduceMotion ? 0.02 : 0.12, delegate
		{
			for (int j = 0; j < dots.Count; j++)
			{
				RevealDot(dots[j], j);
			}
		});
		return stackPanel;
	}

	private static void RevealDot(UIElement d, int index)
	{
		if (Anim.Instant || Anim.ReduceMotion)
		{
			d.Translation = Vector3.Zero;
			d.Scale = Vector3.One;
			Anim.Opacity(d, 1f, 0.12, Easing.EaseOut(Ui.Compositor));
			return;
		}
		Compositor compositor = Ui.Compositor;
		LinearEasingFunction easingFunction = compositor.CreateLinearEasingFunction();
		ScalarKeyFrameAnimation scalarKeyFrameAnimation = compositor.CreateScalarKeyFrameAnimation();
		Vector3KeyFrameAnimation vector3KeyFrameAnimation = compositor.CreateVector3KeyFrameAnimation();
		Vector3KeyFrameAnimation vector3KeyFrameAnimation2 = compositor.CreateVector3KeyFrameAnimation();
		vector3KeyFrameAnimation2.InsertKeyFrame(0f, new Vector3(0.78f, 0.78f, 1f));
		for (int i = 1; i <= 36; i++)
		{
			float num = (float)i / 36f;
			float num2 = (float)Math.Clamp((CubicBezier(0.23, 1.0, 0.32, 1.0, num) - 0.11 * (double)index) / 0.56, 0.0, 1.0);
			scalarKeyFrameAnimation.InsertKeyFrame(num, num2, easingFunction);
			vector3KeyFrameAnimation.InsertKeyFrame(num, new Vector3(0f, (1f - num2) * 10f, 0f), easingFunction);
			float num3 = 0.78f + 0.22f * num2;
			vector3KeyFrameAnimation2.InsertKeyFrame(num, new Vector3(num3, num3, 1f), easingFunction);
		}
		(KeyFrameAnimation, string)[] array = new(KeyFrameAnimation, string)[2]
		{
			(scalarKeyFrameAnimation, "Opacity"),
			(vector3KeyFrameAnimation, "Translation")
		};
		for (int j = 0; j < array.Length; j++)
		{
			(KeyFrameAnimation, string) tuple = array[j];
			KeyFrameAnimation item = tuple.Item1;
			string item2 = tuple.Item2;
			item.Duration = TimeSpan.FromSeconds(0.58);
			item.Target = item2;
			d.StartAnimation(item);
		}
		vector3KeyFrameAnimation2.Duration = TimeSpan.FromSeconds(0.58);
		Anim.GrowFrom(d, vector3KeyFrameAnimation2, Vector3.One);
	}

	private static double CubicBezier(double x1, double y1, double x2, double y2, double x)
	{
		double num = 0.0;
		double num2 = 1.0;
		double num3 = x;
		for (int i = 0; i < 40; i++)
		{
			num3 = (num + num2) / 2.0;
			if (B(x1, x2, num3) < x)
			{
				num = num3;
			}
			else
			{
				num2 = num3;
			}
		}
		return B(y1, y2, num3);
		static double B(double a, double b, double t)
		{
			return 3.0 * a * (1.0 - t) * (1.0 - t) * t + 3.0 * b * (1.0 - t) * t * t + t * t * t;
		}
	}

	internal void PickColor(string name, Color color)
	{
		pickedColor = color;
		PreSignInIntroViewModel vm = Vm;
		if (vm != null)
		{
			vm.PickCursorColorAsync(DS.ToHex(color));
		}
		else
		{
			s.Settings.CursorColorHex = DS.ToHex(color);
		}
		s.Cursor.SetColor(DS.ToHex(color));
		TrackButton("pick_color", name.ToLowerInvariant());
		After(0.12, delegate
		{
			Go(Step.Hatched);
		});
	}

	private FrameworkElement HatchGlyph()
	{
		Grid grid = new Grid
		{
			Width = 96.0,
			Height = 96.0,
			HorizontalAlignment = HorizontalAlignment.Center
		};
		hatchGlow = new Grid
		{
			Width = 104.0,
			Height = 104.0,
			Opacity = 0.0,
			IsHitTestVisible = false,
			HorizontalAlignment = HorizontalAlignment.Center,
			VerticalAlignment = VerticalAlignment.Center,
			Margin = new Thickness(-4.0)
		};
		hatchGlow.Children.Add(new ShadowLayer(52.0, Color.FromArgb((byte)Math.Round(140.25), pickedColor.R, pickedColor.G, pickedColor.B), 26.0, 0.0));
		grid.Children.Add(hatchGlow);
		hatchMorph = new IntroHatchMorphMark(pickedColor, Anim.ReduceMotion);
		Grid grid2 = new Grid
		{
			Width = 96.0,
			Height = 96.0,
			HorizontalAlignment = HorizontalAlignment.Center,
			VerticalAlignment = VerticalAlignment.Center,
			Opacity = 0.0
		};
		grid2.Children.Add(hatchMorph);
		grid2.CenterPoint = new Vector3(48f, 48f, 0f);
		grid2.Scale = new Vector3(0.3f, 0.3f, 1f);
		grid.Children.Add(grid2);
		hatchMark = grid2;
		hatchGlyphHost = grid;
		return grid;
	}

	private void RunHatchTimeline()
	{
		Sounds.Stop("hatching");
		Sounds.Play("hatching", 0.85);
		if ((object)hatchMark == null || (object)hatchGlow == null)
		{
			return;
		}
		int generation = ++hatchGeneration;
		Compositor c = Ui.Compositor;
		if (Anim.ReduceMotion)
		{
			Log.Info("intro", "hatch: reduced motion (a 0.6 s fade)");
			hatchMorph?.BecomeCursor(animated: false);
			hatchMark.Scale = Vector3.One;
			hatchMark.Rotation = 0f;
			Anim.ReducedMotionFade(hatchGlow, 1f, 0.6);
			Anim.ReducedMotionFade(hatchMark, 1f, 0.6);
			At(0.7, delegate
			{
				if ((object)titleText != null)
				{
					Anim.ReducedMotionFade(titleText, 1f, 0.18);
				}
			});
			At(0.73, delegate
			{
				if ((object)subtitleText != null)
				{
					Anim.ReducedMotionFade(subtitleText, 1f, 0.18);
				}
			});
			At(0.76, delegate
			{
				if ((object)footerHost != null)
				{
					Anim.ReducedMotionFade(footerHost, 1f, 0.18);
				}
			});
			return;
		}
		CubicBezierEasingFunction inOut = Easing.EaseInOut(c);
		Anim.Opacity(hatchGlow, 1f, 0.55, Easing.EaseOut(c));
		Anim.Opacity(hatchMark, 1f, 0.3, Easing.EaseOut(c));
		Anim.ScaleSpring(hatchMark, 0.6f, new SwiftSpring(0.55, 0.68));
		Pose(0.75, 0.7f, 7f, 0.3, CompositionEasingFunctionKind.InOut);
		Pose(1.05, 0.8f, -6f, 0.3, CompositionEasingFunctionKind.InOut);
		Pose(1.35, 0.92f, 8f, 0.3, CompositionEasingFunctionKind.InOut);
		Pose(1.65, 1.04f, -5f, 0.3, CompositionEasingFunctionKind.InOut);
		Pose(1.95, 0.9f, -4f, 0.22, CompositionEasingFunctionKind.In);
		At(2.17, delegate
		{
			hatchMorph?.BecomeCursor(animated: true);
			SwiftSpring spring = new SwiftSpring(0.75, 0.7);
			Anim.ScaleSpring(hatchMark, 1f, spring);
			SpringScalarNaturalMotionAnimation springScalarNaturalMotionAnimation = spring.Scalar(c, 0f);
			springScalarNaturalMotionAnimation.Target = "Rotation";
			hatchMark.StartAnimation(springScalarNaturalMotionAnimation);
		});
		CubicBezierEasingFunction reveal = Easing.Expressive(c);
		At(3.22, delegate
		{
			if ((object)titleText != null)
			{
				Anim.Opacity(titleText, 1f, 0.4, reveal);
			}
		});
		At(3.28, delegate
		{
			if ((object)subtitleText != null)
			{
				Anim.Opacity(subtitleText, 1f, 0.4, reveal);
			}
		});
		At(3.34, delegate
		{
			if ((object)footerHost != null)
			{
				Anim.Opacity(footerHost, 1f, 0.4, reveal);
			}
		});
		void At(double seconds, Action action)
		{
			After(seconds, delegate
			{
				if (generation == hatchGeneration && step == Step.Hatched)
				{
					action();
				}
			});
		}
		void Pose(double at, float scale, float deg, double dur, CompositionEasingFunctionKind kind)
		{
			At(at, delegate
			{
				CubicBezierEasingFunction easing = ((kind == CompositionEasingFunctionKind.In) ? c.CreateCubicBezierEasingFunction(new Vector2(0.42f, 0f), Vector2.One) : inOut);
				Anim.Scale(hatchMark, scale, dur, easing);
				Anim.Rotate(hatchMark, deg, dur, easing);
			});
		}
	}

	internal void DemoReplayHatch()
	{
		step = Step.Hatched;
		Render(animate: false);
		RunHatchTimeline();
	}

	internal void DemoHatchPose(double seconds, float scale, float rotation)
	{
		if (step != Step.Hatched)
		{
			step = Step.Hatched;
			Render(animate: false);
		}
		if ((object)hatchMark != null && (object)hatchGlow != null && (object)hatchMorph != null)
		{
			hatchGlow.Opacity = (float)Math.Min(1.0, seconds / 0.55);
			hatchMark.Opacity = (float)Math.Min(1.0, seconds / 0.3);
			hatchMark.Scale = new Vector3(scale, scale, 1f);
			hatchMark.Rotation = rotation;
			hatchMorph.DemoPose(Math.Max(0.0, seconds - 2.17));
			bool flag = seconds >= 3.22;
			if ((object)titleText != null)
			{
				titleText.Opacity = (flag ? 1 : 0);
			}
			if ((object)subtitleText != null)
			{
				subtitleText.Opacity = ((seconds >= 3.28) ? 1 : 0);
			}
			if ((object)footerHost != null)
			{
				footerHost.Opacity = ((seconds >= 3.34) ? 1 : 0);
			}
		}
	}

	public void SettleHatched()
	{
		if ((object)hatchMark != null && (object)hatchGlow != null)
		{
			hatchMorph?.BecomeCursor(animated: false);
			hatchGlow.Opacity = 1.0;
			hatchMark.Opacity = 1.0;
			hatchMark.Scale = Vector3.One;
			hatchMark.Rotation = 0f;
			if ((object)titleText != null)
			{
				titleText.Opacity = 1.0;
			}
			if ((object)subtitleText != null)
			{
				subtitleText.Opacity = 1.0;
			}
			if ((object)footerHost != null)
			{
				footerHost.Opacity = 1.0;
			}
		}
	}

	internal void GiveHome()
	{
		TrackButton("give_clicky_a_home");
		Sounds.Play("clicky-question", 0.95);
		if (Anim.ReduceMotion)
		{
			Anim.Opacity(window.Root, 0f, 1.0, Easing.EaseOut(Ui.Compositor));
			After(0.25, delegate
			{
				this.ReducedMotionHandOff?.Invoke();
			});
			return;
		}
		if ((object)hatchMark != null)
		{
			Anim.KeyframesScalar(hatchMark, "Rotation", new(float, double)[4]
			{
				(0f, 0.04),
				(10f, 0.08),
				(-7f, 0.08),
				(0f, 0.1)
			});
			if (!Anim.Instant)
			{
				Compositor compositor = Ui.Compositor;
				Vector3KeyFrameAnimation vector3KeyFrameAnimation = compositor.CreateVector3KeyFrameAnimation();
				double num = 0.3;
				double num2 = 0.0;
				(float, double)[] array = new(float, double)[4]
				{
					(1f, 0.04),
					(1.18f, 0.1),
					(0.94f, 0.08),
					(1f, 0.08)
				};
				for (int num3 = 0; num3 < array.Length; num3++)
				{
					(float, double) tuple = array[num3];
					float item = tuple.Item1;
					double item2 = tuple.Item2;
					num2 += item2;
					vector3KeyFrameAnimation.InsertKeyFrame((float)(num2 / num), new Vector3(item, item, 1f), Easing.EaseInOut(compositor));
				}
				vector3KeyFrameAnimation.Duration = TimeSpan.FromSeconds(num);
				vector3KeyFrameAnimation.Target = "Scale";
				hatchMark.StartAnimation(vector3KeyFrameAnimation);
			}
		}
		Anim.Opacity(window.Root, 0f, 1.0, Easing.EaseOut(Ui.Compositor), 0.5);
		After(0.32, delegate
		{
			if ((object)hatchGlyphHost != null)
			{
				Point point = hatchGlyphHost.TransformToVisual(null).TransformPoint(new Point(48f, 48f));
				double scale = window.Scale;
				Native.GetWindowRectPublic(window.Hwnd, out var rc);
				this.FlightRequested?.Invoke(new Point2((double)rc.Left + point.X * scale, (double)rc.Top + point.Y * scale));
			}
			if ((object)hatchMark != null)
			{
				Anim.Opacity(hatchMark, 0f, 0.18);
			}
		});
	}

	public void HandOffComplete()
	{
		window.HideWindow();
		window.Root.Opacity = 1.0;
		if (IsLanguageStepPreview)
		{
			IsLanguageStepPreview = false;
			return;
		}
		if (Vm == null)
		{
			s.Settings.HasCompletedIntro = true;
		}
		this.Finished?.Invoke();
	}

	private void After(double seconds, Action a)
	{
		Microsoft.UI.Dispatching.DispatcherQueueTimer dispatcherQueueTimer = dq.CreateTimer().Rooted();
		dispatcherQueueTimer.Interval = TimeSpan.FromSeconds(seconds);
		dispatcherQueueTimer.IsRepeating = false;
		dispatcherQueueTimer.Tick += delegate
		{
			a();
		};
		dispatcherQueueTimer.Start();
	}
}
