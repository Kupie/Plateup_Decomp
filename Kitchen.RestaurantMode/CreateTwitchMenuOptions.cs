using System;
using System.Collections.Generic;
using KitchenData;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020002A7 RID: 679
	[UpdateAfter(typeof(SelectFishOfDay))]
	public class CreateTwitchMenuOptions : RestaurantSystem
	{
		// Token: 0x06000825 RID: 2085 RVA: 0x00027D84 File Offset: 0x00025F84
		protected override void Initialise()
		{
			base.Initialise();
			this.Options = base.GetEntityQuery(new ComponentType[] { typeof(CTwitchOrderOption) });
			this.MenuItems = base.GetEntityQuery(new EntityQueryDesc[] { new QueryHelper().All(new ComponentType[] { typeof(CMenuItem) }).None(new ComponentType[] { typeof(CDisabledMenuItem) }) });
			this.Ingredients = base.GetEntityQuery(new ComponentType[] { typeof(CAvailableIngredient) });
		}

		// Token: 0x06000826 RID: 2086 RVA: 0x00027E48 File Offset: 0x00026048
		protected override void OnUpdate()
		{
			if (base.Has<SIsNightTime>() || !base.Has<STwitchOrderingActive>())
			{
				base.EntityManager.DestroyEntity(this.Options);
				return;
			}
			if (this.Options.IsEmpty && !base.Has<SIsDayFirstUpdate>())
			{
				this.SelectedOptions.Clear();
				int num = 0;
				for (int i = 0; i < 20; i++)
				{
					if (this.CreateOption(num))
					{
						num++;
						if (num >= 3)
						{
							break;
						}
					}
				}
			}
		}

		// Token: 0x06000827 RID: 2087 RVA: 0x00027EBC File Offset: 0x000260BC
		private bool CreateOption(int index)
		{
			bool flag;
			using (NativeArray<Entity> nativeArray = this.MenuItems.ToEntityArray(Allocator.TempJob))
			{
				using (NativeArray<CMenuItem> nativeArray2 = this.MenuItems.ToComponentDataArray<CMenuItem>(Allocator.TempJob))
				{
					using (NativeArray<CAvailableIngredient> nativeArray3 = this.Ingredients.ToComponentDataArray<CAvailableIngredient>(Allocator.TempJob))
					{
						if (nativeArray.Length == 0)
						{
							flag = false;
						}
						else
						{
							int num = this.PickRandomMenuItem(nativeArray2, MenuPhase.Main);
							if (num == -1)
							{
								flag = false;
							}
							else
							{
								CMenuItem cmenuItem = nativeArray2[num];
								NativeArray<CAvailableIngredient> nativeArray4 = nativeArray3;
								this.TempIngredients.Clear();
								for (int i = 0; i < nativeArray4.Length; i++)
								{
									CAvailableIngredient cavailableIngredient = nativeArray4[i];
									if (cavailableIngredient.MenuItem == cmenuItem.Item)
									{
										this.TempIngredients.Add(cavailableIngredient.Ingredient);
									}
								}
								int item = cmenuItem.Item;
								Item item2;
								if (!base.Data.TryGet<Item>(item, out item2, true))
								{
									flag = false;
								}
								else
								{
									ItemList itemList = ((item2 is ItemGroup) ? base.Data.ItemSetView.GetRandomConfiguration(item, this.TempIngredients, false) : new ItemList(item));
									foreach (ItemList itemList2 in this.SelectedOptions)
									{
										if (itemList2.IsEquivalent(itemList, false))
										{
											return false;
										}
									}
									this.SelectedOptions.Add(itemList);
									Entity entity = base.EntityManager.CreateEntity();
									base.EntityManager.AddComponentData<CRequiresView>(entity, new CRequiresView
									{
										Type = ViewType.TwitchOrderOption,
										ViewMode = ViewMode.Screen
									});
									base.EntityManager.AddComponentData<CTwitchOrderOption>(entity, new CTwitchOrderOption
									{
										Index = index + 1
									});
									base.EntityManager.AddComponentData<CPosition>(entity, new CPosition(new Vector3(0f, 1f, 0f)));
									base.EntityManager.AddComponentData<CItem>(entity, new CItem
									{
										ID = item,
										Items = itemList
									});
									flag = true;
								}
							}
						}
					}
				}
			}
			return flag;
		}

		// Token: 0x06000828 RID: 2088 RVA: 0x00028168 File Offset: 0x00026368
		public int PickRandomMenuItem(NativeArray<CMenuItem> items, MenuPhase phase)
		{
			float num = 0f;
			foreach (CMenuItem cmenuItem in items)
			{
				if (cmenuItem.Phase == phase)
				{
					num += cmenuItem.Weight;
				}
			}
			float num2 = global::UnityEngine.Random.Range(0f, num);
			for (int i = 0; i < items.Length; i++)
			{
				if (items[i].Phase == phase)
				{
					num2 -= items[i].Weight;
					if (num2 <= 0f)
					{
						return i;
					}
				}
			}
			return -1;
		}

		// Token: 0x0600082A RID: 2090 RVA: 0x000021E4 File Offset: 0x000003E4
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x040006C1 RID: 1729
		private EntityQuery Options;

		// Token: 0x040006C2 RID: 1730
		private EntityQuery MenuItems;

		// Token: 0x040006C3 RID: 1731
		private EntityQuery Ingredients;

		// Token: 0x040006C4 RID: 1732
		private HashSet<int> TempIngredients = new HashSet<int>();

		// Token: 0x040006C5 RID: 1733
		private HashSet<ItemList> SelectedOptions = new HashSet<ItemList>();
	}
}
