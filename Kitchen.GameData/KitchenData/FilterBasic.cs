using System;
using System.Collections.Generic;
using System.Linq;

namespace KitchenData
{
	// Token: 0x020000C8 RID: 200
	[Serializable]
	public class FilterBasic : IUnlockFilter
	{
		// Token: 0x06000222 RID: 546 RVA: 0x00009BB4 File Offset: 0x00007DB4
		public bool ShouldBlockCard(Unlock candidate, HashSet<int> current_cards, UnlockRequest request)
		{
			if (!this.IgnoreUnlockability && !candidate.IsUnlockable)
			{
				return true;
			}
			if ((!this.IgnoreFranchiseTier && candidate.IsSpecificFranchiseTier) ? (candidate.MinimumFranchiseTier != request.Tier) : (candidate.MinimumFranchiseTier > request.Tier))
			{
				return true;
			}
			if (!this.IgnoreDuplicateFilter && current_cards.Contains(candidate.ID))
			{
				return true;
			}
			if (!this.IgnoreRequirements && candidate.Requires.Any((Unlock r) => !current_cards.Contains(r.ID)))
			{
				return true;
			}
			if (!this.IgnoreRequirements && candidate.BlockedBy.Any((Unlock r) => current_cards.Contains(r.ID)))
			{
				return true;
			}
			if (!this.AllowBaseDishes)
			{
				Dish dish = candidate as Dish;
				if (dish != null && dish.Type == DishType.Base)
				{
					return true;
				}
			}
			if (!this.IgnoreBlocksOtherFood)
			{
				foreach (int num in current_cards)
				{
					Unlock unlock;
					if (GameData.Main.TryGet<Unlock>(num, out unlock, false) && unlock.BlocksAllOtherFood && candidate is Dish && !unlock.AllowedFoods.Contains(candidate))
					{
						return true;
					}
				}
			}
			if (!this.IgnoreFilterByHasMain)
			{
				Dish dish2 = candidate as Dish;
				if (dish2 != null && (dish2.ProvidesPhase(MenuPhase.Starter) || dish2.ProvidesPhase(MenuPhase.Side)))
				{
					bool flag = false;
					foreach (int num2 in current_cards)
					{
						Dish dish3;
						if (GameData.Main.TryGet<Dish>(num2, out dish3, false) && dish3.ProvidesPhase(MenuPhase.Main))
						{
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x040003E1 RID: 993
		public bool IgnoreUnlockability;

		// Token: 0x040003E2 RID: 994
		public bool IgnoreFranchiseTier;

		// Token: 0x040003E3 RID: 995
		public bool IgnoreDuplicateFilter;

		// Token: 0x040003E4 RID: 996
		public bool IgnoreRequirements;

		// Token: 0x040003E5 RID: 997
		public bool AllowBaseDishes;

		// Token: 0x040003E6 RID: 998
		public bool IgnoreBlocksOtherFood;

		// Token: 0x040003E7 RID: 999
		public bool IgnoreFilterByHasMain;
	}
}
