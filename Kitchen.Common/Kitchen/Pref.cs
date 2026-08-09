using System;
using Sirenix.Utilities;

namespace Kitchen
{
	// Token: 0x020004E7 RID: 1255
	public struct Pref
	{
		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x06000E91 RID: 3729 RVA: 0x0003E73A File Offset: 0x0003C93A
		public string StorageKey
		{
			get
			{
				return (this.Namespace.IsNullOrWhitespace() ? "" : (this.Namespace + "/")) + this.Name;
			}
		}

		// Token: 0x06000E92 RID: 3730 RVA: 0x0003E76B File Offset: 0x0003C96B
		public static implicit operator string(Pref p)
		{
			return p.StorageKey;
		}

		// Token: 0x06000E93 RID: 3731 RVA: 0x0003E774 File Offset: 0x0003C974
		public override string ToString()
		{
			return this.StorageKey;
		}

		// Token: 0x06000E94 RID: 3732 RVA: 0x0003E77C File Offset: 0x0003C97C
		private Pref(string p)
		{
			this.Name = p;
			this.Namespace = "";
		}

		// Token: 0x06000E95 RID: 3733 RVA: 0x0003E790 File Offset: 0x0003C990
		public Pref(string ns, string key)
		{
			this.Name = key;
			this.Namespace = ns;
		}

		// Token: 0x04000C81 RID: 3201
		public string Namespace;

		// Token: 0x04000C82 RID: 3202
		public string Name;

		// Token: 0x04000C83 RID: 3203
		public static Pref OverallVolume = new Pref("OverallVolume");

		// Token: 0x04000C84 RID: 3204
		public static Pref MusicVolume = new Pref("MusicVolume");

		// Token: 0x04000C85 RID: 3205
		public static Pref EffectVolume = new Pref("EffectVolume");

		// Token: 0x04000C86 RID: 3206
		public static Pref VSyncCount = new Pref("VSyncCount");

		// Token: 0x04000C87 RID: 3207
		public static Pref LiveSplitEnabled = new Pref("LiveSplitEnabled");

		// Token: 0x04000C88 RID: 3208
		public static Pref ScreenResolution = new Pref("ScreenResolution");

		// Token: 0x04000C89 RID: 3209
		public static Pref MaxFPS = new Pref("MaxFPS");

		// Token: 0x04000C8A RID: 3210
		public static Pref Quality = new Pref("Quality");

		// Token: 0x04000C8B RID: 3211
		public static Pref AccessibilityEnableNightFade = new Pref("AccessibilityEnableNightFade");

		// Token: 0x04000C8C RID: 3212
		public static Pref AccessibilityColourBlindMode = new Pref("ColourBlindMode");

		// Token: 0x04000C8D RID: 3213
		public static Pref AccessibilityWeatherVisible = new Pref("WeatherOffMode");

		// Token: 0x04000C8E RID: 3214
		public static Pref LettersSpawnInside = new Pref("LettersSpawnInside");

		// Token: 0x04000C8F RID: 3215
		public static Pref ProvideStartingEnvelopesAsParcels = new Pref("ProvideStartingEnvelopesAsParcels");

		// Token: 0x04000C90 RID: 3216
		public static Pref Localisation = new Pref("Localisation");

		// Token: 0x04000C91 RID: 3217
		public static Pref RequirePingForBlueprintInfo = new Pref("RequirePingForBlueprintInfo");

		// Token: 0x04000C92 RID: 3218
		public static Pref SeedsAffectEverything = new Pref("SeedsAffectEverything");

		// Token: 0x04000C93 RID: 3219
		public static Pref SkipNewRecipePopups = new Pref("SkipNewRecipePopups");

		// Token: 0x04000C94 RID: 3220
		public static Pref AlwaysShowRunTimer = new Pref("AlwaysShowRunTimer");

		// Token: 0x04000C95 RID: 3221
		public static Pref SpeedrunMode = new Pref("SpeedrunMode");

		// Token: 0x04000C96 RID: 3222
		public static Pref SwitchLegacyControls = new Pref("SwitchLegacyControls");

		// Token: 0x04000C97 RID: 3223
		public static Pref DishLastHeat = new Pref("DishLastHeat");

		// Token: 0x04000C98 RID: 3224
		public static Pref SettingLastChoice = new Pref("SettingLastChoice");

		// Token: 0x04000C99 RID: 3225
		public static Pref ShowChillAlways = new Pref("ShowChillAlways");
	}
}
