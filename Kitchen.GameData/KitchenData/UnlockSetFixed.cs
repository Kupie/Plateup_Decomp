using System;
using System.Collections.Generic;

namespace KitchenData
{
	// Token: 0x020000D6 RID: 214
	[Serializable]
	public class UnlockSetFixed : IUnlockSet
	{
		// Token: 0x0600023C RID: 572 RVA: 0x0000A2B6 File Offset: 0x000084B6
		public IEnumerable<Unlock> GetCardSet(UnlockRequest request)
		{
			return this.Unlocks;
		}

		// Token: 0x040003FF RID: 1023
		public List<Unlock> Unlocks = new List<Unlock>();
	}
}
