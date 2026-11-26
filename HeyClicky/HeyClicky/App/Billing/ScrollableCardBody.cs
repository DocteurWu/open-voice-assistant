using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace HeyClicky.App.Billing;

public sealed class ScrollableCardBody : Grid
{
	private static readonly Thickness BreathingRoom = new Thickness(8.0, 6.0, 8.0, 6.0);

	private const double ScrollGutter = 16.0;

	private readonly FrameworkElement content;

	private ScrollViewer? scroller;

	private Border? room;

	private UIElement? Child
	{
		get
		{
			if (base.Children.Count <= 0)
			{
				return null;
			}
			return base.Children[0];
		}
		set
		{
			base.Children.Clear();
			if ((object)value != null)
			{
				base.Children.Add(value);
			}
		}
	}

	public double MeasuredHeight => base.DesiredSize.Height;

	public ScrollableCardBody(FrameworkElement content)
	{
		this.content = content;
		Child = content;
	}

	public void SetMaxHeight(double? maxHeight)
	{
		if (maxHeight.HasValue)
		{
			double valueOrDefault = maxHeight.GetValueOrDefault();
			if ((object)room == null)
			{
				room = new Border
				{
					Padding = new Thickness(BreathingRoom.Left, BreathingRoom.Top, BreathingRoom.Right + 16.0, BreathingRoom.Bottom)
				};
			}
			if ((object)scroller == null)
			{
				scroller = new ScrollViewer
				{
					HorizontalScrollMode = ScrollMode.Disabled,
					HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
					VerticalScrollMode = ScrollMode.Enabled,
					VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
					IsTabStop = false,
					Margin = new Thickness(0.0 - BreathingRoom.Left, 0.0 - BreathingRoom.Top, 0.0 - (BreathingRoom.Right + 16.0), 0.0 - BreathingRoom.Bottom),
					Content = room
				};
			}
			scroller.MaxHeight = valueOrDefault + BreathingRoom.Top + BreathingRoom.Bottom;
			if (room.Child != content)
			{
				if (Child == content)
				{
					Child = null;
				}
				room.Child = content;
			}
			if (Child != scroller)
			{
				Child = scroller;
			}
		}
		else if (!(Child == content))
		{
			if ((object)room != null)
			{
				room.Child = null;
			}
			Child = content;
		}
	}
}
