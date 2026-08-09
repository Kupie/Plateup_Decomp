using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000215 RID: 533
	public struct CDurationTool : IItemProperty, IAttachableProperty, IComponentData
	{
		// Token: 0x04000590 RID: 1424
		public DurationToolType Type;

		// Token: 0x04000591 RID: 1425
		public float Factor;
	}
}
