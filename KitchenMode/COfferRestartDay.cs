using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000573 RID: 1395
	[Serializable]
	public struct COfferRestartDay : IComponentData
	{
		// Token: 0x04000F34 RID: 3892
		public LossReason Reason;
	}
}
