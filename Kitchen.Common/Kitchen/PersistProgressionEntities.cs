using System;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200039E RID: 926
	public class PersistProgressionEntities : GenericSystemBase
	{
		// Token: 0x06000AA0 RID: 2720 RVA: 0x000034D0 File Offset: 0x000016D0
		protected override void OnUpdate()
		{
		}

		// Token: 0x06000AA1 RID: 2721 RVA: 0x0002E6DC File Offset: 0x0002C8DC
		public void RemoveEntities()
		{
			Debug.Log("Deleting progression entities");
			NativeArray<Entity> allEntities = base.EntityManager.GetAllEntities(Allocator.Temp);
			foreach (Entity entity in allEntities)
			{
				if (SaveUpgrades.DoesLoadedEntityMatch(base.EntityManager, entity) || SaveLevel.DoesLoadedEntityMatch(base.EntityManager, entity) || SaveCardSets.DoesLoadedEntityMatch(base.EntityManager, entity) || SaveResearch.DoesLoadedEntityMatch(base.EntityManager, entity))
				{
					base.EntityManager.DestroyEntity(entity);
				}
			}
			allEntities.Dispose();
		}

		// Token: 0x06000AA2 RID: 2722 RVA: 0x0002E78C File Offset: 0x0002C98C
		public void AddEntitiesToSave(EntityManager save)
		{
			Debug.Log("Beginning a save");
			NativeArray<Entity> allEntities = base.EntityManager.GetAllEntities(Allocator.Temp);
			foreach (Entity entity in allEntities)
			{
				SaveUpgrades.V2 v;
				if (SaveUpgrades.Save(base.EntityManager, entity, out v))
				{
					save.AddComponentData<SaveUpgrades.V2>(save.CreateEntity(), v);
				}
				SaveLevel.V1 v2;
				if (SaveLevel.Save(base.EntityManager, entity, out v2))
				{
					save.AddComponentData<SaveLevel.V1>(save.CreateEntity(), v2);
				}
				SaveResearch.V1 v3;
				if (SaveResearch.Save(base.EntityManager, entity, out v3))
				{
					save.AddComponentData<SaveResearch.V1>(save.CreateEntity(), v3);
				}
				SaveCardSets.Save(base.EntityManager, entity, save);
			}
			allEntities.Dispose();
		}

		// Token: 0x06000AA3 RID: 2723 RVA: 0x0002E86C File Offset: 0x0002CA6C
		public void LoadEntitiesFromSave(EntityManager save)
		{
			Debug.Log("Beginning a load");
			NativeArray<Entity> allEntities = save.GetAllEntities(Allocator.Temp);
			foreach (Entity entity in allEntities)
			{
				SaveUpgrades.Recreate(save, base.EntityManager, entity);
				SaveResearch.Recreate(save, base.EntityManager, entity);
				SaveLevel.Recreate(save, base.EntityManager, entity);
				SaveCardSets.Recreate(save, base.EntityManager, entity);
			}
			allEntities.Dispose();
		}

		// Token: 0x06000AA5 RID: 2725 RVA: 0x00002661 File Offset: 0x00000861
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
