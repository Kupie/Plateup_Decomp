using System;
using System.Collections.Generic;

namespace KitchenData
{
	// Token: 0x020000D5 RID: 213
	[Serializable]
	public class UnlockSetAutomatic : IUnlockSet
	{
		// Token: 0x0600023A RID: 570 RVA: 0x0000A2A2 File Offset: 0x000084A2
		public IEnumerable<Unlock> GetCardSet(UnlockRequest request)
		{
			return GameData.Main.Get<Unlock>();
		}
	}
}
