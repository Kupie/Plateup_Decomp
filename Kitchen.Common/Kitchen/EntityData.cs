using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020004CB RID: 1227
	public struct EntityData<T1, T2, T3> where T1 : struct, IComponentData where T2 : struct, IComponentData where T3 : struct, IComponentData
	{
		// Token: 0x06000E21 RID: 3617 RVA: 0x0003D1DC File Offset: 0x0003B3DC
		public static implicit operator Entity(EntityData<T1, T2, T3> data)
		{
			return data.Entity;
		}

		// Token: 0x06000E22 RID: 3618 RVA: 0x0003D1E4 File Offset: 0x0003B3E4
		public static implicit operator T1(EntityData<T1, T2, T3> data)
		{
			return data.Value1;
		}

		// Token: 0x06000E23 RID: 3619 RVA: 0x0003D1EC File Offset: 0x0003B3EC
		public static implicit operator T2(EntityData<T1, T2, T3> data)
		{
			return data.Value2;
		}

		// Token: 0x06000E24 RID: 3620 RVA: 0x0003D1F4 File Offset: 0x0003B3F4
		public static implicit operator T3(EntityData<T1, T2, T3> data)
		{
			return data.Value3;
		}

		// Token: 0x04000C62 RID: 3170
		public Entity Entity;

		// Token: 0x04000C63 RID: 3171
		public T1 Value1;

		// Token: 0x04000C64 RID: 3172
		public T2 Value2;

		// Token: 0x04000C65 RID: 3173
		public T3 Value3;
	}
}
