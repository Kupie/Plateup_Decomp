using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000305 RID: 773
	public struct CLayoutInfo : IComponentData
	{
		// Token: 0x0400081F RID: 2079
		public Entity Layout;

		// Token: 0x04000820 RID: 2080
		public int Setting;

		// Token: 0x04000821 RID: 2081
		public Seed Seed;
	}
}
