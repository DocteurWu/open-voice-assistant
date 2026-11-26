using System;
using System.Collections.Generic;
using System.Numerics;
using HeyClicky.App.Design;
using HeyClicky.App.Home;
using HeyClicky.App.UI;
using Microsoft.UI;
using Microsoft.UI.Composition;

namespace HeyClicky.App.Notch;

public sealed class NotchSilhouette
{
	private readonly Compositor c;

	private readonly float envelopeWidth;

	internal const double SliverBorderAlpha = 0.24;

	private NotchSystemShape? twin;

	private readonly CompositionSpriteShape sliverBorder;

	private readonly CompositionLinearGradientBrush paneBrush;

	private double paneBlackHeight = 36.0;

	internal const string IslandOffset = "Vector2((p.EnvW - p.Width) / 2, p.Gap)";

	internal const string IslandSize = "Vector2(p.Width, p.Height)";

	internal const string IslandCorners = "Vector2(Min(p.Radius, Min(p.Width, p.Height) / 2), Min(p.Radius, Min(p.Width, p.Height) / 2))";

	internal static readonly Vector2 PaneRampStart = new Vector2(0f, 40f);

	internal static readonly Vector2 PaneRampEnd = new Vector2(0f, 96f);

	private float paneTarget;

	public const string OnBar = "p.Sliver * Clamp((16 - p.Height) / 8, 0, 1)";

	internal const string HairlineOffset = "Vector2((p.EnvW - p.Width) / 2 + p.Px / 2, p.Gap + p.Px / 2)";

	internal const string HairlineSize = "Vector2(p.Width - p.Px, p.Height - p.Px)";

	internal const string HairlineCorners = "Vector2((Min(p.Width, p.Height) - p.Px) / 2, (Min(p.Width, p.Height) - p.Px) / 2)";

	private readonly Dictionary<string, SpringValue> knobs = new Dictionary<string, SpringValue>
	{
		["Width"] = new SpringValue(60.0, 0.05),
		["Height"] = new SpringValue(8.0, 0.05),
		["Radius"] = new SpringValue(4.0, 0.05),
		["Gap"] = new SpringValue(4.0, 0.05),
		["Sliver"] = new SpringValue(1.0, 0.001)
	};

	public CompositionPropertySet Props { get; }

	public ContainerVisual Root { get; }

	public CompositionRoundedRectangleGeometry ClipGeometry { get; }

	public float Hairline { get; private set; } = 0.5f;

	public event Action<float>? HairlineChanged;

	public NotchSilhouette(Compositor compositor, double envelopeWidth)
	{
		c = compositor;
		this.envelopeWidth = (float)envelopeWidth;
		Props = c.CreatePropertySet();
		Props.InsertScalar("Width", 60f);
		Props.InsertScalar("Height", 8f);
		Props.InsertScalar("Radius", 4f);
		Props.InsertScalar("Gap", 4f);
		Props.InsertScalar("Sliver", 1f);
		Props.InsertScalar("EnvW", this.envelopeWidth);
		Props.InsertScalar("Px", Hairline);
		Root = c.CreateContainerVisual();
		Root.RelativeSizeAdjustment = Vector2.One;
		ShapeVisual shapeVisual = c.CreateShapeVisual();
		shapeVisual.RelativeSizeAdjustment = Vector2.One;
		CompositionRoundedRectangleGeometry geometry = c.CreateRoundedRectangleGeometry();
		BindIsland(geometry);
		CompositionSpriteShape compositionSpriteShape = c.CreateSpriteShape(geometry);
		compositionSpriteShape.FillBrush = c.CreateColorBrush(Colors.Black);
		shapeVisual.Shapes.Add(compositionSpriteShape);
		Root.Children.InsertAtTop(shapeVisual);
		Props.InsertScalar("Pane", 0f);
		ShapeVisual shapeVisual2 = c.CreateShapeVisual();
		shapeVisual2.RelativeSizeAdjustment = Vector2.One;
		CompositionRoundedRectangleGeometry geometry2 = c.CreateRoundedRectangleGeometry();
		BindIsland(geometry2);
		CompositionSpriteShape compositionSpriteShape2 = c.CreateSpriteShape(geometry2);
		paneBrush = c.CreateLinearGradientBrush();
		paneBrush.MappingMode = CompositionMappingMode.Absolute;
		paneBrush.ExtendMode = CompositionGradientExtendMode.Clamp;
		paneBrush.ColorStops.Add(c.CreateColorGradientStop(0f, Colors.Black));
		paneBrush.ColorStops.Add(c.CreateColorGradientStop(1f, HomeTheme.PaneFill));
		paneBrush.StartPoint = PaneRampStart;
		paneBrush.EndPoint = PaneRampEnd;
		compositionSpriteShape2.FillBrush = paneBrush;
		shapeVisual2.Shapes.Add(compositionSpriteShape2);
		Bind(shapeVisual2, "Opacity", "p.Pane");
		Root.Children.InsertAtTop(shapeVisual2);
		ShapeVisual shapeVisual3 = c.CreateShapeVisual();
		shapeVisual3.RelativeSizeAdjustment = Vector2.One;
		CompositionRoundedRectangleGeometry geometry3 = c.CreateRoundedRectangleGeometry();
		BindHairline(geometry3);
		sliverBorder = c.CreateSpriteShape(geometry3);
		sliverBorder.StrokeBrush = c.CreateColorBrush(DS.White(0.24));
		sliverBorder.StrokeThickness = Hairline;
		shapeVisual3.Shapes.Add(sliverBorder);
		Bind(shapeVisual3, "Opacity", "p.Sliver * Clamp((16 - p.Height) / 8, 0, 1)");
		Root.Children.InsertAtTop(shapeVisual3);
		ClipGeometry = c.CreateRoundedRectangleGeometry();
		BindIsland(ClipGeometry);
	}

