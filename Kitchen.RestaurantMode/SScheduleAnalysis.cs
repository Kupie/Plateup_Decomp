using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000004 RID: 4
	public struct SScheduleAnalysis : IComponentData
	{
		// Token: 0x04000003 RID: 3
		public int MinGroupSize;

		// Token: 0x04000004 RID: 4
		public int MaxGroupSize;

		// Token: 0x04000005 RID: 5
		public int TotalGroups;

		// Token: 0x04000006 RID: 6
		public int TotalExtraGroups;
	}
}
