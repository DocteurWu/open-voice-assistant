using System;
using HeyClicky.App.Design;
using Microsoft.UI.Xaml;

namespace HeyClicky.App.Notch;

internal static class NotchPane
{
	public static bool Wears(NotchPresentation presentation)
	{
		if (presentation is NotchPresentation.LiveEvent liveEvent)
		{
			NotchLiveEvent e = liveEvent.Event;
			return Wears(e);
		}
		if (presentation is NotchPresentation.OnboardingPinned || presentation is NotchPresentation.TextInput || presentation is NotchPresentation.TextResponse)
		{
			return true;
		}
		return false;
	}

	public static bool Wears(NotchLiveEvent e)
	{
		if (e is NotchLiveEvent.ActivityListening || e is NotchLiveEvent.ActivityThinking || e is NotchLiveEvent.ActivitySpeaking || e is NotchLiveEvent.ActivityCustomStatus || e is NotchLiveEvent.Dictation || e is NotchLiveEvent.AgentMultiActivity || e is NotchLiveEvent.AgentTask || e is NotchLiveEvent.HandoffSent || e is NotchLiveEvent.HandoffQueued || e is NotchLiveEvent.IntroHatchPeek || e is NotchLiveEvent.IntroSkillPing || e is NotchLiveEvent.SkillPinned || e is NotchLiveEvent.RestingMark || e is NotchLiveEvent.AgentPeek)
		{
			return false;
		}
		return true;
	}

	public static double BlackHeight(NotchPresentation presentation)
	{
		if (!(presentation is NotchPresentation.LiveEvent liveEvent) || !(liveEvent.Event is NotchLiveEvent.AgentPeek))
		{
			return NotchGeometry.ContentTopPadding(presentation) + Math.Max(30.0, 30.0);
		}
		return 36.0;
	}

	public static FrameworkElement Dots(double blackHeight)
	{
		return new NotchFadedDots(DS.White(0.09), (double _) => (From: blackHeight, To: blackHeight + 56.0));
	}

	public static FrameworkElement Dots()
	{
		return Dots(36.0);
	}
}
