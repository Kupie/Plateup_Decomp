using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200056F RID: 1391
	public struct CInterfaceOf : IComponentData
	{
		// Token: 0x06000FE9 RID: 4073 RVA: 0x00043D57 File Offset: 0x00041F57
		public static implicit operator Entity(CInterfaceOf h)
		{
			return h.Entity;
		}

		// Token: 0x06000FEA RID: 4074 RVA: 0x00043D60 File Offset: 0x00041F60
		public static implicit operator CInterfaceOf(Entity h)
		{
			return new CInterfaceOf
			{
				Entity = h
			};
		}

		// Token: 0x04000F30 RID: 3888
		public Entity Entity;
	}
}
