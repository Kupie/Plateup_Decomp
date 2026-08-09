using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020001DD RID: 477
	[InternalBufferCapacity(8)]
	public struct CTableAffectedBy : IBufferElementData
	{
		// Token: 0x04000440 RID: 1088
		public int EffectRepresentation;

		// Token: 0x04000441 RID: 1089
		public bool Active;
	}
}
