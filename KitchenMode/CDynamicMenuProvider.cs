using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020006B0 RID: 1712
	public struct CDynamicMenuProvider : IApplianceProperty, IAttachableProperty, IComponentData
	{
		// Token: 0x0400132A RID: 4906
		public DynamicMenuType Type;
	}
}
