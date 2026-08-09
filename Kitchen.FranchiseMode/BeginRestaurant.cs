using System;
using System.Collections;
using System.Collections.Generic;
using KitchenData;
using Sirenix.Utilities;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000115 RID: 277
	public class BeginRestaurant : FranchiseSystem
	{
		// Token: 0x0600031C RID: 796 RVA: 0x000125F0 File Offset: 0x000107F0
		protected override void Initialise()
		{
			base.Initialise();
			this.Pedestals = base.GetEntityQuery(new ComponentType[]
			{
				typeof(CItemHolder),
				typeof(CItemPedestal)
			});
			this.SeedFixers = base.GetEntityQuery(new ComponentType[] { typeof(CSeededRunInfo) });
			this.Selectors = base.GetEntityQuery(new ComponentType[]
			{
				typeof(SBeginGameSelector),
				typeof(CSelectorActivated),
				typeof(CGroupSelector)
			});
			this.Layouts = base.GetEntityQuery(new ComponentType[]
			{
				typeof(CItemHolder),
				typeof(CreateLayoutSlots.CLayoutSlot)
			});
			this.Dishes = base.GetEntityQuery(new ComponentType[]
			{
				typeof(CItemHolder),
				typeof(CDishSource)
			});
			this.Setting = base.GetEntityQuery(new ComponentType[] { typeof(CSettingSelector) });
			base.RequireForUpdate(this.Selectors);
			BeginRestaurant.Instance = this;
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600031D RID: 797 RVA: 0x00012773 File Offset: 0x00010973
		// (set) Token: 0x0600031E RID: 798 RVA: 0x0001277A File Offset: 0x0001097A
		public static BeginRestaurant Instance { get; private set; }

		// Token: 0x0600031F RID: 799 RVA: 0x00012782 File Offset: 0x00010982
		public IEnumerator InitialiseRandomRestaurant()
		{
			yield return new WaitUntil(() => !base.HasSingleton<SPerformSceneTransition>());
			if (GameInfo.CurrentScene == SceneType.Kitchen)
			{
				yield break;
			}
			CItemLayoutMap citemLayoutMap = default(CItemLayoutMap);
			yield return new WaitUntil(() => !this.Layouts.IsEmpty && !this.Dishes.IsEmpty);
			yield return new WaitUntil(delegate
			{
				this.Layouts.First();
				return true;
			});
			using (NativeArray<CItemHolder> nativeArray = this.Layouts.ToComponentDataArray<CItemHolder>(Allocator.TempJob))
			{
				foreach (CItemHolder citemHolder in nativeArray)
				{
					if (base.HasComponent<CItemLayoutMap>(citemHolder.HeldItem))
					{
						this.LayoutList.Add(base.EntityManager.GetComponentData<CItemLayoutMap>(citemHolder.HeldItem));
					}
				}
				citemLayoutMap = this.LayoutList.Random<CItemLayoutMap>();
				CSetting csetting = default(CSetting);
				csetting.RestaurantSetting = this.Setting.First<CSettingSelector>().SettingID;
				if (!csetting.FixedSeed.IsSet && !this.SeedFixers.IsEmpty)
				{
					csetting.FixedSeed = this.SeedFixers.First<CSeededRunInfo>().FixedSeed;
					base.EntityManager.AddComponentData<CSetting>(citemLayoutMap.Layout, csetting);
				}
				else
				{
					base.EntityManager.AddComponentData<CSetting>(citemLayoutMap.Layout, csetting);
				}
				CDishChoice cdishChoice = default(CDishChoice);
				using (NativeArray<CItemHolder> nativeArray2 = this.Dishes.ToComponentDataArray<CItemHolder>(Allocator.TempJob))
				{
					foreach (CItemHolder citemHolder2 in nativeArray2)
					{
						if (base.HasComponent<CDishChoice>(citemHolder2.HeldItem))
						{
							this.DishList.Add(base.EntityManager.GetComponentData<CDishChoice>(citemHolder2.HeldItem));
						}
					}
					cdishChoice = this.DishList.Random<CDishChoice>();
					bool flag = false;
					bool flag2 = true;
					base.EntityManager.AddComponent<CSceneChangeData>(citemLayoutMap.Layout);
					base.EntityManager.AddComponent<SSceneData>(citemLayoutMap.Layout);
					if (flag2)
					{
						base.EntityManager.GetBuffer<CStartingItem>(citemLayoutMap.Layout).Add(new CStartingItem
						{
							ID = cdishChoice.Dish
						});
						Dish dish;
						if (!flag && GameData.Main.TryGet<Dish>(cdishChoice.Dish, out dish, false) && !dish.StartingNameSet.IsNullOrEmpty<string>())
						{
							string text = dish.StartingNameSet.Random<string>();
							try
							{
								base.Set<CStartingName>(citemLayoutMap.Layout, new CStartingName
								{
									Name = text
								});
							}
							catch (ArgumentException ex)
							{
								Debug.LogError(ex);
								Debug.LogError("Failed to rename restaurant " + text);
							}
						}
					}
					Entity entity = base.EntityManager.CreateEntity();
					base.EntityManager.AddComponent<CPersistThroughSceneChanges>(entity);
					base.EntityManager.AddComponentData<CRequestSave>(entity, new CRequestSave
					{
						SaveType = SaveType.Auto
					});
					base.StartSceneTransition(SceneType.Kitchen);
					this.LayoutList.Clear();
					this.DishList.Clear();
					yield break;
				}
			}
			yield break;
		}

		// Token: 0x06000320 RID: 800 RVA: 0x00012794 File Offset: 0x00010994
		protected override void OnUpdate()
		{
			if (base.HasSingleton<SPerformSceneTransition>())
			{
				return;
			}
			if (this._SingletonEntityQuery_SLoadoutStatus_13.GetSingleton<SLoadoutStatus>().Required != SLoadoutStatus.RequiredActions.None)
			{
				return;
			}
			bool flag = false;
			CSpeedrun cspeedrun;
			bool componentOfSingletonHolder = base.GetComponentOfSingletonHolder<CSpeedrun, SSelectedLayoutPedestal>(out cspeedrun);
			bool flag2 = true;
			Entity entity = default(Entity);
			if (!componentOfSingletonHolder && base.HasSingleton<SFranchiseSelector>())
			{
				SFranchiseSelector singleton = this._SingletonEntityQuery_SFranchiseSelector_14.GetSingleton<SFranchiseSelector>();
				entity = singleton.SelectedFranchise;
				if (entity != default(Entity))
				{
					flag = true;
				}
				flag2 = !flag || singleton.RequiresAdditionalBase;
			}
			using (NativeArray<CItemHolder> nativeArray = this.Pedestals.ToComponentDataArray<CItemHolder>(Allocator.TempJob))
			{
				CItemLayoutMap citemLayoutMap = default(CItemLayoutMap);
				if (base.GetComponentOfSingletonHolder<CItemLayoutMap, SSelectedLayoutPedestal>(out citemLayoutMap))
				{
					int num = 0;
					CDishChoice cdishChoice;
					CDishChoice cdishChoice2;
					if (componentOfSingletonHolder)
					{
						base.EntityManager.AddComponent<CSpeedrun>(citemLayoutMap.Layout);
						base.EntityManager.SetComponentData<CSpeedrun>(citemLayoutMap.Layout, cspeedrun);
						num = cspeedrun.DishID;
					}
					else if (!flag && base.GetComponentOfSingletonHolder<CDishChoice, SFixedDishPedestal>(out cdishChoice) && cdishChoice.Dish != 0)
					{
						num = cdishChoice.Dish;
					}
					else if (base.GetComponentOfSingletonHolder<CDishChoice, SDishPedestal>(out cdishChoice2))
					{
						num = cdishChoice2.Dish;
					}
					else if (flag2)
					{
						return;
					}
					int num2 = num;
					base.EntityManager.AddComponent<CSceneChangeData>(citemLayoutMap.Layout);
					base.EntityManager.AddComponent<SSceneData>(citemLayoutMap.Layout);
					if (flag)
					{
						int num3 = 0;
						CFranchiseTier cfranchiseTier;
						if (base.EntityManager.RequireComponent(entity, out cfranchiseTier))
						{
							num3 = cfranchiseTier.Tier;
						}
						CFranchiseItem componentData = base.EntityManager.GetComponentData<CFranchiseItem>(entity);
						foreach (int num4 in componentData.Cards)
						{
							base.EntityManager.GetBuffer<CStartingItem>(citemLayoutMap.Layout).Add(new CStartingItem
							{
								ID = num4,
								SkipFirstTimeInfo = true
							});
						}
						base.EntityManager.AddComponentData<CFranchiseTier>(citemLayoutMap.Layout, new CFranchiseTier
						{
							Tier = num3
						});
						CFranchiseItem cfranchiseItem;
						if (base.Require<CFranchiseItem>(entity, out cfranchiseItem))
						{
							base.EntityManager.AddComponentData<CFranchiseItem>(citemLayoutMap.Layout, cfranchiseItem);
						}
						base.EntityManager.DestroyEntity(entity);
						for (int i = componentData.Cards.Count - 1; i >= 0; i--)
						{
							int num5 = componentData.Cards[i];
							Unlock unlock;
							if (GameData.Main.TryGet<Unlock>(num5, out unlock, false))
							{
								Dish dish = unlock as Dish;
								if (dish != null && dish.Type == DishType.Base)
								{
									num = dish.ID;
									break;
								}
							}
						}
					}
					Entity entity2;
					CSetting csetting;
					if (base.GetEntityOfSingletonHolder<SSelectedLayoutPedestal>(out entity2) && base.Require<CSetting>(entity2, out csetting))
					{
						if (!csetting.FixedSeed.IsSet && !this.SeedFixers.IsEmpty)
						{
							csetting.FixedSeed = this.SeedFixers.First<CSeededRunInfo>().FixedSeed;
						}
						else if (base.Has<CShowSeed>(entity2))
						{
							base.EntityManager.AddComponentData<CShowSeed>(citemLayoutMap.Layout, default(CShowSeed));
						}
						base.EntityManager.AddComponentData<CSetting>(citemLayoutMap.Layout, csetting);
					}
					if (flag2)
					{
						base.EntityManager.GetBuffer<CStartingItem>(citemLayoutMap.Layout).Add(new CStartingItem
						{
							ID = num2
						});
						Dish dish2;
						if (!flag && GameData.Main.TryGet<Dish>(num2, out dish2, false) && !dish2.StartingNameSet.IsNullOrEmpty<string>())
						{
							string text = dish2.StartingNameSet.Random<string>();
							try
							{
								base.Set<CStartingName>(citemLayoutMap.Layout, new CStartingName
								{
									Name = text
								});
							}
							catch (ArgumentException ex)
							{
								Debug.LogError(ex);
								Debug.LogError("Failed to rename restaurant " + text);
							}
						}
					}
					int num6 = 0;
					bool flag3;
					Preferences.TryGet<bool>(Pref.SpeedrunMode, out flag3);
					if (!componentOfSingletonHolder && !flag3)
					{
						foreach (CItemHolder citemHolder in nativeArray)
						{
							if (base.HasComponent<CProvidesLoadoutItem>(citemHolder.HeldItem))
							{
								int id = base.GetComponent<CProvidesLoadoutItem>(citemHolder.HeldItem).ID;
								Appliance appliance;
								if (GameData.Main.TryGet<Appliance>(id, out appliance, false))
								{
									Plant plant = appliance as Plant;
									if (plant != null)
									{
										Entity entity3 = base.EntityManager.CreateEntity(new ComponentType[]
										{
											typeof(CStartingPlant),
											typeof(CSceneChangeData),
											typeof(CModifiers)
										});
										base.EntityManager.SetComponentData<CStartingPlant>(entity3, new CStartingPlant
										{
											ID = appliance.ID
										});
										CPlant cplant;
										if (base.Require<CPlant>(citemHolder.HeldItem, out cplant))
										{
											base.Set<CPlant>(entity3, cplant);
										}
										CModifiers cmodifiers;
										if (base.Require<CModifiers>(citemHolder.HeldItem, out cmodifiers))
										{
											base.Set<CModifiers>(entity3, cmodifiers);
										}
										using (List<IApplianceProperty>.Enumerator enumerator3 = plant.GetAppliancePlantProperties(cplant.Strength).GetEnumerator())
										{
											while (enumerator3.MoveNext())
											{
												IApplianceProperty applianceProperty = enumerator3.Current;
												if (applianceProperty is CAddRunHeat)
												{
													CAddRunHeat caddRunHeat = (CAddRunHeat)applianceProperty;
													num6 += caddRunHeat.Heat;
												}
											}
											continue;
										}
									}
								}
								base.EntityManager.GetBuffer<CStartingItem>(citemLayoutMap.Layout).Add(new CStartingItem
								{
									ID = id
								});
								base.EntityManager.DestroyEntity(citemHolder.HeldItem);
							}
						}
					}
					SHeatSelector orDefault = base.GetOrDefault<SHeatSelector>();
					base.EntityManager.AddComponentData<SRunHeat>(citemLayoutMap.Layout, new SRunHeat
					{
						Dish = num,
						Level = orDefault.Current + num6
					});
					Preferences.Get<PerDishPreference.PerDishRecord>(Pref.DishLastHeat).SetValueForDish(num, orDefault.Current);
					Preferences.Save();
					Entity entity4 = base.EntityManager.CreateEntity();
					base.EntityManager.AddComponent<CPersistThroughSceneChanges>(entity4);
					base.EntityManager.AddComponentData<CRequestSave>(entity4, new CRequestSave
					{
						SaveType = SaveType.Auto
					});
					base.StartSceneTransition(SceneType.Kitchen);
				}
			}
		}

		// Token: 0x06000325 RID: 805 RVA: 0x00013248 File Offset: 0x00011448
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this._SingletonEntityQuery_SLoadoutStatus_13 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SLoadoutStatus>() });
			this._SingletonEntityQuery_SFranchiseSelector_14 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SFranchiseSelector>() });
		}

		// Token: 0x040002D1 RID: 721
		private EntityQuery Pedestals;

		// Token: 0x040002D2 RID: 722
		private EntityQuery Selectors;

		// Token: 0x040002D3 RID: 723
		private EntityQuery SeedFixers;

		// Token: 0x040002D4 RID: 724
		private EntityQuery Layouts;

		// Token: 0x040002D5 RID: 725
		private EntityQuery Dishes;

		// Token: 0x040002D6 RID: 726
		private EntityQuery Setting;

		// Token: 0x040002D7 RID: 727
		private List<CDishChoice> DishList = new List<CDishChoice>();

		// Token: 0x040002D8 RID: 728
		private List<CItemLayoutMap> LayoutList = new List<CItemLayoutMap>();

		// Token: 0x040002DA RID: 730
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SLoadoutStatus_13;

		// Token: 0x040002DB RID: 731
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SFranchiseSelector_14;
	}
}
