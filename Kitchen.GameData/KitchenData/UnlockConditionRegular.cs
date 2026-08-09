using System;
using System.Collections.Generic;

namespace KitchenData
{
	// Token: 0x020000C7 RID: 199
	[Serializable]
	public class UnlockConditionRegular : IUnlockCondition
	{
		// Token: 0x06000220 RID: 544 RVA: 0x00009B14 File Offset: 0x00007D14
		public bool ShouldProvide(List<Unlock> candidates, HashSet<int> current_cards, UnlockRequest request)
		{
			return (request.Day <= this.DayMax || this.DayMax <= 0) && (request.Day >= this.DayMin || this.DayMin <= 0) && (this.DayInterval == 0 || (request.Day - this.DayOffset) % this.DayInterval == 0) && (request.Tier == this.TierRequired || this.TierRequired <= 0);
		}

		// Token: 0x040003DC RID: 988
		public int DayInterval = 3;

		// Token: 0x040003DD RID: 989
		public int DayOffset;

		// Token: 0x040003DE RID: 990
		public int DayMin = -1;

		// Token: 0x040003DF RID: 991
		public int DayMax = -1;

		// Token: 0x040003E0 RID: 992
		public int TierRequired = -1;
	}
}
