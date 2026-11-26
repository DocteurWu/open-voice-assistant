using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using HeyClicky.Contracts;
using HeyClicky.Core.Settings;
using HeyClicky.Core.Telemetry;

namespace HeyClicky.Core.Onboarding;

public sealed class PreSignInIntroViewModel : ObservableObject
{
	private readonly SettingsStore settings;

	private readonly Func<string, string?, Task>? syncDiscoveryChannel;

	[ObservableProperty]
	[NotifyPropertyChangedFor("Title", new string[] { "Body", "CanGoBack", "AnalyticsName" })]
	private PreSignInIntroStep step;

	[ObservableProperty]
	private bool isSignedIn;

	[ObservableProperty]
	private string? userFirstName;

	[ObservableProperty]
	private string? selectedDiscoveryChannel;

	[ObservableProperty]
	private bool isOtherDiscoveryFieldVisible;

	[ObservableProperty]
	private string otherDiscoveryText = "";

	[ObservableProperty]
	private string? selectedCursorColorHex;

	public IReadOnlyList<DiscoveryChannelOption> DiscoveryChannels => OnboardingCatalog.DiscoveryChannels;

	public IReadOnlyList<CursorColorOption> CursorColors => OnboardingCatalog.CursorColors;

	public string AnalyticsName => Step switch
	{
		PreSignInIntroStep.WhatIsClicky => "what_is_clicky", 
		PreSignInIntroStep.WhereClickyLives => "where_clicky_lives", 
		PreSignInIntroStep.ClickyGetsLost => "clicky_gets_lost", 
		PreSignInIntroStep.WhereHeardAbout => "where_heard_about", 
		PreSignInIntroStep.OpenClicky => "open_clicky", 
		PreSignInIntroStep.Hatched => "hatched", 
		PreSignInIntroStep.SkillSelection => "skill_selection", 
		_ => "ready_to_start", 
	};

	public string Title => Step switch
	{
		PreSignInIntroStep.WhatIsClicky => Strings.App.WelcomeToHeyclicky, 
		PreSignInIntroStep.WhereClickyLives => Strings.App.ILiveInYour, 
		PreSignInIntroStep.ClickyGetsLost => Strings.App.SometimesHeyclickyGetsLost, 
		PreSignInIntroStep.WhereHeardAbout => Strings.App.HowdYouFindThis, 
		PreSignInIntroStep.OpenClicky => Strings.App.PickAColor, 
		PreSignInIntroStep.Hatched => string.IsNullOrWhiteSpace(UserFirstName) ? Strings.Common.HiFriend : Strings.Common.Hi(UserFirstName), 
		PreSignInIntroStep.SkillSelection => Strings.App.WhatShouldHeyclickyBe, 
		_ => Strings.App.YoureAllSet, 
	};

	public string? Body => Step switch
	{
		PreSignInIntroStep.WhatIsClicky => Strings.App.ATinyAiBuddy, 
		PreSignInIntroStep.WhereClickyLives => Strings.Onboarding.TryItOutHover, 
		PreSignInIntroStep.WhereHeardAbout => Strings.App.WereATinyTeam, 
		PreSignInIntroStep.OpenClicky => Strings.App.ClickOneToBring, 
		PreSignInIntroStep.Hatched => Strings.Common.ImHeyclicky, 
		_ => null, 
	};

	public bool CanGoBack => PreviousStep(Step).HasValue;

