using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000685 RID: 1669
	public struct SKitchenParameters : IComponentData
	{
		// Token: 0x040012C1 RID: 4801
		public KitchenParameters Parameters;

		// Token: 0x040012C2 RID: 4802
		public static readonly SKitchenParameters Defaults = new SKitchenParameters
		{
			Parameters = new KitchenParameters
			{
				CustomersPerHour = 1f,
				MinimumGroupSize = 1,
				MaximumGroupSize = 2
			}
		};
	}
}
