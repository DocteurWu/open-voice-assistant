using System;
using System.Linq;
using System.Numerics;
using HeyClicky.App.UI;
using Microsoft.Graphics.Canvas;
using Microsoft.Graphics.Canvas.Geometry;
using Microsoft.UI.Composition;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Hosting;
using Windows.UI;

namespace HeyClicky.App.Onboarding;

public sealed class IntroHatchMorphMark : Grid
{
	public const float ViewSize = 96f;

	private const float TriangleSide = 44f;

	private const float MarkWidth = 76f;

	public const double MorphDuration = 0.95;

	private const float TriangleCornerRadius = 3.96f;

	private const float MarkLineWidth = 4.75f;

	private const float CursorLineWidth = 7.92f;

	private readonly Compositor c = Ui.Compositor;

	private readonly (CompositionSpriteShape Shape, CompositionPathGeometry Path)[] strokes;

	private readonly CompositionSpriteShape fill;

	private readonly ShapeVisual fillVisual;

	private bool showsCursor;

	public bool ShowsCursor => showsCursor;

	public IntroHatchMorphMark(Color color, bool showsCursor = false)
	{
		this.StaysLeftToRight();
		base.Width = 96.0;
		base.Height = 96.0;
		base.IsHitTestVisible = false;
		this.showsCursor = showsCursor;
		CompositionColorBrush compositionColorBrush = c.CreateColorBrush(color);
		fill = c.CreateSpriteShape(c.CreatePathGeometry(new CompositionPath(RoundedTriangle(TriangleCorners(), 3.96f))));
		fill.FillBrush = compositionColorBrush;
		fill.CenterPoint = Centroid();
		fillVisual = c.CreateShapeVisual();
		fillVisual.Size = new Vector2(96f);
		fillVisual.Shapes.Add(fill);
		ShapeVisual shapeVisual = c.CreateShapeVisual();
		shapeVisual.Size = new Vector2(96f);
		Vector2[][] array = (showsCursor ? CursorPoses() : MarkPoses());
		strokes = new(CompositionSpriteShape, CompositionPathGeometry)[3];
		for (int i = 0; i < 3; i++)
		{
			CompositionPathGeometry compositionPathGeometry = c.CreatePathGeometry(Polyline(array[i]));
			CompositionSpriteShape compositionSpriteShape = c.CreateSpriteShape(compositionPathGeometry);
			compositionSpriteShape.StrokeBrush = compositionColorBrush;
			compositionSpriteShape.StrokeThickness = (showsCursor ? 7.92f : 4.75f);
			CompositionStrokeCap strokeStartCap = (compositionSpriteShape.StrokeEndCap = CompositionStrokeCap.Round);
			compositionSpriteShape.StrokeStartCap = strokeStartCap;
			compositionSpriteShape.StrokeLineJoin = CompositionStrokeLineJoin.Round;
			shapeVisual.Shapes.Add(compositionSpriteShape);
			strokes[i] = (Shape: compositionSpriteShape, Path: compositionPathGeometry);
		}
		ShowFill(showsCursor);
		ContainerVisual containerVisual = c.CreateContainerVisual();
		containerVisual.Size = new Vector2(96f);
		containerVisual.Children.InsertAtTop(fillVisual);
		containerVisual.Children.InsertAtTop(shapeVisual);
		CompositionVisualSurface compositionVisualSurface = c.CreateVisualSurface();
		compositionVisualSurface.SourceVisual = containerVisual;
		compositionVisualSurface.SourceSize = new Vector2(96f);
		ContainerVisual containerVisual2 = c.CreateContainerVisual();
		containerVisual2.Size = new Vector2(96f);
		(float, float)[] array2 = new(float, float)[2]
		{
			(0.35f, 32f),
			(0.55f, 16f)
		};
		for (int j = 0; j < array2.Length; j++)
		{
			(float, float) tuple = array2[j];
			float item = tuple.Item1;
			float item2 = tuple.Item2;
			CompositionSurfaceBrush compositionSurfaceBrush = c.CreateSurfaceBrush(compositionVisualSurface);
			compositionSurfaceBrush.Stretch = CompositionStretch.None;
			DropShadow dropShadow = c.CreateDropShadow();
			dropShadow.Color = color;
			dropShadow.Opacity = item;
			dropShadow.BlurRadius = item2 * 2f;
			dropShadow.Mask = compositionSurfaceBrush;
			SpriteVisual spriteVisual = c.CreateSpriteVisual();
			spriteVisual.Size = new Vector2(96f);
			spriteVisual.Shadow = dropShadow;
			containerVisual2.Children.InsertAtTop(spriteVisual);
		}
		containerVisual2.Children.InsertAtTop(containerVisual);
		ElementCompositionPreview.SetElementChildVisual(this, containerVisual2);
	}

