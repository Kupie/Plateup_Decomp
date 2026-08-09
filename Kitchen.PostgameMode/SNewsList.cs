using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200001F RID: 31
	public struct SNewsList : IBufferElementData
	{
		// Token: 0x04000040 RID: 64
		public Entity Item;

		// Token: 0x02000020 RID: 32
		public struct Marker : IComponentData
		{
		}
	}
}
