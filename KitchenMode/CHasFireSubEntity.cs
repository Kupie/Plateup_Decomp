using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020004FC RID: 1276
	public struct CHasFireSubEntity : IComponentData
	{
		// Token: 0x06000E78 RID: 3704 RVA: 0x0003E379 File Offset: 0x0003C579
		public static implicit operator Entity(CHasFireSubEntity c)
		{
			return c.Entity;
		}

		// Token: 0x06000E79 RID: 3705 RVA: 0x0003E384 File Offset: 0x0003C584
		public static implicit operator CHasFireSubEntity(Entity c)
		{
			return new CHasFireSubEntity
			{
				Entity = c
			};
		}

		// Token: 0x04000DDF RID: 3551
		public Entity Entity;
	}
}
