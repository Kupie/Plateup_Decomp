using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020000A2 RID: 162
	public struct CModifyBlueprintStoreAfterDuration : IApplianceProperty, IAttachableProperty, IComponentData
	{
		// Token: 0x04000128 RID: 296
		public bool PerformUpgrade;

		// Token: 0x04000129 RID: 297
		public bool PerformCopy;

		// Token: 0x0400012A RID: 298
		public bool MakeFree;
	}
}
