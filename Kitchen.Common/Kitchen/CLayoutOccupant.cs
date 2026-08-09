using System;
using KitchenData;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020002FF RID: 767
	[InternalBufferCapacity(64)]
	public struct CLayoutOccupant : IBufferElementData
	{
		// Token: 0x04000814 RID: 2068
		public Vector3 Position;

		// Token: 0x04000815 RID: 2069
		public Entity Entity;

		// Token: 0x04000816 RID: 2070
		public OccupancyLayer Layer;
	}
}
