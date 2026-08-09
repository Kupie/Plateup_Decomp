using System;
using Unity.Entities;
using Unity.Mathematics;

namespace Kitchen
{
	// Token: 0x0200007B RID: 123
	[InternalBufferCapacity(4)]
	public struct CGhostChairTableCandidates : IBufferElementData
	{
		// Token: 0x040000E9 RID: 233
		public Entity Table;

		// Token: 0x040000EA RID: 234
		public quaternion Rotation;
	}
}
