using System;
using System.Collections.Generic;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020004D2 RID: 1234
	public static class DynamicBufferExtensions
	{
		// Token: 0x06000E45 RID: 3653 RVA: 0x0003D790 File Offset: 0x0003B990
		public static void Cache<T>(this DynamicBuffer<T> buffer, List<T> list) where T : struct, IBufferElementData
		{
			list.Clear();
			foreach (T t in buffer)
			{
				list.Add(t);
			}
		}

		// Token: 0x06000E46 RID: 3654 RVA: 0x0003D7E8 File Offset: 0x0003B9E8
		public static void CopyToArray<T>(this DynamicBuffer<T> buffer, T[] array, int offset = 0) where T : struct, IBufferElementData
		{
			int length = buffer.Length;
			for (int i = 0; i < length; i++)
			{
				array[offset + i] = buffer[i];
			}
		}
	}
}
