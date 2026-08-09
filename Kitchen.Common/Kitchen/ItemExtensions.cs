using System;
using System.Collections.Generic;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020001FE RID: 510
	public static class ItemExtensions
	{
		// Token: 0x06000685 RID: 1669 RVA: 0x0001AD1C File Offset: 0x00018F1C
		public static void UpdateHolder(this EntityContext ctx, Entity held_item, Entity new_holder = default(Entity))
		{
			CHeldBy cheldBy;
			if (ctx.Require<CHeldBy>(held_item, out cheldBy) && cheldBy.Holder != default(Entity))
			{
				ctx.Set<CItemHolder>(cheldBy.Holder, default(CItemHolder));
			}
			ctx.Set<CHeldBy>(held_item, new_holder);
			if (new_holder != default(Entity))
			{
				ctx.Set<CItemHolder>(new_holder, held_item);
			}
		}

		// Token: 0x06000686 RID: 1670 RVA: 0x0001AD8E File Offset: 0x00018F8E
		public static Entity CreateItem(this EntityContext ctx, int item_id)
		{
			return ctx.CreateItemFromBase(ctx.CreateEntity(), item_id);
		}

		// Token: 0x06000687 RID: 1671 RVA: 0x0001AD9E File Offset: 0x00018F9E
		public static Entity CreateItem(this EntityContext ctx, ItemList item_components)
		{
			return ctx.CreateItemGroup(item_components.Primary, item_components, false, false);
		}

		// Token: 0x06000688 RID: 1672 RVA: 0x0001ADB0 File Offset: 0x00018FB0
		public static Entity CreateItem(this EntityContext ctx, Entity creation_request, int item_id)
		{
			ctx.Remove<CCreateItem>(creation_request);
			return ctx.CreateItemFromBase(creation_request, item_id);
		}

		// Token: 0x06000689 RID: 1673 RVA: 0x0001ADC4 File Offset: 0x00018FC4
		public static Entity CreateItemSet(this EntityContext ctx, ItemList components)
		{
			Entity entity = ctx.CreateEntity();
			ctx.Set<CItem>(entity, new CItem
			{
				ID = 0,
				IsPartial = true,
				IsTransient = true,
				IsGroup = true,
				Category = ItemCategory.Generic,
				Items = components
			});
			return entity;
		}

		// Token: 0x0600068A RID: 1674 RVA: 0x0001AE1C File Offset: 0x0001901C
		public static Entity CreateItemGroup(this EntityContext ctx, int item_id, ItemList components, bool is_partial = false, bool is_transient = false)
		{
			Item item;
			if (!GameData.Main.TryGet<Item>(item_id, out item, true))
			{
				return ctx.CreateEntity();
			}
			ItemGroup itemGroup = item as ItemGroup;
			if (itemGroup != null && itemGroup.AutoCollapsing)
			{
				return ctx.CreateItem(item_id);
			}
			Entity entity = ctx.CreateEntity();
			ctx.Set<CItem>(entity, new CItem
			{
				ID = item_id,
				IsPartial = is_partial,
				IsTransient = is_transient,
				IsGroup = true,
				Category = item.ItemCategory,
				Items = components
			});
			ctx.Set<CRequiresView>(entity, new CRequiresView
			{
				Type = ViewType.Item
			});
			ctx.InitialiseItem(entity, item);
			return entity;
		}

		// Token: 0x0600068B RID: 1675 RVA: 0x0001AED0 File Offset: 0x000190D0
		private static Entity CreateItemFromBase(this EntityContext ctx, Entity creation_request, int item_id)
		{
			Item item;
			if (!GameData.Main.TryGet<Item>(item_id, out item, true))
			{
				return ctx.CreateEntity();
			}
			ctx.Set<CItem>(creation_request, new CItem
			{
				ID = item_id,
				IsPartial = false,
				IsTransient = false,
				IsGroup = false,
				Category = item.ItemCategory,
				Items = new ItemList(item_id)
			});
			ctx.Set<CRequiresView>(creation_request, new CRequiresView
			{
				Type = ViewType.Item
			});
			ctx.InitialiseItem(creation_request, item);
			return creation_request;
		}

		// Token: 0x0600068C RID: 1676 RVA: 0x0001AF64 File Offset: 0x00019164
		public static void ChangeItemType(this EntityContext ctx, Entity item, int new_type, bool collapse_components, int apply_process_to_components, bool mark_self_splittable)
		{
			CItem citem = ctx.Get<CItem>(item);
			Item item2;
			if (!GameData.Main.TryGet<Item>(new_type, out item2, true))
			{
				return;
			}
			ItemList items = citem.Items;
			bool flag = false;
			ItemGroup itemGroup = item2 as ItemGroup;
			if (itemGroup != null)
			{
				flag = true;
				if (itemGroup.ApplyProcessesToComponents && !collapse_components && apply_process_to_components != 0)
				{
					for (int i = 0; i < items.Count; i++)
					{
						int num = items[i];
						int num2;
						if (GameData.Main.ProcessesView.GetResultOfProcess(num, apply_process_to_components, out num2, true))
						{
							items[i] = num2;
						}
					}
				}
			}
			ctx.Set<CItem>(item, new CItem
			{
				ID = new_type,
				IsPartial = false,
				IsTransient = false,
				IsGroup = (citem.IsGroup && flag),
				Category = item2.ItemCategory,
				Items = ((collapse_components || !flag) ? new ItemList(new_type) : items)
			});
			ctx.Remove<CItemUndergoingProcess>(item);
			ctx.ClearItemProperties(item);
			if (mark_self_splittable)
			{
				ctx.Set<CSplittableItem>(item, new CSplittableItem
				{
					SplitAsSelf = true
				});
			}
			ctx.InitialiseItem(item, item2);
		}

		// Token: 0x0600068D RID: 1677 RVA: 0x0001B088 File Offset: 0x00019288
		private static void InitialiseItem(this EntityContext ctx, Entity item, Item item_data)
		{
			if (item_data.IsSplittable)
			{
				int num = ((item_data.SplitSubItem != null) ? item_data.SplitSubItem.ID : 0);
				int num2 = ((item_data.SplitByComponentsHolder != null) ? item_data.SplitByComponentsHolder.ID : 0);
				ctx.Set<CSplittableItem>(item, new CSplittableItem
				{
					RemainingCount = item_data.SplitCount,
					TotalCount = item_data.SplitCount,
					SubItem = num,
					SplitSpeed = item_data.SplitSpeed,
					AllowMergeSplit = item_data.AllowSplitMerging,
					PreventExplicitSplit = item_data.PreventExplicitSplit,
					CopySplit = item_data.SplitByCopying,
					SplitByComponents = item_data.SplitByComponents,
					SplitByComponentsWrapper = ((item_data.SplitByComponentsWrapper != null) ? item_data.SplitByComponentsWrapper.ID : 0),
					SplitByComponentsHolder = num2,
					RefuseSplitWith = ((item_data.RefuseSplitWith != null) ? item_data.RefuseSplitWith.ID : 0)
				});
			}
			ItemProperties.Add(ctx, item, item_data);
			ItemHelpers.AddItemComponents(ctx, item, item_data);
		}

		// Token: 0x0600068E RID: 1678 RVA: 0x0001B1AC File Offset: 0x000193AC
		private static void ClearItemProperties(this EntityContext ctx, Entity item)
		{
			ctx.Remove<CSplittableItem>(item);
			ItemProperties.Clear(ctx, item);
		}

		// Token: 0x0600068F RID: 1679 RVA: 0x0001B1C0 File Offset: 0x000193C0
		public static bool AttemptItemMerge(this EntityContext ctx, out Entity result, int item1_id, int item2_id, ItemList item1_components, ItemList item2_components, MergeCondition c1, MergeCondition c2, bool only_test = false)
		{
			result = default(Entity);
			ItemMergeCacheKey itemMergeCacheKey = new ItemMergeCacheKey(item1_id, item2_id, item1_components, item2_components, c1, c2);
			if (ItemExtensions.FailedMerges.Contains(itemMergeCacheKey))
			{
				return false;
			}
			bool flag = c1.CanSide() || c2.CanSide();
			bool flag2 = c1.CanChangeWrapper();
			bool flag3 = c2.CanChangeWrapper();
			if (c1 == MergeCondition.OnlyWithPlate && item2_id != AssetReference.Plate)
			{
				ItemExtensions.FailedMerges.Add(itemMergeCacheKey);
				return false;
			}
			if (c2 == MergeCondition.OnlyWithPlate && item1_id != AssetReference.Plate)
			{
				ItemExtensions.FailedMerges.Add(itemMergeCacheKey);
				return false;
			}
			if (item1_id != 0 && item2_id != 0 && (flag || (c1.CanWrap() && c2.CanWrap())) && flag2 && flag3 && ctx.AttemptComponentMerge(out result, ItemExtensions.DoubleWrapperMergeResult(item1_id, item2_id), only_test, 0))
			{
				return true;
			}
			if (item1_id != 0 && (flag || (c1.CanWrap() && c2.CanComp())) && flag2 && flag3 && ctx.AttemptComponentMerge(out result, ItemExtensions.SingleWrapperMergeResult(item1_id, item2_components), only_test, 0))
			{
				return true;
			}
			if (item2_id != 0 && (flag || (c1.CanComp() && c2.CanWrap())) && flag2 && flag3 && ctx.AttemptComponentMerge(out result, ItemExtensions.SingleWrapperMergeResult(item2_id, item1_components), only_test, 0))
			{
				return true;
			}
			int num = ((!flag2) ? item1_id : ((!flag3) ? item2_id : 0));
			if ((flag || (c1.CanComp() && c2.CanComp())) && (flag2 || flag3 || item1_id == item2_id) && ctx.AttemptComponentMerge(out result, ItemExtensions.MergeByComponentsResult(item1_components, item2_components), only_test, num))
			{
				return true;
			}
			ItemExtensions.FailedMerges.Add(itemMergeCacheKey);
			return false;
		}

		// Token: 0x06000690 RID: 1680 RVA: 0x0001B354 File Offset: 0x00019554
		public static bool AttemptItemMerge(this EntityContext ctx, out Entity result, Entity item1, int item2_id, ItemList item2_components, MergeCondition c2, bool only_test = false)
		{
			CItem citem;
			if (!ctx.Require<CItem>(item1, out citem))
			{
				result = default(Entity);
				return false;
			}
			MergeCondition condition = ctx.GetOrDefault<CPreventItemMerge>(item1).Condition;
			return ctx.AttemptItemMerge(out result, citem.ID, item2_id, citem.Items, item2_components, condition, c2, only_test);
		}

		// Token: 0x06000691 RID: 1681 RVA: 0x0001B3A0 File Offset: 0x000195A0
		public static bool AttemptItemMerge(this EntityContext ctx, out Entity result, int item1_id, Entity item2, bool only_test = false)
		{
			CItem citem;
			if (!ctx.Require<CItem>(item2, out citem))
			{
				result = default(Entity);
				return false;
			}
			ItemList itemList = new ItemList(item1_id);
			ItemList items = citem.Items;
			MergeCondition condition = ctx.GetOrDefault<CPreventItemMerge>(item2).Condition;
			MergeCondition mergeCondition = MergeCondition.All;
			Item item3;
			if (GameData.Main.TryGet<Item>(item1_id, out item3, true) && item3.IsMergeableSide)
			{
				mergeCondition = MergeCondition.AsSide;
			}
			return ctx.AttemptItemMerge(out result, item1_id, ctx.Get<CItem>(item2), itemList, items, mergeCondition, condition, only_test);
		}

		// Token: 0x06000692 RID: 1682 RVA: 0x0001B41C File Offset: 0x0001961C
		public static bool AttemptItemMerge(this EntityContext ctx, out Entity result, Entity item1, int item2_type, ItemList item2, bool only_test = false)
		{
			CItem citem;
			Item item3;
			if (!ctx.Require<CItem>(item1, out citem) || !GameData.Main.TryGet<Item>(item2_type, out item3, false))
			{
				result = default(Entity);
				return false;
			}
			MergeCondition condition = ctx.GetOrDefault<CPreventItemMerge>(item1).Condition;
			return ctx.AttemptItemMerge(out result, ctx.Get<CItem>(item1), item2_type, citem.Items, item2, condition, MergeCondition.All, only_test);
		}

		// Token: 0x06000693 RID: 1683 RVA: 0x0001B480 File Offset: 0x00019680
		public static bool AttemptItemMerge(this EntityContext ctx, out Entity result, Entity item1, Entity item2, bool only_test = false)
		{
			CItem citem;
			CItem citem2;
			if (!ctx.Require<CItem>(item1, out citem) || !ctx.Require<CItem>(item2, out citem2))
			{
				result = default(Entity);
				return false;
			}
			MergeCondition condition = ctx.GetOrDefault<CPreventItemMerge>(item1).Condition;
			MergeCondition condition2 = ctx.GetOrDefault<CPreventItemMerge>(item2).Condition;
			return ctx.AttemptItemMerge(out result, ctx.Get<CItem>(item1), ctx.Get<CItem>(item2), citem.Items, citem2.Items, condition, condition2, only_test);
		}

		// Token: 0x06000694 RID: 1684 RVA: 0x0001B4FC File Offset: 0x000196FC
		public static bool AttemptComponentMerge(this EntityContext ctx, out Entity result, ItemList components, bool only_test = false, int must_result_in = 0)
		{
			result = default(Entity);
			int num;
			Satisfaction satisfaction = GameData.Main.ItemSetView.IsValidGroup(components, out num);
			if (must_result_in != 0 && num != must_result_in)
			{
				return false;
			}
			if (satisfaction == Satisfaction.Impossible)
			{
				return false;
			}
			if (!only_test)
			{
				if (components.Count > 1)
				{
					result = ctx.CreateItemGroup(num, components, satisfaction == Satisfaction.Partial, true);
				}
				else
				{
					result = ctx.CreateItem(num);
				}
			}
			return true;
		}

		// Token: 0x06000695 RID: 1685 RVA: 0x0001B564 File Offset: 0x00019764
		private static ItemList DoubleWrapperMergeResult(int item1_id, int item2_id)
		{
			return new ItemList(item1_id, item2_id);
		}

		// Token: 0x06000696 RID: 1686 RVA: 0x0001B56D File Offset: 0x0001976D
		private static ItemList SingleWrapperMergeResult(int item1_id, ItemList item2_components)
		{
			return item1_id + item2_components;
		}

		// Token: 0x06000697 RID: 1687 RVA: 0x0001B576 File Offset: 0x00019776
		private static ItemList MergeByComponentsResult(ItemList item1_components, ItemList item2_components)
		{
			return item1_components + item2_components;
		}

		// Token: 0x04000579 RID: 1401
		private static HashSet<ItemMergeCacheKey> FailedMerges = new HashSet<ItemMergeCacheKey>();
	}
}
