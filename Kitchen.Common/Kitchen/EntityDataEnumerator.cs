using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020004CD RID: 1229
	public struct EntityDataEnumerator<T1, T2, T3> where T1 : struct, IComponentData where T2 : struct, IComponentData where T3 : struct, IComponentData
	{
		// Token: 0x06000E28 RID: 3624 RVA: 0x0003D214 File Offset: 0x0003B414
		public EntityDataEnumerator(EntityLookup<T1, T2, T3> lookup)
		{
			this.Lookup = lookup;
			this.Index = -1;
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x06000E29 RID: 3625 RVA: 0x0003D224 File Offset: 0x0003B424
		public EntityData<T1, T2, T3> Current
		{
			get
			{
				return this.Lookup.Get(this.Index);
			}
		}

		// Token: 0x06000E2A RID: 3626 RVA: 0x0003D248 File Offset: 0x0003B448
		public bool MoveNext()
		{
			this.Index++;
			return this.Index < this.Lookup.Count;
		}

		// Token: 0x06000E2B RID: 3627 RVA: 0x0003D279 File Offset: 0x0003B479
		public EntityDataEnumerator<T1, T2, T3> GetEnumerator()
		{
			return this;
		}

		// Token: 0x04000C66 RID: 3174
		private readonly EntityLookup<T1, T2, T3> Lookup;

		// Token: 0x04000C67 RID: 3175
		private int Index;
	}
}
