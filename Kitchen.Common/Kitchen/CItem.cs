using System;
using System.Collections.Generic;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200021C RID: 540
	public struct CItem : IComponentData
	{
		// Token: 0x060006A0 RID: 1696 RVA: 0x0001B808 File Offset: 0x00019A08
		public static implicit operator CItem(int t)
		{
			return new CItem
			{
				ID = t
			};
		}

		// Token: 0x060006A1 RID: 1697 RVA: 0x0001B826 File Offset: 0x00019A26
		public static implicit operator int(CItem h)
		{
			return h.ID;
		}

		// Token: 0x060006A2 RID: 1698 RVA: 0x0001B830 File Offset: 0x00019A30
		public bool Satisfies(Item request)
		{
			bool flag = false;
			using (List<Item>.Enumerator enumerator = request.SatisfiedBy.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.ID == this.ID)
					{
						flag = true;
						break;
					}
				}
			}
			if (!flag)
			{
				return false;
			}
			ItemList items = this.Items;
			foreach (Item item in request.NeedsIngredients)
			{
				bool flag2 = false;
				for (int i = 0; i < items.Count; i++)
				{
					if (items[i] == item.ID)
					{
						items[i] = 0;
						flag2 = true;
						break;
					}
				}
				if (!flag2)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x04000597 RID: 1431
		public int ID;

		// Token: 0x04000598 RID: 1432
		public bool IsPartial;

		// Token: 0x04000599 RID: 1433
		public bool IsTransient;

		// Token: 0x0400059A RID: 1434
		public bool IsGroup;

		// Token: 0x0400059B RID: 1435
		public ItemList Items;

		// Token: 0x0400059C RID: 1436
		public ItemCategory Category;
	}
}
