using System;
using System.Collections.Generic;

namespace Kitchen
{
	// Token: 0x02000019 RID: 25
	public static class ListExtensions
	{
		// Token: 0x06000025 RID: 37 RVA: 0x00002A40 File Offset: 0x00000C40
		public static bool IsEqual<T>(this List<T> list1, List<T> list2) where T : IEquatable<T>
		{
			if (list1 == null)
			{
				return list2 == null;
			}
			if (list2 == null)
			{
				return false;
			}
			if (list1.Count != list2.Count)
			{
				return false;
			}
			for (int i = 0; i < list1.Count; i++)
			{
				T t = list1[i];
				if (!t.Equals(list2[i]))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00002A9C File Offset: 0x00000C9C
		public static int GetCurrentIndex<T>(this List<T> options, T current, Func<T, T, bool> is_equal)
		{
			for (int i = 0; i < options.Count; i++)
			{
				if (is_equal(options[i], current))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00002AD0 File Offset: 0x00000CD0
		public static List<T> MakeCopy<T>(this List<T> source, List<T> dest)
		{
			dest.Clear();
			foreach (T t in source)
			{
				dest.Add(t);
			}
			return dest;
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00002B28 File Offset: 0x00000D28
		public static void Fill<T>(this List<T> input, int count, T val = default(T))
		{
			input.Clear();
			for (int i = 0; i < count; i++)
			{
				input.Add(val);
			}
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00002B50 File Offset: 0x00000D50
		public static void StripDuplicates<T>(this List<T> input)
		{
			HashSet<T> hashSet = new HashSet<T>();
			for (int i = 0; i < input.Count; i++)
			{
				if (!hashSet.Add(input[i]))
				{
					input.RemoveAt(i--);
				}
			}
		}
	}
}
