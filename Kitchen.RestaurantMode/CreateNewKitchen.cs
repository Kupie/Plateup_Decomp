using System;
using KitchenData;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000120 RID: 288
	[UpdateInGroup(typeof(ChangeModeGroup))]
	public class CreateNewKitchen : GenericSystemBase
	{
		// Token: 0x060003D6 RID: 982 RVA: 0x0001129D File Offset: 0x0000F49D
		protected override void Initialise()
		{
			base.Initialise();
			base.RequireSingletonForUpdate<SCreateScene>();
		}

		// Token: 0x060003D7 RID: 983 RVA: 0x000112AC File Offset: 0x0000F4AC
		protected override void OnUpdate()
		{
			if (this._SingletonEntityQuery_SCreateScene_29.GetSingleton<SCreateScene>().Type != SceneType.Kitchen)
			{
				return;
			}
			EntityManager entityManager = base.EntityManager;
			Entity singletonEntity = this._SingletonEntityQuery_SSceneData_30.GetSingletonEntity();
			base.EntityManager.AddComponent<SKitchenLayout>(singletonEntity);
			base.MarkTransitionStageCompleted();
			Entity entity = entityManager.CreateEntity(new ComponentType[]
			{
				typeof(SKitchenMarker),
				typeof(SGameplayMarker)
			});
			entityManager.AddComponent<CreateNewKitchen.SKitchenFirstFrame>(entity);
			base.GetCommandBuffer(ECB.End).RemoveComponent<CreateNewKitchen.SKitchenFirstFrame>(entity);
			base.EntityManager.CreateEntity(new ComponentType[] { typeof(SIsNightTime) });
			base.EntityManager.CreateEntity(new ComponentType[] { typeof(SIsNightFirstUpdate) });
			if (!entityManager.HasComponent<CLayoutRoomTile>(singletonEntity))
			{
				entityManager.AddBuffer<CLayoutRoomTile>(singletonEntity);
			}
			Entity entity2 = entityManager.CreateEntity();
			entityManager.AddComponentData<CLayoutView>(entity2, new CLayoutView
			{
				Layout = singletonEntity
			});
			entityManager.AddComponentData<CPosition>(entity2, Vector3.zero);
			entityManager.AddComponentData<CRequiresView>(entity2, ViewType.Floorplan);
			entityManager.AddComponent<SLayout>(singletonEntity);
			entityManager.AddBuffer<CLayoutOccupant>(singletonEntity);
			bool flag = this.InitialiseHeat(singletonEntity);
			if (entityManager.HasComponent<CLayoutAppliancePlacement>(singletonEntity))
			{
				NativeArray<CLayoutAppliancePlacement> nativeArray = base.GetBuffer<CLayoutAppliancePlacement>(singletonEntity).ToNativeArray(Allocator.Temp);
				foreach (CLayoutAppliancePlacement clayoutAppliancePlacement in nativeArray)
				{
					Entity entity3 = entityManager.CreateEntity();
					int num = clayoutAppliancePlacement.Appliance;
					Appliance appliance;
					if (flag && GameData.Main.TryGet<Appliance>(num, out appliance, false) && appliance.WeakVariant != null)
					{
						num = appliance.WeakVariant.ID;
					}
					entityManager.AddComponentData<CCreateAppliance>(entity3, new CCreateAppliance
					{
						ID = num
					});
					entityManager.AddComponentData<CPosition>(entity3, new CPosition(clayoutAppliancePlacement.Position, clayoutAppliancePlacement.Rotation));
					base.TileManager.SetOccupant(clayoutAppliancePlacement.Position, entity3, OccupancyLayer.Default);
				}
				nativeArray.Dispose();
			}
			Bounds bounds = (base.HasComponent<CBounds>(singletonEntity) ? base.GetComponent<CBounds>(singletonEntity).Bounds : default(Bounds));
			bounds.Expand(1f);
			this.AddBoundPoint(bounds.center + new Vector3(bounds.extents.x + 1f, 0f, bounds.extents.z + 0.5f));
			this.AddBoundPoint(bounds.center + new Vector3(bounds.extents.x + 1f, 0f, -bounds.extents.z - 1f));
			this.AddBoundPoint(bounds.center + new Vector3(-bounds.extents.x - 1f, 0f, bounds.extents.z + 0.5f));
			this.AddBoundPoint(bounds.center + new Vector3(-bounds.extents.x - 1f, 0f, -bounds.extents.z - 1f));
			this.AddNewView<CTimeDisplay>(ViewType.TimeDisplay, new Vector3(0.5f, 1f, 0f));
			this.AddNewView<CDayDisplay>(ViewType.DayDisplay, new Vector3(1f, 1f, 0f));
			this.AddNewView<CMoneyDisplay>(ViewType.MoneyDisplay, new Vector3(0f, 1f, 0f));
			this.AddNewView<CParametersDisplay>(ViewType.ParametersDisplay, new Vector3(0f, 1f, 0f));
			Entity entity4 = base.EntityManager.CreateEntity(new ComponentType[]
			{
				typeof(SWeatherPrecipitation),
				typeof(CRequiresView),
				typeof(CPosition)
			});
			base.EntityManager.SetComponentData<CRequiresView>(entity4, new CRequiresView
			{
				Type = ViewType.Weather
			});
			CSetting csetting;
			if (!base.Require<CSetting>(singletonEntity, out csetting))
			{
				base.Set<SFixedSeed>(new SFixedSeed
				{
					Seed = Seed.Generate(global::UnityEngine.Random.Range(-100000, 100000))
				});
				base.EntityManager.SetComponentData<SWeatherPrecipitation>(entity4, new SWeatherPrecipitation
				{
					Mode = WeatherMode.None
				});
				return;
			}
			RestaurantSetting restaurantSetting = base.Data.Get<RestaurantSetting>(csetting.RestaurantSetting);
			base.EntityManager.SetComponentData<SWeatherPrecipitation>(entity4, new SWeatherPrecipitation
			{
				Mode = restaurantSetting.WeatherMode
			});
			if (csetting.FixedSeed.IsSet)
			{
				base.Set<SFixedSeed>(new SFixedSeed
				{
					Seed = csetting.FixedSeed
				});
				return;
			}
			base.Set<SFixedSeed>(new SFixedSeed
			{
				Seed = Seed.Generate(global::UnityEngine.Random.Range(-100000, 100000))
			});
		}

		// Token: 0x060003D8 RID: 984 RVA: 0x00011A20 File Offset: 0x0000FC20
		private bool InitialiseHeat(Entity create_data)
		{
			bool flag = false;
			SRunHeat srunHeat;
			if (base.Require<SRunHeat>(create_data, out srunHeat))
			{
				srunHeat.HasAddedCards = true;
				base.Set<SRunHeat>(create_data, srunHeat);
				Dish dish;
				if (GameData.Main.TryGet<Dish>(srunHeat.Dish, out dish, false) && srunHeat.Level != 0)
				{
					bool flag2 = srunHeat.Level < 0;
					for (int i = 1; i <= Mathf.Abs(srunHeat.Level); i++)
					{
						ICard heatCard = GameData.Main.GetHeatCard(dish, flag2 ? (-i) : i);
						if (heatCard != null)
						{
							Entity entity = base.EntityManager.CreateEntity(new ComponentType[] { typeof(CProgressionOption) });
							base.EntityManager.SetComponentData<CProgressionOption>(entity, new CProgressionOption
							{
								ID = heatCard.CardID
							});
							base.Set<CUnlockSelectPopupType>(entity, new CUnlockSelectPopupType
							{
								RewardType = UnlockRewardType.Heat
							});
							base.Set<CProgressionOption.Selected>(entity, default(CProgressionOption.Selected));
							if (!flag)
							{
								UnlockCard unlockCard = heatCard as UnlockCard;
								if (unlockCard != null)
								{
									foreach (UnlockEffect unlockEffect in unlockCard.Effects)
									{
										StatusEffect statusEffect = unlockEffect as StatusEffect;
										if (statusEffect != null && statusEffect.Status.HasFlag(RestaurantStatus.HeatWeakStartingAppliances))
										{
											flag = true;
											break;
										}
									}
								}
							}
						}
					}
				}
			}
			return flag;
		}

		// Token: 0x060003D9 RID: 985 RVA: 0x00011BB8 File Offset: 0x0000FDB8
		private void AddBoundPoint(Vector3 p)
		{
			EntityManager entityManager = base.EntityManager;
			Entity entity = entityManager.CreateEntity(new ComponentType[]
			{
				typeof(CRequiresView),
				typeof(CMaintainInView),
				typeof(CPosition)
			});
			entityManager.SetComponentData<CRequiresView>(entity, new CRequiresView
			{
				Type = ViewType.Marker
			});
			entityManager.SetComponentData<CPosition>(entity, new CPosition(p));
		}

		// Token: 0x060003DA RID: 986 RVA: 0x00011C44 File Offset: 0x0000FE44
		private void AddNewView<T>(ViewType view, Vector3 pos) where T : IComponentData
		{
			EntityManager entityManager = base.EntityManager;
			Entity entity = entityManager.CreateEntity();
			entityManager.AddComponent<T>(entity);
			entityManager.AddComponentData<CPosition>(entity, pos);
			entityManager.AddComponentData<CRequiresView>(entity, new CRequiresView
			{
				Type = view,
				ViewMode = ViewMode.Screen
			});
		}

		// Token: 0x060003DC RID: 988 RVA: 0x00011CA4 File Offset: 0x0000FEA4
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this._SingletonEntityQuery_SCreateScene_29 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SCreateScene>() });
			this._SingletonEntityQuery_SSceneData_30 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SSceneData>() });
		}

		// Token: 0x040002B5 RID: 693
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SCreateScene_29;

		// Token: 0x040002B6 RID: 694
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SSceneData_30;

		// Token: 0x02000121 RID: 289
		public struct SKitchenFirstFrame : IComponentData
		{
		}
	}
}
