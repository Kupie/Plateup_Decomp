using System;
using System.Collections.Generic;

namespace KitchenData
{
	// Token: 0x020000D9 RID: 217
	public interface IUnlockSorter
	{
		// Token: 0x06000243 RID: 579
		void SortCards(ref List<Unlock> candidates, HashSet<int> current_cards, UnlockRequest request);
	}
}
