using System;
using KitchenData;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200043B RID: 1083
	public struct CFranchiseItem : IComponentData
	{
		// Token: 0x04000B70 RID: 2928
		public FixedString64 Name;

		// Token: 0x04000B71 RID: 2929
		public DataObjectList Cards;

		// Token: 0x04000B72 RID: 2930
		public Seed MapSeed;
	}
}
