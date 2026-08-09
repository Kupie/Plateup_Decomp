using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000591 RID: 1425
	public struct CTemporaryApplianceInfo : IComponentData
	{
		// Token: 0x04000F73 RID: 3955
		public float RemainingLifetime;

		// Token: 0x04000F74 RID: 3956
		public Entity Interactor;
	}
}
