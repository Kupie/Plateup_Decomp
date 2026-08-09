using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020001C8 RID: 456
	public struct CAttachedEffect : IComponentData
	{
		// Token: 0x04000425 RID: 1061
		public Entity Parent;

		// Token: 0x04000426 RID: 1062
		public int Source;
	}
}
