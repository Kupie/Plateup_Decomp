using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200010B RID: 267
	[InternalBufferCapacity(4)]
	public struct CBeingActedOnBy : IBufferElementData
	{
		// Token: 0x040002A7 RID: 679
		public Entity Interactor;

		// Token: 0x040002A8 RID: 680
		public bool IsTransferOnly;
	}
}
