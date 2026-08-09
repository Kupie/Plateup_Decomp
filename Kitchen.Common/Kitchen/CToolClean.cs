using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000210 RID: 528
	public struct CToolClean : IItemProperty, IAttachableProperty, IComponentData
	{
		// Token: 0x0400058A RID: 1418
		public int WaterAppliance;

		// Token: 0x0400058B RID: 1419
		public bool CanReplace;

		// Token: 0x0400058C RID: 1420
		public bool CanRefresh;
	}
}
