using System;
using System.Collections.Generic;

namespace KitchenData
{
	// Token: 0x020000CE RID: 206
	public abstract class UnlockPack : GameDataObject
	{
		// Token: 0x06000228 RID: 552
		public abstract UnlockOptions GetOptions(HashSet<int> current_cards, UnlockRequest request, int skip_choices = 0);

		// Token: 0x06000229 RID: 553 RVA: 0x00009DF0 File Offset: 0x00007FF0
		public virtual UnlockLabel GetLabel(HashSet<int> current_cards, UnlockRequest request)
		{
			UnlockOptions options = this.GetOptions(current_cards, request, 0);
			if (options.Unlock1 == null)
			{
				return UnlockLabel.None;
			}
			current_cards.Add(options.Unlock1.ID);
			if (this.OverrideIconToBeHeat)
			{
				return UnlockLabel.Heat;
			}
			if (options.Unlock1.CardType == CardType.FranchiseTier)
			{
				return UnlockLabel.Franchise;
			}
			if (options.Unlock1.CardType == CardType.ThemeUnlock)
			{
				return UnlockLabel.Theme;
			}
			return UnlockLabel.Standard;
		}

		// Token: 0x0600022A RID: 554 RVA: 0x00009E54 File Offset: 0x00008054
		protected override void InitialiseDefaults()
		{
		}

		// Token: 0x040003F4 RID: 1012
		public bool OverrideIconToBeHeat;
	}
}
