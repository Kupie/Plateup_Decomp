using System;
using Sirenix.Serialization;
using UnityEngine;

namespace KitchenData.Localisations
{
	// Token: 0x02000111 RID: 273
	[CreateAssetMenu(fileName = "Generic Localisation", menuName = "Kitchen/Localisation/Generic")]
	public class GenericLocalisation : LocalisationSet<BasicInfo>
	{
		// Token: 0x060002EF RID: 751 RVA: 0x0000BF66 File Offset: 0x0000A166
		protected override void InitialiseDefaults()
		{
		}

		// Token: 0x060002F0 RID: 752 RVA: 0x0000BF68 File Offset: 0x0000A168
		public override bool Localise(Locale locale, StringSubstitutor subs)
		{
			if (this.Info == null)
			{
				return false;
			}
			BasicInfo basicInfo = this.Info.Get(locale);
			if (basicInfo == null)
			{
				return false;
			}
			this.Name = subs.Parse(basicInfo.Name);
			this.Description = subs.Parse(basicInfo.Description);
			return true;
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x060002F1 RID: 753 RVA: 0x0000BFBC File Offset: 0x0000A1BC
		public override LocalisationObject<BasicInfo> LocalisationInfo
		{
			get
			{
				return this.Info;
			}
		}

		// Token: 0x040004C7 RID: 1223
		[OdinSerialize]
		public LocalisationObject<BasicInfo> Info;

		// Token: 0x040004C8 RID: 1224
		[HideInInspector]
		[NonSerialized]
		public string Name = "Title";

		// Token: 0x040004C9 RID: 1225
		[HideInInspector]
		[NonSerialized]
		public string Description = "Description!";
	}
}
