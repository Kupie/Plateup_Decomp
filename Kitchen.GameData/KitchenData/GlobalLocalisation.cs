using System;
using System.Collections.Generic;
using Platforms;
using TMPro;
using UnityEngine;

namespace KitchenData
{
	// Token: 0x02000094 RID: 148
	[CreateAssetMenu(fileName = "Global Localisation", menuName = "Kitchen/Localisation/Global")]
	public class GlobalLocalisation : DictionaryLocalisation
	{
		// Token: 0x0600016D RID: 365 RVA: 0x00007EFC File Offset: 0x000060FC
		public string GetIcon(DisplayedPatienceFactor f)
		{
			string text;
			if (this.PatienceFactorIcons.TryGetValue(f, out text))
			{
				return text;
			}
			return "?";
		}

		// Token: 0x0600016E RID: 366 RVA: 0x00007F20 File Offset: 0x00006120
		public string GetIcon(PatienceReason f)
		{
			string text;
			if (this.PatienceReasonIcons.TryGetValue(f, out text))
			{
				return text;
			}
			return "?";
		}

		// Token: 0x0600016F RID: 367 RVA: 0x00007F44 File Offset: 0x00006144
		public string GetIcon(DecorationType f)
		{
			string text;
			if (this.DecorationIcons.TryGetValue(f, out text))
			{
				return text;
			}
			return "?";
		}

		// Token: 0x06000170 RID: 368 RVA: 0x00007F68 File Offset: 0x00006168
		public string GetAchievementName(string identifier)
		{
			return this["ACH_" + identifier];
		}

		// Token: 0x06000171 RID: 369 RVA: 0x00007F7B File Offset: 0x0000617B
		public string GetAchievementDescription(string identifier)
		{
			return this["ACH_" + identifier + "_DESC"];
		}

		// Token: 0x06000172 RID: 370 RVA: 0x00007F93 File Offset: 0x00006193
		public string GetAchievementDescriptionLocked(string identifier)
		{
			return this["ACH_" + identifier + "_DESC_LOCKED"];
		}

		// Token: 0x06000173 RID: 371 RVA: 0x00007FAB File Offset: 0x000061AB
		protected override void InitialiseDefaults()
		{
		}

		// Token: 0x06000174 RID: 372 RVA: 0x00007FB0 File Offset: 0x000061B0
		public string NewLocalisationNeeded(string i)
		{
			string text;
			if (this.Text.TryGetValue(i, out text))
			{
				Debug.LogError("New localisation no longer needed for " + i);
			}
			return i;
		}

		// Token: 0x06000175 RID: 373 RVA: 0x00007FE0 File Offset: 0x000061E0
		public string LocalisePlantProperty(Type t)
		{
			string text;
			if (this.Text.TryGetValue(t.Name, out text) && !string.IsNullOrEmpty(text))
			{
				return text;
			}
			string text2 = ((t.DeclaringType != null) ? t.DeclaringType.Name : t.Name);
			if (!this.Text.TryGetValue(text2, out text))
			{
				return text2;
			}
			return text;
		}

		// Token: 0x17000041 RID: 65
		public override string this[string i]
		{
			get
			{
				string text;
				if (this.Text.TryGetValue(i, out text))
				{
					return text;
				}
				string text2;
				if (this.Text.TryGetValue(i.ToUpper(), out text2))
				{
					return text2;
				}
				Debug.LogWarning("No localisation for " + i);
				return i;
			}
		}

		// Token: 0x06000177 RID: 375 RVA: 0x0000808C File Offset: 0x0000628C
		public string GetPlatformPrompt(string i)
		{
			string text = PlatformSettings.CurrentPlatformType.ToString().ToUpper();
			string text2;
			if (this.Text.TryGetValue(i + "_" + text, out text2))
			{
				return text2;
			}
			return this[i];
		}

		// Token: 0x17000042 RID: 66
		public string this[int id]
		{
			get
			{
				return this.Recipes[id];
			}
		}

		// Token: 0x17000043 RID: 67
		public PopupDetails this[PopupType popup_type]
		{
			get
			{
				return this.PopupTextLocalisation[popup_type];
			}
		}

		// Token: 0x17000044 RID: 68
		public PopupDetails this[PopupType popup_type, float f]
		{
			get
			{
				return this.PopupTextLocalisation[popup_type, f];
			}
		}

		// Token: 0x04000306 RID: 774
		public Dictionary<DisplayedPatienceFactor, string> PatienceFactorIcons;

		// Token: 0x04000307 RID: 775
		public Dictionary<PatienceReason, string> PatienceReasonIcons;

		// Token: 0x04000308 RID: 776
		public Dictionary<DecorationType, string> DecorationIcons;

		// Token: 0x04000309 RID: 777
		[SerializeField]
		public NewsItemFallbackLocalisation NewsItemFallbackLocalisation;

		// Token: 0x0400030A RID: 778
		[SerializeField]
		public StartDayWarningLocalisation StartDayWarningLocalisation;

		// Token: 0x0400030B RID: 779
		[SerializeField]
		public PopupTextLocalisation PopupTextLocalisation;

		// Token: 0x0400030C RID: 780
		[SerializeField]
		public RecipeLocalisation Recipes;

		// Token: 0x0400030D RID: 781
		[SerializeField]
		public Dictionary<Font, TMP_FontAsset> Fonts;

		// Token: 0x0400030E RID: 782
		[SerializeField]
		public ControllerIcons ControllerIcons;
	}
}
