using System;
using System.Numerics;
using HeyClicky.App.Design;
using HeyClicky.App.Interop;
using HeyClicky.App.Shell;
using HeyClicky.App.UI;
using Microsoft.UI.Composition;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Hosting;
using Windows.Foundation;

namespace HeyClicky.App.Billing;

public sealed class PaywallWindow : OverlayWindow
{
	private sealed record CompareMotion(double Target, bool Shrinking, DispatcherQueueTimer Timer);

	private sealed record StepMotion(Grid Holder, UIElement NextCard, UIElement NextPart, UIElement? OldCard, UIElement? OldPart, DispatcherQueueTimer Timer);

	private enum Placement
	{
		Centered,
		KeepingTop,
		KeepingCenter
	}

	public const double CompareMotionSeconds = 0.28;

	private static readonly Vector2 CompareCurveFrom = new Vector2(0.25f, 0.1f);

	private static readonly Vector2 CompareCurveTo = new Vector2(0.25f, 1f);

	private CompareMotion? compareMotion;

	private const double ShadowMargin = 32.0;

	private readonly Grid stage;

	private readonly Border chrome;

	private readonly ShadowLayer shadow;

	private readonly Grid dottedGround;

	private readonly Border edgeTagHost = new Border
	{
		IsHitTestVisible = false,
		HorizontalAlignment = HorizontalAlignment.Right,
		VerticalAlignment = VerticalAlignment.Top
	};

	private readonly ScrollViewer scroller;

	private UIElement? card;

	private double requestedCardWidth;

	private double cardWidth;

	private Displays.Monitor monitor;

	private int generation;

	private PaywallPalette? groundPalette;

	private static readonly SwiftSpring StepSpring = new SwiftSpring(0.38, 0.86);

	private StepMotion? stepMotion;

	private double shownHeight;

	private double roomHeight;

	private double cardInset;

	private bool hasCardRegion;

	private DispatcherQueueTimer? regionRetry;

	public bool IsShowing { get; private set; }

	public UIElement? Card => card;

	private void StartCompareMotion(double from, double to, bool shrinking)
	{
		Compositor compositor = Ui.Compositor;
		double num = (Anim.ReduceMotion ? 0.12 : 0.28);
		CompositionEasingFunction easingFunction = (Anim.ReduceMotion ? compositor.CreateCubicBezierEasingFunction(new Vector2(0f, 0f), new Vector2(0.58f, 1f)) : compositor.CreateCubicBezierEasingFunction(CompareCurveFrom, CompareCurveTo));
		double num2 = Math.Max(from, to);
		CompositionPropertySet motion = compositor.CreatePropertySet();
		motion.InsertScalar("H", (float)from);
		motion.InsertScalar("W", (float)cardWidth);
		motion.InsertScalar("Big", (float)num2);
		ElementCompositionPreview.GetElementVisual(chrome).Clip = Clip();
		ElementCompositionPreview.GetElementVisual(dottedGround).Clip = Clip();
		shadow.CenterPoint = new Vector3((float)(cardWidth / 2.0), 0f, 0f);
		ExpressionAnimation expressionAnimation = compositor.CreateExpressionAnimation("Vector3(1, m.H / m.Big, 1)");
		expressionAnimation.SetReferenceParameter("m", motion);
		expressionAnimation.Target = "Scale";
		shadow.StartAnimation(expressionAnimation);
		ScalarKeyFrameAnimation scalarKeyFrameAnimation = compositor.CreateScalarKeyFrameAnimation();
		scalarKeyFrameAnimation.InsertKeyFrame(1f, (float)to, easingFunction);
		scalarKeyFrameAnimation.Duration = TimeSpan.FromSeconds(num);
		motion.StartAnimation("H", scalarKeyFrameAnimation);
		DispatcherQueueTimer dispatcherQueueTimer = base.DispatcherQueue.CreateTimer().Rooted();
		dispatcherQueueTimer.Interval = TimeSpan.FromSeconds(num + 0.02);
		dispatcherQueueTimer.IsRepeating = false;
		compareMotion = new CompareMotion(to, shrinking, dispatcherQueueTimer);
		dispatcherQueueTimer.Tick += delegate
		{
			FinishCompareMotion();
		};
		dispatcherQueueTimer.Start();
		CompositionClip Clip()
		{
			CompositionRoundedRectangleGeometry compositionRoundedRectangleGeometry = compositor.CreateRoundedRectangleGeometry();
			compositionRoundedRectangleGeometry.CornerRadius = new Vector2(18f);
			ExpressionAnimation expressionAnimation2 = compositor.CreateExpressionAnimation("Vector2(m.W, m.H)");
			expressionAnimation2.SetReferenceParameter("m", motion);
			compositionRoundedRectangleGeometry.StartAnimation("Size", expressionAnimation2);
			return compositor.CreateGeometricClip(compositionRoundedRectangleGeometry);
		}
	}

