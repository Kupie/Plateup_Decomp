using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000399 RID: 921
	[Serializable]
	public abstract class PackLoader<T> : GenericSystemBase, IPackLoader where T : struct, IPackSaveObject
	{
		// Token: 0x06000A90 RID: 2704 RVA: 0x0002E4AC File Offset: 0x0002C6AC
		public bool LoadEntity(EntityManager ctx, ISaveObject save_object)
		{
			if (save_object is T)
			{
				T t = (T)((object)save_object);
				t.Load(ctx);
				return true;
			}
			return false;
		}

		// Token: 0x06000A91 RID: 2705 RVA: 0x000034D0 File Offset: 0x000016D0
		protected override void OnUpdate()
		{
		}

		// Token: 0x06000A93 RID: 2707 RVA: 0x00002661 File Offset: 0x00000861
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
