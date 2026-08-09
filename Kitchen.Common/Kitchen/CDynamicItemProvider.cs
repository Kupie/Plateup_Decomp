using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200001B RID: 27
	public struct CDynamicItemProvider : IApplianceProperty, IAttachableProperty, IComponentData
	{
		// Token: 0x04000031 RID: 49
		public ItemStorage StorageFlags;
	}
}
