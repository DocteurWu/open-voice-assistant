using System;
using System.Numerics;
using Microsoft.UI;
using Microsoft.UI.Composition;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Hosting;
using Windows.UI;

namespace HeyClicky.App.UI;

public sealed class ShadowLayer : Grid
{
	private readonly CompositionRoundedRectangleGeometry geo;

	private readonly SpriteVisual sprite;

	public ShadowLayer(double cornerRadius, Color color, double swiftRadius, double offsetY, double offsetX = 0.0, double fillOpacity = 1.0, double borderWidth = 0.0)
	{
		ShadowLayer shadowLayer = this;
		this.StaysLeftToRight();
		base.IsHitTestVisible = false;
		Compositor compositor = Ui.Compositor;
		geo = compositor.CreateRoundedRectangleGeometry();
		geo.CornerRadius = new Vector2((float)cornerRadius);
		CompositionSpriteShape compositionSpriteShape = compositor.CreateSpriteShape(geo);
		compositionSpriteShape.FillBrush = compositor.CreateColorBrush(Color.FromArgb((byte)Math.Round(Math.Clamp(fillOpacity, 0.0, 1.0) * 255.0), 0, 0, 0));
		ShapeVisual shapeVisual = compositor.CreateShapeVisual();
		shapeVisual.Shapes.Add(compositionSpriteShape);
		CompositionRoundedRectangleGeometry borderGeo = null;
		if (borderWidth > 0.0)
		{
			borderGeo = compositor.CreateRoundedRectangleGeometry();
			CompositionSpriteShape compositionSpriteShape2 = compositor.CreateSpriteShape(borderGeo);
			compositionSpriteShape2.StrokeBrush = compositor.CreateColorBrush(Colors.Black);
			compositionSpriteShape2.StrokeThickness = (float)borderWidth;
			shapeVisual.Shapes.Add(compositionSpriteShape2);
		}
		CompositionVisualSurface surface = compositor.CreateVisualSurface();
		surface.SourceVisual = shapeVisual;
		CompositionSurfaceBrush compositionSurfaceBrush = compositor.CreateSurfaceBrush(surface);
		compositionSurfaceBrush.Stretch = CompositionStretch.None;
		DropShadow dropShadow = compositor.CreateDropShadow();
		dropShadow.Color = color;
		dropShadow.BlurRadius = (float)(swiftRadius * 2.0);
		dropShadow.Offset = new Vector3((float)offsetX, (float)offsetY, 0f);
		dropShadow.Mask = compositionSurfaceBrush;
		sprite = compositor.CreateSpriteVisual();
		sprite.Shadow = dropShadow;
		ElementCompositionPreview.SetElementChildVisual(this, sprite);
		base.SizeChanged += delegate
		{
			Vector2 vector = new Vector2((float)shadowLayer.ActualWidth, (float)shadowLayer.ActualHeight);
			float num = (float)Math.Min(cornerRadius, Math.Min(shadowLayer.ActualWidth, shadowLayer.ActualHeight) / 2.0);
			shadowLayer.geo.CornerRadius = new Vector2(num);
			shadowLayer.geo.Size = vector;
			shapeVisual.Size = vector;
			surface.SourceSize = vector;
			shadowLayer.sprite.Size = vector;
			if ((object)borderGeo != null)
			{
				float num2 = (float)(borderWidth / 2.0);
				borderGeo.Offset = new Vector2(num2);
				borderGeo.Size = vector - new Vector2(num2 * 2f);
				borderGeo.CornerRadius = new Vector2(Math.Max(0f, num - num2));
			}
		};
	}
}
