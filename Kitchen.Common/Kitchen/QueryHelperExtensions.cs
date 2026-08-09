using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020004F5 RID: 1269
	public static class QueryHelperExtensions
	{
		// Token: 0x06000EE4 RID: 3812 RVA: 0x0003F9C4 File Offset: 0x0003DBC4
		public static QueryHelper Query(this SystemBase system)
		{
			return new QueryHelper();
		}
	}
}
