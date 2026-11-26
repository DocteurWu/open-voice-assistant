namespace HeyClicky.Contracts;

public sealed record AppLanguage(string Code, string Native, string English, bool Rtl, string? Voice)
{
	public bool IsEnglish => Code == "en";
}
