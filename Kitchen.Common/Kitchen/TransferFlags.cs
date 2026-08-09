using System;

namespace Kitchen
{
	// Token: 0x02000275 RID: 629
	[Flags]
	public enum TransferFlags
	{
		// Token: 0x04000688 RID: 1672
		Null = 0,
		// Token: 0x04000689 RID: 1673
		Interaction = 1,
		// Token: 0x0400068A RID: 1674
		Drop = 2,
		// Token: 0x0400068B RID: 1675
		Holder = 4,
		// Token: 0x0400068C RID: 1676
		Storage = 8,
		// Token: 0x0400068D RID: 1677
		RequireMerge = 16,
		// Token: 0x0400068E RID: 1678
		NoReturns = 32,
		// Token: 0x0400068F RID: 1679
		Provider = 64,
		// Token: 0x04000690 RID: 1680
		RequireSplit = 128,
		// Token: 0x04000691 RID: 1681
		Split = 256,
		// Token: 0x04000692 RID: 1682
		RequireDrop = 512,
		// Token: 0x04000693 RID: 1683
		NoDrops = 1024,
		// Token: 0x04000694 RID: 1684
		ToolSlot = 2048,
		// Token: 0x04000695 RID: 1685
		ToolGrab = 4096,
		// Token: 0x04000696 RID: 1686
		TraySwapType = 8192,
		// Token: 0x04000697 RID: 1687
		Refresh = 16384,
		// Token: 0x04000698 RID: 1688
		SpecialInteraction = 32768,
		// Token: 0x04000699 RID: 1689
		OrderSatisfaction = 65536,
		// Token: 0x0400069A RID: 1690
		OnlyOrderSatisfaction = 131072,
		// Token: 0x0400069B RID: 1691
		Buffet = 262144,
		// Token: 0x0400069C RID: 1692
		PartialSatisfaction = 524288,
		// Token: 0x0400069D RID: 1693
		LooseSplit = 1048576,
		// Token: 0x0400069E RID: 1694
		AllowSourceDuplication = 2097152,
		// Token: 0x0400069F RID: 1695
		AllowAutomatedInteraction = 4194304,
		// Token: 0x040006A0 RID: 1696
		IsUsingToolStorage = 8388608
	}
}
