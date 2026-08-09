using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000011 RID: 17
	public struct CCreateAppliance : IComponentData
	{
		// Token: 0x06000037 RID: 55 RVA: 0x00002AF0 File Offset: 0x00000CF0
		public static implicit operator CCreateAppliance(int t)
		{
			return new CCreateAppliance
			{
				ID = t
			};
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00002B0E File Offset: 0x00000D0E
		public static implicit operator int(CCreateAppliance h)
		{
			return h.ID;
		}

		// Token: 0x0400001A RID: 26
		public int ID;

		// Token: 0x0400001B RID: 27
		public OccupancyLayer ForceLayer;
	}
}
