using System;
using System.Collections.Generic;

namespace KitchenData
{
	// Token: 0x020000C6 RID: 198
	[Serializable]
	public class UnlockConditionOnce : IUnlockCondition
	{
		// Token: 0x0600021E RID: 542 RVA: 0x00009AEE File Offset: 0x00007CEE
		public bool ShouldProvide(List<Unlock> candidates, HashSet<int> current_cards, UnlockRequest request)
		{
			return request.Day == this.Day;
		}

		// Token: 0x040003DB RID: 987
		public int Day = 15;
	}
}
