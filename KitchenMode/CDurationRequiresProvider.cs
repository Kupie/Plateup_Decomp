using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200006D RID: 109
	public struct CDurationRequiresProvider : IApplianceProperty, IAttachableProperty, IComponentData
	{
		// Token: 0x040000B9 RID: 185
		public int RequiredItem;

		// Token: 0x040000BA RID: 186
		public int MinimumItems;
	}
}
