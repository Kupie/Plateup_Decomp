using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000369 RID: 873
	public struct CCustomerType : IComponentData
	{
		// Token: 0x060009FC RID: 2556 RVA: 0x00028727 File Offset: 0x00026927
		public CCustomerType(int t)
		{
			this.Type = t;
		}

		// Token: 0x04000942 RID: 2370
		public int Type;
	}
}
