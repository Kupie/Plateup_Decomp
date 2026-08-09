using System;
using System.Collections.Generic;
using KitchenData;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000123 RID: 291
	[UpdateAfter(typeof(CreateNewKitchen))]
	[UpdateInGroup(typeof(ChangeModeGroup))]
	public class CreateStartingItems : RestaurantSystem
	{
		// Token: 0x060003E1 RID: 993 RVA: 0x00011E50 File Offset: 0x00010050
		protected override void Initialise()
		{
			base.Initialise();
			base.RequireSingletonForUpdate<SSceneData>();
			this.Plants = base.GetEntityQuery(new ComponentType[]
			{
				typeof(CStartingPlant),
				typeof(CModifiers),
				typeof(CPlant)
			});
		}

		// Token: 0x060003E2 RID: 994 RVA: 0x00011EC0 File Offset: 0x000100C0
		protected override void OnUpdate()
		{
			Entity singletonEntity = this._SingletonEntityQuery_SSceneData_31.GetSingletonEntity();
			if (base.HasComponent<CreateStartingItems.CStartingItemsProvided>(singletonEntity))
			{
				return;
			}
			base.EntityManager.AddComponent<CreateStartingItems.CStartingItemsProvided>(singletonEntity);
			if (!base.EntityManager.HasComponent<CStartingItem>(singletonEntity))
			{
				return;
			}
			EntityManager entityManager = base.EntityManager;
			List<Vector3> postTiles = base.GetPostTiles(false);
			int num = 0;
			NativeArray<CStartingItem> nativeArray = base.GetBuffer<CStartingItem>(singletonEntity).ToNativeArray(Allocator.Temp);
			foreach (CStartingItem cstartingItem in nativeArray)
			{
				this.PlaceItem(cstartingItem, ref num, postTiles, entityManager);
			}
			using (EntityLookup<CStartingPlant, CModifiers, CPlant> entityLookup = EntityLookup.Create<CStartingPlant, CModifiers, CPlant>(this.Plants))
			{
				foreach (EntityData<CStartingPlant, CModifiers, CPlant> entityData in entityLookup.Iterate())
				{
					Entity entity = this.PlaceItem(new CStartingItem
					{
						ID = entityData.Value1.ID,
						SkipFirstTimeInfo = false
					}, ref num, postTiles, entityManager);
					base.Set<CModifiers>(entity, entityData.Value2);
					base.Set<CPlant>(entity, entityData.Value3);
				}
				nativeArray.Dispose();
			}
		}

		// Token: 0x060003E3 RID: 995 RVA: 0x000120D4 File Offset: 0x000102D4
		private Entity PlaceItem(CStartingItem item, ref int placed_tile, List<Vector3> floor_tiles, EntityManager em)
		{
			Appliance appliance;
			if (base.Data.TryGet<Appliance>(item, out appliance, false))
			{
				Vector3 vector = Vector3.zero;
				bool flag = false;
				while (!flag && placed_tile < floor_tiles.Count)
				{
					int num = placed_tile;
					placed_tile = num + 1;
					vector = floor_tiles[num];
					if (base.TileManager.GetOccupant(vector, OccupancyLayer.Default) == default(Entity) && !base.TileManager.GetTile(vector).HasFeature)
					{
						flag = true;
					}
				}
				Entity entity = PostHelpers.CreateApplianceParcel(base.EntityManager, vector, appliance.ID);
				base.EntityManager.AddComponent<CreateStartingItems.CIsBonusItem>(entity);
				return entity;
			}
			Entity entity2 = base.EntityManager.CreateEntity(new ComponentType[]
			{
				typeof(CProgressionOption),
				typeof(CProgressionOption.Selected),
				typeof(CProgressionOption.Displayed)
			});
			em.SetComponentData<CProgressionOption>(entity2, new CProgressionOption
			{
				ID = item.ID,
				FromFranchise = true
			});
			if (item.SkipFirstTimeInfo)
			{
				em.AddComponent<CSkipShowingRecipe>(entity2);
			}
			return entity2;
		}

		// Token: 0x060003E5 RID: 997 RVA: 0x0001221C File Offset: 0x0001041C
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this._SingletonEntityQuery_SSceneData_31 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SSceneData>() });
		}

		// Token: 0x040002B7 RID: 695
		private EntityQuery Plants;

		// Token: 0x040002B8 RID: 696
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SSceneData_31;

		// Token: 0x02000124 RID: 292
		public struct CStartingItemsProvided : IComponentData
		{
		}

		// Token: 0x02000125 RID: 293
		public struct CIsBonusItem : IComponentData
		{
		}
	}
}
