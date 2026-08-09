using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000230 RID: 560
	public struct CPreventItemMerge : IItemProperty, IAttachableProperty, IComponentData
	{
		// Token: 0x040005DC RID: 1500
		public MergeCondition Condition;
	}
}
