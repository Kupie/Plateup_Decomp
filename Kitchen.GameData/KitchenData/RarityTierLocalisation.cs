using System;
using System.Collections.Generic;
using Sirenix.Serialization;
using UnityEngine;

namespace KitchenData
{
	// Token: 0x0200009E RID: 158
	[CreateAssetMenu(fileName = "Rarity Tier Localisation", menuName = "Kitchen/Localisation/Rarity Tier")]
	public class RarityTierLocalisation : LocalisationSet<RarityTierInfo>
	{
		// Token: 0x060001BF RID: 447 RVA: 0x00008C50 File Offset: 0x00006E50
		protected override void InitialiseDefaults()
		{
		}

		// Token: 0x1700005B RID: 91
		public string this[RarityTier i]
		{
			get
			{
				string text;
				if (this.Text.TryGetValue(i, out text))
				{
					return text;
				}
				return i.ToString();
			}
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x00008C80 File Offset: 0x00006E80
		public override bool Localise(Locale locale, StringSubstitutor subs)
		{
			if (this.Info == null)
			{
				return false;
			}
			RarityTierInfo rarityTierInfo = this.Info.Get(locale);
			if (rarityTierInfo == null)
			{
				return false;
			}
			this.Text = new Dictionary<RarityTier, string>();
			foreach (KeyValuePair<RarityTier, string> keyValuePair in rarityTierInfo.Name)
			{
				this.Text.Add(keyValuePair.Key, subs.Parse(keyValuePair.Value));
			}
			return true;
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060001C2 RID: 450 RVA: 0x00008D1C File Offset: 0x00006F1C
		public override LocalisationObject<RarityTierInfo> LocalisationInfo
		{
			get
			{
				return this.Info;
			}
		}

		// Token: 0x0400033D RID: 829
		[OdinSerialize]
		public LocalisationObject<RarityTierInfo> Info;

		// Token: 0x0400033E RID: 830
		[HideInInspector]
		[NonSerialized]
		public Dictionary<RarityTier, string> Text;
	}
}
