using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000335 RID: 821
	[InternalBufferCapacity(16)]
	public struct CEndgameUnlock : IBufferElementData
	{
		// Token: 0x040008C6 RID: 2246
		public int UnlockID;

		// Token: 0x040008C7 RID: 2247
		public bool FromFranchise;

		// Token: 0x040008C8 RID: 2248
		public CardType Type;
	}
}
