using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020004DF RID: 1247
	public struct CHeatGrant : IComponentData
	{
		// Token: 0x04000C73 RID: 3187
		public int Dish;

		// Token: 0x04000C74 RID: 3188
		public int HeatLevel;
	}
}
