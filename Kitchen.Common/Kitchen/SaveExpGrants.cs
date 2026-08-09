using System;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020003AD RID: 941
	public class SaveExpGrants : GenericSystemBase
	{
		// Token: 0x06000AA9 RID: 2729 RVA: 0x0002EBF1 File Offset: 0x0002CDF1
		protected override void Initialise()
		{
			this.ExpGrants = base.GetEntityQuery(new ComponentType[] { typeof(CExpGrant) });
		}

		// Token: 0x06000AAA RID: 2730 RVA: 0x000034D0 File Offset: 0x000016D0
		protected override void OnUpdate()
		{
		}

		// Token: 0x06000AAB RID: 2731 RVA: 0x0002EC1C File Offset: 0x0002CE1C
		public void RemoveEntities()
		{
			NativeArray<Entity> allEntities = base.EntityManager.GetAllEntities(Allocator.Temp);
			foreach (Entity entity in allEntities)
			{
				if (base.EntityManager.HasComponent<CExpGrant>(entity))
				{
					base.EntityManager.DestroyEntity(entity);
				}
			}
			allEntities.Dispose();
		}

		// Token: 0x06000AAC RID: 2732 RVA: 0x0002EC9C File Offset: 0x0002CE9C
		public void AddEntitiesToSave(EntityManager dst)
		{
			foreach (CExpGrant cexpGrant in this.ExpGrants.ToComponentDataArray<CExpGrant>(Allocator.Temp))
			{
				Entity entity = dst.CreateEntity(new ComponentType[] { typeof(CExpGrant) });
				dst.SetComponentData<CExpGrant>(entity, cexpGrant);
			}
		}

		// Token: 0x06000AAD RID: 2733 RVA: 0x0002ED20 File Offset: 0x0002CF20
		public void LoadEntitiesFromSave(EntityManager src)
		{
			foreach (Entity entity in src.GetAllEntities(Allocator.Temp))
			{
				if (src.HasComponent<CExpGrant>(entity))
				{
					Entity entity2 = base.EntityManager.CreateEntity(new ComponentType[]
					{
						typeof(CExpGrant),
						typeof(CPersistThroughSceneChanges)
					});
					base.EntityManager.SetComponentData<CExpGrant>(entity2, src.GetComponentData<CExpGrant>(entity));
				}
			}
		}

		// Token: 0x06000AAF RID: 2735 RVA: 0x00002661 File Offset: 0x00000861
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000982 RID: 2434
		private EntityQuery ExpGrants;
	}
}
