using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020004DC RID: 1244
	public static class WorldExtensions
	{
		// Token: 0x06000E68 RID: 3688 RVA: 0x0003DF70 File Offset: 0x0003C170
		public static Entity Add<T>(this World w) where T : struct, IComponentData
		{
			Entity entity = w.EntityManager.CreateEntity();
			w.EntityManager.AddComponent<T>(entity);
			return entity;
		}

		// Token: 0x06000E69 RID: 3689 RVA: 0x0003DFA0 File Offset: 0x0003C1A0
		public static Entity Add<T>(this World w, T comp) where T : struct, IComponentData
		{
			Entity entity = w.EntityManager.CreateEntity();
			w.EntityManager.AddComponentData<T>(entity, comp);
			return entity;
		}
	}
}
