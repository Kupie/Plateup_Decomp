using System;
using UnityEngine;

namespace KitchenData
{
	// Token: 0x02000070 RID: 112
	[CreateAssetMenu(fileName = "Effect Representation", menuName = "Kitchen/Effect Representation", order = 3)]
	public class EffectRepresentation : LocalisedGameDataObject<EffectInfo>
	{
		// Token: 0x06000108 RID: 264 RVA: 0x00006F51 File Offset: 0x00005151
		protected override void InitialiseDefaults()
		{
		}

		// Token: 0x06000109 RID: 265 RVA: 0x00006F54 File Offset: 0x00005154
		public override bool Localise(Locale locale, StringSubstitutor subs)
		{
			if (this.Info == null)
			{
				return false;
			}
			EffectInfo effectInfo = this.Info.Get(locale);
			if (effectInfo == null)
			{
				return false;
			}
			this.Name = subs.Parse(effectInfo.Name);
			this.Description = subs.Parse(effectInfo.Description);
			this.Icon = subs.Parse(effectInfo.Icon);
			return true;
		}

		// Token: 0x0400024A RID: 586
		public string Name;

		// Token: 0x0400024B RID: 587
		public string Description;

		// Token: 0x0400024C RID: 588
		public string Icon;
	}
}