	private void BindIsland(CompositionRoundedRectangleGeometry geometry)
	{
		Bind(geometry, "Offset", "Vector2((p.EnvW - p.Width) / 2, p.Gap)");
		Bind(geometry, "Size", "Vector2(p.Width, p.Height)");
		Bind(geometry, "CornerRadius", "Vector2(Min(p.Radius, Min(p.Width, p.Height) / 2), Min(p.Radius, Min(p.Width, p.Height) / 2))");
	}

	public void SetPaneBlackHeight(double blackHeight)
	{
		if (!(Math.Abs(blackHeight - paneBlackHeight) < 0.01))
		{
			paneBlackHeight = blackHeight;
			(paneBrush.StartPoint, paneBrush.EndPoint) = PaneRamp(blackHeight);
			twin?.SetPaneBlackHeight(blackHeight);
		}
	}

	internal static (Vector2 Start, Vector2 End) PaneRamp(double blackHeight)
	{
		return (Start: new Vector2(0f, (float)(4.0 + blackHeight)), End: new Vector2(0f, (float)(4.0 + blackHeight + 56.0)));
	}

	public void SetPane(bool shows, double seconds)
	{
		float num = (shows ? 1f : 0f);
		if (num != paneTarget)
		{
			paneTarget = num;
			if (Anim.Instant || Anim.ReduceMotion)
			{
				seconds = 0.0;
			}
			ScalarKeyFrameAnimation scalarKeyFrameAnimation = c.CreateScalarKeyFrameAnimation();
			scalarKeyFrameAnimation.InsertKeyFrame(1f, num, Easing.EaseOut(c));
			scalarKeyFrameAnimation.Duration = TimeSpan.FromSeconds(Math.Max(0.001, seconds));
			Props.StartAnimation("Pane", scalarKeyFrameAnimation);
			twin?.SetPane(num, seconds);
		}
	}

	public void BindHairline(CompositionRoundedRectangleGeometry geometry)
	{
		Bind(geometry, "Offset", "Vector2((p.EnvW - p.Width) / 2 + p.Px / 2, p.Gap + p.Px / 2)");
		Bind(geometry, "Size", "Vector2(p.Width - p.Px, p.Height - p.Px)");
		Bind(geometry, "CornerRadius", "Vector2((Min(p.Width, p.Height) - p.Px) / 2, (Min(p.Width, p.Height) - p.Px) / 2)");
	}

	public void SetDeviceScale(double scale)
	{
		Hairline = (float)(1.0 / Math.Max(1.0, scale));
		Props.InsertScalar("Px", Hairline);
		sliverBorder.StrokeThickness = Hairline;
		this.HairlineChanged?.Invoke(Hairline);
		twin?.SetHairline(Hairline);
	}

	public void AttachTwin(NotchSystemShape shape)
	{
		twin = shape;
		foreach (var (propertyName, springValue2) in knobs)
		{
			shape.Props.InsertScalar(propertyName, (float)springValue2.Target);
		}
		shape.SetPane(paneTarget, 0.0);
		shape.SetPaneBlackHeight(paneBlackHeight);
		shape.SetHairline(Hairline);
	}

	private void Bind(CompositionObject target, string property, string expression)
	{
		ExpressionAnimation expressionAnimation = c.CreateExpressionAnimation(expression);
		expressionAnimation.SetReferenceParameter("p", Props);
		target.StartAnimation(property, expressionAnimation);
	}

	public void AnimateTo(double width, double height, double radius, double gap, double sliver, SwiftSpring? spring)
	{
		if (Anim.Instant || Anim.ReduceMotion)
		{
			spring = null;
		}
		Go("Width", width);
		Go("Height", height);
		Go("Radius", radius);
		Go("Gap", gap);
		Go("Sliver", sliver);
		void Go(string name, double v)
		{
			SpringMove springMove = knobs[name].Move(v, spring);
			if ((object)springMove != null)
			{
				Props.StartAnimation(name, springMove.Animation(c));
				twin?.Play(name, springMove);
			}
		}
	}
}