	private void FinishCompareMotion()
	{
		CompareMotion compareMotion = this.compareMotion;
		if ((object)compareMotion != null)
		{
			this.compareMotion = null;
			compareMotion.Timer.Stop();
			TimerRoots.Release(compareMotion.Timer);
			ElementCompositionPreview.GetElementVisual(chrome).Clip = null;
			ElementCompositionPreview.GetElementVisual(dottedGround).Clip = null;
			Anim.Stop(shadow, "Scale");
			shadow.Scale = Vector3.One;
			if (compareMotion.Shrinking && IsShowing)
			{
				shadow.Height = compareMotion.Target;
				chrome.Height = compareMotion.Target;
				shownHeight = compareMotion.Target;
				PlaceForHeight(compareMotion.Target, Placement.KeepingTop);
				LeaveRoom(compareMotion.Target);
			}
		}
	}

	public PaywallWindow(bool excludeFromCapture)
		: base("HeyClicky", excludeFromCapture)
	{
		stage = new Grid
		{
			Margin = new Thickness(32.0),
			HorizontalAlignment = HorizontalAlignment.Left,
			VerticalAlignment = VerticalAlignment.Top
		};
		shadow = new ShadowLayer(18.0, DS.Black(0.45), 16.0, 10.0);
		chrome = new Border
		{
			CornerRadius = new CornerRadius(18.0),
			BorderThickness = new Thickness(0.5),
			Padding = new Thickness(28.0, 26.0, 28.0, 26.0)
		};
		scroller = new ScrollViewer
		{
			HorizontalScrollMode = ScrollMode.Disabled,
			HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
			VerticalScrollMode = ScrollMode.Enabled,
			VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
			IsTabStop = false
		};
		dottedGround = new Grid
		{
			CornerRadius = new CornerRadius(18.0),
			IsHitTestVisible = false,
			Visibility = Visibility.Collapsed
		};
		stage.Children.Add(shadow);
		stage.Children.Add(dottedGround);
		stage.Children.Add(chrome.FollowsAppLanguage());
		stage.Children.Add(edgeTagHost);
		base.Root.Children.Add(stage);
		MoveByBackground(chrome);
	}

