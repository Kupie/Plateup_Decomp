using System;
using System.Collections.Generic;

namespace KitchenData
{
	// Token: 0x020000C9 RID: 201
	[Serializable]
	public class FilterByType : IUnlockFilter
	{
		// Token: 0x06000224 RID: 548 RVA: 0x00009DAC File Offset: 0x00007FAC
		public bool ShouldBlockCard(Unlock candidate, HashSet<int> current_cards, UnlockRequest request)
		{
			return this.AllowIfOnList != this.Types.Contains(candidate.CardType);
		}

		// Token: 0x040003E8 RID: 1000
		public bool AllowIfOnList;

		// Token: 0x040003E9 RID: 1001
		public List<CardType> Types = new List<CardType>();
	}
}