	public bool NeedsAppLanguage => settings.Read((AppSettings s) => s.AppLanguageCode) == null;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public PreSignInIntroStep Step
	{
		get
		{
			return step;
		}
		set
		{
			if (!EqualityComparer<PreSignInIntroStep>.Default.Equals(step, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Step);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Title);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Body);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CanGoBack);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AnalyticsName);
				step = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Step);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Title);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Body);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CanGoBack);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AnalyticsName);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsSignedIn
	{
		get
		{
			return isSignedIn;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(isSignedIn, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsSignedIn);
				isSignedIn = value;
				OnIsSignedInChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsSignedIn);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string? UserFirstName
	{
		get
		{
			return userFirstName;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(userFirstName, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.UserFirstName);
				userFirstName = value;
				OnUserFirstNameChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.UserFirstName);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string? SelectedDiscoveryChannel
	{
		get
		{
			return selectedDiscoveryChannel;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(selectedDiscoveryChannel, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SelectedDiscoveryChannel);
				selectedDiscoveryChannel = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SelectedDiscoveryChannel);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsOtherDiscoveryFieldVisible
	{
		get
		{
			return isOtherDiscoveryFieldVisible;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(isOtherDiscoveryFieldVisible, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsOtherDiscoveryFieldVisible);
				isOtherDiscoveryFieldVisible = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsOtherDiscoveryFieldVisible);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string OtherDiscoveryText
	{
		get
		{
			return otherDiscoveryText;
		}
		[MemberNotNull("otherDiscoveryText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(otherDiscoveryText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.OtherDiscoveryText);
				otherDiscoveryText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.OtherDiscoveryText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string? SelectedCursorColorHex
	{
		get
		{
			return selectedCursorColorHex;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(selectedCursorColorHex, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SelectedCursorColorHex);
				selectedCursorColorHex = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SelectedCursorColorHex);
			}
		}
	}

	public event EventHandler? HandOffToNotchRequested;

	public event EventHandler? Dismissed;

	public event EventHandler? SignInRequested;

	public PreSignInIntroViewModel(SettingsStore settings, Func<string, string?, Task>? syncDiscoveryChannel = null)
	{
		this.settings = settings;
		this.syncDiscoveryChannel = syncDiscoveryChannel;
		OnboardingProgress onboardingProgress = settings.Read((AppSettings s) => s.Onboarding);
		selectedDiscoveryChannel = onboardingProgress.DiscoveryChannel;
	}

	public static bool ShouldPresent(OnboardingProgress progress, bool isSignedIn)
	{
		if (!progress.PreSignInIntroDismissed)
		{
			return !progress.HasCompletedOnboarding;
		}
		return false;
	}

	public void ContinueFromWelcome()
	{
		if (Step == PreSignInIntroStep.WhatIsClicky)
		{
			if (IsSignedIn)
			{
				Step = PreSignInIntroStep.WhereHeardAbout;
			}
			else
			{
				this.SignInRequested?.Invoke(this, EventArgs.Empty);
			}
		}
	}

	public async Task PickDiscoveryChannelAsync(string channelId)
	{
		SelectedDiscoveryChannel = channelId;
		if (channelId == "other")
		{
			IsOtherDiscoveryFieldVisible = true;
			return;
		}
		IsOtherDiscoveryFieldVisible = false;
		await SaveDiscoveryChannelAsync(channelId, null).ConfigureAwait(continueOnCapturedContext: true);
		await Task.Delay(140).ConfigureAwait(continueOnCapturedContext: true);
		if (Step == PreSignInIntroStep.WhereHeardAbout)
		{
			ApplyDefaultOnboardingLook();
			Step = PreSignInIntroStep.OpenClicky;
		}
	}

	public async Task CommitOtherDiscoveryChannelAsync()
	{
		string text = OtherDiscoveryText.Trim();
		if (text.Length > 280)
		{
			text = text.Substring(0, 280);
		}
		await SaveDiscoveryChannelAsync("other", (text.Length == 0) ? null : text).ConfigureAwait(continueOnCapturedContext: true);
		if (Step == PreSignInIntroStep.WhereHeardAbout)
		{
			ApplyDefaultOnboardingLook();
			Step = PreSignInIntroStep.OpenClicky;
		}
	}

	private async Task SaveDiscoveryChannelAsync(string channelId, string? other)
	{
		ClickyAnalytics.TrackDiscoveryChannelSelected(channelId, other);
		settings.Update(delegate(AppSettings s)
		{
			s.Onboarding.DiscoveryChannel = channelId;
			s.Onboarding.DiscoveryChannelOther = other;
			s.Onboarding.DiscoveryChannelSynced = false;
		});
		if (!IsSignedIn || syncDiscoveryChannel == null)
		{
			return;
		}
		try
		{
			await syncDiscoveryChannel(channelId, other).ConfigureAwait(continueOnCapturedContext: true);
			settings.Update(delegate(AppSettings s)
			{
				s.Onboarding.DiscoveryChannelSynced = true;
			});
		}
		catch (Exception ex)
		{
			Log.Warn("Onboarding", "discovery channel not synced yet: " + ex.Message);
		}
	}

	public void ApplyDefaultOnboardingLook()
	{
		SquadPack pack = OnboardingCatalog.DefaultSquadPack;
		settings.Update(delegate(AppSettings s)
		{
			s.Onboarding.SquadPackId = pack.Id;
			s.SquadMemberId = pack.Id;
		});
	}

	public void PickAppLanguage(string code)
	{
		settings.Update(delegate(AppSettings s)
		{
			AppLanguageSettings.ApplyOnboardingPick(s, code);
		});
		settings.Flush();
	}

	public void ChangeAppLanguage(string code)
	{
		settings.Update(delegate(AppSettings s)
		{
			AppLanguageSettings.ApplySettingsChange(s, code);
		});
		settings.Flush();
	}

	public void PickVoiceLanguage(string? code, bool keepsPickedVoice, string? systemLanguageTag = null)
	{
		settings.Update(delegate(AppSettings s)
		{
			AppLanguageSettings.ApplyOnboardingVoicePick(s, code, keepsPickedVoice, systemLanguageTag);
		});
		settings.Flush();
	}

	public async Task PickCursorColorAsync(string hex)
	{
		SelectedCursorColorHex = hex;
		settings.Update(delegate(AppSettings s)
		{
			s.CursorColorHex = hex;
		});
		await Task.Delay(120).ConfigureAwait(continueOnCapturedContext: true);
		if (Step == PreSignInIntroStep.OpenClicky)
		{
			Step = PreSignInIntroStep.Hatched;
		}
	}

	public void GiveClickyAHome()
	{
		if (Step == PreSignInIntroStep.Hatched)
		{
			this.HandOffToNotchRequested?.Invoke(this, EventArgs.Empty);
		}
	}

	public void Back()
	{
		PreSignInIntroStep? preSignInIntroStep = PreviousStep(Step);
		if (preSignInIntroStep.HasValue)
		{
			PreSignInIntroStep valueOrDefault = preSignInIntroStep.GetValueOrDefault();
			Step = valueOrDefault;
		}
	}

	private static PreSignInIntroStep? PreviousStep(PreSignInIntroStep step)
	{
		return step switch
		{
			PreSignInIntroStep.WhereHeardAbout => PreSignInIntroStep.WhatIsClicky, 
			PreSignInIntroStep.OpenClicky => PreSignInIntroStep.WhereHeardAbout, 
			PreSignInIntroStep.SkillSelection => PreSignInIntroStep.OpenClicky, 
			PreSignInIntroStep.ReadyToStart => PreSignInIntroStep.OpenClicky, 
			_ => null, 
		};
	}

	public void Dismiss()
	{
		if (!settings.Read((AppSettings s) => s.Onboarding.PreSignInIntroDismissed))
		{
			ClickyAnalytics.TrackPreSignInIntroDismissed();
		}
		settings.Update(delegate(AppSettings s)
		{
			s.Onboarding.PreSignInIntroDismissed = true;
		});
		this.Dismissed?.Invoke(this, EventArgs.Empty);
	}

	public void Reset()
	{
		Step = PreSignInIntroStep.WhatIsClicky;
		IsOtherDiscoveryFieldVisible = false;
		OtherDiscoveryText = "";
	}

	public static async Task FlushPendingDiscoveryChannelAsync(SettingsStore settings, Func<string, string?, Task> syncDiscoveryChannel)
	{
		(string, string, bool) tuple = settings.Read((AppSettings s) => (DiscoveryChannel: s.Onboarding.DiscoveryChannel, DiscoveryChannelOther: s.Onboarding.DiscoveryChannelOther, DiscoveryChannelSynced: s.Onboarding.DiscoveryChannelSynced));
		if (tuple.Item1 == null || tuple.Item3)
		{
			return;
		}
		try
		{
			await syncDiscoveryChannel(tuple.Item1, tuple.Item2).ConfigureAwait(continueOnCapturedContext: false);
			settings.Update(delegate(AppSettings s)
			{
				s.Onboarding.DiscoveryChannelSynced = true;
			});
		}
		catch (Exception ex)
		{
			Log.Warn("Onboarding", "discovery channel sync failed: " + ex.Message);
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnIsSignedInChanged(bool value)
	{
		if (value && Step == PreSignInIntroStep.WhatIsClicky)
		{
			Step = PreSignInIntroStep.WhereHeardAbout;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnUserFirstNameChanged(string? value)
	{
		OnPropertyChanged("Title");
	}
}
