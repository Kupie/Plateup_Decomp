using System;
using System.Collections.Generic;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200049F RID: 1183
	public class SystemReferenceCache<T>
	{
		// Token: 0x06000D41 RID: 3393 RVA: 0x0003AA08 File Offset: 0x00038C08
		public SystemReferenceCache(World world)
		{
			foreach (ComponentSystemBase componentSystemBase in world.Systems)
			{
				if (componentSystemBase is T)
				{
					T t = componentSystemBase as T;
					this.ReferenceCache.Add(componentSystemBase, t);
				}
			}
		}

		// Token: 0x06000D42 RID: 3394 RVA: 0x0003AA90 File Offset: 0x00038C90
		public bool Get(SystemReference reference, out T system)
		{
			return this.ReferenceCache.TryGetValue(reference, out system);
		}

		// Token: 0x04000C01 RID: 3073
		private readonly Dictionary<SystemReference, T> ReferenceCache = new Dictionary<SystemReference, T>();
	}
}
