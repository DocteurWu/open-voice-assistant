using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using HeyClicky.App.Design;
using HeyClicky.App.Settings;
using HeyClicky.App.UI;
using HeyClicky.Contracts;
using HeyClicky.Core.Voice;
using Microsoft.UI;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.Media.Core;
using Windows.Media.Playback;

namespace HeyClicky.App.Notch.Surfaces;

public sealed class VoiceOfferSurface : NotchSurface
{
	private readonly Grid view;

	private readonly NotchLiveEvent.VoiceOffer offer;

	private readonly List<VoiceOfferTile> tiles = new List<VoiceOfferTile>();

	private readonly DispatcherQueue dq = DispatcherQueue.GetForCurrentThread();

	private MediaPlayer? samplePlayer;

	private int sampleRequest;

	public override FrameworkElement View => view;

	public VoiceOfferSurface(NotchLiveEvent.VoiceOffer e)
	{
		offer = e;
		TextBlock item = Ui.Text(Strings.Notch.HearMeInYourLanguage, 15.0, FontWeights.SemiBold, Colors.White, TextAlignment.Center, 0, wrap: true);
		TextBlock textBlock = Ui.Text(Strings.Notch.TheseVoicesSpeakYourLanguage, 12.0, FontWeights.Normal, DS.White(0.62), TextAlignment.Center, 0, wrap: true);
		textBlock.Margin = new Thickness(0.0, 4.0, 0.0, 0.0);
		Grid grid = new Grid
		{
			ColumnSpacing = 8.0,
			Margin = new Thickness(0.0, 14.0, 0.0, 0.0)
		};
		IReadOnlyList<ExpressiveVoice> offeredVoices = VoiceOffer.OfferedVoices;
		for (int i = 0; i < offeredVoices.Count; i++)
		{
			grid.ColumnDefinitions.Add(new ColumnDefinition());
			ExpressiveVoice voice = offeredVoices[i];
			VoiceOfferTile voiceOfferTile = new VoiceOfferTile(voice);
			voiceOfferTile.Click += delegate
			{
				TapVoice(voice);
			};
			Grid.SetColumn(voiceOfferTile, i);
			grid.Children.Add(voiceOfferTile);
			tiles.Add(voiceOfferTile);
		}
		StackPanel stackPanel = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Spacing = 8.0,
			HorizontalAlignment = HorizontalAlignment.Center,
			Margin = new Thickness(0.0, 14.0, 0.0, 0.0)
		};
		string seeAllVoices = Strings.Notch.SeeAllVoices;
		double? minimumHeight = 38.0;
		GelButton gelButton = new GelButton(seeAllVoices, GelAppearance.SecondaryOutline, GelButton.Sizing.Normal, 100.0, null, null, minimumHeight)
		{
			Width = 156.0
		};
		gelButton.Click += delegate
		{
			StopSample();
			if (base.Host.Actions is AppHost appHost)
			{
				appHost.OpenAllVoicesFromOffer();
			}
			else
			{
				base.Host.Services.Presenter.DismissLiveEvent(typeof(NotchLiveEvent.VoiceOffer));
			}
		};
		string done = Strings.Common.Done;
		minimumHeight = 38.0;
		GelButton gelButton2 = new GelButton(done, GelAppearance.PrimaryBlue, GelButton.Sizing.Normal, 100.0, null, null, minimumHeight)
		{
			Width = 156.0
		};
		gelButton2.Click += Dismiss;
		stackPanel.Children.Add(gelButton);
		stackPanel.Children.Add(gelButton2);
		StackPanel stackPanel2 = new StackPanel
		{
			Width = VoiceOfferLayout.ContentWidth,
			HorizontalAlignment = HorizontalAlignment.Center,
			VerticalAlignment = VerticalAlignment.Top,
			Margin = new Thickness(0.0, 38.0, 0.0, 0.0),
			Children = 
			{
				(UIElement)item,
				(UIElement)textBlock,
				(UIElement)grid,
				(UIElement)stackPanel
			}
		};
		RingCloseButton ringCloseButton = new RingCloseButton(showRing: false)
		{
			HorizontalAlignment = HorizontalAlignment.Right,
			VerticalAlignment = VerticalAlignment.Center
		};
		ringCloseButton.Tip(Strings.Common.NotNow);
		ringCloseButton.Click += Dismiss;
		Grid grid2 = new Grid
		{
			Height = 30.0,
			VerticalAlignment = VerticalAlignment.Top,
			Margin = new Thickness(0.0, -2.0, 12.0, 0.0),
			Children = { (UIElement)ringCloseButton }
		};
		view = CardParts.Stack(stackPanel2, grid2);
	}

	public override void Detached()
	{
		StopSample();
	}

	private void Dismiss()
	{
		StopSample();
		if (base.Host.Actions is AppHost appHost)
		{
			appHost.DismissVoiceOffer();
		}
		else
		{
			base.Host.Services.Presenter.DismissLiveEvent(typeof(NotchLiveEvent.VoiceOffer));
		}
	}

	internal void ShowPickedForDemo(int index)
	{
		for (int i = 0; i < tiles.Count; i++)
		{
			tiles[i].IsPicked = i == index;
		}
	}

	private void TapVoice(ExpressiveVoice voice)
	{
		foreach (VoiceOfferTile tile in tiles)
		{
			tile.IsPicked = tile.Voice.Id == voice.Id;
		}
		(base.Host.Actions as AppHost)?.PickVoiceFromOffer(offer, voice.Id);
		PlaySample(voice.Id);
	}

	private void PlaySample(string voiceId)
	{
		StopSample();
		int request = ++sampleRequest;
		if (Environment.GetEnvironmentVariable("HEYCLICKY_MUTE_AUDIO") == "1")
		{
			return;
		}
		SetPlaying(voiceId);
		string bundled = SettingsContent.BundledVoicePreviewPath(voiceId);
		string language = offer.Language;
		VoicePreviewStore store;
		if (language != null && !VoiceCatalog.IsEnglish(language))
		{
			store = VoicePreviewStore.Shared;
			if (store != null)
			{
				string text = store.Cached(voiceId, language);
				if (text != null)
				{
					StartClip(text, request);
				}
				else
				{
					MakeAndPlayAsync();
				}
				return;
			}
		}
		StartClip(bundled, request);
		async Task MakeAndPlayAsync()
		{
			string made = await store.PreviewAsync(voiceId, language);
			dq.TryEnqueue(delegate
			{
				if (request == sampleRequest)
				{
					StartClip(made ?? bundled, request);
				}
			});
		}
	}

	private void StartClip(string path, int request)
	{
		if (!File.Exists(path))
		{
			Log.Warn("notch", "voice offer sample missing: " + path);
			SetPlaying(null);
			return;
		}
		double rate = (base.Host.Actions as AppHost)?.Real?.Core.Settings.Current.SpeechSpeed ?? 1.0;
		MediaPlayer mediaPlayer = new MediaPlayer
		{
			Source = MediaSource.CreateFromUri(new Uri(path)),
			Volume = 0.95,
			AudioCategory = MediaPlayerAudioCategory.Speech
		};
		try
		{
			mediaPlayer.PlaybackSession.PlaybackRate = rate;
		}
		catch
		{
		}
		mediaPlayer.MediaOpened += delegate(MediaPlayer p, object _)
		{
			try
			{
				p.PlaybackSession.PlaybackRate = rate;
			}
			catch
			{
			}
		};
		mediaPlayer.MediaEnded += delegate
		{
			dq.TryEnqueue(delegate
			{
				if (request == sampleRequest)
				{
					SetPlaying(null);
				}
			});
		};
		samplePlayer = mediaPlayer;
		mediaPlayer.Play();
	}

	private void StopSample()
	{
		sampleRequest++;
		SetPlaying(null);
		if ((object)samplePlayer != null)
		{
			try
			{
				samplePlayer.Pause();
				samplePlayer.Dispose();
			}
			catch
			{
			}
			samplePlayer = null;
		}
	}

	private void SetPlaying(string? voiceId)
	{
		foreach (VoiceOfferTile tile in tiles)
		{
			tile.IsPlaying = tile.Voice.Id == voiceId;
		}
	}
}
