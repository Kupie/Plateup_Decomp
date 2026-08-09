using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000078 RID: 120
	public struct CConveyTeleport : IApplianceProperty, IAttachableProperty, IComponentData
	{
		// Token: 0x040000DE RID: 222
		public Entity Target;

		// Token: 0x040000DF RID: 223
		public bool HasReceivedTeleport;

		// Token: 0x040000E0 RID: 224
		public float CurrentCooldown;

		// Token: 0x040000E1 RID: 225
		public float SendCooldown;

		// Token: 0x040000E2 RID: 226
		public int GroupID;
	}
}
