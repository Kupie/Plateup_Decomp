using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200067F RID: 1663
	public struct SGlobalStatus : IComponentData
	{
		// Token: 0x040012B7 RID: 4791
		public RestaurantStatus Status;

		// Token: 0x040012B8 RID: 4792
		public DecorationType Theme;
	}
}
