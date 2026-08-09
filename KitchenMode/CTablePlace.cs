using System;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200036D RID: 877
	[InternalBufferCapacity(8)]
	public struct CTablePlace : IBufferElementData
	{
		// Token: 0x06000A01 RID: 2561 RVA: 0x0002877E File Offset: 0x0002697E
		public static implicit operator CPosition(CTablePlace x)
		{
			return x.SeatPosition;
		}

		// Token: 0x06000A02 RID: 2562 RVA: 0x00028788 File Offset: 0x00026988
		public static implicit operator CTablePlace(CPosition x)
		{
			return new CTablePlace
			{
				SeatPosition = x
			};
		}

		// Token: 0x04000947 RID: 2375
		public CPosition SeatPosition;

		// Token: 0x04000948 RID: 2376
		public Vector3 TablePosition;

		// Token: 0x04000949 RID: 2377
		public Entity Chair;
	}
}
