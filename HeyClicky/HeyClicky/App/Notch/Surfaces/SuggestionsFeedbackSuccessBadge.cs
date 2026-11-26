using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using HeyClicky.App.Design;
using HeyClicky.App.UI;
using Microsoft.Graphics.Canvas;
using Microsoft.Graphics.Canvas.Geometry;
using Microsoft.UI.Composition;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Automation.Peers;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Hosting;
using Windows.UI;

namespace HeyClicky.App.Notch.Surfaces;

public sealed class SuggestionsFeedbackSuccessBadge : Grid
{
	public enum Glyph
	{
		Star,
		Chat
	}

	public const double PopDelay = 0.55;

	private const float Size = 44f;

	private const float Inner = 42f;

	private const float Frame = 60f;

	private static readonly Color Paper = Color.FromArgb(byte.MaxValue, 211, 240, 220);

	private static readonly Color Ink = Color.FromArgb(byte.MaxValue, 29, 90, 51);

	private static readonly Color Ring = Color.FromArgb(byte.MaxValue, 112, 194, 140);

	public SuggestionsFeedbackSuccessBadge(Glyph glyph, bool animates)
	{
		base.Width = (base.Height = 60.0);
		base.IsHitTestVisible = false;
		AutomationProperties.SetAccessibilityView(this, AccessibilityView.Raw);
		bool flag = animates && !Anim.Instant && !Anim.ReduceMotion;
		Compositor compositor = Ui.Compositor;
		ContainerVisual containerVisual = compositor.CreateContainerVisual();
		containerVisual.Size = new Vector2(60f);
		float num2 = 58f;
		CompositionPathGeometry compositionPathGeometry = compositor.CreatePathGeometry(PenRing(num2));
		CompositionSpriteShape compositionSpriteShape = compositor.CreateSpriteShape(compositionPathGeometry);
		compositionSpriteShape.StrokeBrush = compositor.CreateColorBrush(Ring);
		compositionSpriteShape.StrokeThickness = 2.3f;
		compositionSpriteShape.StrokeStartCap = (compositionSpriteShape.StrokeEndCap = CompositionStrokeCap.Round);
		compositionSpriteShape.StrokeLineJoin = CompositionStrokeLineJoin.Round;
		ShapeVisual shapeVisual = compositor.CreateShapeVisual();
		shapeVisual.Size = new Vector2(num2);
		shapeVisual.Offset = new Vector3((60f - num2) / 2f, (60f - num2) / 2f, 0f);
		shapeVisual.Shapes.Add(compositionSpriteShape);
		containerVisual.Children.InsertAtTop(shapeVisual);
		List<(ShapeVisual, Vector3)> list = new List<(ShapeVisual, Vector3)>();
		for (int i = 0; i < 6; i++)
		{
			double num3 = (double)i / 6.0 * 2.0 * Math.PI + 0.4;
			CompositionEllipseGeometry compositionEllipseGeometry = compositor.CreateEllipseGeometry();
			compositionEllipseGeometry.Center = new Vector2(2f);
			compositionEllipseGeometry.Radius = new Vector2(2f);
			CompositionSpriteShape compositionSpriteShape2 = compositor.CreateSpriteShape(compositionEllipseGeometry);
			compositionSpriteShape2.FillBrush = compositor.CreateColorBrush((i % 2 == 0) ? Ring : Paper);
			ShapeVisual shapeVisual2 = compositor.CreateShapeVisual();
			shapeVisual2.Size = new Vector2(4f);
			shapeVisual2.Shapes.Add(compositionSpriteShape2);
			Vector3 vector = new Vector3(28f, 28f, 0f);
			Vector3 vector2 = new Vector3((float)Math.Cos(num3) * 44f * 0.85f, (float)Math.Sin(num3) * 44f * 0.85f, 0f);
			shapeVisual2.Offset = (flag ? vector : (vector + vector2));
			shapeVisual2.Opacity = 0f;
			containerVisual.Children.InsertAtTop(shapeVisual2);
			list.Add((shapeVisual2, vector + vector2));
		}
		ShapeVisual shapeVisual3 = compositor.CreateShapeVisual();
		shapeVisual3.Size = new Vector2(42f);
		shapeVisual3.Offset = new Vector3(9f, 9f, 0f);
		shapeVisual3.CenterPoint = new Vector3(21f, 21f, 0f);
		shapeVisual3.RotationAngleInDegrees = -4f;
		CompositionPath path = HandCutCircle(42f);
		CompositionSpriteShape compositionSpriteShape3 = compositor.CreateSpriteShape(compositor.CreatePathGeometry(path));
		compositionSpriteShape3.FillBrush = compositor.CreateColorBrush(Paper);
		shapeVisual3.Shapes.Add(compositionSpriteShape3);
		CompositionSpriteShape compositionSpriteShape4 = compositor.CreateSpriteShape(compositor.CreatePathGeometry(HandCutCircle(42f)));
		compositionSpriteShape4.StrokeBrush = compositor.CreateColorBrush(Color.FromArgb((byte)Math.Round(140.25), Ink.R, Ink.G, Ink.B));
		compositionSpriteShape4.StrokeThickness = 1.1f;
		compositionSpriteShape4.StrokeLineJoin = CompositionStrokeLineJoin.Round;
		shapeVisual3.Shapes.Add(compositionSpriteShape4);
		CompositionPathGeometry compositionPathGeometry2 = compositor.CreatePathGeometry(GlyphPath(glyph));
		CompositionSpriteShape compositionSpriteShape5 = compositor.CreateSpriteShape(compositionPathGeometry2);
		compositionSpriteShape5.StrokeBrush = compositor.CreateColorBrush(Ink);
		compositionSpriteShape5.StrokeThickness = 2.2f;
		compositionSpriteShape5.StrokeStartCap = (compositionSpriteShape5.StrokeEndCap = CompositionStrokeCap.Round);
		compositionSpriteShape5.StrokeLineJoin = CompositionStrokeLineJoin.Round;
		float value = 0.875f;
		compositionSpriteShape5.CenterPoint = new Vector2(12f, 12f);
		compositionSpriteShape5.Scale = new Vector2(value);
		compositionSpriteShape5.Offset = new Vector2(9f, 9f);
		shapeVisual3.Shapes.Add(compositionSpriteShape5);
		containerVisual.Children.InsertAtTop(shapeVisual3);
		ElementCompositionPreview.SetElementChildVisual(this, containerVisual);
		if (!flag)
		{
			compositionPathGeometry.TrimEnd = 1f;
			compositionPathGeometry2.TrimEnd = 1f;
			shapeVisual3.Scale = Vector3.One;
			shapeVisual3.Opacity = 1f;
			return;
		}
		compositionPathGeometry.TrimEnd = 0f;
		compositionPathGeometry2.TrimEnd = 0f;
		shapeVisual3.Scale = new Vector3(0.72f, 0.72f, 1f);
		shapeVisual3.Opacity = 0.35f;
		CubicBezierEasingFunction easingFunction = compositor.CreateCubicBezierEasingFunction(new Vector2(0.42f, 0f), new Vector2(0.58f, 1f));
		CubicBezierEasingFunction easingFunction2 = Easing.EaseOut(compositor);
		ScalarKeyFrameAnimation scalarKeyFrameAnimation = compositor.CreateScalarKeyFrameAnimation();
		scalarKeyFrameAnimation.InsertKeyFrame(1f, 1f, easingFunction);
		scalarKeyFrameAnimation.Duration = TimeSpan.FromSeconds(0.55);
		compositionPathGeometry.StartAnimation("TrimEnd", scalarKeyFrameAnimation);
		SwiftSpring swiftSpring = new SwiftSpring(0.34, 0.55);
		SpringVector3NaturalMotionAnimation springVector3NaturalMotionAnimation = swiftSpring.Vector3(compositor, Vector3.One);
		springVector3NaturalMotionAnimation.DelayTime = TimeSpan.FromSeconds(0.55);
		shapeVisual3.StartAnimation("Scale", springVector3NaturalMotionAnimation);
		SpringScalarNaturalMotionAnimation springScalarNaturalMotionAnimation = swiftSpring.Scalar(compositor, 1f);
		springScalarNaturalMotionAnimation.DelayTime = TimeSpan.FromSeconds(0.55);
		shapeVisual3.StartAnimation("Opacity", springScalarNaturalMotionAnimation);
		ScalarKeyFrameAnimation scalarKeyFrameAnimation2 = compositor.CreateScalarKeyFrameAnimation();
		scalarKeyFrameAnimation2.InsertKeyFrame(1f, 1f, easingFunction2);
		scalarKeyFrameAnimation2.Duration = TimeSpan.FromSeconds(0.45);
		scalarKeyFrameAnimation2.DelayTime = TimeSpan.FromSeconds(0.63);
		compositionPathGeometry2.StartAnimation("TrimEnd", scalarKeyFrameAnimation2);
		foreach (var item3 in list)
		{
			ShapeVisual item = item3.Item1;
			Vector3 item2 = item3.Item2;
			ScalarKeyFrameAnimation scalarKeyFrameAnimation3 = compositor.CreateScalarKeyFrameAnimation();
			scalarKeyFrameAnimation3.InsertKeyFrame(0f, 1f);
			scalarKeyFrameAnimation3.InsertKeyFrame(1f, 0f, easingFunction2);
			scalarKeyFrameAnimation3.Duration = TimeSpan.FromSeconds(0.55);
			scalarKeyFrameAnimation3.DelayTime = TimeSpan.FromSeconds(0.5900000000000001);
			scalarKeyFrameAnimation3.DelayBehavior = AnimationDelayBehavior.SetInitialValueAfterDelay;
			item.StartAnimation("Opacity", scalarKeyFrameAnimation3);
			Vector3KeyFrameAnimation vector3KeyFrameAnimation = compositor.CreateVector3KeyFrameAnimation();
			vector3KeyFrameAnimation.InsertKeyFrame(1f, item2, easingFunction2);
			vector3KeyFrameAnimation.Duration = TimeSpan.FromSeconds(0.55);
			vector3KeyFrameAnimation.DelayTime = TimeSpan.FromSeconds(0.5900000000000001);
			item.StartAnimation("Offset", vector3KeyFrameAnimation);
		}
	}

