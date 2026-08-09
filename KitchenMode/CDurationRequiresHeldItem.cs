using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000140 RID: 320
	public struct CDurationRequiresHeldItem : IApplianceProperty, IAttachableProperty, IComponentData
	{
		// Token: 0x040002C3 RID: 707
		public bool MustHaveItem;
	}
}
