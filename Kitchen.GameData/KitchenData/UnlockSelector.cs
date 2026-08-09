using System;
using System.Collections.Generic;

namespace KitchenData
{
	// Token: 0x020000CF RID: 207
	public abstract class UnlockSelector
	{
		// Token: 0x0600022C RID: 556
		public abstract UnlockOptions GetOptions(List<Unlock> candidates, HashSet<int> current_cards, UnlockRequest request, int skip_choices);

		// Token: 0x0600022D RID: 557 RVA: 0x00009E60 File Offset: 0x00008060
		protected Unlock GetOffsetChoice(List<Unlock> candidates, int skips)
		{
			if (candidates.Count == 0)
			{
				return null;
			}
			int num = skips % candidates.Count;
			return candidates[num];
		}
	}
}
