using System;
using System.Numerics;
using HeyClicky.App.Design;
using HeyClicky.App.Home;
using Microsoft.UI;
using Windows.UI.Composition;

namespace HeyClicky.App.Notch;

public sealed class NotchSystemShape
{
	private readonly Compositor c;

	private readonly CompositionSpriteShape sliverBorder;

	private readonly CompositionLinearGradientBrush paneBrush;

	public CompositionPropertySet Props { get; }

	public ContainerVisual Root { get; }

	public CompositionRoundedRectangleGeometry ClipGeometry { get; }

	public float Hairline { get; private set; } = 0.5f;

	public event Action<float>? HairlineChanged;

	public NotchSystemShape(Compositor compositor, double envelopeWidth)
	{
		c = compositor;
		Props = c.CreatePropertySet();
		Props.InsertScalar("Width", 60f);
		Props.InsertScalar("Height", 8f);
		Props.InsertScalar("Radius", 4f);
		Props.InsertScalar("Gap", 4f);
		Props.InsertScalar("Sliver", 1f);
		Props.InsertScalar("EnvW", (float)envelopeWidth);
		Props.InsertScalar("Px", 0.5f);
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
		paneBrush.StartPoint = NotchSilhouette.PaneRampStart;
		paneBrush.EndPoint = NotchSilhouette.PaneRampEnd;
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
		sliverBorder.StrokeThickness = 0.5f;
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

	public void BindHairline(CompositionRoundedRectangleGeometry geometry)
	{
		Bind(geometry, "Offset", "Vector2((p.EnvW - p.Width) / 2 + p.Px / 2, p.Gap + p.Px / 2)");
		Bind(geometry, "Size", "Vector2(p.Width - p.Px, p.Height - p.Px)");
		Bind(geometry, "CornerRadius", "Vector2((Min(p.Width, p.Height) - p.Px) / 2, (Min(p.Width, p.Height) - p.Px) / 2)");
	}

	public void SetHairline(float hairline)
	{
		Hairline = hairline;
		Props.InsertScalar("Px", hairline);
		sliverBorder.StrokeThickness = hairline;
		this.HairlineChanged?.Invoke(hairline);
	}

	public void Play(string knob, SpringMove move)
	{
		Props.StartAnimation(knob, move.Animation(c));
	}

	public void SetPane(float target, double seconds)
	{
		ScalarKeyFrameAnimation scalarKeyFrameAnimation = c.CreateScalarKeyFrameAnimation();
		scalarKeyFrameAnimation.InsertKeyFrame(1f, target, c.CreateCubicBezierEasingFunction(new Vector2(0f, 0f), new Vector2(0.58f, 1f)));
		scalarKeyFrameAnimation.Duration = TimeSpan.FromSeconds(Math.Max(0.001, seconds));
		Props.StartAnimation("Pane", scalarKeyFrameAnimation);
	}

	public void SetPaneBlackHeight(double blackHeight)
	{
		(paneBrush.StartPoint, paneBrush.EndPoint) = NotchSilhouette.PaneRamp(blackHeight);
	}

	private void Bind(CompositionObject target, string property, string expression)
	{
		ExpressionAnimation expressionAnimation = c.CreateExpressionAnimation(expression);
		expressionAnimation.SetReferenceParameter("p", Props);
		target.StartAnimation(property, expressionAnimation);
	}
}
