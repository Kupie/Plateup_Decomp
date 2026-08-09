using System;
using System.Collections.Generic;

namespace KitchenData
{
	// Token: 0x020000C4 RID: 196
	public interface IUnlockCondition
	{
		// Token: 0x0600021B RID: 539
		bool ShouldProvide(List<Unlock> candidates, HashSet<int> current_cards, UnlockRequest request);
	}
}
