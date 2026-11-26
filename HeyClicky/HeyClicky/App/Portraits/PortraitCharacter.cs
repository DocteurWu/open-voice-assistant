using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using HeyClicky.Contracts;

namespace HeyClicky.App.Portraits;

public sealed record PortraitCharacter(string Name, Hairstyle Hairstyle, Colorway Colorway, string Introduction, Outfit OutfitStyle = Outfit.Classic, Colorway? OutfitColor = null, Colorway? AccentColor = null, SkinTone? SkinTone = null, Colorway? EyeColor = null)
{
	public PortraitPack Pack => Hairstyle.Pack();

	public PortraitAppearance Appearance
	{
		get
		{
			PortraitAppearance portraitAppearance = PortraitAppearance.Make(Hairstyle, Colorway);
			Colorway colorway = OutfitColor ?? Colorway;
			return portraitAppearance with
			{
				OutfitStyle = OutfitStyle,
				OutfitColor = colorway,
				AccentColor = (AccentColor ?? colorway),
				SkinTone = (SkinTone ?? Colorway.DefaultSkinTone()),
				EyeColor = (EyeColor ?? Colorway)
			};
		}
	}

	public static readonly PortraitCharacter Sprout = new PortraitCharacter("Sprout", Hairstyle.Pixie, Colorway.Mint, Strings.Home.ProbablyHasAPlan);

	public static readonly PortraitCharacter Sunny = new PortraitCharacter("Sunny", Hairstyle.TwinBuns, Colorway.Honey, Strings.Home.PocketSizedSunshineTwo);

	public static readonly PortraitCharacter EmberCharacter = new PortraitCharacter("Ember", Hairstyle.Curls, Colorway.Ember, Strings.Home.ASparkOfMischief);

	public static readonly IReadOnlyList<PortraitCharacter> Cast = new PortraitCharacter[10]
	{
		new PortraitCharacter("Blue", Hairstyle.Bob, Colorway.Blue, Strings.Home.ALittleCuriousVery),
		new PortraitCharacter("Poppy", Hairstyle.Topknot, Colorway.Coral, Strings.Home.BigIdeasOneVery),
		Sprout,
		Sunny,
		new PortraitCharacter("Lumi", Hairstyle.Waves, Colorway.Violet, Strings.Home.DreamyHairSurprisinglyGood),
		EmberCharacter,
		new PortraitCharacter("Peppy", Hairstyle.Ponytail, Colorway.Rose, Strings.Home.AlwaysUpForIt),
		new PortraitCharacter("Indie", Hairstyle.Undercut, Colorway.Cobalt, Strings.Home.QuietConfidenceASlightly),
		new PortraitCharacter("Coco", Hairstyle.Braids, Colorway.Peach, Strings.Home.KeepsYourLooseEnds),
		new PortraitCharacter("Mochi", Hairstyle.Puff, Colorway.Moon, Strings.Home.CloudSoftHairAn)
	};

	private static readonly IReadOnlyList<PortraitCharacter> PuffPalsDisplay = Cast.Select((PortraitCharacter c, int i) => i switch
	{
		3 => Cast[1], 
		1 => Cast[3], 
		_ => c, 
	}).ToList();

	private static readonly IReadOnlyList<PortraitCharacter> ClassicClouds = new PortraitCharacter[10]
	{
		new PortraitCharacter("Sky", Hairstyle.ClassicSky, Colorway.Blue, Strings.Home.AFamiliarLittleFace),
		new PortraitCharacter("Peaches", Hairstyle.ClassicPeach, Colorway.Coral, Strings.Home.AWarmWelcomeEvery),
		new PortraitCharacter("Meadow", Hairstyle.ClassicMeadow, Colorway.Mint, Strings.Home.AQuietMomentAnd),
		new PortraitCharacter("Sunbeam", Hairstyle.ClassicSunbeam, Colorway.Honey, Strings.Home.ALittleSunshineFor),
		new PortraitCharacter("Twilight", Hairstyle.ClassicTwilight, Colorway.Violet, Strings.Home.GoodIdeasComeIn),
		new PortraitCharacter("Apricot", Hairstyle.ClassicApricot, Colorway.Ember, Strings.Home.ATinyGlowOf),
		new PortraitCharacter("Petal", Hairstyle.ClassicPetal, Colorway.Rose, Strings.Home.GentleCompanyThoughtfulHelp),
		new PortraitCharacter("Bluebell", Hairstyle.ClassicBluebell, Colorway.Cobalt, Strings.Home.ADaydreamWithA),
		new PortraitCharacter("Sherbet", Hairstyle.ClassicSherbet, Colorway.Peach, Strings.Home.ALittleColorFor),
		new PortraitCharacter("Moonbeam", Hairstyle.ClassicMoonbeam, Colorway.Moon, Strings.Home.KeepingYouCompanyDay)
	};

