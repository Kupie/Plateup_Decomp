using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000686 RID: 1670
	public struct CCustomerSpawnModifier : IComponentData
	{
		// Token: 0x040012C3 RID: 4803
		public Factor BaseCustomerMultiplier;

		// Token: 0x040012C4 RID: 4804
		public Factor PerDayCustomerMultiplier;
	}
}
