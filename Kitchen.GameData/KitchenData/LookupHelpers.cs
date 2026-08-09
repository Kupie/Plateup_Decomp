using System;
using System.Collections.Generic;

namespace KitchenData
{
	// Token: 0x02000101 RID: 257
	public static class LookupHelpers
	{
		// Token: 0x060002CF RID: 719 RVA: 0x0000BAD4 File Offset: 0x00009CD4
		public static bool TryGet<T, TKey, TValue>(List<T> list, TKey key, out TValue value) where T : IListLookup<TKey, TValue>
		{
			foreach (T t in list)
			{
				if (EqualityComparer<TKey>.Default.Equals(t.Key, key))
				{
					value = t.Value;
					return true;
				}
			}
			value = default(TValue);
			return false;
		}
	}
}
