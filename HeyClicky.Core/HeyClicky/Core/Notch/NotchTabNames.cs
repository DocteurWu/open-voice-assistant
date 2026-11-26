using HeyClicky.Contracts;

namespace HeyClicky.Core.Notch;

public static class NotchTabNames
{
	public static string RawValue(this NotchTab tab)
	{
		return tab switch
		{
			NotchTab.Home => "home", 
			NotchTab.Chat => "chat", 
			NotchTab.Settings => "settings", 
			_ => "document", 
		};
	}

	public static string Title(this NotchTab tab)
	{
		return tab switch
		{
			NotchTab.Home => Strings.Notch.Home, 
			NotchTab.Chat => Strings.Notch.Chat, 
			NotchTab.Settings => Strings.Notch.Settings, 
			_ => Strings.Common.Document, 
		};
	}

	public static string RawValue(this NotchSettingsSection section)
	{
		if (section == NotchSettingsSection.Referral)
		{
			return "referral";
		}
		return section.ToString().ToLowerInvariant();
	}
}
