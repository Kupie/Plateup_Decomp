using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200021B RID: 539
	public static class ItemHelpers
	{
		// Token: 0x0600069F RID: 1695 RVA: 0x0001B7B4 File Offset: 0x000199B4
		public static void AddItemComponents(EntityContext ctx, Entity e, Item item)
		{
			foreach (IItemProperty itemProperty in item.Properties)
			{
				ItemComponentHelpers.SetDynamic<IItemProperty>(ctx, e, itemProperty);
			}
		}
	}
}
