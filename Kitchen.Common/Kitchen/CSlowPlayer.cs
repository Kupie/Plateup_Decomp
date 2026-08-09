using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020003C7 RID: 967
	public struct CSlowPlayer : IItemProperty, IAttachableProperty, IComponentData, IApplianceProperty
	{
		// Token: 0x040009A8 RID: 2472
		public float Radius;

		// Token: 0x040009A9 RID: 2473
		public float Factor;
	}
}
