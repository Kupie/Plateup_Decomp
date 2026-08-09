using System;
using MessagePack;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020003AE RID: 942
	public static class SaveLevel
	{
		// Token: 0x06000AB0 RID: 2736 RVA: 0x0002EDD8 File Offset: 0x0002CFD8
		public static bool DoesLoadedEntityMatch(EntityManager em, Entity e)
		{
			return em.HasComponent<SPlayerLevel>(e);
		}

		// Token: 0x06000AB1 RID: 2737 RVA: 0x0002EDE4 File Offset: 0x0002CFE4
		public static bool Recreate(EntityManager save, EntityManager em, Entity e)
		{
			SaveLevel.V1 v;
			if (save.RequireComponent(e, out v))
			{
				Entity entity = em.CreateEntity(new ComponentType[] { typeof(CPersistThroughSceneChanges) });
				em.AddComponentData<SPlayerLevel>(entity, new SPlayerLevel
				{
					Level = v.Level,
					ExpProgress = v.ExpProgress
				});
				return true;
			}
			return false;
		}

		// Token: 0x06000AB2 RID: 2738 RVA: 0x0002EE50 File Offset: 0x0002D050
		public static bool Save(EntityManager em, Entity e, out SaveLevel.V1 output)
		{
			SPlayerLevel splayerLevel;
			if (em.RequireComponent(e, out splayerLevel))
			{
				output = new SaveLevel.V1
				{
					Level = splayerLevel.Level,
					ExpProgress = splayerLevel.ExpProgress
				};
				return true;
			}
			output = default(SaveLevel.V1);
			return false;
		}

		// Token: 0x020003AF RID: 943
		[MessagePackObject(false)]
		public struct V1 : IComponentData
		{
			// Token: 0x04000983 RID: 2435
			[Key(0)]
			public int Level;

			// Token: 0x04000984 RID: 2436
			[Key(1)]
			public int ExpProgress;
		}
	}
}
