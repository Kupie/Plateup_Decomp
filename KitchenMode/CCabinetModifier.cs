using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200009F RID: 159
	public struct CCabinetModifier : IApplianceProperty, IAttachableProperty, IComponentData, IEffectType
	{
		// Token: 0x060000DE RID: 222 RVA: 0x000068A4 File Offset: 0x00004AA4
		public void Combine(CCabinetModifier other)
		{
			this.Upgrades |= other.Upgrades;
			this.Duplicates |= other.Duplicates;
			this.MakesFree |= other.MakesFree;
			this.DisablesDeskAfterImprovement |= other.DisablesDeskAfterImprovement;
		}

		// Token: 0x060000DF RID: 223 RVA: 0x000068FD File Offset: 0x00004AFD
		public void Reset()
		{
			this.Upgrades = this.DefaultUpgrades;
			this.Duplicates = this.DefaultDuplicates;
			this.MakesFree = this.DefaultMakesFree;
			this.DisablesDeskAfterImprovement = this.DefaultDisablesDeskAfterImprovement;
		}

		// Token: 0x0400011A RID: 282
		public bool Upgrades;

		// Token: 0x0400011B RID: 283
		public bool Duplicates;

		// Token: 0x0400011C RID: 284
		public bool MakesFree;

		// Token: 0x0400011D RID: 285
		public bool DisablesDeskAfterImprovement;

		// Token: 0x0400011E RID: 286
		public bool DefaultUpgrades;

		// Token: 0x0400011F RID: 287
		public bool DefaultDuplicates;

		// Token: 0x04000120 RID: 288
		public bool DefaultMakesFree;

		// Token: 0x04000121 RID: 289
		public bool DefaultDisablesDeskAfterImprovement;
	}
}
