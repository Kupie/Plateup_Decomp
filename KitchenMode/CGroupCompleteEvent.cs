using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020006C1 RID: 1729
	public struct CGroupCompleteEvent : IComponentData
	{
		// Token: 0x04001346 RID: 4934
		public Entity Group;

		// Token: 0x04001347 RID: 4935
		public bool IsFailure;
	}
}
