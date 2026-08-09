using System;
using Sirenix.Serialization;
using UnityEngine;

namespace KitchenData.Localisations
{
	// Token: 0x02000110 RID: 272
	[CreateAssetMenu(fileName = "Contract Localisation", menuName = "Kitchen/Localisation/Contract")]
	public class ContractLocalisation : LocalisationSet<ContractInfo>
	{
		// Token: 0x060002EB RID: 747 RVA: 0x0000BEE7 File Offset: 0x0000A0E7
		protected override void InitialiseDefaults()
		{
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x060002EC RID: 748 RVA: 0x0000BEE9 File Offset: 0x0000A0E9
		public override LocalisationObject<ContractInfo> LocalisationInfo
		{
			get
			{
				return this.Info;
			}
		}

		// Token: 0x060002ED RID: 749 RVA: 0x0000BEF4 File Offset: 0x0000A0F4
		public override bool Localise(Locale locale, StringSubstitutor subs)
		{
			if (this.Info == null)
			{
				return false;
			}
			ContractInfo contractInfo = this.Info.Get(locale);
			if (contractInfo == null)
			{
				return false;
			}
			this.Name = subs.Parse(contractInfo.Name);
			this.Description = subs.Parse(contractInfo.Description);
			return true;
		}

		// Token: 0x040004C4 RID: 1220
		[OdinSerialize]
		public LocalisationObject<ContractInfo> Info;

		// Token: 0x040004C5 RID: 1221
		[HideInInspector]
		[NonSerialized]
		public string Name = "Title";

		// Token: 0x040004C6 RID: 1222
		[HideInInspector]
		[NonSerialized]
		public string Description = "Description!";
	}
}
