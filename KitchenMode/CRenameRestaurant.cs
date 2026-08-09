using System;
using KitchenData;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000088 RID: 136
	public struct CRenameRestaurant : IApplianceProperty, IAttachableProperty, IComponentData
	{
		// Token: 0x040000FE RID: 254
		public FixedString64 Name;
	}
}