	public void Present(UIElement card, double width, PaywallPalette palette, bool dotted = true)
	{
		FinishStepMotion();
		FinishCompareMotion();
		generation++;
		requestedCardWidth = width - 16.0;
		SetLook(dotted, palette);
		base.Root.RequestedTheme = ((!palette.IsDark) ? ElementTheme.Light : ElementTheme.Dark);
		this.card = card;
		ShowEdgeTag(card);
		scroller.Content = null;
		chrome.Child = card;
		monitor = Displays.UnderCursor();
		bool num = (object)base.Root.XamlRoot == null;
		Fit();
		bool isShowing = IsShowing;
		IsShowing = true;
		Anim.Stop(base.Root, "Opacity");
		base.Root.Opacity = 1.0;
		ShowNoActivate();
		Vector3 vector = new Vector3((float)(cardWidth / 2.0), (float)(MeasuredHeight() / 2.0), 0f);
		SwiftSpring spring = new SwiftSpring(0.35, 0.82);
		int num2;
		if (isShowing)
		{
			num2 = ((stage.Opacity < 1.0) ? 1 : 0);
			if (num2 == 0)
			{
				goto IL_0138;
			}
		}
		else
		{
			num2 = 1;
		}
		stage.CenterPoint = vector;
		goto IL_0138;
		IL_0138:
		if (num2 != 0 && !Anim.Instant)
		{
			stage.Opacity = 0.0;
			Anim.ScaleUpFrom(stage, 0.94f, spring, vector);
		}
		else
		{
			Anim.ScaleSpring(stage, 1f, spring, vector);
		}
		Anim.OpacitySpring(stage, 1f, spring);
		if (num)
		{
			RefitWhenLoaded();
		}
	}

	private void RefitWhenLoaded()
	{
		int shownGeneration = generation;
		chrome.Loaded += OnLoaded;
		void OnLoaded(object sender, RoutedEventArgs e)
		{
			chrome.Loaded -= OnLoaded;
			if (generation == shownGeneration && IsShowing && (object)stepMotion == null)
			{
				FitAndPlace(Placement.KeepingCenter);
				stage.CenterPoint = new Vector3((float)(cardWidth / 2.0), (float)(shownHeight / 2.0), 0f);
			}
		}
	}

	public void SetLook(bool dotted, PaywallPalette palette)
	{
		if (!(groundPalette == palette) || dottedGround.Visibility != Visibility.Visible)
		{
			groundPalette = palette;
			dottedGround.Background = Ui.Brush(palette.PaywallWindowSurface);
			dottedGround.Children.Clear();
			dottedGround.Children.Add(new ClickyDotGrid(palette.PaywallDots, 18.0));
			dottedGround.Visibility = Visibility.Visible;
			chrome.Background = Ui.Transparent;
			chrome.BorderBrush = Ui.Brush(palette.PaywallWindowBorder);
			chrome.BorderThickness = new Thickness(0.5);
		}
	}

	private void ShowEdgeTag(UIElement? shownCard)
	{
		edgeTagHost.Child = (shownCard as IWindowEdgeTag)?.WindowEdgeTag;
	}

	private double MeasuredHeight()
	{
		chrome.Height = double.NaN;
		chrome.Measure(new Size(cardWidth, double.PositiveInfinity));
		return Math.Ceiling(chrome.DesiredSize.Height);
	}

	public void Fit()
	{
		FitAndPlace(Placement.Centered);
	}

	public void FitKeepingTop()
	{
		FitAndPlace(base.IsShown ? Placement.KeepingTop : Placement.Centered);
	}

	public void Replace(UIElement nextCard, double width)
	{
		if (IsShowing)
		{
			FinishStepMotion();
			FinishCompareMotion();
			requestedCardWidth = width - 16.0;
			card = nextCard;
			ShowEdgeTag(nextCard);
			scroller.Content = null;
			chrome.Child = nextCard;
			FitAndPlace(Placement.KeepingCenter);
		}
	}

	public void FitKeepingCenter()
	{
		FitAndPlace(base.IsShown ? Placement.KeepingCenter : Placement.Centered);
	}

