using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200036E RID: 878
	public struct CPartOfTableSet : IComponentData
	{
		// Token: 0x06000A03 RID: 2563 RVA: 0x000287A6 File Offset: 0x000269A6
		public static implicit operator Entity(CPartOfTableSet x)
		{
			return x.TableSet;
		}

		// Token: 0x06000A04 RID: 2564 RVA: 0x000287B0 File Offset: 0x000269B0
		public static implicit operator CPartOfTableSet(Entity x)
		{
			return new CPartOfTableSet
			{
				TableSet = x
			};
		}

		// Token: 0x0400094A RID: 2378
		public Entity TableSet;
	}
}
