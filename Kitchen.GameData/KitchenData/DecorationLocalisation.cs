using System;
using System.Collections.Generic;
using Sirenix.Serialization;
using UnityEngine;

namespace KitchenData
{
	// Token: 0x02000090 RID: 144
	[CreateAssetMenu(fileName = "Decoration Localisation", menuName = "Kitchen/Localisation/Decoration")]
	public class DecorationLocalisation : LocalisationSet<DecorationBonusInfo>
	{
		// Token: 0x06000162 RID: 354 RVA: 0x00007CE4 File Offset: 0x00005EE4
		protected override void InitialiseDefaults()
		{
		}

		// Token: 0x1700003C RID: 60
		public string this[DecorationBonus b]
		{
			get
			{
				string text;
				if (this.Text.TryGetValue(b, out text))
				{
					return text;
				}
				return "";
			}
		}

		// Token: 0x06000164 RID: 356 RVA: 0x00007D0C File Offset: 0x00005F0C
		public override bool Localise(Locale locale, StringSubstitutor subs)
		{
			if (this.Info == null)
			{
				return false;
			}
			DecorationBonusInfo decorationBonusInfo = this.Info.Get(locale);
			if (decorationBonusInfo == null)
			{
				return false;
			}
			this.Text = new Dictionary<DecorationBonus, string>();
			foreach (KeyValuePair<DecorationBonus, string> keyValuePair in decorationBonusInfo.Text)
			{
				this.Text.Add(keyValuePair.Key, subs.Parse(keyValuePair.Value));
			}
			this.Icons = new Dictionary<DecorationType, string>();
			foreach (KeyValuePair<DecorationType, string> keyValuePair2 in decorationBonusInfo.Icons)
			{
				this.Icons.Add(keyValuePair2.Key, subs.Parse(keyValuePair2.Value));
			}
			return true;
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000165 RID: 357 RVA: 0x00007E0C File Offset: 0x0000600C
		public override LocalisationObject<DecorationBonusInfo> LocalisationInfo
		{
			get
			{
				return this.Info;
			}
		}

		// Token: 0x040002FC RID: 764
		[OdinSerialize]
		public LocalisationObject<DecorationBonusInfo> Info;

		// Token: 0x040002FD RID: 765
		[HideInInspector]
		[NonSerialized]
		public Dictionary<DecorationBonus, string> Text;

		// Token: 0x040002FE RID: 766
		[HideInInspector]
		[NonSerialized]
		public Dictionary<DecorationType, string> Icons;
	}
}
