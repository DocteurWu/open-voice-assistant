using System;
using System.Collections.Generic;
using System.Linq;
using HeyClicky.App.Home;
using HeyClicky.App.Portraits;
using HeyClicky.Contracts;

namespace HeyClicky.App.Onboarding;

public static class StarterCast
{
	public sealed record Member(string Slug, string Name, string Role, string OneLiner, IReadOnlyList<string> SuggestedAsks);

	public static readonly Member ResearchBuddy = new Member("research-buddy", "Research Buddy", Strings.Common.Researcher, Strings.Home.DigsIntoCompaniesMarkets, new global::_003C_003Ez__ReadOnlyArray<string>(new string[3]
	{
		Strings.Home.ResearchMyTopThree,
		Strings.Home.FindOutWhoIs,
		Strings.Home.PutTogetherAOne
	}));

	public static readonly Member Shippy = new Member("shippy", "Shippy", Strings.Common.WebBuilder, Strings.Home.BuildsAndShipsWebsites, new global::_003C_003Ez__ReadOnlyArray<string>(new string[3]
	{
		Strings.Home.BuildMeASimple,
		Strings.Home.MakeAOnePage,
		Strings.Home.ShipALittleWeb
	}));

	public static readonly IReadOnlyList<Member> Members = new global::_003C_003Ez__ReadOnlyArray<Member>(new Member[2] { ResearchBuddy, Shippy });

	public static bool IsCast(string slug)
	{
		return Members.Any((Member m) => m.Slug == slug);
	}

	public static IReadOnlyList<string> PresentSlugs()
	{
		return (from m in Members
			select m.Slug into s
			where (object)ClickyRoster.Shared.Clicky(s) != null
			select s).ToList();
	}

	public static void Outfit()
	{
		ClickyRoster.Shared.OutfitStarterCast(Members.Select((Member m) => m.Slug));
	}

	public static void Unlock()
	{
		ClickyRoster shared = ClickyRoster.Shared;
		foreach (Member member in Members)
		{
			IHomeSource? source = shared.Source;
			if ((source == null || !source.KnowsClicky(member.Slug)) && (object)shared.Clicky(member.Slug) == null)
			{
				RosterClicky rosterClicky = shared.CreateClicky(member.Name, member.Role, member.OneLiner, Array.Empty<string>(), member.SuggestedAsks, null, null, null);
				Log.Info("onboarding", $"starter cast: {rosterClicky.Name} ({rosterClicky.Slug})");
			}
		}
	}
}
