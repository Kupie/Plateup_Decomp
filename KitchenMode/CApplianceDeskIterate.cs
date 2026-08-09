using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200009C RID: 156
	public struct CApplianceDeskIterate : IApplianceProperty, IAttachableProperty, IComponentData
	{
		// Token: 0x04000115 RID: 277
		public float AverageTime;

		// Token: 0x04000116 RID: 278
		public bool IsLocked;

		// Token: 0x04000117 RID: 279
		public bool RequestUpdate;

		// Token: 0x04000118 RID: 280
		public float NextUpdateTime;
	}
}
