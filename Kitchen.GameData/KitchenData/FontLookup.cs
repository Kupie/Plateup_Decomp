using System;
using System.Collections.Generic;
using Sirenix.Utilities;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.TextCore;

namespace KitchenData
{
	// Token: 0x02000029 RID: 41
	[CreateAssetMenu(fileName = "Font Lookup", menuName = "Kitchen/Font Lookup")]
	public class FontLookup : KitchenObject
	{
		// Token: 0x06000056 RID: 86 RVA: 0x00004048 File Offset: 0x00002248
		public void SetLocale(Locale l)
		{
			this.ClearCache();
			foreach (TMP_FontAsset tmp_FontAsset in this.BaseFonts)
			{
				if (tmp_FontAsset != null)
				{
					tmp_FontAsset.fallbackFontAssetTable.Clear();
					tmp_FontAsset.fallbackFontAssetTable.Add(this.GetFont(l, tmp_FontAsset));
				}
			}
		}

		// Token: 0x06000057 RID: 87 RVA: 0x000040C4 File Offset: 0x000022C4
		private void ValidateFont(TMP_FontAsset font)
		{
			if (!font.glyphTable.IsNullOrEmpty<Glyph>())
			{
				Debug.LogWarning(string.Format("Base font {0} has glyphs - it should contain no glyphs so that it uses fallbacks correctly", font), font);
			}
			if (font.atlasPopulationMode == AtlasPopulationMode.Dynamic)
			{
				Debug.LogWarning(string.Format("Base font {0} is Dynamic - it should be static to prevent it adding glyphs", font), font);
			}
		}

		// Token: 0x06000058 RID: 88 RVA: 0x000040FE File Offset: 0x000022FE
		private void ClearCache()
		{
			this.TempAssets.Clear();
		}

		// Token: 0x06000059 RID: 89 RVA: 0x0000410C File Offset: 0x0000230C
		private TMP_FontAsset GetFont(Locale l, TMP_FontAsset base_font)
		{
			TMP_FontAsset tmp_FontAsset;
			if (!this.Substitutions.TryGetValue(l, out tmp_FontAsset))
			{
				tmp_FontAsset = this.Substitutions[Locale.Default];
			}
			return tmp_FontAsset;
		}

		// Token: 0x04000101 RID: 257
		[FormerlySerializedAs("BaseFont")]
		public List<TMP_FontAsset> BaseFonts = new List<TMP_FontAsset>();

		// Token: 0x04000102 RID: 258
		public Dictionary<Locale, TMP_FontAsset> Substitutions = new Dictionary<Locale, TMP_FontAsset>();

		// Token: 0x04000103 RID: 259
		private HashSet<TMP_FontAsset> TempAssets = new HashSet<TMP_FontAsset>();
	}
}
