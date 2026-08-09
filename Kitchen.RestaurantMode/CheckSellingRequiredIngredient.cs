using System;
using System.Collections.Generic;
using KitchenData;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020000D3 RID: 211
	[UpdateInGroup(typeof(EndOfDayProgressionGroup))]
	public class CheckSellingRequiredIngredient : RestaurantSystem
	{
		// Token: 0x060002CF RID: 719 RVA: 0x0000BE54 File Offset: 0x0000A054
		protected override void Initialise()
		{
			base.Initialise();
			this.CurrentUnlocks = base.GetEntityQuery(new ComponentType[] { typeof(CProgressionUnlock) });
			this.CurrentIngredients = base.GetEntityQuery(new EntityQueryDesc[] { new QueryHelper().All(new ComponentType[] { typeof(CItemProvider) }).None(new ComponentType[]
			{
				typeof(CDynamicItemProvider),
				typeof(CDestroyApplianceAtDay)
			}) });
			this.CurrentVariableIngredients = base.GetEntityQuery(new EntityQueryDesc[] { new QueryHelper().All(new ComponentType[] { typeof(CVariableProvider) }).None(new ComponentType[] { typeof(CDestroyApplianceAtDay) }) });
			this.CurrentIngredientBlocks = base.GetEntityQuery(new ComponentType[] { typeof(CBlockedIngredient) });
			this.AllAppliancesNotBeingSold = base.GetEntityQuery(new EntityQueryDesc[] { new QueryHelper().All(new ComponentType[] { typeof(CAppliance) }).None(new ComponentType[] { typeof(CDestroyApplianceAtDay) }) });
		}

		// Token: 0x060002D0 RID: 720 RVA: 0x0000BFF0 File Offset: 0x0000A1F0
		protected override void OnUpdate()
		{
			GameData data = base.Data;
			using (NativeArray<CProgressionUnlock> nativeArray = this.CurrentUnlocks.ToComponentDataArray<CProgressionUnlock>(Allocator.Temp))
			{
				using (NativeArray<CItemProvider> nativeArray2 = this.CurrentIngredients.ToComponentDataArray<CItemProvider>(Allocator.Temp))
				{
					using (NativeArray<CVariableProvider> nativeArray3 = this.CurrentVariableIngredients.ToComponentDataArray<CVariableProvider>(Allocator.Temp))
					{
						using (NativeArray<CBlockedIngredient> nativeArray4 = this.CurrentIngredientBlocks.ToComponentDataArray<CBlockedIngredient>(Allocator.Temp))
						{
							HashSet<int> hashSet = new HashSet<int>();
							foreach (CProgressionUnlock cprogressionUnlock in nativeArray)
							{
								Dish dish;
								if (GameData.Main.TryGet<Dish>(cprogressionUnlock.ID, out dish, false))
								{
									foreach (Item item in dish.MinimumIngredients)
									{
										hashSet.Add(item.ID);
									}
								}
							}
							foreach (CItemProvider citemProvider in nativeArray2)
							{
								ItemList providedComponents = citemProvider.ProvidedComponents;
								Item item2;
								if (providedComponents.IsNonGroup && data.TryGet<Item>(citemProvider.ProvidedItem, out item2, true))
								{
									hashSet.Remove(item2.ID);
								}
							}
							foreach (CVariableProvider cvariableProvider in nativeArray3)
							{
								hashSet.Remove(cvariableProvider.Provide1);
								hashSet.Remove(cvariableProvider.Provide2);
								hashSet.Remove(cvariableProvider.Provide3);
							}
							foreach (CBlockedIngredient cblockedIngredient in nativeArray4)
							{
								hashSet.Remove(cblockedIngredient.Item);
							}
							hashSet.Remove(0);
							base.Clear<CheckSellingRequiredIngredient.SWarning>();
							if (hashSet.Count != 0)
							{
								using (NativeArray<CAppliance> nativeArray5 = this.AllAppliancesNotBeingSold.ToComponentDataArray<CAppliance>(Allocator.Temp))
								{
									foreach (int num in hashSet)
									{
										Item item3;
										if (GameData.Main.TryGet<Item>(num, out item3, false))
										{
											bool flag = false;
											if (item3.DedicatedProvider)
											{
												using (NativeArray<CAppliance>.Enumerator enumerator7 = nativeArray5.GetEnumerator())
												{
													while (enumerator7.MoveNext())
													{
														if (enumerator7.Current.ID == item3.DedicatedProvider.ID)
														{
															flag = true;
															break;
														}
													}
												}
											}
											if (!flag)
											{
												base.Set<CheckSellingRequiredIngredient.SWarning>();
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

		// Token: 0x060002D2 RID: 722 RVA: 0x000021E4 File Offset: 0x000003E4
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x040001D5 RID: 469
		private EntityQuery CurrentUnlocks;

		// Token: 0x040001D6 RID: 470
		private EntityQuery CurrentIngredients;

		// Token: 0x040001D7 RID: 471
		private EntityQuery CurrentVariableIngredients;

		// Token: 0x040001D8 RID: 472
		private EntityQuery CurrentIngredientBlocks;

		// Token: 0x040001D9 RID: 473
		private EntityQuery CurrentIngredientUnlocks;

		// Token: 0x040001DA RID: 474
		private EntityQuery AllAppliancesNotBeingSold;

		// Token: 0x020000D4 RID: 212
		public struct SWarning : IComponentData
		{
		}
	}
}
