using System;
using System.Linq;
using HeyClicky.Contracts;

namespace HeyClicky.App.Notch.Peek;

public static class NotchGreeting
{
	public static string? FirstName(UserProfile? user)
	{
		if ((object)user == null)
		{
			return null;
		}
		string text = user.DisplayName?.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault();
		if (text != null && text.Length > 0)
		{
			return text;
		}
		string text2 = user.Email.Split('@').FirstOrDefault();
		if (string.IsNullOrEmpty(text2))
		{
			return null;
		}
		string text3 = text2.Split((ReadOnlySpan<char>)new char[3] { '.', '_', '-' }).FirstOrDefault((string s) => s.Length > 0) ?? text2;
		ReadOnlySpan<char> readOnlySpan = new ReadOnlySpan<char>(char.ToUpperInvariant(text3[0]));
		string text4 = text3;
		return string.Concat(readOnlySpan, text4.Substring(1, text4.Length - 1));
	}

	public static string Greeting(UserProfile? user)
	{
		int hour = DateTime.Now.Hour;
		string text = FirstName(user);
		if (text != null)
		{
			if (hour >= 12)
			{
				if (hour >= 17)
				{
					return Strings.Common.EveningFirstName(text);
				}
				return Strings.Common.AfternoonFirstName(text);
			}
			return Strings.Common.MorningFirstName(text);
		}
		if (hour >= 12)
		{
			if (hour >= 17)
			{
				return Strings.Common.Evening;
			}
			return Strings.Common.Afternoon;
		}
		return Strings.Common.Morning;
	}
}