	private static readonly IReadOnlyList<PortraitCharacter> CloudClub = new PortraitCharacter[10]
	{
		new PortraitCharacter("Nimbus", Hairstyle.CloudCumulus, Colorway.Blue, Strings.Home.TheOriginalDaydreamerAlways),
		new PortraitCharacter("Mallow", Hairstyle.CloudCotton, Colorway.Moon, Strings.Home.SoftLandingVeryGood),
		new PortraitCharacter("Dewdrop", Hairstyle.CloudRipple, Colorway.Mint, Strings.Home.AFreshLittleThought),
		new PortraitCharacter("Buttercup", Hairstyle.CloudBillow, Colorway.Honey, Strings.Home.APocketOfSunshine),
		new PortraitCharacter("Daydream", Hairstyle.CloudBloom, Colorway.Violet, Strings.Home.HeadInTheClouds),
		new PortraitCharacter("Sorbet", Hairstyle.CloudTuft, Colorway.Peach, Strings.Home.ATinySwirlOf),
		new PortraitCharacter("Drift", Hairstyle.CloudDrift, Colorway.Cobalt, Strings.Home.KeepsThingsMovingAt),
		new PortraitCharacter("Rosie", Hairstyle.CloudPillow, Colorway.Rose, Strings.Home.SmallCloudWarmWelcome),
		new PortraitCharacter("Blush", Hairstyle.CloudNimbus, Colorway.Coral, Strings.Home.ALittleBashfulA),
		new PortraitCharacter("Wisp", Hairstyle.CloudWisp, Colorway.Ember, Strings.Home.LightOnTheBreeze)
	};

	private static readonly IReadOnlyList<PortraitCharacter> Storybook = new PortraitCharacter[10]
	{
		new PortraitCharacter("Fern", Hairstyle.SeedHood, Colorway.Mint, Strings.Home.KnowsAQuietShortcut, Outfit.ForestPoncho, Colorway.Mint, Colorway.Honey, HeyClicky.App.Portraits.SkinTone.Sand, Colorway.Peach),
		new PortraitCharacter("Miri", Hairstyle.RibbonBob, Colorway.Peach, Strings.Home.ASmallDeliveryA, Outfit.CourierDress, Colorway.Cobalt, Colorway.Coral, HeyClicky.App.Portraits.SkinTone.WarmTan, Colorway.Peach),
		new PortraitCharacter("Bramble", Hairstyle.SleepyEars, Colorway.Moon, Strings.Home.CarriesAnExtraScarf, Outfit.ForestPoncho, Colorway.Moon, Colorway.Ember, HeyClicky.App.Portraits.SkinTone.Porcelain, Colorway.Cobalt),
		new PortraitCharacter("Tansy", Hairstyle.MeadowHat, Colorway.Honey, Strings.Home.PlantsLittleIdeasAnd, Outfit.GardenApron, Colorway.Mint, Colorway.Peach, HeyClicky.App.Portraits.SkinTone.Cocoa, Colorway.Honey),
		new PortraitCharacter("Nori", Hairstyle.CatKerchief, Colorway.Cobalt, Strings.Home.ExcellentCompanyForA, Outfit.CourierDress, Colorway.Violet, Colorway.Honey, HeyClicky.App.Portraits.SkinTone.Sand, Colorway.Mint),
		new PortraitCharacter("Solvi", Hairstyle.WindPart, Colorway.Ember, Strings.Home.KeepsAMapOf, Outfit.TravelCoat, Colorway.Blue, Colorway.Honey, HeyClicky.App.Portraits.SkinTone.Caramel, Colorway.Blue),
		new PortraitCharacter("Wick", Hairstyle.CandleTuft, Colorway.Ember, Strings.Home.AWarmLittleLight, Outfit.LanternRobe, Colorway.Honey, Colorway.Ember, HeyClicky.App.Portraits.SkinTone.Peach, Colorway.Honey),
		new PortraitCharacter("Pippa", Hairstyle.BerryBraids, Colorway.Peach, Strings.Home.BigPocketsForVery, Outfit.GardenApron, Colorway.Coral, Colorway.Mint, HeyClicky.App.Portraits.SkinTone.Deep, Colorway.Peach),
		new PortraitCharacter("Yarrow", Hairstyle.AcornCap, Colorway.Honey, Strings.Home.EveryLongJourneyStarts, Outfit.TravelCoat, Colorway.Ember, Colorway.Mint, HeyClicky.App.Portraits.SkinTone.Umber, Colorway.Honey),
		new PortraitCharacter("Lune", Hairstyle.MoonMantle, Colorway.Violet, Strings.Home.ListensToTheRain, Outfit.LanternRobe, Colorway.Violet, Colorway.Blue, HeyClicky.App.Portraits.SkinTone.Porcelain, Colorway.Violet)
	};

