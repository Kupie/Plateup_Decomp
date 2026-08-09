using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200000A RID: 10
	public interface IPackSaver
	{
		// Token: 0x0600001B RID: 27
		bool PrepareEntity(EntityManager ctx, Entity e);

		// Token: 0x0600001C RID: 28
		bool SaveEntity(EntityManager ctx, Entity e, out ISaveObject save_object);
	}
}
