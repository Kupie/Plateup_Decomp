using System;
using System.Collections.Generic;
using System.Linq;

namespace KitchenData
{
	// Token: 0x020000D7 RID: 215
	[Serializable]
	public class UnlockSetGroup : IUnlockSet
	{
		// Token: 0x0600023E RID: 574 RVA: 0x0000A2D1 File Offset: 0x000084D1
		public IEnumerable<Unlock> GetCardSet(UnlockRequest request)
		{
			return from u in GameData.Main.Get<Unlock>()
				where u.UnlockGroup == this.Group
				select u;
		}

		// Token: 0x04000400 RID: 1024
		public UnlockGroup Group;
	}
}
