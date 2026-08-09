using System;

namespace KitchenData
{
	// Token: 0x02000071 RID: 113
	[Flags]
	public enum DisplayedPatienceFactor
	{
		// Token: 0x0400024E RID: 590
		None = 0,
		// Token: 0x0400024F RID: 591
		PlayerInView = 1,
		// Token: 0x04000250 RID: 592
		PlayerNearby = 2,
		// Token: 0x04000251 RID: 593
		MessNearby = 4
	}
}
