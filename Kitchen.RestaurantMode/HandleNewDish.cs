using System;
using System.Collections.Generic;
using KitchenData;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200018E RID: 398
	[UpdateInGroup(typeof(EndOfDayProgressionGroup))]
	public class HandleNewDish : RestaurantSystem
	{
		// Token: 0x06000520 RID: 1312 RVA: 0x00017C48 File Offset: 0x00015E48
		protected override void Initialise()
		{
			base.Initialise();
			this.NewPendingDishes = base.GetEntityQuery(new ComponentType[] { typeof(CNewDish) });
			this.CurrentMenuItems = base.GetEntityQuery(new ComponentType[]
			{
				typeof(CMenuItem),
				typeof(CAvailableIngredient)
			});
			this.CurrentIngredients = base.GetEntityQuery(new EntityQueryDesc[]
			{
				new EntityQueryDesc
				{
					All = new ComponentType[] { typeof(CItemProvider) },
					None = new ComponentType[] { typeof(CDynamicItemProvider) }
				}
			});
			this.CurrentVariableIngredients = base.GetEntityQuery(new EntityQueryDesc[]
			{
				new EntityQueryDesc
				{
					All = new ComponentType[] { typeof(CVariableProvider) }
				}
			});
			this.CurrentAppliances = base.GetEntityQuery(new ComponentType[] { typeof(CAppliance) });
			this.CurrentIngredientBlocks = base.GetEntityQuery(new ComponentType[] { typeof(CBlockedIngredient) });
			this.ParcelsAppliances = base.GetEntityQuery(new EntityQueryDesc[] { new QueryHelper().All(new ComponentType[] { typeof(CLetterAppliance) }).None(new ComponentType[] { typeof(CreateStartingItems.CIsBonusItem) }) });
			this.ParcelsIngredients = base.GetEntityQuery(new ComponentType[] { typeof(CLetterIngredient) });
			this.Slots = base.GetEntityQuery(new EntityQueryDesc[] { new QueryHelper().All(new ComponentType[] { typeof(CApplianceIngredientSlot) }).None(new ComponentType[] { typeof(CForSale) }) });
			base.RequireForUpdate(this.NewPendingDishes);
		}

		// Token: 0x06000521 RID: 1313 RVA: 0x00017EA8 File Offset: 0x000160A8
		protected override void OnUpdate()
		{
			bool flag = base.HasStatus(RestaurantStatus.HeatWeakStartingAppliances);
			GameData data = base.Data;
			using (NativeArray<Entity> nativeArray = this.NewPendingDishes.ToEntityArray(Allocator.Temp))
			{
				using (this.CurrentMenuItems.ToEntityArray(Allocator.Temp))
				{
					using (NativeArray<CItemProvider> nativeArray3 = this.CurrentIngredients.ToComponentDataArray<CItemProvider>(Allocator.Temp))
					{
						using (NativeArray<CVariableProvider> nativeArray4 = this.CurrentVariableIngredients.ToComponentDataArray<CVariableProvider>(Allocator.Temp))
						{
							using (NativeArray<CAppliance> nativeArray5 = this.CurrentAppliances.ToComponentDataArray<CAppliance>(Allocator.Temp))
							{
								HashSet<Item> hashSet = new HashSet<Item>();
								foreach (CItemProvider citemProvider in nativeArray3)
								{
									ItemList providedComponents = citemProvider.ProvidedComponents;
									Item item;
									if (providedComponents.IsNonGroup && data.TryGet<Item>(citemProvider.ProvidedItem, out item, true))
									{
										hashSet.Add(item);
									}
								}
								NativeArray<CLetterIngredient> nativeArray6 = this.ParcelsIngredients.ToComponentDataArray<CLetterIngredient>(Allocator.Temp);
								foreach (CLetterIngredient cletterIngredient in nativeArray6)
								{
									Item item2;
									if (cletterIngredient.IngredientID != 0 && data.TryGet<Item>(cletterIngredient.IngredientID, out item2, true))
									{
										hashSet.Add(item2);
									}
								}
								foreach (CVariableProvider cvariableProvider in nativeArray4)
								{
									Item item3;
									if (cvariableProvider.Provide1 != 0 && data.TryGet<Item>(cvariableProvider.Provide1, out item3, true))
									{
										hashSet.Add(item3);
									}
									Item item4;
									if (cvariableProvider.Provide2 != 0 && data.TryGet<Item>(cvariableProvider.Provide2, out item4, true))
									{
										hashSet.Add(item4);
									}
									Item item5;
									if (cvariableProvider.Provide3 != 0 && data.TryGet<Item>(cvariableProvider.Provide3, out item5, true))
									{
										hashSet.Add(item5);
									}
								}
								nativeArray6.Dispose();
								using (NativeArray<CBlockedIngredient> nativeArray7 = this.CurrentIngredientBlocks.ToComponentDataArray<CBlockedIngredient>(Allocator.Temp))
								{
									HashSet<int> hashSet2 = new HashSet<int>();
									foreach (CBlockedIngredient cblockedIngredient in nativeArray7)
									{
										hashSet2.Add(cblockedIngredient.Item);
									}
									HashSet<Process> hashSet3 = new HashSet<Process>();
									foreach (CAppliance cappliance in nativeArray5)
									{
										Appliance appliance;
										if (data.TryGet<Appliance>(cappliance, out appliance, true))
										{
											foreach (Appliance.ApplianceProcesses applianceProcesses in appliance.Processes)
											{
												if (applianceProcesses.Validity != ProcessValidity.DoesNotRegister)
												{
													hashSet3.Add(applianceProcesses.Process);
												}
											}
										}
									}
									NativeArray<CLetterAppliance> nativeArray8 = this.ParcelsAppliances.ToComponentDataArray<CLetterAppliance>(Allocator.Temp);
									foreach (CLetterAppliance cletterAppliance in nativeArray8)
									{
										Appliance appliance2;
										if (cletterAppliance.ApplianceID != 0 && data.TryGet<Appliance>(cletterAppliance.ApplianceID, out appliance2, true))
										{
											foreach (Appliance.ApplianceProcesses applianceProcesses2 in appliance2.Processes)
											{
												if (applianceProcesses2.Validity != ProcessValidity.DoesNotRegister)
												{
													hashSet3.Add(applianceProcesses2.Process);
												}
											}
										}
									}
									nativeArray8.Dispose();
									if (nativeArray.Length > 0)
									{
										CNewDish component = base.GetComponent<CNewDish>(nativeArray[0]);
										int id = component.ID;
										base.EntityManager.DestroyEntity(nativeArray[0]);
										Dish dish;
										if (data.TryGet<Dish>(id, out dish, true))
										{
											HashSet<Process> hashSet4 = new HashSet<Process>(dish.RequiredProcesses);
											hashSet4.ExceptWith(hashSet3);
											HashSet<Item> hashSet5 = new HashSet<Item>(dish.MinimumIngredients);
											hashSet5.ExceptWith(hashSet);
											HashSet<int> hashSet6 = new HashSet<int>();
											foreach (Item item6 in hashSet5)
											{
												if (!hashSet2.Contains(item6.ID))
												{
													Appliance dedicatedProvider = item6.DedicatedProvider;
													int num = ((dedicatedProvider == null) ? base.Data.ReferableObjects.DefaultProvider.ID : dedicatedProvider.ID);
													if (!hashSet6.Contains(num))
													{
														if (dedicatedProvider != null)
														{
															hashSet6.Add(num);
														}
														Entity entity = base.EntityManager.CreateEntity(new ComponentType[] { typeof(CNeedsNewIngredient) });
														base.EntityManager.AddComponentData<CNeedsNewIngredient>(entity, new CNeedsNewIngredient
														{
															Item = item6.ID
														});
													}
												}
											}
											List<Vector3> postTiles = base.GetPostTiles(false);
											int num2 = 0;
											NativeArray<Entity> nativeArray9 = this.Slots.ToEntityArray(Allocator.Temp);
											int num3 = 0;
											this.UsedTiles.Clear();
											foreach (Process process in hashSet4)
											{
												GameDataObject gameDataObject = process.BasicEnablingAppliance;
												if (!(gameDataObject == null))
												{
													if (flag)
													{
														Appliance appliance3 = gameDataObject as Appliance;
														if (appliance3 != null && appliance3.WeakVariant != null)
														{
															gameDataObject = appliance3.WeakVariant;
														}
													}
													if (!hashSet6.Contains(gameDataObject.ID))
													{
														hashSet6.Add(gameDataObject.ID);
														for (int i = 0; i < process.EnablingApplianceCount; i++)
														{
															if (num3 < nativeArray9.Length)
															{
																Entity entity2 = nativeArray9[num3];
																num3++;
																CPosition component2 = base.GetComponent<CPosition>(entity2);
																Entity entity3 = base.EntityManager.CreateEntity(new ComponentType[]
																{
																	typeof(CCreateAppliance),
																	typeof(CPosition)
																});
																base.EntityManager.SetComponentData<CCreateAppliance>(entity3, new CCreateAppliance
																{
																	ID = gameDataObject.ID
																});
																base.EntityManager.SetComponentData<CPosition>(entity3, component2);
																base.EntityManager.DestroyEntity(entity2);
															}
															else
															{
																Vector3 vector = Vector3.zero;
																bool flag2 = false;
																while (!flag2 && num2 < postTiles.Count)
																{
																	vector = postTiles[num2++];
																	if (!this.UsedTiles.Contains(vector) && base.TileManager.GetOccupant(vector, OccupancyLayer.Default) == default(Entity) && !base.TileManager.GetTile(vector).HasFeature)
																	{
																		flag2 = true;
																	}
																}
																if (!flag2)
																{
																	vector = base.GetFallbackTile();
																}
																this.UsedTiles.Add(vector);
																PostHelpers.CreateApplianceParcel(base.EntityManager, vector, gameDataObject.ID);
															}
														}
													}
												}
											}
											nativeArray9.Dispose();
											HashSet<Dish.IngredientUnlock> unlocksIngredients = dish.UnlocksIngredients;
											int count = dish.UnlocksMenuItems.Count;
											foreach (Dish.MenuItem menuItem in dish.UnlocksMenuItems)
											{
												Entity entity4 = base.EntityManager.CreateEntity(new ComponentType[]
												{
													typeof(CMenuItem),
													typeof(CAvailableIngredient)
												});
												base.EntityManager.AddComponentData<CMenuItem>(entity4, new CMenuItem
												{
													Item = menuItem.Item.ID,
													Weight = menuItem.Weight / (float)count,
													Phase = menuItem.Phase,
													SourceDish = dish.ID
												});
												if (menuItem.DynamicMenuType != DynamicMenuType.Static)
												{
													base.EntityManager.AddComponentData<CDynamicMenuItem>(entity4, new CDynamicMenuItem
													{
														Type = menuItem.DynamicMenuType,
														Ingredient = menuItem.DynamicMenuIngredient.ID
													});
												}
												switch (menuItem.Phase)
												{
												case MenuPhase.Starter:
													base.EntityManager.AddComponent<CMenuItemStarter>(entity4);
													break;
												case MenuPhase.Main:
													base.EntityManager.AddComponent<CMenuItemMain>(entity4);
													break;
												case MenuPhase.Dessert:
													base.EntityManager.AddComponent<CMenuItemDessert>(entity4);
													break;
												case MenuPhase.Side:
													base.EntityManager.AddComponent<CMenuItemSide>(entity4);
													break;
												}
												ItemGroup itemGroup = menuItem.Item as ItemGroup;
												if (itemGroup != null)
												{
													foreach (ItemGroup.ItemSet itemSet in itemGroup.DerivedSets)
													{
														if (!itemSet.RequiresUnlock)
														{
															foreach (Item item7 in itemSet.Items)
															{
																base.UnlockIngredient(menuItem.Item.ID, item7.ID);
															}
														}
													}
												}
												ItemGroup itemGroup2;
												if (GameData.Main.TryGet<ItemGroup>(menuItem.Item.AlwaysOrderAdditionalItem, out itemGroup2, false))
												{
													foreach (ItemGroup.ItemSet itemSet2 in itemGroup2.DerivedSets)
													{
														if (!itemSet2.RequiresUnlock)
														{
															foreach (Item item8 in itemSet2.Items)
															{
																base.UnlockIngredient(itemGroup2.ID, item8.ID);
															}
														}
													}
												}
											}
											foreach (Item item9 in dish.BlockProviders)
											{
												base.EntityManager.SetComponentData<CBlockedIngredient>(base.EntityManager.CreateEntity(new ComponentType[] { typeof(CBlockedIngredient) }), new CBlockedIngredient
												{
													Item = item9.ID
												});
											}
											if (component.ShowRecipe && !Preferences.Get<bool>(Pref.SkipNewRecipePopups) && !Preferences.Get<bool>(Pref.SpeedrunMode))
											{
												base.PopupUtilities.RequestManagedPopup<CPopupRecipe>(PopupType.Recipe, new CPopupRecipe
												{
													ID = dish.ID
												});
												if (dish.AlsoAddRecipes != null)
												{
													foreach (Dish dish2 in dish.AlsoAddRecipes)
													{
														base.PopupUtilities.RequestManagedPopup<CPopupRecipe>(PopupType.Recipe, new CPopupRecipe
														{
															ID = dish2.ID
														});
													}
												}
											}
											if (unlocksIngredients != null)
											{
												foreach (Dish.IngredientUnlock ingredientUnlock in unlocksIngredients)
												{
													base.UnlockIngredient(ingredientUnlock.MenuItem.ID, ingredientUnlock.Ingredient.ID);
												}
											}
											if (dish.ExtraOrderUnlocks != null)
											{
												foreach (Dish.IngredientUnlock ingredientUnlock2 in dish.ExtraOrderUnlocks)
												{
													base.AddPossibleExtra(ingredientUnlock2.MenuItem.ID, ingredientUnlock2.Ingredient.ID);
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
		}

		// Token: 0x06000523 RID: 1315 RVA: 0x000021E4 File Offset: 0x000003E4
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x040003C9 RID: 969
		private EntityQuery NewPendingDishes;

		// Token: 0x040003CA RID: 970
		private EntityQuery CurrentMenuItems;

		// Token: 0x040003CB RID: 971
		private EntityQuery CurrentIngredients;

		// Token: 0x040003CC RID: 972
		private EntityQuery CurrentIngredientBlocks;

		// Token: 0x040003CD RID: 973
		private EntityQuery CurrentAppliances;

		// Token: 0x040003CE RID: 974
		private EntityQuery ParcelsAppliances;

		// Token: 0x040003CF RID: 975
		private EntityQuery ParcelsIngredients;

		// Token: 0x040003D0 RID: 976
		private EntityQuery Slots;

		// Token: 0x040003D1 RID: 977
		private HashSet<Vector3> UsedTiles = new HashSet<Vector3>();

		// Token: 0x040003D2 RID: 978
		private EntityQuery CurrentVariableIngredients;
	}
}
