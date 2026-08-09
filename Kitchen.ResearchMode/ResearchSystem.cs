using System;
using KitchenData;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000012 RID: 18
	public abstract class ResearchSystem : GameSystemBase
	{
		// Token: 0x0600002E RID: 46 RVA: 0x00002C1E File Offset: 0x00000E1E
		protected override void Initialise()
		{
			base.Initialise();
			base.RequireSingletonForUpdate<SResearchSystemMarker>();
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00002C2C File Offset: 0x00000E2C
		protected Entity Create(Item ingredient, Vector3 location, Vector3 facing)
		{
			int num = ((ingredient.DedicatedProvider == null) ? base.Data.ReferableObjects.DefaultProvider.ID : ingredient.DedicatedProvider.ID);
			EntityManager entityManager = base.EntityManager;
			Entity entity = entityManager.CreateEntity(new ComponentType[]
			{
				typeof(CCreateAppliance),
				typeof(CPosition),
				typeof(CItemProvider)
			});
			entityManager.SetComponentData<CCreateAppliance>(entity, new CCreateAppliance
			{
				ID = num
			});
			entityManager.SetComponentData<CItemProvider>(entity, CItemProvider.InfiniteItemProvider(ingredient.ID));
			entityManager.SetComponentData<CPosition>(entity, new CPosition(location, quaternion.LookRotation(facing, new float3(0f, 1f, 0f))));
			base.TileManager.SetOccupant(location, entity, OccupancyLayer.Default);
			return entity;
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00002D30 File Offset: 0x00000F30
		protected Entity Create(int appliance, Vector3 location, Vector3 facing)
		{
			EntityManager entityManager = base.EntityManager;
			Entity entity = entityManager.CreateEntity(new ComponentType[]
			{
				typeof(CCreateAppliance),
				typeof(CPosition)
			});
			entityManager.SetComponentData<CCreateAppliance>(entity, new CCreateAppliance
			{
				ID = appliance
			});
			entityManager.SetComponentData<CPosition>(entity, new CPosition(location, quaternion.LookRotation(facing, new float3(0f, 1f, 0f))));
			base.TileManager.SetOccupant(location, entity, OccupancyLayer.Default);
			return entity;
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00002DD8 File Offset: 0x00000FD8
		protected Entity Create(Appliance appliance, Vector3 location, Vector3 facing)
		{
			EntityManager entityManager = base.EntityManager;
			Entity entity = entityManager.CreateEntity(new ComponentType[]
			{
				typeof(CCreateAppliance),
				typeof(CPosition)
			});
			entityManager.SetComponentData<CCreateAppliance>(entity, new CCreateAppliance
			{
				ID = appliance.ID
			});
			entityManager.SetComponentData<CPosition>(entity, new CPosition(location, quaternion.LookRotation(facing, new float3(0f, 1f, 0f))));
			base.TileManager.SetOccupant(location, entity, OccupancyLayer.Default);
			return entity;
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00002E8D File Offset: 0x0000108D
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
