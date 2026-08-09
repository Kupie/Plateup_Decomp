using System;
using System.Collections.Generic;

namespace KitchenData
{
	// Token: 0x020000D1 RID: 209
	[Serializable]
	public class UnlockSelectorForcedCard : UnlockSelector
	{
		// Token: 0x06000231 RID: 561 RVA: 0x00009F70 File Offset: 0x00008170
		public override UnlockOptions GetOptions(List<Unlock> candidates, HashSet<int> current_cards, UnlockRequest request, int skip_choices)
		{
			return new UnlockOptions
			{
				Unlock1 = base.GetOffsetChoice(candidates, skip_choices),
				Unlock2 = null
			};
		}
	}
}