	private static CanvasPathBuilder Builder()
	{
		return new CanvasPathBuilder(CanvasDevice.GetSharedDevice());
	}

	private static CompositionPath Done(CanvasPathBuilder builder)
	{
		return new CompositionPath(CanvasGeometry.CreatePath(builder));
	}

	private static CompositionPath HandCutCircle(float span)
	{
		double[] wobble = new double[7] { 0.0, 0.035, -0.02, 0.03, -0.03, 0.02, -0.015 };
		double center = span / 2f;
		double radius = span / 2f;
		Vector2[] array = wobble.Select(delegate(double w, int index)
		{
			double num2 = (double)index / (double)wobble.Length * 2.0 * Math.PI - Math.PI / 2.0;
			double num3 = radius * (1.0 + w);
			return new Vector2((float)(center + num3 * Math.Cos(num2)), (float)(center + num3 * Math.Sin(num2)));
		}).ToArray();
		CanvasPathBuilder canvasPathBuilder = Builder();
		canvasPathBuilder.BeginFigure(Mid(array[^1], array[0]));
		for (int num = 0; num < array.Length; num++)
		{
			canvasPathBuilder.AddQuadraticBezier(array[num], Mid(array[num], array[(num + 1) % array.Length]));
		}
		canvasPathBuilder.EndFigure(CanvasFigureLoop.Closed);
		return Done(canvasPathBuilder);
		static Vector2 Mid(Vector2 a, Vector2 b)
		{
			return (a + b) / 2f;
		}
	}

