using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000133 RID: 307
	[InternalBufferCapacity(4)]
	public struct CCapturedUserInput : IBufferElementData
	{
		// Token: 0x04000329 RID: 809
		public Entity User;
	}
}
