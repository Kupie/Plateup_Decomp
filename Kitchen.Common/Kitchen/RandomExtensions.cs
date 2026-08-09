using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020004CF RID: 1231
	public static class RandomExtensions
	{
		// Token: 0x06000E35 RID: 3637 RVA: 0x0003D525 File Offset: 0x0003B725
		public static T Random<T>(this List<T> list)
		{
			return list[global::UnityEngine.Random.Range(0, list.Count)];
		}

		// Token: 0x06000E36 RID: 3638 RVA: 0x0003D539 File Offset: 0x0003B739
		public static T Random<T>(this List<T> list, out int index)
		{
			index = global::UnityEngine.Random.Range(0, list.Count);
			return list[index];
		}

		// Token: 0x06000E37 RID: 3639 RVA: 0x0003D551 File Offset: 0x0003B751
		public static T Random<T>(this T[] array)
		{
			return array[global::UnityEngine.Random.Range(0, array.Length)];
		}

		// Token: 0x06000E38 RID: 3640 RVA: 0x0003D562 File Offset: 0x0003B762
		public static T Random<T>(this NativeArray<T> list) where T : struct
		{
			return list[global::UnityEngine.Random.Range(0, list.Length)];
		}

		// Token: 0x06000E39 RID: 3641 RVA: 0x0003D578 File Offset: 0x0003B778
		public static T Random<T>(this EntityQuery query) where T : struct, IComponentData
		{
			NativeArray<T> nativeArray = query.ToComponentDataArray<T>(Allocator.Temp);
			T t = nativeArray.Random<T>();
			nativeArray.Dispose();
			return t;
		}

		// Token: 0x06000E3A RID: 3642 RVA: 0x0003D59B File Offset: 0x0003B79B
		public static List<T> Shuffle<T>(this List<T> list)
		{
			return list.OrderBy((T r) => global::UnityEngine.Random.value).ToList<T>();
		}

		// Token: 0x06000E3B RID: 3643 RVA: 0x0003D5C8 File Offset: 0x0003B7C8
		public static void ShuffleInPlace<T>(this IList<T> list)
		{
			int i = list.Count;
			while (i > 1)
			{
				i--;
				int num = global::UnityEngine.Random.Range(0, i + 1);
				int num2 = num;
				int num3 = i;
				T t = list[i];
				T t2 = list[num];
				list[num2] = t;
				list[num3] = t2;
			}
		}

		// Token: 0x06000E3C RID: 3644 RVA: 0x0003D624 File Offset: 0x0003B824
		public static void ShuffleInPlace<T>(this NativeArray<T> list) where T : struct
		{
			int i = list.Length;
			while (i > 1)
			{
				i--;
				int num = global::UnityEngine.Random.Range(0, i + 1);
				int num2 = num;
				ref NativeArray<T> ptr = ref list;
				int num3 = i;
				T t = list[i];
				T t2 = list[num];
				list[num2] = t;
				ptr[num3] = t2;
			}
		}
	}
}
