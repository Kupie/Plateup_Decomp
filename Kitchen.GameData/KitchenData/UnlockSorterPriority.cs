using System;
using System.Collections.Generic;
using System.Linq;
using Sirenix.Utilities;
using UnityEngine;

namespace KitchenData
{
	// Token: 0x020000DC RID: 220
	[Serializable]
	public class UnlockSorterPriority : IUnlockSorter
	{
		// Token: 0x06000249 RID: 585 RVA: 0x0000A3EC File Offset: 0x000085EC
		public void SortCards(ref List<Unlock> candidates, HashSet<int> current_cards, UnlockRequest request)
		{
			bool is_priority = global::UnityEngine.Random.value < this.PriorityProbability;
			candidates = candidates.OrderByDescending(delegate(Unlock c)
			{
				if (!is_priority || !this.IsPriority(c))
				{
					return 0;
				}
				return 1;
			}).ToList<Unlock>();
		}

		// Token: 0x0600024A RID: 586 RVA: 0x0000A434 File Offset: 0x00008634
		private bool IsPriority(Unlock u)
		{
			if (this.PrioritiseRequirements && !u.Requires.IsNullOrEmpty<Unlock>())
			{
				return true;
			}
			if (this.Groups.Contains(u.UnlockGroup))
			{
				return true;
			}
			Dish dish = u as Dish;
			return dish != null && this.DishTypes.Contains(dish.Type);
		}

		// Token: 0x04000403 RID: 1027
		public float PriorityProbability = 0.5f;

		// Token: 0x04000404 RID: 1028
		public bool PrioritiseRequirements = true;

		// Token: 0x04000405 RID: 1029
		public List<UnlockGroup> Groups = new List<UnlockGroup>();

		// Token: 0x04000406 RID: 1030
		public List<DishType> DishTypes = new List<DishType>();
	}
}
