using System;

namespace KitchenData
{
	// Token: 0x02000086 RID: 134
	[Flags]
	public enum ItemCategory
	{
		// Token: 0x04000293 RID: 659
		Generic = 0,
		// Token: 0x04000294 RID: 660
		Crates = 1,
		// Token: 0x04000295 RID: 661
		Documents = 2,
		// Token: 0x04000296 RID: 662
		MenuChoice = 4,
		// Token: 0x04000297 RID: 663
		LayoutChoice = 8,
		// Token: 0x04000298 RID: 664
		ProviderOnly = 16,
		// Token: 0x04000299 RID: 665
		Plant = 32,
		// Token: 0x0400029A RID: 666
		Contract = 64,
		// Token: 0x0400029B RID: 667
		NonLoadoutCrate = 128,
		// Token: 0x0400029C RID: 668
		PlantSapling = 256
	}
}
