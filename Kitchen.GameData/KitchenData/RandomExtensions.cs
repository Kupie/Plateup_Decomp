using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace KitchenData
{
	// Token: 0x02000102 RID: 258
	public static class RandomExtensions
	{
		// Token: 0x060002D0 RID: 720 RVA: 0x0000BB58 File Offset: 0x00009D58
		public static T Random<T>(this List<T> list)
		{
			return list[global::UnityEngine.Random.Range(0, list.Count)];
		}

		// Token: 0x060002D1 RID: 721 RVA: 0x0000BB6C File Offset: 0x00009D6C
		public static T Random<T>(this T[] array)
		{
			return array[global::UnityEngine.Random.Range(0, array.Length)];
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x0000BB7D File Offset: 0x00009D7D
		public static T Random<T>(this NativeArray<T> list) where T : struct
		{
			return list[global::UnityEngine.Random.Range(0, list.Length)];
		}

		// Token: 0x060002D3 RID: 723 RVA: 0x0000BB94 File Offset: 0x00009D94
		public static T Random<T>(this EntityQuery query) where T : struct, IComponentData
		{
			NativeArray<T> nativeArray = query.ToComponentDataArray<T>(Allocator.Temp);
			T t = nativeArray.Random<T>();
			nativeArray.Dispose();
			return t;
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x0000BBB7 File Offset: 0x00009DB7
		public static List<T> Shuffle<T>(this List<T> list)
		{
			return list.OrderBy((T r) => global::UnityEngine.Random.value).ToList<T>();
		}
	}
}
