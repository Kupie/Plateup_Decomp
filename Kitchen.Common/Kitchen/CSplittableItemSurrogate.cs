using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200022C RID: 556
	public struct CSplittableItemSurrogate : IComponentData, TypeHash.ISurrogate<CSplittableItem>, TypeHash.ISurrogate
	{
		// Token: 0x060006B4 RID: 1716 RVA: 0x0001BB44 File Offset: 0x00019D44
		public IComponentData Convert()
		{
			return new CSplittableItem
			{
				SubItem = this.SubItem,
				RemainingCount = this.RemainingCount,
				TotalCount = this.TotalCount,
				SplitSpeed = this.SplitSpeed,
				AllowMergeSplit = this.AllowMergeSplit,
				PreventExplicitSplit = this.PreventExplicitSplit,
				CopySplit = this.CopySplit,
				SplitByComponents = this.SplitByComponents,
				SplitByComponentsHolder = this.SplitByComponentsHolder,
				RefuseSplitWith = this.RefuseSplitWith,
				SplitAsSelf = this.SplitAsSelf,
				SplitByComponentsWrapper = 0
			};
		}

		// Token: 0x040005C8 RID: 1480
		public int SubItem;

		// Token: 0x040005C9 RID: 1481
		public int RemainingCount;

		// Token: 0x040005CA RID: 1482
		public int TotalCount;

		// Token: 0x040005CB RID: 1483
		public float SplitSpeed;

		// Token: 0x040005CC RID: 1484
		public bool AllowMergeSplit;

		// Token: 0x040005CD RID: 1485
		public bool PreventExplicitSplit;

		// Token: 0x040005CE RID: 1486
		public bool CopySplit;

		// Token: 0x040005CF RID: 1487
		public bool SplitByComponents;

		// Token: 0x040005D0 RID: 1488
		public int SplitByComponentsHolder;

		// Token: 0x040005D1 RID: 1489
		public int RefuseSplitWith;

		// Token: 0x040005D2 RID: 1490
		public bool SplitAsSelf;
	}
}
