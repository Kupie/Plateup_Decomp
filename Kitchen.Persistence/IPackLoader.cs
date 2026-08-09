using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200000B RID: 11
	public interface IPackLoader
	{
		// Token: 0x0600001D RID: 29
		bool LoadEntity(EntityManager ctx, ISaveObject save_object);
	}
}
