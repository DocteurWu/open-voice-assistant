using HeyClicky.App.Design;
using HeyClicky.App.Settings;
using HeyClicky.App.UI;
using HeyClicky.Core.Voice;
using Microsoft.UI;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Windows.UI;

namespace HeyClicky.App.Notch.Surfaces;

internal sealed class VoiceOfferTile : Pressable
{
	private const double Radius = 14.0;

	private readonly Border plate;

	private readonly GelSurface pickedGel;

	private readonly FrameworkElement glyph;

	private readonly FrameworkElement pickedGlyph;

	private readonly TextBlock speaker;

	private readonly TextBlock name;

	private readonly TextBlock subtitle;

	private readonly Color voiceColor;

	private bool picked;

	private bool playing;

	public ExpressiveVoice Voice { get; }

	public bool IsPicked
	{
		get
		{
			return picked;
		}
		set
		{
			bool num = picked != value;
			picked = value;
			name.Foreground = Ui.Brush(value ? DS.Black(0.9) : Colors.White);
			subtitle.Foreground = Ui.Brush(value ? DS.Black(0.6) : DS.White(0.55));
			speaker.Foreground = Ui.Brush(value ? DS.Black(0.85) : voiceColor);
			if (!value)
			{
				plate.Background = Ui.Brush(DS.Hex(base.IsHovered ? 3684408u : 2829099u));
			}
			ShowGlyph();
			if (num)
			{
				Anim.Opacity(pickedGel, value ? 1 : 0, 0.15, Easing.EaseOut(Ui.Compositor));
				Anim.Opacity(plate, (!value) ? 1 : 0, 0.15, Easing.EaseOut(Ui.Compositor));
			}
		}
	}

	public bool IsPlaying
	{
		get
		{
			return playing;
		}
		set
		{
			playing = value;
			ShowGlyph();
		}
	}

	public VoiceOfferTile(ExpressiveVoice voice)
	{
		Voice = voice;
		base.Height = 76.0;
		base.CornerRadius = new CornerRadius(14.0);
		base.Background = Ui.Transparent;
		plate = new Border
		{
			CornerRadius = new CornerRadius(14.0),
			Background = Ui.Brush(DS.Hex(2829099u)),
			BorderBrush = Ui.Brush(DS.White(0.12)),
			BorderThickness = new Thickness(1.0),
			IsHitTestVisible = false
		};
		pickedGel = new GelSurface(GelAppearance.SecondaryWhite, 14.0)
		{
			Opacity = 0.0,
			IsHitTestVisible = false
		};
		(string, string, Color)? tuple = SettingsContent.ExpressiveGlyph(voice.Id);
		glyph = Icons.Vector(18.0, tuple?.Item3 ?? DS.White(0.85), tuple?.Item1, tuple?.Item2, 1.9);
		pickedGlyph = Icons.Vector(18.0, DS.Black(0.85), tuple?.Item1, tuple?.Item2, 1.9);
		pickedGlyph.Visibility = Visibility.Collapsed;
		voiceColor = tuple?.Item3 ?? DS.White(0.85);
		speaker = Icons.Glyph("\ue767", 15.0, voiceColor);
		speaker.FontWeight = FontWeights.SemiBold;
		speaker.Visibility = Visibility.Collapsed;
		Grid item = new Grid
		{
			Height = 20.0,
			HorizontalAlignment = HorizontalAlignment.Center,
			Children = 
			{
				(UIElement)glyph,
				(UIElement)pickedGlyph,
				(UIElement)speaker
			}
		};
		name = Ui.Text(voice.Name, 12.5, FontWeights.SemiBold, Colors.White, TextAlignment.Center, 1);
		subtitle = Ui.Text(voice.Subtitle, 10.5, FontWeights.Normal, DS.White(0.55), TextAlignment.Center, 1);
		StackPanel item2 = new StackPanel
		{
			Spacing = 4.0,
			VerticalAlignment = VerticalAlignment.Center,
			HorizontalAlignment = HorizontalAlignment.Center,
			Children = 
			{
				(UIElement)item,
				(UIElement)name,
				(UIElement)subtitle
			}
		};
		base.Children.Add(plate);
		base.Children.Add(pickedGel);
		base.Children.Add(item2);
		base.HoverChanged += delegate(bool hovered)
		{
			pickedGel.Hovered = hovered;
			if (!picked)
			{
				plate.Background = Ui.Brush(DS.Hex(hovered ? 3684408u : 2829099u));
			}
		};
		AutomationProperties.SetName(this, voice.Name);
		ToolTipService.SetToolTip(this, voice.Name + ", " + voice.Subtitle);
	}

	private void ShowGlyph()
	{
		speaker.Visibility = ((!playing) ? Visibility.Collapsed : Visibility.Visible);
		glyph.Visibility = ((playing || picked) ? Visibility.Collapsed : Visibility.Visible);
		pickedGlyph.Visibility = ((playing || !picked) ? Visibility.Collapsed : Visibility.Visible);
	}
}
