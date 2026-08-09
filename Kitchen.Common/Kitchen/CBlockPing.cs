using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020003D6 RID: 982
	public struct CBlockPing : IComponentData
	{
		// Token: 0x17000071 RID: 113
		// (get) Token: 0x06000AE8 RID: 2792 RVA: 0x0003022B File Offset: 0x0002E42B
		public bool PreventPing
		{
			get
			{
				return this.IsEnablingCraneMode;
			}
		}

		// Token: 0x040009E6 RID: 2534
		public bool IsEnablingCraneMode;
	}
}
