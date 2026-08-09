using System;
using KitchenData;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200000F RID: 15
	[UpdateAfter(typeof(CreateNewspaperItem))]
	public class CreateHeatItem : PostgameInitialisationSystem
	{
		// Token: 0x06000024 RID: 36 RVA: 0x0000386C File Offset: 0x00001A6C
		protected override void OnUpdate()
		{
			Entity singletonEntity = this._SingletonEntityQuery_SEndgameStats_13.GetSingletonEntity();
			if (!this._SingletonEntityQuery_SEndgameStats_13.GetSingleton<SEndgameStats>().IsFranchiseCreation)
			{
				return;
			}
			SRunHeat srunHeat;
			if (!base.Require<SRunHeat>(singletonEntity, out srunHeat))
			{
				foreach (CEndgameUnlock cendgameUnlock in base.GetBuffer<CEndgameUnlock>(this._SingletonEntityQuery_SEndgameStats_13.GetSingletonEntity()))
				{
					Unlock unlock;
					if (GameData.Main.TryGet<Unlock>(cendgameUnlock.UnlockID, out unlock, false))
					{
						Dish dish = unlock as Dish;
						if (dish != null && dish.Type == DishType.Base)
						{
							srunHeat.Level = 0;
							srunHeat.Dish = dish.ID;
						}
					}
				}
			}
			bool flag = Achievements.GetHeat(srunHeat.Dish) > 0;
			int num = Achievements.HasBeatenHeatLevel(srunHeat.Dish, srunHeat.Level);
			if (num < 0)
			{
				return;
			}
			Entity entity = this.CreateNewsItem(num, srunHeat.Dish, NewsItemType.HeatIncrease);
			base.GetBuffer<SNewsList>(this._SingletonEntityQuery_Marker_14.GetSingletonEntity()).Add(new SNewsList
			{
				Item = entity
			});
			if (!flag)
			{
				Entity entity2 = this.CreateNewsItem(-3, srunHeat.Dish, NewsItemType.ChillUnlocked);
				base.GetBuffer<SNewsList>(this._SingletonEntityQuery_Marker_14.GetSingletonEntity()).Add(new SNewsList
				{
					Item = entity2
				});
			}
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00003A98 File Offset: 0x00001C98
		protected Entity CreateNewsItem(int new_heat, int dish, NewsItemType type)
		{
			Entity entity = base.EntityManager.CreateEntity(new ComponentType[]
			{
				typeof(CPosition),
				typeof(CNewsItem),
				typeof(CRequiresView)
			});
			base.EntityManager.SetComponentData<CNewsItem>(entity, new CNewsItem
			{
				Type = type
			});
			base.EntityManager.AddComponentData<CNewsHeat>(entity, new CNewsHeat
			{
				HeatLevelUnlocked = new_heat,
				Dish = dish
			});
			base.EntityManager.SetComponentData<CRequiresView>(entity, new CRequiresView
			{
				Type = ViewType.NewsItem
			});
			return entity;
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00003B68 File Offset: 0x00001D68
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this._SingletonEntityQuery_SEndgameStats_13 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SEndgameStats>() });
			this._SingletonEntityQuery_Marker_14 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SNewsList.Marker>() });
		}

		// Token: 0x04000018 RID: 24
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SEndgameStats_13;

		// Token: 0x04000019 RID: 25
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_Marker_14;
	}
}
