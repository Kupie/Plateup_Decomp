using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace KitchenData
{
	// Token: 0x020000DB RID: 219
	[Serializable]
	public class UnlockSorterEncourageCard : IUnlockSorter
	{
		// Token: 0x06000246 RID: 582 RVA: 0x0000A378 File Offset: 0x00008578
		public void SortCards(ref List<Unlock> candidates, HashSet<int> current_cards, UnlockRequest request)
		{
			bool is_priority = global::UnityEngine.Random.value < this.PriorityProbability;
			candidates = candidates.OrderBy(delegate(Unlock c)
			{
				if (!is_priority || !this.IsPriority(c))
				{
					return 0;
				}
				return 1;
			}).ToList<Unlock>();
		}

		// Token: 0x06000247 RID: 583 RVA: 0x0000A3BF File Offset: 0x000085BF
		private bool IsPriority(Unlock u)
		{
			return this.Cards.Contains(u);
		}

		// Token: 0x04000401 RID: 1025
		public float PriorityProbability = 0.5f;

		// Token: 0x04000402 RID: 1026
		public List<Unlock> Cards = new List<Unlock>();
	}
}
