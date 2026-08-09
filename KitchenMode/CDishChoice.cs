using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000607 RID: 1543
	public struct CDishChoice : IComponentData
	{
		// Token: 0x04001167 RID: 4455
		public int Dish;

		// Token: 0x04001168 RID: 4456
		public FixedDishReason Reason;
	}
}
