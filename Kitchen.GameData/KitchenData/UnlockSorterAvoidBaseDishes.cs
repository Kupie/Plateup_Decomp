using System;
using System.Collections.Generic;
using System.Linq;

namespace KitchenData
{
	// Token: 0x020000DA RID: 218
	[Serializable]
	public class UnlockSorterAvoidBaseDishes : IUnlockSorter
	{
		// Token: 0x06000244 RID: 580 RVA: 0x0000A33E File Offset: 0x0000853E
		public void SortCards(ref List<Unlock> candidates, HashSet<int> current_cards, UnlockRequest request)
		{
			candidates = candidates.OrderBy(delegate(Unlock c)
			{
				Dish dish = c as Dish;
				if (dish == null || dish.Type == DishType.Base)
				{
					return 0;
				}
				return 1;
			}).ToList<Unlock>();
		}
	}
}
