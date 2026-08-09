using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200020D RID: 525
	public struct CEquippableTool : IItemProperty, IAttachableProperty, IComponentData
	{
		// Token: 0x04000587 RID: 1415
		public bool CanHoldItems;
	}
}