	private static readonly IReadOnlyList<PortraitCharacter> Arcade = new PortraitCharacter[10]
	{
		new PortraitCharacter("Dash", Hairstyle.HeroCap, Colorway.Coral, Strings.Home.ReadySetLetsMake, Outfit.Adventurer, Colorway.Blue, null, HeyClicky.App.Portraits.SkinTone.Peach, Colorway.Honey),
		new PortraitCharacter("Pip", Hairstyle.FoxHood, Colorway.Ember, Strings.Home.QuickPawsCleverIdeas, Outfit.MascotSuit, Colorway.Ember, null, HeyClicky.App.Portraits.SkinTone.Sand, Colorway.Mint),
		new PortraitCharacter("Rook", Hairstyle.KnightHelm, Colorway.Moon, Strings.Home.YourBraveLittleFirst, Outfit.KnightArmor, Colorway.Moon, null, HeyClicky.App.Portraits.SkinTone.Deep, Colorway.Blue),
		new PortraitCharacter("Luma", Hairstyle.Crown, Colorway.Honey, Strings.Home.RoyalMannersMischievousPlans, Outfit.RoyalDress, Colorway.Rose, null, HeyClicky.App.Portraits.SkinTone.Caramel, Colorway.Violet),
		new PortraitCharacter("Bolt", Hairstyle.Robot, Colorway.Mint, Strings.Home.BeepBoopBeautifullyDone, Outfit.SpaceSuit, Colorway.Mint, null, HeyClicky.App.Portraits.SkinTone.Cocoa, Colorway.Honey),
		new PortraitCharacter("Moss", Hairstyle.LeafCap, Colorway.Mint, Strings.Home.TakesTheScenicRoute, Outfit.Adventurer, Colorway.Mint, null, HeyClicky.App.Portraits.SkinTone.WarmTan, Colorway.Peach),
		new PortraitCharacter("Nova", Hairstyle.Pilot, Colorway.Violet, Strings.Home.EverySmallStepIs, Outfit.SpaceSuit, Colorway.Violet, null, HeyClicky.App.Portraits.SkinTone.Umber, Colorway.Coral),
		new PortraitCharacter("Bram", Hairstyle.BearHood, Colorway.Peach, Strings.Home.BigHugsSurprisinglyNimble, Outfit.MascotSuit, Colorway.Peach, null, HeyClicky.App.Portraits.SkinTone.Porcelain, Colorway.Cobalt),
		new PortraitCharacter("Jinx", Hairstyle.Jester, Colorway.Rose, Strings.Home.HasATrickOr, Outfit.RoyalDress, Colorway.Violet, null, HeyClicky.App.Portraits.SkinTone.Deep, Colorway.Moon),
		new PortraitCharacter("Finn", Hairstyle.Pirate, Colorway.Cobalt, Strings.Home.APocketSizedCaptain, Outfit.Adventurer, Colorway.Coral, null, HeyClicky.App.Portraits.SkinTone.Sand, Colorway.Ember)
	};

