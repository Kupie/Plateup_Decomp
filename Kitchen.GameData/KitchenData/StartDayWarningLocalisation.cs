using System;
using System.Collections.Generic;
using Kitchen;
using Sirenix.Serialization;
using UnityEngine;

namespace KitchenData
{
	// Token: 0x020000A0 RID: 160
	[CreateAssetMenu(fileName = "Start Day Warning Localisation", menuName = "Kitchen/Localisation/Start Day Warning Text")]
	public class StartDayWarningLocalisation : LocalisationSet<StartDayWarningInfo>
	{
		// Token: 0x060001CB RID: 459 RVA: 0x00008E7C File Offset: 0x0000707C
		protected override void InitialiseDefaults()
		{
		}

		// Token: 0x060001CC RID: 460 RVA: 0x00008E80 File Offset: 0x00007080
		public override bool Localise(Locale locale, StringSubstitutor subs)
		{
			if (this.Info == null)
			{
				return false;
			}
			StartDayWarningInfo startDayWarningInfo = this.Info.Get(locale);
			if (startDayWarningInfo == null)
			{
				return false;
			}
			this.Text = new Dictionary<StartDayWarning, GenericLocalisationStruct>();
			foreach (KeyValuePair<StartDayWarning, GenericLocalisationStruct> keyValuePair in startDayWarningInfo.Text)
			{
				this.Text.Add(keyValuePair.Key, new GenericLocalisationStruct
				{
					Name = subs.Parse(keyValuePair.Value.Name),
					Description = subs.Parse(keyValuePair.Value.Description)
				});
			}
			return true;
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060001CD RID: 461 RVA: 0x00008F48 File Offset: 0x00007148
		public override LocalisationObject<StartDayWarningInfo> LocalisationInfo
		{
			get
			{
				return this.Info;
			}
		}

		// Token: 0x04000341 RID: 833
		[OdinSerialize]
		public LocalisationObject<StartDayWarningInfo> Info;

		// Token: 0x04000342 RID: 834
		[HideInInspector]
		[NonSerialized]
		public Dictionary<StartDayWarning, GenericLocalisationStruct> Text;
	}
}
