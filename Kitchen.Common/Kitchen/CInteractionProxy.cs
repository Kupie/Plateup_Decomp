using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200010F RID: 271
	public struct CInteractionProxy : IApplianceProperty, IAttachableProperty, IComponentData
	{
		// Token: 0x040002AE RID: 686
		public Entity Target;

		// Token: 0x040002AF RID: 687
		public bool IsActive;
	}
}
