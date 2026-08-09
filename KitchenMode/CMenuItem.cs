using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020006AC RID: 1708
	public struct CMenuItem : IComponentData
	{
		// Token: 0x04001322 RID: 4898
		public int Item;

		// Token: 0x04001323 RID: 4899
		public float Weight;

		// Token: 0x04001324 RID: 4900
		public MenuPhase Phase;

		// Token: 0x04001325 RID: 4901
		public int SourceDish;
	}
}