	public void BecomeCursor(bool animated)
	{
		if (!showsCursor)
		{
			showsCursor = true;
			if (!animated || Anim.Instant || Anim.ReduceMotion)
			{
				SetPose(cursor: true);
			}
			else
			{
				AddMorphToCursor();
			}
		}
	}

	public void ResetToMark()
	{
		showsCursor = false;
		SetPose(cursor: false);
	}

	private void SetPose(bool cursor)
	{
		Vector2[][] array = (cursor ? CursorPoses() : MarkPoses());
		for (int i = 0; i < 3; i++)
		{
			strokes[i].Path.StopAnimation("Path");
			strokes[i].Shape.StopAnimation("StrokeThickness");
			strokes[i].Path.Path = Polyline(array[i]);
			strokes[i].Shape.StrokeThickness = (cursor ? 7.92f : 4.75f);
		}
		fill.StopAnimation("Scale");
		fillVisual.StopAnimation("Opacity");
		ShowFill(cursor);
	}

	private void ShowFill(bool shown)
	{
		fill.Scale = Vector2.One;
		fillVisual.Opacity = (shown ? 1 : 0);
	}

	private void AddMorphToCursor()
	{
		CubicBezierEasingFunction easingFunction = c.CreateCubicBezierEasingFunction(new Vector2(0.55f, 0f), new Vector2(0.3f, 1f));
		Vector2[][] array = MarkPoses();
		Vector2[][] array2 = CursorPoses();
		TimeSpan duration = TimeSpan.FromSeconds(0.76);
		for (int i = 0; i < 3; i++)
		{
			PathKeyFrameAnimation pathKeyFrameAnimation = c.CreatePathKeyFrameAnimation();
			pathKeyFrameAnimation.InsertKeyFrame(0f, Polyline(array[i]));
			pathKeyFrameAnimation.InsertKeyFrame(1f, Polyline(array2[i]), easingFunction);
			pathKeyFrameAnimation.Duration = duration;
			ScalarKeyFrameAnimation scalarKeyFrameAnimation = c.CreateScalarKeyFrameAnimation();
			scalarKeyFrameAnimation.InsertKeyFrame(0f, 4.75f);
			scalarKeyFrameAnimation.InsertKeyFrame(1f, 7.92f, easingFunction);
			scalarKeyFrameAnimation.Duration = duration;
			strokes[i].Path.Path = Polyline(array2[i]);
			strokes[i].Shape.StrokeThickness = 7.92f;
			strokes[i].Path.StartAnimation("Path", pathKeyFrameAnimation);
			strokes[i].Shape.StartAnimation("StrokeThickness", scalarKeyFrameAnimation);
		}
		TimeSpan delayTime = TimeSpan.FromSeconds(0.4275);
		Vector2KeyFrameAnimation vector2KeyFrameAnimation = c.CreateVector2KeyFrameAnimation();
		vector2KeyFrameAnimation.InsertKeyFrame(0f, new Vector2(0.1f));
		vector2KeyFrameAnimation.InsertKeyFrame(1f, Vector2.One, c.CreateCubicBezierEasingFunction(new Vector2(0.3f, 0f), new Vector2(0.2f, 1f)));
		vector2KeyFrameAnimation.Duration = TimeSpan.FromSeconds(0.5225);
		vector2KeyFrameAnimation.DelayTime = delayTime;
		vector2KeyFrameAnimation.DelayBehavior = AnimationDelayBehavior.SetInitialValueBeforeDelay;
		fill.Scale = Vector2.One;
		fill.StartAnimation("Scale", vector2KeyFrameAnimation);
		ScalarKeyFrameAnimation scalarKeyFrameAnimation2 = c.CreateScalarKeyFrameAnimation();
		scalarKeyFrameAnimation2.InsertKeyFrame(0f, 1f);
		scalarKeyFrameAnimation2.InsertKeyFrame(1f, 1f);
		scalarKeyFrameAnimation2.Duration = TimeSpan.FromMilliseconds(1L, 0L);
		scalarKeyFrameAnimation2.DelayTime = delayTime;
		scalarKeyFrameAnimation2.DelayBehavior = AnimationDelayBehavior.SetInitialValueAfterDelay;
		fillVisual.Opacity = 0f;
		fillVisual.StartAnimation("Opacity", scalarKeyFrameAnimation2);
	}

