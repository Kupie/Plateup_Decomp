using System;
using Kitchen.Layouts;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020002FD RID: 765
	[InternalBufferCapacity(16)]
	public struct CLayoutFeature : IBufferElementData
	{
		// Token: 0x0400080E RID: 2062
		public Vector3 Tile1;

		// Token: 0x0400080F RID: 2063
		public Vector3 Tile2;

		// Token: 0x04000810 RID: 2064
		public FeatureType Type;
	}
}