	private static readonly IReadOnlyList<PortraitCharacter> Ki = new PortraitCharacter[10]
	{
		new PortraitCharacter("Kiro", Hairstyle.Flame, Colorway.Cobalt, Strings.Home.SmallStanceUnreasonablyBig, Outfit.Gi, Colorway.Cobalt, null, HeyClicky.App.Portraits.SkinTone.Sand, Colorway.Cobalt),
		new PortraitCharacter("Sora", Hairstyle.Comet, Colorway.Honey, Strings.Home.AlwaysChasingTheNext, Outfit.BattleArmor, Colorway.Honey, Colorway.Blue, HeyClicky.App.Portraits.SkinTone.Cocoa, Colorway.Honey),
		new PortraitCharacter("Ren", Hairstyle.PartedSpikes, Colorway.Violet, Strings.Home.CoolHeadAPerfectly, Outfit.TrainingSuit, Colorway.Violet, null, HeyClicky.App.Portraits.SkinTone.Peach, Colorway.Violet),
		new PortraitCharacter("Aiko", Hairstyle.BladeTail, Colorway.Peach, Strings.Home.ASoftSmileAnd, Outfit.Gi, Colorway.Peach, null, HeyClicky.App.Portraits.SkinTone.Caramel, Colorway.Peach),
		new PortraitCharacter("Taro", Hairstyle.Crest, Colorway.Coral, Strings.Home.FirstToPracticeLast, Outfit.BattleArmor, Colorway.Coral, Colorway.Peach, HeyClicky.App.Portraits.SkinTone.Deep, Colorway.Coral),
		new PortraitCharacter("Nami", Hairstyle.Crescent, Colorway.Blue, Strings.Home.MakesTheHardStuff, Outfit.FlightSuit, Colorway.Blue, null, HeyClicky.App.Portraits.SkinTone.Porcelain, Colorway.Blue),
		new PortraitCharacter("Zeno", Hairstyle.Storm, Colorway.Moon, Strings.Home.QuietUntilItsTime, Outfit.TrainingSuit, Colorway.Moon, null, HeyClicky.App.Portraits.SkinTone.Umber, Colorway.Moon),
		new PortraitCharacter("Kuma", Hairstyle.MonkKnot, Colorway.Ember, Strings.Home.DeepBreathThenOne, Outfit.MonkRobe, Colorway.Ember, Colorway.Peach, HeyClicky.App.Portraits.SkinTone.WarmTan, Colorway.Ember),
		new PortraitCharacter("Rumi", Hairstyle.WindTails, Colorway.Rose, Strings.Home.TwiceTheEnergyTwice, Outfit.Gi, Colorway.Rose, null, HeyClicky.App.Portraits.SkinTone.Sand, Colorway.Rose),
		new PortraitCharacter("Iona", Hairstyle.HaloBob, Colorway.Mint, Strings.Home.ATinyExplorerWith, Outfit.FlightSuit, Colorway.Mint, null, HeyClicky.App.Portraits.SkinTone.Cocoa, Colorway.Mint)
	};

	public static PortraitCharacter For(string seed)
	{
		ulong num = 5381uL;
		byte[] bytes = Encoding.UTF8.GetBytes(seed);
		foreach (byte b in bytes)
		{
			num = num * 33 + b;
		}
		return Cast[(int)(num % (ulong)Cast.Count)];
	}

	public static IReadOnlyList<PortraitCharacter> CharactersOf(PortraitPack pack)
	{
		return pack switch
		{
			PortraitPack.PuffPals => PuffPalsDisplay, 
			PortraitPack.ClassicClouds => ClassicClouds, 
			PortraitPack.StorybookSpirits => Storybook, 
			PortraitPack.CloudClub => CloudClub, 
			PortraitPack.ArcadeAllStars => Arcade, 
			_ => Ki, 
		};
	}

	[CompilerGenerated]
	private PortraitCharacter(PortraitCharacter original)
	{
		Name = original.Name;
		Hairstyle = original.Hairstyle;
		Colorway = original.Colorway;
		Introduction = original.Introduction;
		OutfitStyle = original.OutfitStyle;
		OutfitColor = original.OutfitColor;
		AccentColor = original.AccentColor;
		SkinTone = original.SkinTone;
		EyeColor = original.EyeColor;
	}
}
