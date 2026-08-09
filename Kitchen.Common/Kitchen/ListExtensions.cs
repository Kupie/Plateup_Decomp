using System;
using System.Collections.Generic;

namespace Kitchen
{
	// Token: 0x020004D6 RID: 1238
	public static class ListExtensions
	{
		// Token: 0x06000E51 RID: 3665 RVA: 0x0003DC1C File Offset: 0x0003BE1C
		public static T Wrap<T>(this List<T> list, ref int index)
		{
			return list[index % list.Count];
		}
	}
}
