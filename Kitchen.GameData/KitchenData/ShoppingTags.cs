using System;

namespace KitchenData
{
	// Token: 0x0200004C RID: 76
	[Flags]
	public enum ShoppingTags
	{
		// Token: 0x0400016E RID: 366
		None = 0,
		// Token: 0x0400016F RID: 367
		Basic = 1,
		// Token: 0x04000170 RID: 368
		Decoration = 2,
		// Token: 0x04000171 RID: 369
		Technology = 4,
		// Token: 0x04000172 RID: 370
		FrontOfHouse = 8,
		// Token: 0x04000173 RID: 371
		Plumbing = 16,
		// Token: 0x04000174 RID: 372
		Cooking = 32,
		// Token: 0x04000175 RID: 373
		Automation = 64,
		// Token: 0x04000176 RID: 374
		Christmas = 128,
		// Token: 0x04000177 RID: 375
		Misc = 256,
		// Token: 0x04000178 RID: 376
		Office = 512,
		// Token: 0x04000179 RID: 377
		BlueprintUpgrader = 1024,
		// Token: 0x0400017A RID: 378
		BlueprintStore = 2048,
		// Token: 0x0400017B RID: 379
		Halloween = 4096,
		// Token: 0x0400017C RID: 380
		SpecialEvent = 8192
	}
}
