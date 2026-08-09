using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200022B RID: 555
	public struct CSplittableItem : IComponentData
	{
		// Token: 0x040005BC RID: 1468
		public int SubItem;

		// Token: 0x040005BD RID: 1469
		public int RemainingCount;

		// Token: 0x040005BE RID: 1470
		public int TotalCount;

		// Token: 0x040005BF RID: 1471
		public float SplitSpeed;

		// Token: 0x040005C0 RID: 1472
		public bool AllowMergeSplit;

		// Token: 0x040005C1 RID: 1473
		public bool PreventExplicitSplit;

		// Token: 0x040005C2 RID: 1474
		public bool CopySplit;

		// Token: 0x040005C3 RID: 1475
		public bool SplitByComponents;

		// Token: 0x040005C4 RID: 1476
		public int SplitByComponentsHolder;

		// Token: 0x040005C5 RID: 1477
		public int SplitByComponentsWrapper;

		// Token: 0x040005C6 RID: 1478
		public int RefuseSplitWith;

		// Token: 0x040005C7 RID: 1479
		public bool SplitAsSelf;
	}
}
