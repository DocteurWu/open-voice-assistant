using System;
using System.Collections.Generic;
using HeyClicky.App.Design;
using HeyClicky.App.Notch.Peek;
using HeyClicky.App.Notch.Surfaces;
using HeyClicky.Contracts;
using Windows.UI;

namespace HeyClicky.App.Notch;

public static class NotchSurfaces
{
	public static Func<string, IReadOnlyList<string>> UseCasesFor { get; set; } = (string toolkit) => toolkit.ToLowerInvariant() switch
	{
		"gmail" => new string[4]
		{
			Strings.Notch.DraftRepliesFromYour,
			Strings.Notch.SummarizeUnreadThreads,
			Strings.Notch.FindThatOneEmail,
			Strings.Notch.CleanUpNewsletters
		}, 
		"github" => new string[4]
		{
			Strings.Notch.ReviewOpenPullRequests,
			Strings.Notch.TriageNewIssues,
			Strings.Notch.SummarizeARepo,
			Strings.Notch.WriteReleaseNotes
		}, 
		"googlecalendar" => new string[4]
		{
			Strings.Notch.PlanYourWeek,
			Strings.Notch.FindAFreeSlot,
			Strings.Notch.PrepForYourNext,
			Strings.Notch.MoveAMeeting
		}, 
		_ => new string[4]
		{
			Strings.Notch.AnswerQuestionsWithYour,
			Strings.Common.AutomateBusywork,
			Strings.Notch.DraftAndSummarize,
			Strings.Notch.KeepThingsInSync
		}, 
	};

	public static NotchSurface? Create(NotchPresentation p, INotchHost host)
	{
		p = NotchGeometry.Shown(p);
		if (!(p is NotchPresentation.TextInput p2))
		{
			if (!(p is NotchPresentation.TextResponse r))
			{
				if (!(p is NotchPresentation.OnboardingPinned onboardingPinned))
				{
					if (p is NotchPresentation.LiveEvent liveEvent)
					{
						NotchLiveEvent notchLiveEvent = liveEvent.Event;
						(ActivityPhase, string, bool)? tuple = ActivitySurface.Classify(notchLiveEvent);
						if (tuple.HasValue)
						{
							var (phase, label, recording) = tuple.GetValueOrDefault();
							return new ActivitySurface(phase, label, recording, Cursor);
						}
						if (notchLiveEvent is NotchLiveEvent.AgentTask agentTask)
						{
							return new AgentTaskSurface(agentTask, AgentColors.For(agentTask.TaskId, 0));
						}
						if (notchLiveEvent is NotchLiveEvent.RestingMark)
						{
							if (!NotchGeometry.IsWorkingBar(p))
							{
								return new RestingMarkSurface();
							}
							return null;
						}
						if (notchLiveEvent is NotchLiveEvent.ClickyUpdate)
						{
							return new ClickyUpdateSurface();
						}
						if (notchLiveEvent is NotchLiveEvent.AppUpdated e)
						{
							return new AppUpdatedSurface(e);
						}
						if (notchLiveEvent is NotchLiveEvent.PlanChanging e2)
						{
							return new PlanChangingSurface(e2);
						}
						if (notchLiveEvent is NotchLiveEvent.VoiceOffer e3)
						{
							return new VoiceOfferSurface(e3);
						}
						if (notchLiveEvent is NotchLiveEvent.SuggestionsFeedback e4)
						{
							return new SuggestionsFeedbackSurface(e4);
						}
						if (notchLiveEvent is NotchLiveEvent.UsageNudgeHeadsUp e5)
						{
							return new UsageNudgeHeadsUpSurface(e5);
						}
						if (notchLiveEvent is NotchLiveEvent.DictationCopiedToClipboard)
						{
							return new DictationClipboardSurface();
						}
						if (notchLiveEvent is NotchLiveEvent.VoiceReplyMutedCopiedToClipboard e6)
						{
							return new MutedSpeakerSurface(e6);
						}
						if (notchLiveEvent is NotchLiveEvent.MicrophoneTrouble e7)
						{
							return new MicrophoneTroubleSurface(e7);
						}
						if (notchLiveEvent is NotchLiveEvent.MeetingCountdown e8)
						{
							return new MeetingCountdownSurface(e8);
						}
						if (notchLiveEvent is NotchLiveEvent.OnboardingTutorialInvite)
						{
							return new TutorialInviteSurface(TutorialInviteSurface.Mode.Invite);
						}
						if (notchLiveEvent is NotchLiveEvent.OnboardingTutorialResume)
						{
							return new TutorialInviteSurface(TutorialInviteSurface.Mode.Resume, host.SizeContext.TutorialResumeShowsContinue);
						}
						if (notchLiveEvent is NotchLiveEvent.MorningSuggestions e9)
						{
							return new MorningSuggestionsSurface(e9);
						}
						if (notchLiveEvent is NotchLiveEvent.IntegrationSuggestion integrationSuggestion)
						{
							IReadOnlyList<string> readOnlyList = UseCasesFor(integrationSuggestion.Toolkit);
							host.SizeContext.IntegrationHasUseCases = readOnlyList.Count > 0;
							return new IntegrationSuggestionSurface(integrationSuggestion, readOnlyList);
						}
						if (notchLiveEvent is NotchLiveEvent.IntegrationConnected integrationConnected)
						{
							IReadOnlyList<string> readOnlyList2 = UseCasesFor(integrationConnected.Toolkit);
							host.SizeContext.IntegrationHasUseCases = readOnlyList2.Count > 0;
							return new IntegrationConnectedSurface(integrationConnected, readOnlyList2);
						}
						if (notchLiveEvent is NotchLiveEvent.AgentPeek)
						{
							return new NotchPeekSurface();
						}
						if (notchLiveEvent is NotchLiveEvent.HandoffQueued || notchLiveEvent is NotchLiveEvent.HandoffSent)
						{
							return new HandoffSurface(notchLiveEvent);
						}
						if (notchLiveEvent is NotchLiveEvent.SkillPinned e10)
						{
							return new SkillPinnedSurface(e10);
						}
						if (notchLiveEvent is NotchLiveEvent.IntroSkillPing e11)
						{
							return new IntroSkillPingSurface(e11, Cursor());
						}
						if (notchLiveEvent is NotchLiveEvent.SidecarLearningSuggestion || notchLiveEvent is NotchLiveEvent.SpotifyVoiceTip)
						{
							return new AppTipSurface(notchLiveEvent);
						}
						if (notchLiveEvent is NotchLiveEvent.DictionaryWordLearned e12)
						{
							return new DictionaryLearnedSurface(e12);
						}
						if (notchLiveEvent is NotchLiveEvent.DocumentFolderAccessDenied e13)
						{
							return new DocumentAccessSurface(e13);
						}
					}
					return null;
				}
				return new OnboardingCardSurface(onboardingPinned.Step);
			}
			return new TextResponseSurface(r);
		}
		return new TextInputSurface(p2, host.Services.Auth.IsSignedIn, () => host.WindowHandle);
		Color Cursor()
		{
			return DS.CursorColor(host.Services.Settings.CursorColorHex);
		}
	}
}
