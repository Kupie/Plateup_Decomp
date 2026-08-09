using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200045E RID: 1118
	public struct CSpeedrun : IComponentData
	{
		// Token: 0x04000B98 RID: 2968
		public Seed Seed;

		// Token: 0x04000B99 RID: 2969
		public int Year;

		// Token: 0x04000B9A RID: 2970
		public int Week;

		// Token: 0x04000B9B RID: 2971
		public int DishID;
	}
}
