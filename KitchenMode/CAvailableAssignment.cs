using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200044B RID: 1099
	public struct CAvailableAssignment : IComponentData
	{
		// Token: 0x06000C27 RID: 3111 RVA: 0x00032B23 File Offset: 0x00030D23
		public bool CanFit(CWaitingGroup group)
		{
			return this.MaxCapacity < 0 || this.MaxCapacity >= group.MemberCount;
		}

		// Token: 0x04000B75 RID: 2933
		public Entity Entity;

		// Token: 0x04000B76 RID: 2934
		public GroupState State;

		// Token: 0x04000B77 RID: 2935
		public int MaxCapacity;

		// Token: 0x04000B78 RID: 2936
		public float Attractiveness;

		// Token: 0x04000B79 RID: 2937
		public bool PrioritiseExactSize;

		// Token: 0x04000B7A RID: 2938
		public SystemReference System;
	}
}
