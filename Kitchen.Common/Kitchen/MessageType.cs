using System;

namespace Kitchen
{
	// Token: 0x02000544 RID: 1348
	public enum MessageType
	{
		// Token: 0x04000D76 RID: 3446
		ViewUpdate,
		// Token: 0x04000D77 RID: 3447
		ViewReparent,
		// Token: 0x04000D78 RID: 3448
		SpecificViewUpdate,
		// Token: 0x04000D79 RID: 3449
		CreateView,
		// Token: 0x04000D7A RID: 3450
		DestroyView,
		// Token: 0x04000D7B RID: 3451
		Command,
		// Token: 0x04000D7C RID: 3452
		ViewPositionUpdate,
		// Token: 0x04000D7D RID: 3453
		MaintainInBounds
	}
}
