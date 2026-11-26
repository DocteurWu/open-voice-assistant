using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Automation.Peers;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using Windows.Foundation;
using Windows.UI;

namespace HeyClicky.App.UI;

public sealed class ClickyDotGrid : Grid
{
	public ClickyDotGrid(Color color, double cornerRadius = 0.0, double spacing = 16.0, double radius = 1.1)
	{
		ClickyDotGrid clickyDotGrid = this;
		base.IsHitTestVisible = false;
		Path rows = new Path
		{
			Stroke = Ui.Brush(color),
			StrokeThickness = radius * 2.0,
			StrokeDashArray = new DoubleCollection
			{
				0.0,
				spacing / (radius * 2.0)
			},
			StrokeDashCap = PenLineCap.Round,
			StrokeStartLineCap = PenLineCap.Round,
			StrokeEndLineCap = PenLineCap.Round,
			IsHitTestVisible = false
		};
		base.Children.Add(new Canvas
		{
			IsHitTestVisible = false,
			Children = { (UIElement)rows }
		});
		Size drawn = default(Size);
		double half = spacing / 2.0;
		base.SizeChanged += delegate(object _, SizeChangedEventArgs e)
		{
			Size newSize = e.NewSize;
			if (newSize.Width > drawn.Width || newSize.Height > drawn.Height)
			{
				drawn = new Size(newSize.Width + 480.0, newSize.Height + 480.0);
				GeometryGroup geometryGroup = new GeometryGroup();
				for (double num = half; num < drawn.Height; num += spacing)
				{
					geometryGroup.Children.Add(new LineGeometry
					{
						StartPoint = new Point(half, num),
						EndPoint = new Point(drawn.Width, num)
					});
				}
				rows.Data = geometryGroup;
			}
			if (cornerRadius <= 0.0)
			{
				clickyDotGrid.Clip = new RectangleGeometry
				{
					Rect = new Rect(0.0, 0.0, newSize.Width, newSize.Height)
				};
			}
		};
		if (cornerRadius > 0.0)
		{
			Ui.ClipRounded(this, cornerRadius);
		}
		AutomationProperties.SetAccessibilityView(this, AccessibilityView.Raw);
	}
}
