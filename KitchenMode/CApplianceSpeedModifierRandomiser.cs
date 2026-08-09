using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020001D8 RID: 472
	public struct CApplianceSpeedModifierRandomiser : IApplianceProperty, IAttachableProperty, IComponentData
	{
		// Token: 0x04000433 RID: 1075
		public float MinimumSpeed;

		// Token: 0x04000434 RID: 1076
		public float MaximumSpeed;

		// Token: 0x04000435 RID: 1077
		public float SwitchPeriod;
	}
}
