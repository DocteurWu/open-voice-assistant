using System;
using System.Collections.Generic;
using HeyClicky.App.Shell;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;

namespace HeyClicky.App.Demo;

internal static class CornerAudit
{
	private static readonly HashSet<string> reportedElements = new HashSet<string>();

	private static int checkedStateCount;

	public static void Check(string stateName)
	{
		int num = 0;
		foreach (OverlayWindow item in OverlayWindow.Made)
		{
			if (!item.AppWin.IsVisible)
			{
				continue;
			}
			Grid root = item.Root;
			if ((object)root == null)
			{
				continue;
			}
			XamlRoot xamlRoot = root.XamlRoot;
			if ((object)xamlRoot == null)
			{
				continue;
			}
			num += Walk(stateName, item.Title, root);
			foreach (Popup item2 in VisualTreeHelper.GetOpenPopupsForXamlRoot(xamlRoot))
			{
				if (item2.Child is FrameworkElement walkRoot)
				{
					num += Walk(stateName, item.Title + " popup", walkRoot);
				}
			}
		}
		checkedStateCount++;
		if (num == 0)
		{
			Log.Info("corners", $"{stateName}: every corner fits ({checkedStateCount} states checked)");
		}
	}

	private static int Walk(string stateName, string windowTitle, FrameworkElement walkRoot)
	{
		int num = 0;
		Stack<DependencyObject> stack = new Stack<DependencyObject>();
		stack.Push(walkRoot);
		while (stack.Count > 0)
		{
			DependencyObject dependencyObject = stack.Pop();
			if (dependencyObject is UIElement { Visibility: Visibility.Collapsed })
			{
				continue;
			}
			if (dependencyObject is FrameworkElement { ActualWidth: >0.0, ActualHeight: >0.0 } frameworkElement)
			{
				CornerRadius? cornerRadius = DrawnCorners(frameworkElement);
				if (cornerRadius.HasValue)
				{
					CornerRadius valueOrDefault = cornerRadius.GetValueOrDefault();
					double num2 = Math.Min(frameworkElement.ActualWidth, frameworkElement.ActualHeight) / 2.0;
					double num3 = Math.Max(Math.Max(valueOrDefault.TopLeft, valueOrDefault.TopRight), Math.Max(valueOrDefault.BottomRight, valueOrDefault.BottomLeft));
					if (num3 > num2 + 0.01)
					{
						num++;
						string value = Describe(frameworkElement);
						if (reportedElements.Add($"{windowTitle}|{value}|{num3:0.#}"))
						{
							Log.Warn("corners", $"{stateName} ({windowTitle}): {value} asks for radius {num3:0.##} on {frameworkElement.ActualWidth:0.#}x{frameworkElement.ActualHeight:0.#} (half is {num2:0.##})");
						}
					}
				}
			}
			for (int num4 = VisualTreeHelper.GetChildrenCount(dependencyObject) - 1; num4 >= 0; num4--)
			{
				stack.Push(VisualTreeHelper.GetChild(dependencyObject, num4));
			}
		}
		return num;
	}

	private static CornerRadius? DrawnCorners(FrameworkElement element)
	{
		if (element is Border border)
		{
			if ((object)border.Background != null || (object)border.BorderBrush != null)
			{
				return ((Border)element).CornerRadius;
			}
		}
		else if (element is Grid grid)
		{
			if ((object)grid.Background != null && !(grid.Background is SolidColorBrush { Color: { A: 0 } }))
			{
				return grid.CornerRadius;
			}
		}
		else if (element is StackPanel stackPanel)
		{
			if ((object)stackPanel.Background != null)
			{
				return stackPanel.CornerRadius;
			}
		}
		else if (element is Control control)
		{
			if ((object)control.Background != null)
			{
				return control.CornerRadius;
			}
		}
		else if (element is Rectangle rectangle)
		{
			return new CornerRadius(Math.Max(rectangle.RadiusX, rectangle.RadiusY));
		}
		return null;
	}

	private static string Describe(FrameworkElement element)
	{
		string name = element.GetType().Name;
		string value = (string.IsNullOrEmpty(element.Name) ? "" : (" #" + element.Name));
		string name2 = AutomationProperties.GetName(element);
		string text = ((name2 != null && name2.Length > 0) ? name2 : (FirstText(element) ?? ""));
		if (text.Length == 0 && VisualTreeHelper.GetParent(element) is FrameworkElement searchRoot)
		{
			text = FirstText(searchRoot) ?? "";
		}
		if (text.Length > 48)
		{
			text = text.Substring(0, 48) + "…";
		}
		List<string> list = new List<string>();
		DependencyObject parent = VisualTreeHelper.GetParent(element);
		while ((object)parent != null && list.Count < 4)
		{
			string? text2 = parent.GetType().Namespace;
			if (text2 != null && text2.StartsWith("HeyClicky", StringComparison.Ordinal))
			{
				list.Add(parent.GetType().Name);
			}
			parent = VisualTreeHelper.GetParent(parent);
		}
		return $"{name}{value} \"{text}\" in {((list.Count == 0) ? "?" : string.Join(" < ", list))}";
	}

	private static string? FirstText(DependencyObject searchRoot)
	{
		Queue<DependencyObject> queue = new Queue<DependencyObject>();
		queue.Enqueue(searchRoot);
		int num = 0;
		while (queue.Count > 0 && num++ < 200)
		{
			DependencyObject dependencyObject = queue.Dequeue();
			if (dependencyObject is TextBlock { Text: { Length: >0 } } textBlock)
			{
				return textBlock.Text;
			}
			for (int i = 0; i < VisualTreeHelper.GetChildrenCount(dependencyObject); i++)
			{
				queue.Enqueue(VisualTreeHelper.GetChild(dependencyObject, i));
			}
		}
		return null;
	}
}
