using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000087 RID: 135
	public struct CSeededRunInfo : IComponentData
	{
		// Token: 0x04000156 RID: 342
		public Seed FixedSeed;

		// Token: 0x04000157 RID: 343
		public bool IsSeedOverride;
	}
}
