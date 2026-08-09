using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace KitchenData
{
	// Token: 0x020000DD RID: 221
	[Serializable]
	public class UnlockSorterShuffle : IUnlockSorter
	{
		// Token: 0x0600024C RID: 588 RVA: 0x0000A4BA File Offset: 0x000086BA
		public void SortCards(ref List<Unlock> candidates, HashSet<int> current_cards, UnlockRequest request)
		{
			candidates = candidates.OrderBy((Unlock c) => global::UnityEngine.Random.value).ToList<Unlock>();
		}
	}
}
