using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000021 RID: 33
	public struct CNewsItem : IComponentData
	{
		// Token: 0x04000041 RID: 65
		public NewsItemType Type;

		// Token: 0x04000042 RID: 66
		public int Reward;

		// Token: 0x04000043 RID: 67
		public LossReason LossReason;
	}
}
