using System;
using KitchenData;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020003C5 RID: 965
	public static class OrderingHelpers
	{
		// Token: 0x06000A6F RID: 2671 RVA: 0x0002AB24 File Offset: 0x00028D24
		public static int FindRandomUnsatisfiedOrder(DynamicBuffer<CWaitingForItem> orders)
		{
			int num = global::UnityEngine.Random.Range(0, orders.Length);
			int num2 = -1;
			for (int i = 0; i < orders.Length; i++)
			{
				int num3 = (i + num) % orders.Length;
				if (!orders[num3].Satisfied)
				{
					num2 = num3;
					break;
				}
			}
			return num2;
		}

		// Token: 0x06000A70 RID: 2672 RVA: 0x0002AB74 File Offset: 0x00028D74
		public static void SatisfyOrder(EntityContext ctx, CWaitingForItem satisfied_order, ref DynamicBuffer<CWaitingForItem> all_orders, int satisfy_equivalent_max, out int reward_count)
		{
			reward_count = 0;
			int num = 0;
			for (int i = 0; i < all_orders.Length; i++)
			{
				CWaitingForItem cwaitingForItem = all_orders[i];
				bool flag = cwaitingForItem.Item == satisfied_order.Item;
				if (!cwaitingForItem.Satisfied)
				{
					if (!flag)
					{
						if (satisfied_order.MemberIndex == cwaitingForItem.MemberIndex || num >= satisfy_equivalent_max || !OrderingHelpers.IsEquivalentRequest(ctx, cwaitingForItem, satisfied_order))
						{
							goto IL_006F;
						}
						num++;
						cwaitingForItem.SatisfiedBySharer = true;
					}
					reward_count++;
					cwaitingForItem.Satisfied = true;
					all_orders[i] = cwaitingForItem;
				}
				IL_006F:;
			}
		}

		// Token: 0x06000A71 RID: 2673 RVA: 0x0002AC00 File Offset: 0x00028E00
		public static bool IsEquivalentRequest(EntityContext ctx, CWaitingForItem request1, CWaitingForItem request2)
		{
			CItem citem;
			CItem citem2;
			return ctx.Require<CItem>(request1.Item, out citem) && ctx.Require<CItem>(request2.Item, out citem2) && citem.ID == citem2.ID && citem.Items.IsEquivalent(citem2.Items, false);
		}

		// Token: 0x06000A72 RID: 2674 RVA: 0x0002AC5C File Offset: 0x00028E5C
		public static bool IsEquivalentRequest(EntityContext ctx, CWaitingForItem request1, CItem item2)
		{
			CItem citem;
			return ctx.Require<CItem>(request1.Item, out citem) && citem.ID == item2.ID && citem.Items.IsEquivalent(item2.Items, false);
		}

		// Token: 0x06000A73 RID: 2675 RVA: 0x0002ACA4 File Offset: 0x00028EA4
		public static bool IsEquivalentRequest(EntityContext ctx, CItem item1, CItem item2)
		{
			return item1.ID == item2.ID && item1.Items.IsEquivalent(item2.Items, false);
		}

		// Token: 0x06000A74 RID: 2676 RVA: 0x0002ACD0 File Offset: 0x00028ED0
		public static bool AttemptTakeSideFrom(EntityContext ctx, CItem request, CItem candidate, out Entity leftover)
		{
			leftover = default(Entity);
			int i = 0;
			while (i < candidate.Items.Count)
			{
				int num = candidate.Items[i];
				if (GameData.Main.Get<Item>(num).IsMergeableSide && num == request.ID)
				{
					candidate.Items.RemoveAt(i);
					if (candidate.Items.Count == 1)
					{
						leftover = ctx.CreateItem(candidate.Items[0]);
						return true;
					}
					Entity entity;
					bool flag = ctx.AttemptComponentMerge(out entity, candidate.Items, false, 0);
					leftover = entity;
					return flag;
				}
				else
				{
					i++;
				}
			}
			return false;
		}

		// Token: 0x06000A75 RID: 2677 RVA: 0x0002AD78 File Offset: 0x00028F78
		public static bool IsRequestSatisfied(CItem requested, CItem candidate, out int also_provided_side, CSplittableItem candidate_split = default(CSplittableItem))
		{
			also_provided_side = 0;
			Item item = GameData.Main.Get<Item>(requested.ID);
			CItem citem = candidate;
			if (item.CanBeOrderedPiecemeal && requested.Items.Count == 1 && citem.Items.Count <= 1 && requested.Items[0] == citem.ID)
			{
				return true;
			}
			if (item.SatisfiedBy.Count != 0)
			{
				return citem.Satisfies(item);
			}
			if (requested.ID != citem.ID)
			{
				return false;
			}
			if (candidate.Items.Count <= 1 && requested.Items.Count <= 1)
			{
				return true;
			}
			int num = 0;
			foreach (int num2 in citem.Items)
			{
				bool flag = false;
				for (int i = 0; i < requested.Items.Count; i++)
				{
					if (requested.Items[i] == num2)
					{
						requested.Items[i] = 0;
						flag = true;
						num++;
						break;
					}
				}
				if (!flag)
				{
					if (!GameData.Main.Get<Item>(num2).IsMergeableSide)
					{
						return false;
					}
					also_provided_side = num2;
				}
			}
			return num == requested.Items.Count;
		}

		// Token: 0x06000A76 RID: 2678 RVA: 0x0002AEE8 File Offset: 0x000290E8
		public static bool IsRequestSatisfied(EntityContext ctx, Entity request, Entity candidate, out int also_provided_side)
		{
			return OrderingHelpers.IsRequestSatisfied(ctx.GetOrDefault<CItem>(request), ctx.GetOrDefault<CItem>(candidate), out also_provided_side, ctx.GetOrDefault<CSplittableItem>(candidate));
		}

		// Token: 0x06000A77 RID: 2679 RVA: 0x0002AF08 File Offset: 0x00029108
		public static bool IsRequestSatisfied(EntityContext ctx, CItem request, Entity candidate, out int also_provided_side)
		{
			return OrderingHelpers.IsRequestSatisfied(request, ctx.GetOrDefault<CItem>(candidate), out also_provided_side, ctx.GetOrDefault<CSplittableItem>(candidate));
		}
	}
}
