using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000458 RID: 1112
	public struct SRunHeat : IComponentData
	{
		// Token: 0x04000B90 RID: 2960
		public int Dish;

		// Token: 0x04000B91 RID: 2961
		public int Level;

		// Token: 0x04000B92 RID: 2962
		public bool HasAddedCards;
	}
}
