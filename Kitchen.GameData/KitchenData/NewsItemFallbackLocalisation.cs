using System;
using System.Collections.Generic;
using Sirenix.Serialization;
using UnityEngine;

namespace KitchenData
{
	// Token: 0x02000099 RID: 153
	[CreateAssetMenu(fileName = "News Item Fallback Localisation", menuName = "Kitchen/Localisation/News Item Fallback Text")]
	public class NewsItemFallbackLocalisation : LocalisationSet<NewsItemFallbackInfo>
	{
		// Token: 0x060001B3 RID: 435 RVA: 0x00008975 File Offset: 0x00006B75
		protected override void InitialiseDefaults()
		{
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x00008978 File Offset: 0x00006B78
		public override bool Localise(Locale locale, StringSubstitutor subs)
		{
			if (this.Info == null)
			{
				return false;
			}
			NewsItemFallbackInfo newsItemFallbackInfo = this.Info.Get(locale);
			if (newsItemFallbackInfo == null)
			{
				return false;
			}
			this.Text = new Dictionary<NewsItemType, GenericLocalisationStruct>();
			foreach (KeyValuePair<NewsItemType, GenericLocalisationStruct> keyValuePair in newsItemFallbackInfo.Text)
			{
				this.Text.Add(keyValuePair.Key, new GenericLocalisationStruct
				{
					Name = subs.Parse(keyValuePair.Value.Name),
					Description = subs.Parse(keyValuePair.Value.Description)
				});
			}
			return true;
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060001B5 RID: 437 RVA: 0x00008A40 File Offset: 0x00006C40
		public override LocalisationObject<NewsItemFallbackInfo> LocalisationInfo
		{
			get
			{
				return this.Info;
			}
		}

		// Token: 0x04000326 RID: 806
		[OdinSerialize]
		public LocalisationObject<NewsItemFallbackInfo> Info;

		// Token: 0x04000327 RID: 807
		[HideInInspector]
		[NonSerialized]
		public Dictionary<NewsItemType, GenericLocalisationStruct> Text;
	}
}