	public void ReplaceAnimated(UIElement nextCard, double width, bool crossFade, bool scales = true)
	{
		if (!IsShowing || (object)card == null || chrome.Child != card || Anim.Instant || Anim.ReduceMotion || Math.Abs(width - 16.0 - requestedCardWidth) > 0.5)
		{
			Replace(nextCard, width);
			return;
		}
		FinishStepMotion();
		FinishCompareMotion();
		UIElement uIElement = card;
		double num = ((shownHeight > 0.0) ? shownHeight : chrome.ActualHeight);
		double num2 = PaywallFit.MaxCardHeight((double)monitor.Work.Height / monitor.Scale, 32.0);
		chrome.Child = null;
		card = nextCard;
		ShowEdgeTag(nextCard);
		if (nextCard is IScrollableCard scrollableCard)
		{
			scrollableCard.ScrollBody.SetMaxHeight(null);
		}
		chrome.Child = nextCard;
		double num3 = MeasuredHeight();
		bool flag = Math.Abs(num3 - num) >= 1.0;
		if (num3 > num2 || num > num2)
		{
			FitAndPlace(Placement.KeepingCenter);
			return;
		}
		if (!crossFade && !flag)
		{
			SettleInRoom(num3);
			return;
		}
		chrome.Child = null;
		Grid grid = new Grid();
		if (crossFade)
		{
			uIElement.IsHitTestVisible = false;
			grid.Children.Add(uIElement);
		}
		grid.Children.Add(nextCard);
		chrome.Child = grid;
		double num4 = Math.Max(roomHeight, Math.Max(num, num3));
		bool num5 = num4 > roomHeight + 0.5;
		if (num5 || num3 > num)
		{
			ClearCardRegion();
		}
		if (num5)
		{
			PlaceForHeight(num4, Placement.KeepingCenter);
			roomHeight = num4;
		}
		cardInset = 0.0;
		stage.Margin = new Thickness(32.0);
		chrome.Height = num4;
		shadow.Height = num4;
		Compositor compositor = Ui.Compositor;
		CompositionPropertySet compositionPropertySet = compositor.CreatePropertySet();
		compositionPropertySet.InsertScalar("H", (float)num);
		compositionPropertySet.InsertScalar("Big", (float)num4);
		compositionPropertySet.InsertScalar("W", (float)cardWidth);
		CompositionRoundedRectangleGeometry compositionRoundedRectangleGeometry = compositor.CreateRoundedRectangleGeometry();
		compositionRoundedRectangleGeometry.CornerRadius = new Vector2(18f);
		Bind(compositionRoundedRectangleGeometry, "Offset", "Vector2(0, (m.Big - m.H) / 2)", compositionPropertySet);
		Bind(compositionRoundedRectangleGeometry, "Size", "Vector2(m.W, m.H)", compositionPropertySet);
		ElementCompositionPreview.GetElementVisual(chrome).Clip = compositor.CreateGeometricClip(compositionRoundedRectangleGeometry);
		if (dottedGround.Visibility == Visibility.Visible)
		{
			CompositionRoundedRectangleGeometry compositionRoundedRectangleGeometry2 = compositor.CreateRoundedRectangleGeometry();
			compositionRoundedRectangleGeometry2.CornerRadius = new Vector2(18f);
			Bind(compositionRoundedRectangleGeometry2, "Offset", "Vector2(0, (m.Big - m.H) / 2)", compositionPropertySet);
			Bind(compositionRoundedRectangleGeometry2, "Size", "Vector2(m.W, m.H)", compositionPropertySet);
			ElementCompositionPreview.GetElementVisual(dottedGround).Clip = compositor.CreateGeometricClip(compositionRoundedRectangleGeometry2);
		}
		shadow.CenterPoint = new Vector3((float)(cardWidth / 2.0), (float)(num4 / 2.0), 0f);
		shadow.StartAnimation(Expression("Vector3(1, m.H / m.Big, 1)", "Scale", compositionPropertySet));
		grid.StartAnimation(Expression("Vector3(0, (m.Big - m.H) / 2, 0)", "Translation", compositionPropertySet));
		compositionPropertySet.StartAnimation("H", StepSpring.Scalar(compositor, (float)num3));
		UIElement uIElement2 = nextCard;
		UIElement uIElement3 = uIElement;
		if (crossFade && nextCard is IStepCard stepCard && uIElement is IStepCard stepCard2)
		{
			uIElement2 = stepCard.Body;
			uIElement3 = stepCard2.Body;
			stepCard2.Header.Opacity = 0.0;
		}
		if (crossFade)
		{
			Anim.Opacity(uIElement3, 0f, 0.16, Easing.EaseOut(compositor));
			SpringVector3NaturalMotionAnimation springVector3NaturalMotionAnimation = StepSpring.Vector3(compositor, new Vector3(0f, -8f, 0f));
			springVector3NaturalMotionAnimation.Target = "Translation";
			uIElement3.StartAnimation(springVector3NaturalMotionAnimation);
			uIElement2.Opacity = 0.0;
			uIElement2.Translation = new Vector3(0f, 12f, 0f);
			Anim.OpacitySpring(uIElement2, 1f, StepSpring);
			SpringVector3NaturalMotionAnimation springVector3NaturalMotionAnimation2 = StepSpring.Vector3(compositor, Vector3.Zero);
			springVector3NaturalMotionAnimation2.Target = "Translation";
			uIElement2.StartAnimation(springVector3NaturalMotionAnimation2);
			if (scales && uIElement2 is FrameworkElement frameworkElement)
			{
				Anim.ScaleUpFrom(frameworkElement, 0.985f, StepSpring, new Vector3((float)(frameworkElement.DesiredSize.Width / 2.0), (float)(frameworkElement.DesiredSize.Height / 2.0), 0f));
			}
		}
		DispatcherQueueTimer dispatcherQueueTimer = base.DispatcherQueue.CreateTimer().Rooted();
		dispatcherQueueTimer.Interval = StepSpring.SettleTime + TimeSpan.FromMilliseconds(40L, 0L);
		dispatcherQueueTimer.IsRepeating = false;
		stepMotion = (crossFade ? new StepMotion(grid, nextCard, uIElement2, uIElement, uIElement3, dispatcherQueueTimer) : new StepMotion(grid, nextCard, nextCard, null, null, dispatcherQueueTimer));
		dispatcherQueueTimer.Tick += delegate
		{
			FinishStepMotion();
		};
		dispatcherQueueTimer.Start();
	}

