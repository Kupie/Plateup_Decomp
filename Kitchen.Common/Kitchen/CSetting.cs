using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200033A RID: 826
	public struct CSetting : IComponentData
	{
		// Token: 0x040008CD RID: 2253
		public int RestaurantSetting;

		// Token: 0x040008CE RID: 2254
		public Seed FixedSeed;
	}
}
