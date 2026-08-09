using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000216 RID: 534
	public struct CProcessTool : IItemProperty, IAttachableProperty, IComponentData
	{
		// Token: 0x04000592 RID: 1426
		public int Process;

		// Token: 0x04000593 RID: 1427
		public float Factor;
	}
}