	private void FinishStepMotion()
	{
		StepMotion stepMotion = this.stepMotion;
		if ((object)stepMotion == null)
		{
			return;
		}
		this.stepMotion = null;
		stepMotion.Timer.Stop();
		ElementCompositionPreview.GetElementVisual(chrome).Clip = null;
		ElementCompositionPreview.GetElementVisual(dottedGround).Clip = null;
		Anim.Stop(shadow, "Scale");
		shadow.Scale = Vector3.One;
		Anim.Stop(stepMotion.Holder, "Translation");
		stepMotion.Holder.Translation = Vector3.Zero;
		UIElement oldCard = stepMotion.OldCard;
		if ((object)oldCard != null)
		{
			UIElement oldPart = stepMotion.OldPart;
			if ((object)oldPart != null)
			{
				Anim.Stop(oldPart, "Opacity");
				Anim.Stop(oldPart, "Translation");
				oldPart.Opacity = 1.0;
				oldPart.Translation = Vector3.Zero;
				if (oldCard is IStepCard stepCard)
				{
					stepCard.Header.Opacity = 1.0;
				}
				oldCard.IsHitTestVisible = true;
			}
		}
		string[] array = new string[3] { "Opacity", "Translation", "Scale" };
		foreach (string target in array)
		{
			Anim.Stop(stepMotion.NextPart, target);
		}
		stepMotion.NextPart.Opacity = 1.0;
		stepMotion.NextPart.Translation = Vector3.Zero;
		stepMotion.NextPart.Scale = Vector3.One;
		stepMotion.Holder.Children.Clear();
		chrome.Child = null;
		chrome.Child = stepMotion.NextCard;
		double num = MeasuredHeight();
		double num2 = PaywallFit.MaxCardHeight((double)monitor.Work.Height / monitor.Scale, 32.0);
		if (num > roomHeight + 0.5 || num > num2)
		{
			FitAndPlace(Placement.KeepingCenter);
		}
		else
		{
			SettleInRoom(num);
		}
	}

