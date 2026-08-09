using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000279 RID: 633
	public struct CItemTransferAccept : IComponentData
	{
		// Token: 0x040006B2 RID: 1714
		public TransferFlags Flags;

		// Token: 0x040006B3 RID: 1715
		public SystemReference ResolutionSystem;

		// Token: 0x040006B4 RID: 1716
		public Entity Proposal;

		// Token: 0x040006B5 RID: 1717
		public ItemAcceptStatus Status;

		// Token: 0x040006B6 RID: 1718
		public SystemReference PrunedBy;
	}
}
