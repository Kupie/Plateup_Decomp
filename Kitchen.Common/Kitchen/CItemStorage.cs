using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000026 RID: 38
	public struct CItemStorage : IApplianceProperty, IAttachableProperty, IComponentData, IAttachmentLogic
	{
		// Token: 0x06000047 RID: 71 RVA: 0x00002DCE File Offset: 0x00000FCE
		public void Attach(EntityManager em, EntityCommandBuffer ecb, Entity e)
		{
			ecb.AddComponent<CItemStorage>(e, this);
			ecb.AddBuffer<CItemStored>(e);
		}

		// Token: 0x0400003A RID: 58
		public int ActiveIndex;

		// Token: 0x0400003B RID: 59
		public int Capacity;

		// Token: 0x0400003C RID: 60
		public bool IsStack;

		// Token: 0x0400003D RID: 61
		public bool PreventManualCycling;
	}
}
