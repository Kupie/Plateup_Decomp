using System;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000334 RID: 820
	public struct SEndgameStats : IComponentData
	{
		// Token: 0x040008BF RID: 2239
		public bool IsExpGrant;

		// Token: 0x040008C0 RID: 2240
		public bool IsFranchiseScrap;

		// Token: 0x040008C1 RID: 2241
		public int DayReached;

		// Token: 0x040008C2 RID: 2242
		public int ExpGrant;

		// Token: 0x040008C3 RID: 2243
		public bool IsFranchiseCreation;

		// Token: 0x040008C4 RID: 2244
		public int FranchiseTier;

		// Token: 0x040008C5 RID: 2245
		public FixedString32 Name;
	}
}
