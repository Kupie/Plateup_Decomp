using System;
using KitchenData;
using MessagePack;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020003B0 RID: 944
	public static class SaveResearch
	{
		// Token: 0x06000AB3 RID: 2739 RVA: 0x0002EE9B File Offset: 0x0002D09B
		public static bool DoesLoadedEntityMatch(EntityManager em, Entity e)
		{
			return em.HasComponent<CPartialResearch>(e);
		}

		// Token: 0x06000AB4 RID: 2740 RVA: 0x0002EEA8 File Offset: 0x0002D0A8
		public static bool Recreate(EntityManager save, EntityManager em, Entity e)
		{
			SaveResearch.V1 v;
			if (!save.RequireComponent(e, out v))
			{
				return false;
			}
			if (!GameData.Main.Has(v.ID))
			{
				return false;
			}
			Entity entity = em.CreateEntity(new ComponentType[] { typeof(CPersistThroughSceneChanges) });
			em.AddComponentData<CPartialResearch>(entity, new CPartialResearch
			{
				Upgrade = v.ID,
				ResearchProvided = v.ResearchProvided
			});
			return true;
		}

		// Token: 0x06000AB5 RID: 2741 RVA: 0x0002EF28 File Offset: 0x0002D128
		public static bool Save(EntityManager em, Entity e, out SaveResearch.V1 output)
		{
			CPartialResearch cpartialResearch;
			if (em.RequireComponent(e, out cpartialResearch))
			{
				output = new SaveResearch.V1
				{
					ID = cpartialResearch.Upgrade,
					ResearchProvided = cpartialResearch.ResearchProvided
				};
				return true;
			}
			output = default(SaveResearch.V1);
			return false;
		}

		// Token: 0x020003B1 RID: 945
		[MessagePackObject(false)]
		public struct V1 : IComponentData
		{
			// Token: 0x04000985 RID: 2437
			[Key(0)]
			public int ID;

			// Token: 0x04000986 RID: 2438
			[Key(1)]
			public int ResearchProvided;
		}
	}
}