	private static CompositionPath PenRing(float span)
	{
		double num = span / 2f;
		double num2 = span / 2f - 2f;
		double num3 = -1.9207963267948966;
		double num4 = 6.663185307179586;
		CanvasPathBuilder canvasPathBuilder = Builder();
		for (int i = 0; i <= 72; i++)
		{
			double num5 = (double)i / 72.0;
			double num6 = num3 + num4 * num5;
			double num7 = 0.035 * Math.Sin(3.0 * num6 + 0.8) + 0.02 * Math.Sin(5.0 * num6 + 2.1);
			double num8 = num2 * (0.97 + num7 + 0.06 * num5);
			Vector2 vector = new Vector2((float)(num + Math.Cos(num6) * num8), (float)(num + Math.Sin(num6) * num8));
			if (i == 0)
			{
				canvasPathBuilder.BeginFigure(vector);
			}
			else
			{
				canvasPathBuilder.AddLine(vector);
			}
		}
		canvasPathBuilder.EndFigure(CanvasFigureLoop.Open);
		return Done(canvasPathBuilder);
	}

	private static CompositionPath GlyphPath(Glyph glyph)
	{
		Vector2[] array = ((glyph != Glyph.Star) ? new Vector2[5]
		{
			new Vector2(4f, 5f),
			new Vector2(20f, 5f),
			new Vector2(20f, 16f),
			new Vector2(9f, 16f),
			new Vector2(4f, 20f)
		} : new Vector2[10]
		{
			new Vector2(12f, 3f),
			new Vector2(14.6f, 8.6f),
			new Vector2(20.6f, 9.3f),
			new Vector2(16.1f, 13.4f),
			new Vector2(17.3f, 19.4f),
			new Vector2(12f, 16.4f),
			new Vector2(6.7f, 19.4f),
			new Vector2(7.9f, 13.4f),
			new Vector2(3.4f, 9.3f),
			new Vector2(9.4f, 8.6f)
		});
		CanvasPathBuilder canvasPathBuilder = Builder();
		canvasPathBuilder.BeginFigure(array[0]);
		for (int i = 1; i < array.Length; i++)
		{
			canvasPathBuilder.AddLine(array[i]);
		}
		canvasPathBuilder.EndFigure(CanvasFigureLoop.Closed);
		return Done(canvasPathBuilder);
	}
}
