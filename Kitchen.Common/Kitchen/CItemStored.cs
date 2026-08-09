using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000229 RID: 553
	[InternalBufferCapacity(4)]
	public struct CItemStored : IBufferElementData
	{
		// Token: 0x060006B2 RID: 1714 RVA: 0x0001BB1C File Offset: 0x00019D1C
		public static implicit operator CItemStored(Entity e)
		{
			return new CItemStored
			{
				StoredItem = e
			};
		}

		// Token: 0x060006B3 RID: 1715 RVA: 0x0001BB3A File Offset: 0x00019D3A
		public static implicit operator Entity(CItemStored h)
		{
			return h.StoredItem;
		}

		// Token: 0x040005B5 RID: 1461
		public Entity StoredItem;
	}
}
