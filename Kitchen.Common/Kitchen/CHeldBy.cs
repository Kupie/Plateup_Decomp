using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000220 RID: 544
	public struct CHeldBy : IComponentData
	{
		// Token: 0x060006A8 RID: 1704 RVA: 0x0001B978 File Offset: 0x00019B78
		public static implicit operator CHeldBy(Entity e)
		{
			return new CHeldBy
			{
				Holder = e
			};
		}

		// Token: 0x060006A9 RID: 1705 RVA: 0x0001B996 File Offset: 0x00019B96
		public static implicit operator Entity(CHeldBy h)
		{
			return h.Holder;
		}

		// Token: 0x040005AB RID: 1451
		public Entity Holder;
	}
}
