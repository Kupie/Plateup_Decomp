using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000384 RID: 900
	public struct CBelongsToGroup : IComponentData
	{
		// Token: 0x04000985 RID: 2437
		public Entity Group;

		// Token: 0x04000986 RID: 2438
		public int IndexInGroup;
	}
}
