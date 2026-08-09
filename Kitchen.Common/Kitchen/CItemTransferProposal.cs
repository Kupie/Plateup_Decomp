using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000277 RID: 631
	public struct CItemTransferProposal : IComponentData
	{
		// Token: 0x040006A1 RID: 1697
		public SystemReference ResolutionSystem;

		// Token: 0x040006A2 RID: 1698
		public SystemReference PrunedBy;

		// Token: 0x040006A3 RID: 1699
		public Entity Item;

		// Token: 0x040006A4 RID: 1700
		public ItemTransferStatus Status;

		// Token: 0x040006A5 RID: 1701
		public TransferFlags Flags;

		// Token: 0x040006A6 RID: 1702
		public Entity Source;

		// Token: 0x040006A7 RID: 1703
		public Entity Destination;

		// Token: 0x040006A8 RID: 1704
		public CItem ItemData;

		// Token: 0x040006A9 RID: 1705
		public int ItemType;

		// Token: 0x040006AA RID: 1706
		public ItemList ItemComponents;

		// Token: 0x040006AB RID: 1707
		public MergeCondition MergeCondition;

		// Token: 0x040006AC RID: 1708
		public int RefuseMergeWith;
	}
}
