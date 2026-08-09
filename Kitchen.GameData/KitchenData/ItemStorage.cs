using System;

namespace KitchenData
{
	// Token: 0x02000087 RID: 135
	[Flags]
	public enum ItemStorage
	{
		// Token: 0x0400029E RID: 670
		None = 0,
		// Token: 0x0400029F RID: 671
		Small = 1,
		// Token: 0x040002A0 RID: 672
		StackableFood = 2,
		// Token: 0x040002A1 RID: 673
		OutsideRubbish = 4,
		// Token: 0x040002A2 RID: 674
		Dish = 8,
		// Token: 0x040002A3 RID: 675
		DirtyDish = 16
	}
}
