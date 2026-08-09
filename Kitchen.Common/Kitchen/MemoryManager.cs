using System;
using System.Collections.Generic;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020004E6 RID: 1254
	public static class MemoryManager
	{
		// Token: 0x06000E8B RID: 3723 RVA: 0x00012988 File Offset: 0x00010B88
		public static MemoryManagerHandle Handle(global::UnityEngine.Object obj)
		{
			return obj;
		}

		// Token: 0x06000E8C RID: 3724 RVA: 0x0003E62C File Offset: 0x0003C82C
		private static HashSet<global::UnityEngine.Object> GetObjects(MemoryManagerHandle handle, bool do_not_create = false)
		{
			HashSet<global::UnityEngine.Object> hashSet;
			if (MemoryManager.ObjectReferences.TryGetValue(handle, out hashSet))
			{
				return hashSet;
			}
			if (do_not_create)
			{
				return null;
			}
			if (MemoryManager.HashSetPool.Count > 0)
			{
				hashSet = MemoryManager.HashSetPool.Pop();
			}
			else
			{
				hashSet = new HashSet<global::UnityEngine.Object>();
			}
			MemoryManager.ObjectReferences[handle] = hashSet;
			return hashSet;
		}

		// Token: 0x06000E8D RID: 3725 RVA: 0x0003E67C File Offset: 0x0003C87C
		private static void ClearHandle(MemoryManagerHandle handle)
		{
			HashSet<global::UnityEngine.Object> hashSet;
			if (!MemoryManager.ObjectReferences.TryGetValue(handle, out hashSet))
			{
				return;
			}
			hashSet.Clear();
			MemoryManager.HashSetPool.Push(hashSet);
			MemoryManager.ObjectReferences.Remove(handle);
		}

		// Token: 0x06000E8E RID: 3726 RVA: 0x0003E6B6 File Offset: 0x0003C8B6
		public static bool Register(MemoryManagerHandle handle, global::UnityEngine.Object obj)
		{
			return MemoryManager.GetObjects(handle, false).Add(obj);
		}

		// Token: 0x06000E8F RID: 3727 RVA: 0x0003E6C8 File Offset: 0x0003C8C8
		public static void Dispose(MemoryManagerHandle handle)
		{
			HashSet<global::UnityEngine.Object> objects = MemoryManager.GetObjects(handle, true);
			if (objects != null)
			{
				foreach (global::UnityEngine.Object @object in objects)
				{
					global::UnityEngine.Object.Destroy(@object);
				}
				MemoryManager.ClearHandle(handle);
			}
		}

		// Token: 0x04000C7F RID: 3199
		private static Dictionary<MemoryManagerHandle, HashSet<global::UnityEngine.Object>> ObjectReferences = new Dictionary<MemoryManagerHandle, HashSet<global::UnityEngine.Object>>();

		// Token: 0x04000C80 RID: 3200
		private static Stack<HashSet<global::UnityEngine.Object>> HashSetPool = new Stack<HashSet<global::UnityEngine.Object>>();
	}
}
