using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000214 RID: 532
	public struct CToolInteractionMemory : IItemProperty, IAttachableProperty, IComponentData
	{
		// Token: 0x0400058E RID: 1422
		public Entity LastEntity;

		// Token: 0x0400058F RID: 1423
		public bool LastWasDrop;
	}
}
