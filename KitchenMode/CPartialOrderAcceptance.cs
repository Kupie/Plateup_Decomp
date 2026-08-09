using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000400 RID: 1024
	public struct CPartialOrderAcceptance : IComponentData
	{
		// Token: 0x04000AC7 RID: 2759
		public int OrderIndex;

		// Token: 0x04000AC8 RID: 2760
		public int MemberIndex;

		// Token: 0x04000AC9 RID: 2761
		public Entity Group;

		// Token: 0x04000ACA RID: 2762
		public Entity Source;

		// Token: 0x04000ACB RID: 2763
		public int MaxSharers;

		// Token: 0x04000ACC RID: 2764
		public int ComponentServed;
	}
}
