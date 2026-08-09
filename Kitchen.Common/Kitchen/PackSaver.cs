using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200039A RID: 922
	[Serializable]
	public abstract class PackSaver<T> : GenericSystemBase, IPackSaver where T : struct, IPackSaveObject
	{
		// Token: 0x06000A94 RID: 2708 RVA: 0x0002E4DC File Offset: 0x0002C6DC
		public virtual bool PrepareEntity(EntityManager ctx, Entity e)
		{
			ISaveObject saveObject;
			if (this.SaveEntity(ctx, e, out saveObject))
			{
				ctx.DestroyEntity(e);
				return true;
			}
			return false;
		}

		// Token: 0x06000A95 RID: 2709 RVA: 0x0002E500 File Offset: 0x0002C700
		public bool SaveEntity(EntityManager ctx, Entity e, out ISaveObject save_object)
		{
			T t = default(T);
			bool flag = t.Save(ctx, e);
			save_object = t;
			return flag;
		}

		// Token: 0x06000A96 RID: 2710 RVA: 0x000034D0 File Offset: 0x000016D0
		protected override void OnUpdate()
		{
		}

		// Token: 0x06000A98 RID: 2712 RVA: 0x00002661 File Offset: 0x00000861
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
