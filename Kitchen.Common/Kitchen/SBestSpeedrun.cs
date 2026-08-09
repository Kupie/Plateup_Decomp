using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000462 RID: 1122
	public struct SBestSpeedrun : IComponentData
	{
		// Token: 0x04000B9D RID: 2973
		public int Year;

		// Token: 0x04000B9E RID: 2974
		public int Week;

		// Token: 0x04000B9F RID: 2975
		public int DurationMilliseconds;

		// Token: 0x04000BA0 RID: 2976
		public float Percentile;
	}
}
