using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000200 RID: 512
	public static class ItemProperties
	{
		// Token: 0x0600069D RID: 1693 RVA: 0x0001B6D4 File Offset: 0x000198D4
		public static void Add(EntityContext ctx, Entity e, Item item)
		{
			if (item.Properties == null)
			{
				return;
			}
			foreach (IItemProperty itemProperty in item.Properties)
			{
				if (itemProperty is CPreventItemTransfer)
				{
					CPreventItemTransfer cpreventItemTransfer = (CPreventItemTransfer)itemProperty;
					ctx.Set<CPreventItemTransfer>(e, cpreventItemTransfer);
				}
				else if (itemProperty is CPreventItemMerge)
				{
					CPreventItemMerge cpreventItemMerge = (CPreventItemMerge)itemProperty;
					ctx.Set<CPreventItemMerge>(e, cpreventItemMerge);
				}
				else if (itemProperty is CSlowPlayer)
				{
					CSlowPlayer cslowPlayer = (CSlowPlayer)itemProperty;
					ctx.Set<CSlowPlayer>(e, cslowPlayer);
				}
			}
			if (item.IsMergeableSide)
			{
				ctx.Set<CPreventItemMerge>(e, new CPreventItemMerge
				{
					Condition = MergeCondition.AsSide
				});
			}
		}

		// Token: 0x0600069E RID: 1694 RVA: 0x0001B7A0 File Offset: 0x000199A0
		public static void Clear(EntityContext ctx, Entity e)
		{
			ctx.Remove<CPreventItemTransfer>(e);
			ctx.Remove<CPreventItemMerge>(e);
		}
	}
}
