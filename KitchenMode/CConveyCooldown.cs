using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000077 RID: 119
	public struct CConveyCooldown : IApplianceProperty, IAttachableProperty, IComponentData
	{
		// Token: 0x040000DC RID: 220
		public float Total;

		// Token: 0x040000DD RID: 221
		public float Remaining;
	}
}
