using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000068 RID: 104
	public struct CBreakIfBadDuration : IApplianceProperty, IAttachableProperty, IComponentData
	{
		// Token: 0x040000B5 RID: 181
		public bool CatchFire;

		// Token: 0x040000B6 RID: 182
		public bool TriggeredByNoProcess;

		// Token: 0x040000B7 RID: 183
		public bool TriggeredByBadProcess;
	}
}
