using System;
using System.Collections.Generic;
using System.Linq;
using KitchenData;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000008 RID: 8
	[UpdateAfter(typeof(CreateEndgameExpReward))]
	public class CreateEndgameReward : PostgameInitialisationSystem
	{
		// Token: 0x0600000D RID: 13 RVA: 0x00002973 File Offset: 0x00000B73
		protected override void Initialise()
		{
			base.Initialise();
			this.GrantedRewards = base.GetEntityQuery(new ComponentType[] { typeof(CUpgrade) });
			base.RequireSingletonForUpdate<CreateEndgameExpReward.SEndgameExpRewarded>();
		}

		// Token: 0x0600000E RID: 14 RVA: 0x000029AC File Offset: 0x00000BAC
		protected override void OnUpdate()
		{
			if (base.HasSingleton<CreateEndgameReward.SRewardsGranted>())
			{
				return;
			}
			base.EntityManager.CreateEntity(new ComponentType[] { typeof(CreateEndgameReward.SRewardsGranted) });
			SEndgameStats singleton = this._SingletonEntityQuery_SEndgameStats_6.GetSingleton<SEndgameStats>();
			SRunHeat orDefault = base.GetOrDefault<SRunHeat>();
			CExpChange component = base.GetComponent<CExpChange>(this._SingletonEntityQuery_SEndgameExpRewarded_7.GetSingletonEntity());
			NativeArray<CUpgrade> nativeArray = this.GrantedRewards.ToComponentDataArray<CUpgrade>(Allocator.Temp);
			bool flag = component.New.Level - component.Old.Level != 0;
			this.CreateExpNewsItem(component);
			if (flag)
			{
				foreach (LevelUpgradeSet levelUpgradeSet in base.Data.Get<LevelUpgradeSet>().ToList<LevelUpgradeSet>())
				{
					int level2;
					int level;
					for (level = component.Old.Level; level < component.New.Level; level = level2 + 1)
					{
						foreach (LevelUpgrade levelUpgrade in levelUpgradeSet.Upgrades.Where((LevelUpgrade u) => u.Level == level + 1))
						{
							if (this.UpgradeIsValid(nativeArray, levelUpgrade.Upgrade))
							{
								this.ProvideReward(levelUpgrade.Upgrade, 0, 0);
							}
						}
						level2 = level;
					}
				}
			}
			if (!singleton.IsExpGrant)
			{
				int dayReached = singleton.DayReached;
				Plant plant;
				if (dayReached > ProgressionHelpers.FinalDay && GameData.Main.TryGet<Plant>(AssetReference.ChiliPlant, out plant, false))
				{
					int num = 0;
					foreach (CUpgrade cupgrade in nativeArray)
					{
						num += ((cupgrade.ID == AssetReference.ChiliPlant) ? 1 : 0);
					}
					if (orDefault.Level >= 10)
					{
						if (num <= 1)
						{
							this.ProvideReward(plant, 0, 0);
						}
					}
					else if (orDefault.Level >= 5 && num <= 0)
					{
						this.ProvideReward(plant, 0, 0);
					}
				}
				this.GrantRandomReward(nativeArray, dayReached, orDefault.Level);
			}
			nativeArray.Dispose();
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002D6C File Offset: 0x00000F6C
		protected void GrantRandomReward(NativeArray<CUpgrade> all, int day, int heat)
		{
			foreach (RandomUpgradeSet randomUpgradeSet in from s in base.Data.Get<RandomUpgradeSet>()
				where s.Tier <= RandomUpgradeSet.GetTierForDay(day, heat)
				orderby s.Tier descending
				select s)
			{
				foreach (IUpgrade upgrade in randomUpgradeSet.Rewards.Shuffle<IUpgrade>())
				{
					if (this.UpgradeIsValid(all, upgrade))
					{
						this.ProvideReward(upgrade, day, heat);
						return;
					}
				}
			}
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002E60 File Offset: 0x00001060
		protected void ProvideReward(IUpgrade upg, int day = 0, int heat = 0)
		{
			Dish dish = upg as Dish;
			if (dish == null)
			{
				Appliance appliance = upg as Appliance;
				if (appliance == null)
				{
					FranchiseUpgrade franchiseUpgrade = upg as FranchiseUpgrade;
					if (franchiseUpgrade != null)
					{
						this.CreateNewsItem(NewsItemType.FranchiseUpgrade, franchiseUpgrade.ID);
						return;
					}
					LayoutProfile layoutProfile = upg as LayoutProfile;
					if (layoutProfile != null)
					{
						this.CreateNewsItem(NewsItemType.NewLayout, layoutProfile.ID);
						return;
					}
					RestaurantSetting restaurantSetting = upg as RestaurantSetting;
					if (restaurantSetting != null)
					{
						this.CreateNewsItem(NewsItemType.Setting, restaurantSetting.ID);
						return;
					}
					Contract contract = upg as Contract;
					if (contract == null)
					{
						return;
					}
					this.CreateNewsItem(NewsItemType.Contract, contract.ID);
				}
				else
				{
					Entity entity = this.CreateNewsItem(NewsItemType.GarageReward, appliance.ID);
					Plant plant = appliance as Plant;
					if (plant != null)
					{
						base.EntityManager.AddComponentData<CPlant>(entity, new CPlant
						{
							Strength = PlantStrength.RandomFromReward(day, heat)
						});
						Plant plant2;
						CPlantAssignRandomAppliance cplantAssignRandomAppliance;
						if (GameData.Main.TryGet<Plant>(plant.ID, out plant2, false) && plant2.GetProperty<CPlantAssignRandomAppliance>(out cplantAssignRandomAppliance))
						{
							List<Appliance> list = (from a in GameData.Main.Get<Appliance>()
								where a.IsPurchasable && !a.SellOnlyAsDuplicate && !a.SellOnlyAsUnique
								select a).ToList<Appliance>();
							list.ShuffleInPlace<Appliance>();
							CModifiers cmodifiers = default(CModifiers);
							if (list.Count > 0)
							{
								cmodifiers.Modifiers.Add(list.First<Appliance>().ID);
							}
							base.EntityManager.AddComponentData<CModifiers>(entity, cmodifiers);
							return;
						}
					}
				}
				return;
			}
			this.CreateNewsItem(NewsItemType.Dish, dish.ID);
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002FF4 File Offset: 0x000011F4
		protected bool UpgradeIsValid(NativeArray<CUpgrade> all, IUpgrade upg)
		{
			if (upg.MaximumUpgradeCount <= 0)
			{
				return true;
			}
			int num = 0;
			using (NativeArray<CUpgrade>.Enumerator enumerator = all.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.ID == upg.ID)
					{
						num++;
					}
					if (num >= upg.MaximumUpgradeCount)
					{
						break;
					}
				}
			}
			return num < upg.MaximumUpgradeCount;
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00003070 File Offset: 0x00001270
		protected Entity CreateNewsItem(NewsItemType type, int reward)
		{
			Entity entity = base.EntityManager.CreateEntity(new ComponentType[]
			{
				typeof(CPosition),
				typeof(CNewsItem),
				typeof(CRequiresView)
			});
			base.EntityManager.SetComponentData<CNewsItem>(entity, new CNewsItem
			{
				Type = type,
				Reward = reward
			});
			base.EntityManager.SetComponentData<CRequiresView>(entity, new CRequiresView
			{
				Type = ViewType.NewsItem
			});
			base.GetBuffer<SNewsList>(this._SingletonEntityQuery_Marker_8.GetSingletonEntity()).Add(new SNewsList
			{
				Item = entity
			});
			return entity;
		}

		// Token: 0x06000013 RID: 19 RVA: 0x000031AC File Offset: 0x000013AC
		protected void CreateExpNewsItem(CExpChange change)
		{
			Entity entity = base.EntityManager.CreateEntity(new ComponentType[]
			{
				typeof(CPosition),
				typeof(CNewsItem),
				typeof(CRequiresView),
				typeof(CExpChange)
			});
			base.EntityManager.SetComponentData<CNewsItem>(entity, new CNewsItem
			{
				Type = NewsItemType.LevelProgress
			});
			base.EntityManager.SetComponentData<CRequiresView>(entity, new CRequiresView
			{
				Type = ViewType.NewsItem
			});
			base.EntityManager.SetComponentData<CExpChange>(entity, change);
			base.GetBuffer<SNewsList>(this._SingletonEntityQuery_Marker_8.GetSingletonEntity()).Add(new SNewsList
			{
				Item = entity
			});
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00003310 File Offset: 0x00001510
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this._SingletonEntityQuery_SEndgameStats_6 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SEndgameStats>() });
			this._SingletonEntityQuery_SEndgameExpRewarded_7 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<CreateEndgameExpReward.SEndgameExpRewarded>() });
			this._SingletonEntityQuery_Marker_8 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SNewsList.Marker>() });
		}

		// Token: 0x0400000A RID: 10
		private EntityQuery GrantedRewards;

		// Token: 0x0400000B RID: 11
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SEndgameStats_6;

		// Token: 0x0400000C RID: 12
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SEndgameExpRewarded_7;

		// Token: 0x0400000D RID: 13
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_Marker_8;

		// Token: 0x02000009 RID: 9
		private struct SRewardsGranted : IComponentData
		{
		}
	}
}