	internal void DemoPose(double seconds)
	{
		showsCursor = seconds > 0.0;
		double num = 0.76;
		float t = (float)CubicBezier(0.55, 0.0, 0.3, 1.0, Math.Clamp(seconds / num, 0.0, 1.0));
		Vector2[][] array = MarkPoses();
		Vector2[][] array2 = CursorPoses();
		for (int i = 0; i < 3; i++)
		{
			strokes[i].Path.StopAnimation("Path");
			strokes[i].Shape.StopAnimation("StrokeThickness");
			strokes[i].Path.Path = Polyline(array[i].Zip(array2[i], (Vector2 from, Vector2 to) => Vector2.Lerp(from, to, t)).ToArray());
			strokes[i].Shape.StrokeThickness = 4.75f + 3.17f * t;
		}
		fill.StopAnimation("Scale");
		fillVisual.StopAnimation("Opacity");
		double num2 = 0.4275;
		bool flag = seconds >= num2;
		fillVisual.Opacity = (flag ? 1 : 0);
		float num3 = (float)CubicBezier(0.3, 0.0, 0.2, 1.0, Math.Clamp((seconds - num2) / 0.5225, 0.0, 1.0));
		fill.Scale = new Vector2(0.1f + 0.9f * num3);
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

	private static Vector2[][] MarkPoses()
	{
		Vector2 origin = new Vector2(10f, 23.458334f);
		return new Vector2[3][]
		{
			new Vector2[3]
			{
				P(9.5f, 12.4f),
				P(14.5f, 6.5f),
				P(24.3f, 23.3f)
			},
			new Vector2[3]
			{
				P(27.1f, 12.4f),
				P(32.86f, 6.5f),
				P(38.4f, 12.4f)
			},
			new Vector2[2]
			{
				P(24.3f, 23.3f),
				P(33.4f, 23.3f)
			}
		};
		Vector2 P(float x, float y)
		{
			return new Vector2(origin.X + x * 76f / 48f, origin.Y + y * 49.083332f / 31f);
		}
	}

	private static Vector2[] TriangleCorners()
	{
		float num = 44f * MathF.Sqrt(3f) / 4f;
		Vector2 vector = new Vector2(48f);
		return new Vector2[3]
		{
			new Vector2(vector.X + num, vector.Y),
			new Vector2(vector.X - num, vector.Y - 22f),
			new Vector2(vector.X - num, vector.Y + 22f)
		};
	}

	private static Vector2 Centroid()
	{
		Vector2[] array = TriangleCorners();
		return (array[0] + array[1] + array[2]) / 3f;
	}

	private static Vector2[][] CursorPoses()
	{
		float num = 44f / (2f * MathF.Sqrt(3f));
		float insetScale = (num - 3.96f) / num;
		Vector2 centroid = Centroid();
		Vector2[] array = (from corner in TriangleCorners()
			select centroid + (corner - centroid) * insetScale).ToArray();
		Vector2 vector = array[0];
		Vector2 vector2 = array[1];
		Vector2 vector3 = array[2];
		Vector2 vector4 = vector2;
		Vector2 vector5 = vector;
		Vector2 vector6 = (vector3 + vector5) / 2f;
		return new Vector2[3][]
		{
			new Vector2[3] { vector3, vector4, vector5 },
			new Vector2[3] { vector3, vector6, vector5 },
			new Vector2[2] { vector3, vector6 }
		};
	}

	private static CompositionPath Polyline(Vector2[] points)
	{
		CanvasPathBuilder canvasPathBuilder = new CanvasPathBuilder(CanvasDevice.GetSharedDevice());
		canvasPathBuilder.BeginFigure(points[0]);
		for (int i = 1; i < points.Length; i++)
		{
			canvasPathBuilder.AddLine(points[i]);
		}
		canvasPathBuilder.EndFigure(CanvasFigureLoop.Open);
		return new CompositionPath(CanvasGeometry.CreatePath(canvasPathBuilder));
	}

	private static CanvasGeometry RoundedTriangle(Vector2[] corners, float radius)
	{
		Vector2[] array = new Vector2[3]
		{
			corners[0],
			corners[2],
			corners[1]
		};
		float num = radius * MathF.Sqrt(3f);
		CanvasPathBuilder canvasPathBuilder = new CanvasPathBuilder(CanvasDevice.GetSharedDevice());
		for (int i = 0; i < 3; i++)
		{
			Vector2 vector = array[(i + 2) % 3];
			Vector2 vector2 = array[i];
			Vector2 vector3 = array[(i + 1) % 3];
			Vector2 vector4 = vector2 - Vector2.Normalize(vector2 - vector) * num;
			Vector2 endPoint = vector2 + Vector2.Normalize(vector3 - vector2) * num;
			if (i == 0)
			{
				canvasPathBuilder.BeginFigure(vector4);
			}
			else
			{
				canvasPathBuilder.AddLine(vector4);
			}
			canvasPathBuilder.AddArc(endPoint, radius, radius, 0f, CanvasSweepDirection.Clockwise, CanvasArcSize.Small);
		}
		canvasPathBuilder.EndFigure(CanvasFigureLoop.Closed);
		return CanvasGeometry.CreatePath(canvasPathBuilder);
	}
}
