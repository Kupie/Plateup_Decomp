using System;
using System.Collections.Generic;
using System.Linq;

namespace KitchenData
{
	// Token: 0x020000D8 RID: 216
	[Serializable]
	public class UnlockSetHalloween : IUnlockSet
	{
		// Token: 0x06000241 RID: 577 RVA: 0x0000A306 File Offset: 0x00008506
		public IEnumerable<Unlock> GetCardSet(UnlockRequest request)
		{
			return from u in GameData.Main.Get<Unlock>()
				where u.UnlockGroup == UnlockGroup.Special && u.CardType == CardType.HalloweenTrick
				select u;
		}
	}
}
