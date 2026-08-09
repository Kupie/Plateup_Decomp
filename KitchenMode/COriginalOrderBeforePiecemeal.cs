using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000401 RID: 1025
	public struct COriginalOrderBeforePiecemeal : IComponentData
	{
		// Token: 0x04000ACD RID: 2765
		public int ItemID;

		// Token: 0x04000ACE RID: 2766
		public ItemList OriginalItems;
	}
}
