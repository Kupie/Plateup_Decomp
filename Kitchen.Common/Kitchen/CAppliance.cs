using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000012 RID: 18
	public struct CAppliance : IComponentData
	{
		// Token: 0x06000039 RID: 57 RVA: 0x00002B18 File Offset: 0x00000D18
		public static implicit operator CAppliance(int t)
		{
			return new CAppliance
			{
				ID = t
			};
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00002B36 File Offset: 0x00000D36
		public static implicit operator int(CAppliance h)
		{
			return h.ID;
		}

		// Token: 0x0400001C RID: 28
		public int ID;

		// Token: 0x0400001D RID: 29
		public OccupancyLayer Layer;
	}
}