	private void SettleInRoom(double height)
	{
		chrome.Height = height;
		shadow.Height = height;
		shownHeight = height;
		cardInset = Math.Max(0.0, (roomHeight - height) / 2.0);
		stage.Margin = new Thickness(32.0, 32.0 + cardInset, 32.0, 32.0);
		UpdateCardRegion();
	}

	private void LeaveRoom(double height)
	{
		roomHeight = height;
		cardInset = 0.0;
		stage.Margin = new Thickness(32.0);
		ClearCardRegion();
	}

	private void UpdateCardRegion()
	{
		if (cardInset < 0.5)
		{
			ClearCardRegion();
		}
		else if (Native.IsPrimaryButtonDown())
		{
			if ((object)regionRetry == null)
			{
				regionRetry = base.DispatcherQueue.CreateTimer().Rooted();
				regionRetry.Interval = TimeSpan.FromMilliseconds(80L, 0L);
				regionRetry.IsRepeating = false;
				regionRetry.Tick += delegate
				{
					if (IsShowing && (object)stepMotion == null)
					{
						UpdateCardRegion();
					}
				};
			}
			regionRetry.Start();
		}
		else
		{
			double scale = monitor.Scale;
			int num = (int)Math.Floor(cardInset * scale);
			int num2 = (int)Math.Ceiling((cardInset + shownHeight + 64.0) * scale);
			SetRegionPx(0, num, (int)Math.Ceiling((cardWidth + 64.0) * scale), num2 - num);
			hasCardRegion = true;
		}
	}

	private void ClearCardRegion()
	{
		regionRetry?.Stop();
		if (hasCardRegion)
		{
			hasCardRegion = false;
			ClearRegion();
		}
	}

	private static void Bind(CompositionObject target, string property, string expression, CompositionPropertySet motion)
	{
		ExpressionAnimation expressionAnimation = Ui.Compositor.CreateExpressionAnimation(expression);
		expressionAnimation.SetReferenceParameter("m", motion);
		target.StartAnimation(property, expressionAnimation);
	}

	private static ExpressionAnimation Expression(string expression, string target, CompositionPropertySet motion)
	{
		ExpressionAnimation expressionAnimation = Ui.Compositor.CreateExpressionAnimation(expression);
		expressionAnimation.SetReferenceParameter("m", motion);
		expressionAnimation.Target = target;
		return expressionAnimation;
	}

	private void FitAndPlace(Placement placement)
	{
		FinishStepMotion();
		FinishCompareMotion();
		double num = shownHeight;
		bool flag = placement == Placement.KeepingTop && base.IsShown && IsShowing && num > 0.0 && !Anim.Instant && Math.Abs(PaywallFit.CardWidth(requestedCardWidth, (double)monitor.Work.Width / monitor.Scale, 32.0) - cardWidth) < 0.5;
		double workWidthDip = (double)monitor.Work.Width / monitor.Scale;
		double num2 = (double)monitor.Work.Height / monitor.Scale;
		cardWidth = PaywallFit.CardWidth(requestedCardWidth, workWidthDip, 32.0);
		chrome.Width = cardWidth;
		shadow.Width = cardWidth;
		double num3 = PaywallFit.MaxCardHeight(num2, 32.0);
		if (placement == Placement.KeepingTop && base.IsShown)
		{
			int num4 = base.RectPx.Y;
			if (OverlayWindow.Offscreen)
			{
				num4 -= -24000;
			}
			double num5 = (double)(num4 - monitor.Work.Top) / monitor.Scale + 32.0 + cardInset;
			num3 = Math.Min(num3, Math.Max(320.0, num2 - num5 - 32.0));
		}
		double num6;
		if (card is IScrollableCard scrollableCard)
		{
			SetScrolling(scrolls: false);
			scrollableCard.ScrollBody.SetMaxHeight(null);
			num6 = MeasuredHeight();
			if (num6 > num3)
			{
				double num7 = num6 - scrollableCard.ScrollBody.MeasuredHeight;
				scrollableCard.ScrollBody.SetMaxHeight(Math.Max(160.0, num3 - num7));
				num6 = MeasuredHeight();
			}
			SetScrolling(num6 > num3);
		}
		else
		{
			num6 = MeasuredHeight();
			SetScrolling(num6 > num3);
		}
		double num8 = Math.Min(num6, num3);
		if (flag && num8 < num - 0.5)
		{
			shadow.Height = num;
			chrome.Height = num;
			StartCompareMotion(num, num8, shrinking: true);
			return;
		}
		shadow.Height = num8;
		chrome.Height = num8;
		shownHeight = num8;
		PlaceForHeight(num8, placement);
		LeaveRoom(num8);
		if (flag && num8 > num + 0.5)
		{
			StartCompareMotion(num, num8, shrinking: false);
		}
	}

