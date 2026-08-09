using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000052 RID: 82
	public struct CCleanAppliance : IApplianceProperty, IAttachableProperty, IComponentData
	{
		// Token: 0x0400009D RID: 157
		public int WaterAppliance;

		// Token: 0x0400009E RID: 158
		public bool CanReplace;
	}
}
