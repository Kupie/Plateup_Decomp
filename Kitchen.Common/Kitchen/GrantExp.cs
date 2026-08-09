using System;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020004DE RID: 1246
	public static class GrantExp
	{
		// Token: 0x06000E6F RID: 3695 RVA: 0x0003E1C0 File Offset: 0x0003C3C0
		public static void GrantExpFromMultiplayer(int amount, int identifier, int heat_dish, int heat_level)
		{
			World createdWorld = new WorldBootstrapper("XP Grant World", GameSetupMode.Server).CreatedWorld;
			EntityManager entityManager = createdWorld.EntityManager;
			Persistence.Progress.Load(entityManager);
			NativeArray<Entity> allEntities = entityManager.GetAllEntities(Allocator.Temp);
			foreach (Entity entity in allEntities)
			{
				if (entityManager.HasComponent<CExpGrant>(entity) && entityManager.GetComponentData<CExpGrant>(entity).ExpIdentifier == identifier)
				{
					return;
				}
			}
			allEntities.Dispose();
			if (amount > 0)
			{
				entityManager.SetComponentData<CExpGrant>(entityManager.CreateEntity(new ComponentType[] { typeof(CExpGrant) }), new CExpGrant
				{
					Amount = amount,
					ExpIdentifier = identifier
				});
			}
			if (heat_dish != 0)
			{
				entityManager.SetComponentData<CHeatGrant>(entityManager.CreateEntity(new ComponentType[] { typeof(CHeatGrant) }), new CHeatGrant
				{
					Dish = heat_dish,
					HeatLevel = heat_level
				});
			}
			Persistence.Progress.Save(entityManager);
			createdWorld.Dispose();
		}
	}
}
