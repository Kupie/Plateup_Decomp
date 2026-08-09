using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000228 RID: 552
	public struct CStoredBy : IComponentData
	{
		// Token: 0x060006B0 RID: 1712 RVA: 0x0001BAF4 File Offset: 0x00019CF4
		public static implicit operator CStoredBy(Entity e)
		{
			return new CStoredBy
			{
				Storage = e
			};
		}

		// Token: 0x060006B1 RID: 1713 RVA: 0x0001BB12 File Offset: 0x00019D12
		public static implicit operator Entity(CStoredBy h)
		{
			return h.Storage;
		}

		// Token: 0x040005B4 RID: 1460
		public Entity Storage;
	}
}
