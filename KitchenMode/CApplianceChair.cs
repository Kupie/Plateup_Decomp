using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000079 RID: 121
	public struct CApplianceChair : IApplianceProperty, IAttachableProperty, IComponentData
	{
		// Token: 0x040000E3 RID: 227
		public bool IsInUse;

		// Token: 0x040000E4 RID: 228
		public Entity Occupant;
	}
}
