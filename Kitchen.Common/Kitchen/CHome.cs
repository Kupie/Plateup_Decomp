using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000222 RID: 546
	public struct CHome : IComponentData
	{
		// Token: 0x060006AC RID: 1708 RVA: 0x0001B9C8 File Offset: 0x00019BC8
		public static implicit operator CHome(Entity e)
		{
			return new CHome
			{
				Holder = e
			};
		}

		// Token: 0x060006AD RID: 1709 RVA: 0x0001B9E6 File Offset: 0x00019BE6
		public static implicit operator Entity(CHome h)
		{
			return h.Holder;
		}

		// Token: 0x040005AD RID: 1453
		public Entity Holder;
	}
}
