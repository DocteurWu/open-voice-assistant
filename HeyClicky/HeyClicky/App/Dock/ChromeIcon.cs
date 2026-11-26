using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using HeyClicky.Core.Browser;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Windows.Storage;
using Windows.Storage.FileProperties;

namespace HeyClicky.App.Dock;

internal static class ChromeIcon
{
	private static readonly Dictionary<string, ImageSource> icons = new Dictionary<string, ImageSource>();

	private static readonly Dictionary<string, string?> executables = new Dictionary<string, string>();

	private static readonly Dictionary<string, List<WeakReference<Image>>> waiting = new Dictionary<string, List<WeakReference<Image>>>();

	public static FrameworkElement? Make(double size)
	{
		string setupBrowserName = ClickyBrowserBridge.Shared.SetupBrowserName;
		if (!executables.TryGetValue(setupBrowserName, out string value))
		{
			value = (executables[setupBrowserName] = ChromiumBrowsers.ExecutablePathFor(setupBrowserName));
		}
		if (value == null || value.Length <= 0)
		{
			return null;
		}
		Image image = new Image
		{
			Width = size,
			Height = size,
			Stretch = Stretch.Uniform
		};
		List<WeakReference<Image>> value3;
		if (icons.TryGetValue(setupBrowserName, out ImageSource value2))
		{
			image.Source = value2;
		}
		else if (waiting.TryGetValue(setupBrowserName, out value3))
		{
			value3.Add(new WeakReference<Image>(image));
		}
		else
		{
			Dictionary<string, List<WeakReference<Image>>> dictionary = waiting;
			int num = 1;
			List<WeakReference<Image>> list = new List<WeakReference<Image>>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<WeakReference<Image>> span = CollectionsMarshal.AsSpan(list);
			int index = 0;
			span[index] = new WeakReference<Image>(image);
			dictionary[setupBrowserName] = list;
			LoadAsync(setupBrowserName, value);
		}
		return image;
	}

	private static async Task LoadAsync(string name, string executable)
	{
		_ = 2;
		try
		{
			using StorageItemThumbnail thumbnail = await (await StorageFile.GetFileFromPathAsync(executable)).GetThumbnailAsync(ThumbnailMode.SingleItem, 64u);
			BitmapImage bitmap = new BitmapImage();
			await bitmap.SetSourceAsync(thumbnail);
			icons[name] = bitmap;
			if (!waiting.Remove(name, out List<WeakReference<Image>> value))
			{
				return;
			}
			foreach (WeakReference<Image> item in value)
			{
				if (item.TryGetTarget(out var target))
				{
					target.Source = bitmap;
				}
			}
		}
		catch (Exception ex)
		{
			waiting.Remove(name);
			executables[name] = null;
			Log.Warn("dock", "browser icon: " + ex.Message);
		}
	}
}
