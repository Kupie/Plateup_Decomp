using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200037D RID: 893
	[InternalBufferCapacity(12)]
	public struct CRequestWaitingForItem : IBufferElementData
	{
		// Token: 0x04000971 RID: 2417
		public MenuPhase Phase;

		// Token: 0x04000972 RID: 2418
		public int MemberIndex;
	}
}
