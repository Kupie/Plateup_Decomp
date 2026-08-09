using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020004CC RID: 1228
	public static class EntityLookup
	{
		// Token: 0x06000E25 RID: 3621 RVA: 0x0003D1FC File Offset: 0x0003B3FC
		public static EntityLookup<T, NullType, NullType> Create<T>(EntityQuery query) where T : struct, IComponentData
		{
			return new EntityLookup<T, NullType, NullType>(query);
		}

		// Token: 0x06000E26 RID: 3622 RVA: 0x0003D204 File Offset: 0x0003B404
		public static EntityLookup<TA, TB, NullType> Create<TA, TB>(EntityQuery query) where TA : struct, IComponentData where TB : struct, IComponentData
		{
			return new EntityLookup<TA, TB, NullType>(query);
		}

		// Token: 0x06000E27 RID: 3623 RVA: 0x0003D20C File Offset: 0x0003B40C
		public static EntityLookup<TA, TB, TC> Create<TA, TB, TC>(EntityQuery query) where TA : struct, IComponentData where TB : struct, IComponentData where TC : struct, IComponentData
		{
			return new EntityLookup<TA, TB, TC>(query);
		}
	}
}
