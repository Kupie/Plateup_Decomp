using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200000C RID: 12
	public interface IPackSaveObject : ISaveObject
	{
		// Token: 0x0600001E RID: 30
		bool Save(EntityManager ctx, Entity e);

		// Token: 0x0600001F RID: 31
		void Load(EntityManager ctx);
	}
}
