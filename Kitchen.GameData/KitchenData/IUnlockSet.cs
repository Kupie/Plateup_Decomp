using System;
using System.Collections.Generic;

namespace KitchenData
{
	// Token: 0x020000D4 RID: 212
	public interface IUnlockSet
	{
		// Token: 0x06000239 RID: 569
		IEnumerable<Unlock> GetCardSet(UnlockRequest request);
	}
}
