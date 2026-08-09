using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000034 RID: 52
	public struct SClaimExpSelector : IComponentData
	{
		// Token: 0x04000089 RID: 137
		public int ExpValue;

		// Token: 0x0400008A RID: 138
		public Entity Selector;
	}
}
