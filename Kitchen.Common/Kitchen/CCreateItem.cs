using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200021D RID: 541
	public struct CCreateItem : IComponentData
	{
		// Token: 0x060006A3 RID: 1699 RVA: 0x0001B91C File Offset: 0x00019B1C
		public static implicit operator CCreateItem(int t)
		{
			return new CCreateItem
			{
				ID = t
			};
		}

		// Token: 0x060006A4 RID: 1700 RVA: 0x0001B93A File Offset: 0x00019B3A
		public static implicit operator int(CCreateItem h)
		{
			return h.ID;
		}

		// Token: 0x0400059D RID: 1437
		public int ID;

		// Token: 0x0400059E RID: 1438
		public Entity Holder;
	}
}
