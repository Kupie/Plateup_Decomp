using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020003A6 RID: 934
	[InternalBufferCapacity(32)]
	public struct CInboxQueue : IBufferElementData
	{
		// Token: 0x04000979 RID: 2425
		public Entity Item;
	}
}
