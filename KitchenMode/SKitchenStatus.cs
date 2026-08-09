using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000683 RID: 1667
	public struct SKitchenStatus : IComponentData
	{
		// Token: 0x040012BE RID: 4798
		public int RemainingLives;

		// Token: 0x040012BF RID: 4799
		public int TotalLives;
	}
}
