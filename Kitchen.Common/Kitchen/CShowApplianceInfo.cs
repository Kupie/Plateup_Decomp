using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200001C RID: 28
	public struct CShowApplianceInfo : IComponentData
	{
		// Token: 0x04000032 RID: 50
		public int Appliance;

		// Token: 0x04000033 RID: 51
		public int Price;

		// Token: 0x04000034 RID: 52
		public bool ShowPrice;
	}
}
