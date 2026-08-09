using System;
using System.Collections.Generic;

namespace Kitchen
{
	// Token: 0x020004FD RID: 1277
	public static class SetMatcher
	{
		// Token: 0x06000F0B RID: 3851 RVA: 0x0003FFB4 File Offset: 0x0003E1B4
		public static bool Difference<T1, T2>(IEnumerable<T1> set1, IEnumerable<T2> set2, ref List<T1> missing, ref List<T2> extra, Func<T1, T2, bool> is_same)
		{
			missing.Clear();
			extra.Clear();
			foreach (T2 t in set2)
			{
				extra.Add(t);
			}
			foreach (T1 t2 in set1)
			{
				bool flag = false;
				foreach (T2 t3 in extra)
				{
					if (is_same(t2, t3))
					{
						flag = true;
						extra.Remove(t3);
						break;
					}
				}
				if (!flag)
				{
					missing.Add(t2);
				}
			}
			return missing.Count == 0 && extra.Count == 0;
		}
	}
}
