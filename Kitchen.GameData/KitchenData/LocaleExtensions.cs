using System;
using Platforms;

namespace KitchenData
{
	// Token: 0x02000032 RID: 50
	public static class LocaleExtensions
	{
		// Token: 0x06000077 RID: 119 RVA: 0x00004A38 File Offset: 0x00002C38
		public static string NameKey(this Locale locale)
		{
			string text;
			switch (locale)
			{
			case Locale.Default:
				text = (PlatformSettings.SupportsLanguageSelection ? "SETTINGS_LOCALE_SYSTEM" : "SETTINGS_LOCALE_ENGLISH");
				break;
			case Locale.English:
				text = "SETTINGS_LOCALE_ENGLISH";
				break;
			case Locale.BlankText:
				text = "SETTINGS_LOCALE_ENGLISH";
				break;
			case Locale.French:
				text = "SETTINGS_LOCALE_FRENCH";
				break;
			case Locale.German:
				text = "SETTINGS_LOCALE_GERMAN";
				break;
			case Locale.Spanish:
				text = "SETTINGS_LOCALE_SPANISH";
				break;
			case Locale.Polish:
				text = "SETTINGS_LOCALE_POLISH";
				break;
			case Locale.Russian:
				text = "SETTINGS_LOCALE_RUSSIAN";
				break;
			case Locale.PortugueseBrazil:
				text = "SETTINGS_LOCALE_PORTBR";
				break;
			case Locale.Japanese:
				text = "SETTINGS_LOCALE_JAPANESE";
				break;
			case Locale.ChineseSimplified:
				text = "SETTINGS_LOCALE_SIMPCHINESE";
				break;
			case Locale.ChineseTraditional:
				text = "SETTINGS_LOCALE_TRADCHINESE";
				break;
			case Locale.Korean:
				text = "SETTINGS_LOCALE_KOREAN";
				break;
			case Locale.Turkish:
				text = "SETTINGS_LOCALE_TURKISH";
				break;
			default:
				text = "SETTINGS_LOCALE_ENGLISH";
				break;
			}
			return text;
		}
	}
}
