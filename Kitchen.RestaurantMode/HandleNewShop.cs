using System;
using System.Collections.Generic;
using System.Linq;
using Kitchen.Layouts;
using Kitchen.ShopBuilder;
using KitchenData;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000203 RID: 515
	[UpdateAfter(typeof(CreateShopRequests))]
	[UpdateInGroup(typeof(EndOfDayProgressionGroup))]
	public class HandleNewShop : NightSystem
	{
		// Token: 0x06000621 RID: 1569 RVA: 0x0001E5A0 File Offset: 0x0001C7A0
		protected override void Initialise()
		{
			base.Initialise();
			this.NewShops = base.GetEntityQuery(new ComponentType[] { typeof(CNewShop) });
			this.NewDecorShops = base.GetEntityQuery(new ComponentType[] { typeof(CNewDecorShop) });
			this.Discounts = base.GetEntityQuery(new ComponentType[] { typeof(CGrantsShopDiscount) });
			this.Extras = base.GetEntityQuery(new ComponentType[] { typeof(CGrantsExtraBlueprint) });
			this.DestroyExtras = base.GetEntityQuery(new ComponentType[]
			{
				typeof(CGrantsExtraBlueprint),
				typeof(CDestroyAfterUsage)
			});
			this.BlueprintGrantDuplicators = base.GetEntityQuery(new ComponentType[] { typeof(CBlueprintGrantDuplicator) });
			this.RandomShopPrices = base.GetEntityQuery(new ComponentType[] { typeof(CRandomiseShopPrices) });
			this.UpgradedShopChance = base.GetEntityQuery(new ComponentType[] { typeof(CUpgradedShopChance) });
			this.Blockers = base.GetEntityQuery(new EntityQueryDesc[] { new QueryHelper().Any(new ComponentType[]
			{
				typeof(CProgressionOption),
				typeof(CProgressionRequest),
				typeof(CPopup),
				typeof(FindBonusUnlocks.SIsShowing)
			}) });
			this.ShopOptions = base.GetEntityQuery(new ComponentType[] { typeof(CShopBuilderOption) });
			base.Set<HandleNewShop.SShopRandomCounter>();
		}

		// Token: 0x06000622 RID: 1570 RVA: 0x0001E7BC File Offset: 0x0001C9BC
		private FixedSeedContext GetRandomState(int day)
		{
			HandleNewShop.SShopRandomCounter sshopRandomCounter;
			if (base.TryGetSingleton<HandleNewShop.SShopRandomCounter>(out sshopRandomCounter) && sshopRandomCounter.Day == day)
			{
				return new FixedSeedContext(sshopRandomCounter.State, 823828, day);
			}
			sshopRandomCounter.State = base.GetState(823828, day);
			sshopRandomCounter.Day = day;
			base.Set<HandleNewShop.SShopRandomCounter>(sshopRandomCounter);
			return new FixedSeedContext(sshopRandomCounter.State, 823828, day);
		}

		// Token: 0x06000623 RID: 1571 RVA: 0x0001E824 File Offset: 0x0001CA24
		private void SaveRandomState(int day)
		{
			HandleNewShop.SShopRandomCounter orCreate = base.GetOrCreate<HandleNewShop.SShopRandomCounter>();
			orCreate.State = global::UnityEngine.Random.state;
			orCreate.Day = day;
			base.Set<HandleNewShop.SShopRandomCounter>(orCreate);
		}

		// Token: 0x06000624 RID: 1572 RVA: 0x0001E854 File Offset: 0x0001CA54
		protected override void OnUpdate()
		{
			if (!this.Blockers.IsEmpty)
			{
				return;
			}
			using (NativeArray<CGrantsExtraBlueprint> nativeArray = this.Extras.ToComponentDataArray<CGrantsExtraBlueprint>(Allocator.Temp))
			{
				using (NativeArray<Entity> nativeArray2 = this.Extras.ToEntityArray(Allocator.Temp))
				{
					bool flag = false;
					foreach (CGrantsExtraBlueprint cgrantsExtraBlueprint in nativeArray)
					{
						flag |= cgrantsExtraBlueprint.ID != 0;
					}
					if (!this.NewShops.IsEmpty || !this.NewDecorShops.IsEmpty || flag)
					{
						int num = 1;
						SDay sday;
						if (base.Require<SDay>(out sday))
						{
							num = sday.Day;
						}
						using (FixedSeedContext randomState = this.GetRandomState(num))
						{
							using (NativeArray<Entity> nativeArray3 = this.NewShops.ToEntityArray(Allocator.Temp))
							{
								using (NativeArray<Entity> nativeArray4 = this.NewDecorShops.ToEntityArray(Allocator.Temp))
								{
									using (NativeArray<CShopBuilderOption> nativeArray5 = this.ShopOptions.ToComponentDataArray<CShopBuilderOption>(Allocator.Temp))
									{
										bool flag2 = Preferences.Get<bool>(Pref.LettersSpawnInside);
										FixedSeedContext fixedSeedContext = randomState.UseSubcontext(1);
										List<Vector3> list = base.GetPostTiles(false);
										fixedSeedContext.Dispose();
										int num2 = 0;
										bool flag3 = !this.RandomShopPrices.IsEmpty;
										using (NativeArray<CUpgradedShopChance> nativeArray6 = this.UpgradedShopChance.ToComponentDataArray<CUpgradedShopChance>(Allocator.Temp))
										{
											float num3 = DifficultyHelpers.BaseUpgradedShopChance(sday.Day);
											foreach (CUpgradedShopChance cupgradedShopChance in nativeArray6)
											{
												num3 += (1f - num3) * cupgradedShopChance.Chance;
											}
											int num4 = this.BlueprintGrantDuplicators.CalculateEntityCount();
											using (NativeArray<CGrantsShopDiscount> nativeArray7 = this.Discounts.ToComponentDataArray<CGrantsShopDiscount>(Allocator.Temp))
											{
												float num5 = 1f;
												foreach (CGrantsShopDiscount cgrantsShopDiscount in nativeArray7)
												{
													num5 *= 1f - cgrantsShopDiscount.Amount;
												}
												for (int i = 0; i < nativeArray.Length; i++)
												{
													CGrantsExtraBlueprint cgrantsExtraBlueprint2 = nativeArray[i];
													int num6 = (cgrantsExtraBlueprint2.CanBeDuplicated ? (1 + num4) : 1);
													if (cgrantsExtraBlueprint2.ID != 0)
													{
														for (int j = 0; j < num6; j++)
														{
															Vector3 vector = this.FindTile(ref num2, list);
															int num7 = (flag3 ? this.RandomPrice() : (-1));
															PostHelpers.CreateBlueprintLetter(base.EntityManager, vector, cgrantsExtraBlueprint2.ID, cgrantsExtraBlueprint2.IsFree ? 0f : num5, num7, false);
														}
														base.Set<CGrantsExtraBlueprint>(nativeArray2[i], default(CGrantsExtraBlueprint));
													}
												}
												bool flag4 = base.HasStatus(RestaurantStatus.JanuaryRedEnvelopes);
												if (flag4)
												{
													num3 += (1f - num3) * 0.2f;
												}
												if (flag4)
												{
													num5 *= 0.75f;
												}
												this.TmpOffered.Clear();
												for (int k = 0; k < nativeArray3.Length; k++)
												{
													Entity entity = nativeArray3[k];
													CNewShop component = base.GetComponent<CNewShop>(entity);
													bool flag5 = global::UnityEngine.Random.value < num3;
													nativeArray5.ShuffleInPlace<CShopBuilderOption>();
													int l = 0;
													while (l < nativeArray5.Length)
													{
														CShopBuilderOption cshopBuilderOption = nativeArray5[l];
														if (!cshopBuilderOption.IsRemoved && !this.TmpOffered.Contains(cshopBuilderOption.Appliance) && cshopBuilderOption.MatchesRequestTags(component.Tags) && (flag5 || cshopBuilderOption.Staple != ShopStapleType.NonStaple || !cshopBuilderOption.SellAsUpgrade))
														{
															if (component.Tags != ShoppingTags.Decoration)
															{
																this.TmpOffered.Add(cshopBuilderOption.Appliance);
															}
															Vector3 vector2 = component.Location;
															if (!component.FixedLocation)
															{
																vector2 = this.FindTile(ref num2, list);
															}
															int num8 = (flag3 ? this.RandomPrice() : (-1));
															num8 = (component.IsFree ? 0 : num8);
															if (!component.StartOpen)
															{
																PostHelpers.CreateBlueprintLetter(base.EntityManager, vector2, cshopBuilderOption.Appliance, num5, num8, flag4);
																break;
															}
															PostHelpers.CreateOpenedLetter(new EntityContext(base.EntityManager), vector2, cshopBuilderOption.Appliance, num5, num8);
															break;
														}
														else
														{
															l++;
														}
													}
													base.EntityManager.DestroyEntity(entity);
												}
												if (!flag2)
												{
													list = base.GetPostTiles(true);
													num2 = 0;
												}
												List<Decor> list2 = (from e in base.Data.Get<Decor>()
													where e.IsAvailable
													select e).ToList<Decor>().Shuffle<Decor>();
												for (int m = 0; m < Mathf.Min(list2.Count, nativeArray4.Length); m++)
												{
													Decor decor = list2[m];
													Vector3 vector3 = this.FindTile(ref num2, list);
													this.AddDecorationItem(decor.ApplicatorAppliance.ID, decor.ID, vector3, decor.Type);
													base.EntityManager.DestroyEntity(nativeArray4[m]);
												}
												base.EntityManager.DestroyEntity(this.DestroyExtras);
												this.SaveRandomState(num);
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06000625 RID: 1573 RVA: 0x0001EED8 File Offset: 0x0001D0D8
		private int RandomPrice()
		{
			int num = 0;
			int num2 = 0;
			while (num2 < 5 && global::UnityEngine.Random.value >= 0.1f * (float)(num2 + 1))
			{
				num++;
				num2++;
			}
			return Appliance.GetPrice((PriceTier)num);
		}

		// Token: 0x06000626 RID: 1574 RVA: 0x0001EF10 File Offset: 0x0001D110
		public Vector3 FindTile(ref int placed_tile, List<Vector3> floor_tiles)
		{
			Vector3 vector = default(Vector3);
			bool flag = false;
			while (!flag && placed_tile < floor_tiles.Count)
			{
				int num = placed_tile;
				placed_tile = num + 1;
				vector = floor_tiles[num];
				if (base.TileManager.GetOccupant(vector, OccupancyLayer.Default) == default(Entity))
				{
					flag = true;
					foreach (LayoutPosition layoutPosition in LayoutHelpers.Directions)
					{
						Entity occupant = base.TileManager.GetOccupant(vector + layoutPosition, OccupancyLayer.Default);
						if (occupant != default(Entity) && base.Has<CApplianceTable>(occupant))
						{
							flag = false;
							break;
						}
					}
				}
			}
			if (!flag)
			{
				return base.GetFallbackTile();
			}
			return vector;
		}

		// Token: 0x06000627 RID: 1575 RVA: 0x0001EFFC File Offset: 0x0001D1FC
		protected void AddDecorationItem(int applicator_id, int wallpaper_id, Vector3 position, LayoutMaterialType type)
		{
			Entity entity = base.EntityManager.CreateEntity();
			base.EntityManager.AddComponentData<CCreateAppliance>(entity, new CCreateAppliance
			{
				ID = applicator_id
			});
			base.EntityManager.AddComponentData<CPosition>(entity, new CPosition(position));
			base.EntityManager.AddComponentData<CApplyDecor>(entity, new CApplyDecor
			{
				ID = wallpaper_id,
				Type = type
			});
			base.EntityManager.AddComponentData<CDrawApplianceUsing>(entity, new CDrawApplianceUsing
			{
				DrawApplianceID = wallpaper_id
			});
			base.EntityManager.AddComponentData<CShopEntity>(entity, default(CShopEntity));
		}

		// Token: 0x06000629 RID: 1577 RVA: 0x00003BE9 File Offset: 0x00001DE9
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x040004B6 RID: 1206
		private EntityQuery NewShops;

		// Token: 0x040004B7 RID: 1207
		private EntityQuery Discounts;

		// Token: 0x040004B8 RID: 1208
		private EntityQuery Extras;

		// Token: 0x040004B9 RID: 1209
		private EntityQuery DestroyExtras;

		// Token: 0x040004BA RID: 1210
		private EntityQuery NewDecorShops;

		// Token: 0x040004BB RID: 1211
		private EntityQuery Appliances;

		// Token: 0x040004BC RID: 1212
		private EntityQuery Blockers;

		// Token: 0x040004BD RID: 1213
		private EntityQuery BlueprintGrantDuplicators;

		// Token: 0x040004BE RID: 1214
		private EntityQuery RandomShopPrices;

		// Token: 0x040004BF RID: 1215
		private EntityQuery UpgradedShopChance;

		// Token: 0x040004C0 RID: 1216
		private EntityQuery ShopOptions;

		// Token: 0x040004C1 RID: 1217
		private readonly HashSet<int> TmpOffered = new HashSet<int>();

		// Token: 0x040004C2 RID: 1218
		private const int RandomSeedInstance = 823828;

		// Token: 0x02000204 RID: 516
		private struct SShopRandomCounter : IComponentData
		{
			// Token: 0x040004C3 RID: 1219
			public global::UnityEngine.Random.State State;

			// Token: 0x040004C4 RID: 1220
			public int Day;
		}
	}
}
