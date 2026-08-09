using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020001D5 RID: 469
	public struct CEffectRangeTiles : IEffectRange, IAttachableProperty, IComponentData
	{
		// Token: 0x0400042D RID: 1069
		public bool PassThroughWalls;

		// Token: 0x0400042E RID: 1070
		public int Tiles;
	}
}
