using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000689 RID: 1673
	public struct SGameOver : IComponentData
	{
		// Token: 0x040012C9 RID: 4809
		public LossReason Reason;
	}
}
