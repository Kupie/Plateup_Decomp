using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200020C RID: 524
	public struct CApplyDecor : IItemProperty, IAttachableProperty, IComponentData
	{
		// Token: 0x04000585 RID: 1413
		public int ID;

		// Token: 0x04000586 RID: 1414
		public LayoutMaterialType Type;
	}
}
