using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000500 RID: 1280
	public struct CHasBrokenSubEntity : IComponentData
	{
		// Token: 0x06000E7A RID: 3706 RVA: 0x0003E3A2 File Offset: 0x0003C5A2
		public static implicit operator Entity(CHasBrokenSubEntity c)
		{
			return c.Entity;
		}

		// Token: 0x06000E7B RID: 3707 RVA: 0x0003E3AC File Offset: 0x0003C5AC
		public static implicit operator CHasBrokenSubEntity(Entity c)
		{
			return new CHasBrokenSubEntity
			{
				Entity = c
			};
		}

		// Token: 0x04000DE0 RID: 3552
		public Entity Entity;
	}
}
