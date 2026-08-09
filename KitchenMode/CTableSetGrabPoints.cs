using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200036C RID: 876
	[InternalBufferCapacity(8)]
	public struct CTableSetGrabPoints : IBufferElementData
	{
		// Token: 0x060009FF RID: 2559 RVA: 0x00028756 File Offset: 0x00026956
		public static implicit operator Entity(CTableSetGrabPoints x)
		{
			return x.Entity;
		}

		// Token: 0x06000A00 RID: 2560 RVA: 0x00028760 File Offset: 0x00026960
		public static implicit operator CTableSetGrabPoints(Entity x)
		{
			return new CTableSetGrabPoints
			{
				Entity = x
			};
		}

		// Token: 0x04000946 RID: 2374
		public Entity Entity;
	}
}
