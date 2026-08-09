using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020006AF RID: 1711
	public struct CDynamicMenuItem : IComponentData
	{
		// Token: 0x04001327 RID: 4903
		public int Ingredient;

		// Token: 0x04001328 RID: 4904
		public DynamicMenuType Type;

		// Token: 0x04001329 RID: 4905
		public bool HasBeenProvided;
	}
}
