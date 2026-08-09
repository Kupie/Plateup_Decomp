using System;
using System.Collections.Generic;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200059F RID: 1439
	public class ComponentCache
	{
		// Token: 0x06001149 RID: 4425 RVA: 0x000481DD File Offset: 0x000463DD
		public ComponentCache(Transform transform)
		{
			this.Transform = transform;
		}

		// Token: 0x0600114A RID: 4426 RVA: 0x000481F8 File Offset: 0x000463F8
		public T Get<T>(bool skip_null_cache = false) where T : MonoBehaviour
		{
			T t;
			if (this.TryGet<T>(out t) && (!skip_null_cache || t != null))
			{
				return t;
			}
			T t2 = this.Transform.GetComponent<T>();
			if (t2 == null)
			{
				t2 = this.Transform.GetComponentInChildren<T>(true);
			}
			this.CachedComponents[typeof(T)] = t2;
			return t2;
		}

		// Token: 0x0600114B RID: 4427 RVA: 0x00048268 File Offset: 0x00046468
		public bool TryGet<T>(out T component) where T : MonoBehaviour
		{
			Type typeFromHandle = typeof(T);
			component = default(T);
			MonoBehaviour monoBehaviour;
			if (!this.CachedComponents.TryGetValue(typeFromHandle, out monoBehaviour))
			{
				return false;
			}
			component = (T)((object)monoBehaviour);
			return true;
		}

		// Token: 0x0600114C RID: 4428 RVA: 0x000482A6 File Offset: 0x000464A6
		public void Add<T>(T component) where T : MonoBehaviour
		{
			this.CachedComponents[typeof(T)] = component;
		}

		// Token: 0x0600114D RID: 4429 RVA: 0x000482C3 File Offset: 0x000464C3
		public void Clear()
		{
			this.CachedComponents.Clear();
		}

		// Token: 0x04000EC4 RID: 3780
		private Transform Transform;

		// Token: 0x04000EC5 RID: 3781
		private Dictionary<Type, MonoBehaviour> CachedComponents = new Dictionary<Type, MonoBehaviour>();
	}
}
