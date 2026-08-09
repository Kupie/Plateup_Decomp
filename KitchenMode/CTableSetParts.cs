using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200036B RID: 875
	[InternalBufferCapacity(8)]
	public struct CTableSetParts : IBufferElementData
	{
		// Token: 0x060009FD RID: 2557 RVA: 0x00028730 File Offset: 0x00026930
		public static implicit operator Entity(CTableSetParts x)
		{
			return x.Entity;
		}

		// Token: 0x060009FE RID: 2558 RVA: 0x00028738 File Offset: 0x00026938
		public static implicit operator CTableSetParts(Entity x)
		{
			return new CTableSetParts
			{
				Entity = x
			};
		}

		// Token: 0x04000945 RID: 2373
		public Entity Entity;
	}
}
