using System;
using System.Collections.Generic;

namespace KitchenData
{
	// Token: 0x020000CA RID: 202
	public interface IUnlockFilter
	{
		// Token: 0x06000226 RID: 550
		bool ShouldBlockCard(Unlock candidate, HashSet<int> current_cards, UnlockRequest request);
	}
}