	private void PlaceForHeight(double height, Placement placement)
	{
		double num = cardWidth + 64.0;
		double num2 = height + 64.0;
		int num3 = (int)Math.Round(num * monitor.Scale);
		int num4 = (int)Math.Round(num2 * monitor.Scale);
		int x;
		int y;
		if ((uint)(placement - 1) > 1u)
		{
			(x, y) = PaywallFit.Origin(monitor.Bounds.Left, monitor.Bounds.Top, monitor.Bounds.Width, monitor.Bounds.Height, monitor.Work.Left, monitor.Work.Top, monitor.Work.Right, monitor.Work.Bottom, num3, num4);
		}
		else
		{
			int num5;
			int num7;
			int num6;
			int num8;
			(num5, num6, num7, num8) = base.RectPx;
			if (OverlayWindow.Offscreen)
			{
				num5 -= -24000;
				num6 -= -24000;
			}
			int num9 = (int)Math.Round(cardInset * monitor.Scale);
			num6 += num9;
			num8 -= num9 * 2;
			if (placement == Placement.KeepingCenter)
			{
				num5 += (num7 - num3) / 2;
				num6 += (num8 - num4) / 2;
			}
			(x, y) = PaywallFit.OriginKeepingTop(num5, num6, monitor.Work.Left, monitor.Work.Top, monitor.Work.Right, monitor.Work.Bottom, num3, num4);
		}
		PlacePx(x, y, num3, num4);
	}

	private void SetScrolling(bool scrolls)
	{
		if ((object)card != null && !(scrolls ? (chrome.Child == scroller) : (chrome.Child == card)))
		{
			chrome.Child = null;
			scroller.Content = null;
			if (scrolls)
			{
				scroller.Content = card;
				chrome.Child = scroller;
			}
			else
			{
				chrome.Child = card;
			}
		}
	}

	public void Dismiss()
	{
		if (!IsShowing)
		{
			return;
		}
		FinishStepMotion();
		FinishCompareMotion();
		IsShowing = false;
		int dismissGeneration = ++generation;
		CubicBezierEasingFunction easing = Easing.EaseOut(Ui.Compositor);
		Anim.Opacity(stage, 0f, 0.4, easing);
		Anim.Scale(stage, 0.96f, 0.4, easing, new Vector3((float)(cardWidth / 2.0), (float)(chrome.ActualHeight / 2.0), 0f));
		Anim.Opacity(base.Root, 0f, 0.45, easing);
		DispatcherQueueTimer dispatcherQueueTimer = base.DispatcherQueue.CreateTimer().Rooted();
		dispatcherQueueTimer.Interval = TimeSpan.FromSeconds(Anim.Instant ? 0.0 : 0.48);
		dispatcherQueueTimer.IsRepeating = false;
		dispatcherQueueTimer.Tick += delegate
		{
			if (generation == dismissGeneration && !IsShowing)
			{
				chrome.Child = null;
				scroller.Content = null;
				card = null;
				HideWindow();
				Anim.Stop(base.Root, "Opacity");
				base.Root.Opacity = 1.0;
			}
		};
		dispatcherQueueTimer.Start();
	}
}
