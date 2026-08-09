using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000045 RID: 69
	public struct SHeatSelector : IApplianceProperty, IAttachableProperty, IComponentData
	{
		// Token: 0x04000056 RID: 86
		public int Dish;

		// Token: 0x04000057 RID: 87
		public int Current;

		// Token: 0x04000058 RID: 88
		public int Max;

		// Token: 0x04000059 RID: 89
		public int Min;

		// Token: 0x0400005A RID: 90
		public bool HasAnyHeat;
	}
}
