using System;
using System.Collections.Generic;
using System.Linq;
using HeyClicky.Contracts;

namespace HeyClicky.Core.Dictation;

public static class DictationLanguageCatalog
{
	public const string MultilingualCode = "multi";

	public const string DefaultSpecificCode = "en";

	private static readonly string[] PopularCodes = new string[12]
	{
		"en", "es", "fr", "de", "hi", "zh", "ja", "ko", "pt", "ru",
		"ar", "it"
	};

	public static readonly IReadOnlyList<DictationLanguage> Specific = new global::_003C_003Ez__ReadOnlyArray<DictationLanguage>(new DictationLanguage[117]
	{
		new DictationLanguage("af", Strings.Dictation.Afrikaans, null),
		new DictationLanguage("am", Strings.Dictation.Amharic, "አማርኛ"),
		new DictationLanguage("ar", Strings.Dictation.Arabic, "العربية"),
		new DictationLanguage("hy", Strings.Dictation.Armenian, "Հայերեն"),
		new DictationLanguage("rup", Strings.Dictation.Aromanian, "Armãneashti"),
		new DictationLanguage("as", Strings.Dictation.Assamese, "অসম\u09c0য\u09bc\u09be"),
		new DictationLanguage("az", Strings.Dictation.Azerbaijani, "Azərbaycanca"),
		new DictationLanguage("be", Strings.Dictation.Belarusian, "Беларуская"),
		new DictationLanguage("bn", Strings.Dictation.Bengali, "ব\u09be\u0982ল\u09be"),
		new DictationLanguage("bs", Strings.Dictation.Bosnian, "Bosanski"),
		new DictationLanguage("bg", Strings.Dictation.Bulgarian, "Български"),
		new DictationLanguage("my", Strings.Dictation.Burmese, "မ\u103cန\u103aမ\u102c"),
		new DictationLanguage("yue", Strings.Dictation.Cantonese, "粵語"),
		new DictationLanguage("kea", Strings.Dictation.CapeVerdeanCreole, "Kabuverdianu"),
		new DictationLanguage("ca", Strings.Dictation.Catalan, "Català"),
		new DictationLanguage("ceb", Strings.Dictation.Cebuano, "Sinugboanon"),
		new DictationLanguage("zh", Strings.Dictation.Chinese, "中文"),
		new DictationLanguage("hr", Strings.Dictation.Croatian, "Hrvatski"),
		new DictationLanguage("cs", Strings.Dictation.Czech, "Čeština"),
		new DictationLanguage("da", Strings.Dictation.Danish, "Dansk"),
		new DictationLanguage("nl", Strings.Dictation.Dutch, "Nederlands"),
		new DictationLanguage("en", Strings.Dictation.English, null),
		new DictationLanguage("et", Strings.Dictation.Estonian, "Eesti"),
		new DictationLanguage("fi", Strings.Dictation.Finnish, "Suomi"),
		new DictationLanguage("fr", Strings.Dictation.French, "Français"),
		new DictationLanguage("gl", Strings.Dictation.Galician, "Galego"),
		new DictationLanguage("ka", Strings.Dictation.Georgian, "ქართული"),
		new DictationLanguage("de", Strings.Dictation.German, "Deutsch"),
		new DictationLanguage("el", Strings.Dictation.Greek, "Ελληνικά"),
		new DictationLanguage("gu", Strings.Dictation.Gujarati, "ગ\u0ac1જર\u0abeત\u0ac0"),
		new DictationLanguage("ha", Strings.Dictation.Hausa, null),
		new DictationLanguage("he", Strings.Dictation.Hebrew, "עברית"),
		new DictationLanguage("hi", Strings.Dictation.Hindi, "ह\u093fन\u094dद\u0940"),
		new DictationLanguage("hu", Strings.Dictation.Hungarian, "Magyar"),
		new DictationLanguage("is", Strings.Dictation.Icelandic, "Íslenska"),
		new DictationLanguage("id", Strings.Dictation.Indonesian, "Bahasa Indonesia"),
		new DictationLanguage("it", Strings.Dictation.Italian, "Italiano"),
		new DictationLanguage("ja", Strings.Dictation.Japanese, "日本語"),
		new DictationLanguage("jv", Strings.Dictation.Javanese, "Basa Jawa"),
		new DictationLanguage("kn", Strings.Dictation.Kannada, "ಕನ\u0ccdನಡ"),
		new DictationLanguage("kk", Strings.Dictation.Kazakh, "Қазақ тілі"),
		new DictationLanguage("km", Strings.Dictation.Khmer, "ខ\u17d2ម\u17c2រ"),
		new DictationLanguage("ko", Strings.Dictation.Korean, "한국어"),
		new DictationLanguage("ky", Strings.Dictation.Kyrgyz, "Кыргызча"),
		new DictationLanguage("lv", Strings.Dictation.Latvian, "Latviešu"),
		new DictationLanguage("ln", Strings.Dictation.Lingala, "Lingála"),
		new DictationLanguage("lt", Strings.Dictation.Lithuanian, "Lietuvių"),
		new DictationLanguage("mk", Strings.Dictation.Macedonian, "Македонски"),
		new DictationLanguage("ms", Strings.Dictation.Malay, "Bahasa Melayu"),
		new DictationLanguage("ml", Strings.Dictation.Malayalam, "മലയ\u0d3eള\u0d02"),
		new DictationLanguage("mt", Strings.Dictation.Maltese, "Malti"),
		new DictationLanguage("mr", Strings.Dictation.Marathi, "मर\u093eठ\u0940"),
		new DictationLanguage("mn", Strings.Dictation.Mongolian, "Монгол"),
		new DictationLanguage("ne", Strings.Dictation.Nepali, "न\u0947प\u093eल\u0940"),
		new DictationLanguage("no", Strings.Dictation.Norwegian, "Norsk bokmål"),
		new DictationLanguage("or", Strings.Dictation.Odia, "ଓଡ\u0b3c\u0b3fଆ"),
		new DictationLanguage("ps", Strings.Dictation.Pashto, "پښتو"),
		new DictationLanguage("fa", Strings.Dictation.Persian, "فارسی"),
		new DictationLanguage("pl", Strings.Dictation.Polish, "Polski"),
		new DictationLanguage("pt", Strings.Dictation.Portuguese, "Português"),
		new DictationLanguage("pa", Strings.Dictation.Punjabi, "ਪ\u0a70ਜ\u0a3eਬ\u0a40"),
		new DictationLanguage("ro", Strings.Dictation.Romanian, "Română"),
		new DictationLanguage("ru", Strings.Dictation.Russian, "Русский"),
		new DictationLanguage("sr", Strings.Dictation.Serbian, "Српски"),
		new DictationLanguage("sd", Strings.Dictation.Sindhi, "سنڌي"),
		new DictationLanguage("si", Strings.Dictation.Sinhala, "ස\u0dd2\u0d82හල"),
		new DictationLanguage("sk", Strings.Dictation.Slovak, "Slovenčina"),
		new DictationLanguage("sl", Strings.Dictation.Slovenian, "Slovenščina"),
		new DictationLanguage("so", Strings.Dictation.Somali, "Soomaali"),
		new DictationLanguage("es", Strings.Dictation.Spanish, "Español"),
		new DictationLanguage("sw", Strings.Dictation.Swahili, "Kiswahili"),
		new DictationLanguage("sv", Strings.Dictation.Swedish, "Svenska"),
		new DictationLanguage("tl", "Tagalog", "Tagalog"),
		new DictationLanguage("tg", Strings.Dictation.Tajik, "Тоҷикӣ"),
		new DictationLanguage("ta", Strings.Dictation.Tamil, "தம\u0bbfழ\u0bcd"),
		new DictationLanguage("te", Strings.Dictation.Telugu, "త\u0c46ల\u0c41గ\u0c41"),
		new DictationLanguage("th", Strings.Dictation.Thai, "ไทย"),
		new DictationLanguage("tr", Strings.Dictation.Turkish, "Türkçe"),
		new DictationLanguage("uk", Strings.Dictation.Ukrainian, "Українська"),
		new DictationLanguage("ur", Strings.Dictation.Urdu, "اردو"),
		new DictationLanguage("uz", Strings.Dictation.Uzbek, "Oʻzbekcha"),
		new DictationLanguage("vi", Strings.Dictation.Vietnamese, "Tiếng Việt"),
		new DictationLanguage("yo", Strings.Dictation.Yoruba, "Yorùbá"),
		new DictationLanguage("sq", Strings.Dictation.Albanian, "Shqip"),
		new DictationLanguage("awa", Strings.Dictation.Awadhi, "अवध\u0940"),
		new DictationLanguage("ban", Strings.Dictation.Balinese, "Basa Bali"),
		new DictationLanguage("bjn", Strings.Dictation.Banjar, "Bahasa Banjar"),
		new DictationLanguage("ba", Strings.Dictation.Bashkir, "Башҡортса"),
		new DictationLanguage("eu", Strings.Dictation.Basque, "Euskara"),
		new DictationLanguage("bem", Strings.Dictation.Bemba, "Ichibemba"),
		new DictationLanguage("bho", Strings.Dictation.Bhojpuri, "भ\u094bजप\u0941र\u0940"),
		new DictationLanguage("bug", Strings.Dictation.Buginese, "Basa Ugi"),
		new DictationLanguage("ckb", Strings.Dictation.CentralKurdish, "کوردی"),
		new DictationLanguage("hne", Strings.Dictation.Chhattisgarhi, "छत\u094dत\u0940सगढ\u093c\u0940"),
		new DictationLanguage("zh-Hant", Strings.Dictation.ChineseTraditional, "繁體中文"),
		new DictationLanguage("crh", Strings.Dictation.CrimeanTatar, "Qırımtatarca"),
		new DictationLanguage("prs", Strings.Dictation.Dari, "دری"),
		new DictationLanguage("lg", Strings.Dictation.Ganda, "Luganda"),
		new DictationLanguage("gn", Strings.Dictation.Guarani, "Avañe'ẽ"),
		new DictationLanguage("ht", Strings.Dictation.HaitianCreole, "Kreyòl ayisyen"),
		new DictationLanguage("ig", Strings.Dictation.Igbo, "Asụsụ Igbo"),
		new DictationLanguage("ilo", Strings.Dictation.Ilocano, "Ilokano"),
		new DictationLanguage("rw", Strings.Dictation.Kinyarwanda, "Ikinyarwanda"),
		new DictationLanguage("kg", Strings.Dictation.Kongo, "Kikongo"),
		new DictationLanguage("lo", Strings.Dictation.Lao, "ລາວ"),
		new DictationLanguage("ltg", Strings.Dictation.Latgalian, "Latgaļu"),
		new DictationLanguage("lb", Strings.Dictation.Luxembourgish, "Lëtzebuergesch"),
		new DictationLanguage("mag", Strings.Dictation.Magahi, "मगह\u0940"),
		new DictationLanguage("mai", Strings.Dictation.Maithili, "म\u0948थ\u093fल\u0940"),
		new DictationLanguage("min", Strings.Dictation.Minangkabau, "Baso Minangkabau"),
		new DictationLanguage("lus", Strings.Dictation.Mizo, "Mizo ṭawng"),
		new DictationLanguage("nn", Strings.Dictation.NorwegianNynorsk, "Nynorsk"),
		new DictationLanguage("ny", Strings.Dictation.Nyanja, "Chichewa"),
		new DictationLanguage("pag", Strings.Dictation.Pangasinan, null),
		new DictationLanguage("ss", Strings.Dictation.Swati, "SiSwati"),
		new DictationLanguage("ti", Strings.Dictation.Tigrinya, "ትግርኛ"),
		new DictationLanguage("ug", Strings.Dictation.Uyghur, "ئۇيغۇرچە")
	});

	public static IReadOnlyList<DictationLanguage> ForPicker()
	{
		Dictionary<string, DictationLanguage> byCode = Specific.ToDictionary((DictationLanguage l) => l.Code);
		IEnumerable<DictationLanguage> collection = from c in PopularCodes.Where(byCode.ContainsKey)
			select byCode[c];
		List<DictationLanguage> list = new List<DictationLanguage>();
		list.AddRange(collection);
		list.AddRange(Specific.Where((DictationLanguage l) => !PopularCodes.Contains(l.Code)).OrderBy<DictationLanguage, string>((DictationLanguage l) => l.DisplayName, StringComparer.Ordinal));
		return new _003C_003Ez__ReadOnlyList<DictationLanguage>(list);
	}

	public static bool IsKnownSpecific(string? code)
	{
		if (code != null)
		{
			return Specific.Any((DictationLanguage l) => l.Code == code);
		}
		return false;
	}
}
