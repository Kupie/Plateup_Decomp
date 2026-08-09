using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000390 RID: 912
	public struct CGroupMealPhase : IComponentData
	{
		// Token: 0x06000A18 RID: 2584 RVA: 0x00028AB6 File Offset: 0x00026CB6
		public static implicit operator MenuPhase(CGroupMealPhase p)
		{
			return p.Phase;
		}

		// Token: 0x0400098A RID: 2442
		public MenuPhase Phase;
	}
}
