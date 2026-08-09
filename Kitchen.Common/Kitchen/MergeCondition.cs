using System;

namespace Kitchen
{
	// Token: 0x0200022F RID: 559
	public enum MergeCondition
	{
		// Token: 0x040005D4 RID: 1492
		All,
		// Token: 0x040005D5 RID: 1493
		OnlyAsWrapped,
		// Token: 0x040005D6 RID: 1494
		OnlyAsComponents,
		// Token: 0x040005D7 RID: 1495
		NoMerge,
		// Token: 0x040005D8 RID: 1496
		AsSide,
		// Token: 0x040005D9 RID: 1497
		MaintainWrapper,
		// Token: 0x040005DA RID: 1498
		OnlyWithPlate,
		// Token: 0x040005DB RID: 1499
		OnlyAsFirstSplitElement
	}
}
