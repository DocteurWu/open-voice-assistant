using HeyClicky.Contracts;
using HeyClicky.Core.Proactive;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Automation.Peers;

namespace HeyClicky.App.Notch;

public static class NotchAccessibility
{
	private static string? last;

	public static string Describe(NotchPresentation presentation)
	{
		if (!(presentation is NotchPresentation.Idle))
		{
			if (!(presentation is NotchPresentation.TextInput))
			{
				if (presentation is NotchPresentation.TextResponse textResponse)
				{
					if (textResponse.IsThinking)
					{
						return Strings.Common.HeyclickyIsThinking;
					}
					return string.IsNullOrWhiteSpace(textResponse.Answer) ? Strings.Notch.HeyclickyAnswer : Strings.Notch.Heyclicky(Trim(textResponse.Answer));
				}
				if (!(presentation is NotchPresentation.OnboardingPinned))
				{
					if (presentation is NotchPresentation.LiveEvent liveEvent)
					{
						NotchLiveEvent notchLiveEvent = liveEvent.Event;
						string result;
						if (!(notchLiveEvent is NotchLiveEvent.ActivityListening))
						{
							if (!(notchLiveEvent is NotchLiveEvent.ActivityThinking))
							{
								if (!(notchLiveEvent is NotchLiveEvent.ActivitySpeaking))
								{
									if (!(notchLiveEvent is NotchLiveEvent.ActivityCustomStatus activityCustomStatus))
									{
										if (!(notchLiveEvent is NotchLiveEvent.Dictation dictation))
										{
											if (!(notchLiveEvent is NotchLiveEvent.AgentTask agentTask))
											{
												if (!(notchLiveEvent is NotchLiveEvent.AgentMultiActivity agentMultiActivity))
												{
													if (!(notchLiveEvent is NotchLiveEvent.MicrophoneTrouble microphoneTrouble))
													{
														if (!(notchLiveEvent is NotchLiveEvent.VoiceReplyMutedCopiedToClipboard))
														{
															if (!(notchLiveEvent is NotchLiveEvent.DictationCopiedToClipboard))
															{
																if (!(notchLiveEvent is NotchLiveEvent.AppUpdated appUpdated))
																{
																	if (!(notchLiveEvent is NotchLiveEvent.PlanChanging planChanging))
																	{
																		if (!(notchLiveEvent is NotchLiveEvent.VoiceOffer))
																		{
																			if (!(notchLiveEvent is NotchLiveEvent.SuggestionsFeedback suggestionsFeedback))
																			{
																				result = ((notchLiveEvent is NotchLiveEvent.MorningSuggestions morningSuggestions) ? MorningDeck.HeaderLine(morningSuggestions.Count) : ((notchLiveEvent is NotchLiveEvent.UsageNudgeHeadsUp usageNudgeHeadsUp) ? (usageNudgeHeadsUp.Title + " " + usageNudgeHeadsUp.Body) : ((notchLiveEvent is NotchLiveEvent.DictionaryWordLearned dictionaryWordLearned) ? Strings.Notch.AddedLearnedWordTo(dictionaryWordLearned.Word) : ((notchLiveEvent is NotchLiveEvent.RestingMark) ? Strings.Notch.HeyclickyWorking : ((notchLiveEvent is NotchLiveEvent.ClickyUpdate clickyUpdate) ? ((clickyUpdate.Kind == "done") ? Strings.Notch.AJobIsDone : ((clickyUpdate.Kind == "failed") ? Strings.Notch.AJobDidntFinish : Strings.Notch.AJobNeedsYou)) : ((!(notchLiveEvent is NotchLiveEvent.AgentPeek)) ? "HeyClicky" : "HeyClicky"))))));
																			}
																			else
																			{
																				string step = suggestionsFeedback.Step;
																				string text = ((step == "tell") ? Strings.Notch.WhatCouldHaveBeen : ((!(step == "thanks")) ? Strings.Notch.HowWereYourSuggestions : Strings.Notch.ThankYouIllUse));
																				result = text;
																			}
																		}
																		else
																		{
																			result = Strings.Notch.HearMeInYourLanguage;
																		}
																	}
																	else
																	{
																		result = Strings.Notch.YourPlanIsChanging(planChanging.StartsOn);
																	}
																}
																else
																{
																	result = Strings.Notch.HeyclickyUpdatedYoureOn(appUpdated.Version);
																}
															}
															else
															{
																result = Strings.Notch.CopiedToYourClipboard;
															}
														}
														else
														{
															result = Strings.Notch.YourSoundIsOff;
														}
													}
													else
													{
														result = microphoneTrouble.Message;
													}
												}
												else
												{
													result = Strings.Notch.ClickysWorking(agentMultiActivity.Count);
												}
											}
											else
											{
												result = agentTask.Title + ": " + agentTask.Status;
											}
										}
										else
										{
											result = dictation.Label;
										}
									}
									else
									{
										result = activityCustomStatus.Label;
									}
								}
								else
								{
									result = Strings.Notch.Speaking;
								}
							}
							else
							{
								result = Strings.Notch.Thinking;
							}
						}
						else
						{
							result = Strings.Notch.Listening;
						}
						return result;
					}
					return "HeyClicky";
				}
				return Strings.Notch.HeyclickySetup;
			}
			return Strings.Notch.TypeToHeyclicky;
		}
		return "HeyClicky";
	}

	private static string Trim(string text)
	{
		if (text.Length > 200)
		{
			return text.Substring(0, 200);
		}
		return text;
	}

	public static void Announce(FrameworkElement root, NotchPresentation presentation)
	{
		string text = Describe(presentation);
		if (text == last)
		{
			return;
		}
		last = text;
		AutomationProperties.SetName(root, text);
		AutomationProperties.SetLiveSetting(root, AutomationLiveSetting.Polite);
		try
		{
			if (AutomationPeer.ListenerExists(AutomationEvents.LiveRegionChanged))
			{
				(FrameworkElementAutomationPeer.FromElement(root) ?? FrameworkElementAutomationPeer.CreatePeerForElement(root))?.RaiseAutomationEvent(AutomationEvents.LiveRegionChanged);
			}
		}
		catch
		{
		}
	}
}
