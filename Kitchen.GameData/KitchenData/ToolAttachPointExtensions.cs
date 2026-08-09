using System;

namespace KitchenData
{
	// Token: 0x02000089 RID: 137
	public static class ToolAttachPointExtensions
	{
		// Token: 0x0600014A RID: 330 RVA: 0x00007846 File Offset: 0x00005A46
		public static bool HasFreeHand(this ToolAttachPoint tap)
		{
			return tap == ToolAttachPoint.Hand || tap == ToolAttachPoint.HandFlat;
		}
	}
}
