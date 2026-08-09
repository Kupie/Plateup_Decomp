using System;
using System.Collections.Generic;

namespace KitchenData
{
	// Token: 0x020000C5 RID: 197
	[Serializable]
	public class UnlockConditionGuarantee : IUnlockCondition
	{
		// Token: 0x0600021C RID: 540 RVA: 0x00009A4C File Offset: 0x00007C4C
		public bool ShouldProvide(List<Unlock> candidates, HashSet<int> current_cards, UnlockRequest request)
		{
			if (request.Day < this.MinDay)
			{
				return false;
			}
			if (request.Tier < this.MinTier)
			{
				return false;
			}
			foreach (int num in current_cards)
			{
				Unlock unlock;
				if (GameData.Main.TryGet<Unlock>(num, out unlock, false) && unlock.UnlockGroup == this.GuaranteedGroup)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x040003D8 RID: 984
		public int MinDay = 5;

		// Token: 0x040003D9 RID: 985
		public int MinTier = -1;

		// Token: 0x040003DA RID: 986
		public UnlockGroup GuaranteedGroup;
	}
}
