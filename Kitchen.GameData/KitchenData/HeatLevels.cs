using System;
using System.Collections.Generic;
using UnityEngine;

namespace KitchenData
{
	// Token: 0x02000082 RID: 130
	[CreateAssetMenu(fileName = "Heat Levels", menuName = "Kitchen/Heat Levels")]
	public class HeatLevels : GameDataObject
	{
		// Token: 0x06000143 RID: 323 RVA: 0x00007718 File Offset: 0x00005918
		public ICard GetCard(int level)
		{
			if (level == 0)
			{
				return null;
			}
			if (level < 0)
			{
				if (this.ChillCards.Count < -level)
				{
					return null;
				}
				return this.ChillCards[-level - 1];
			}
			else
			{
				if (this.Cards.Count < level)
				{
					return null;
				}
				return this.Cards[level - 1];
			}
		}

		// Token: 0x06000144 RID: 324 RVA: 0x00007770 File Offset: 0x00005970
		public void SetCardLevels()
		{
			for (int i = 0; i < this.Cards.Count; i++)
			{
				UnlockCard unlockCard = this.Cards[i] as UnlockCard;
				if (unlockCard != null)
				{
					unlockCard.HeatCardDisplayedNumber = i + 1;
				}
			}
			for (int j = 0; j < this.ChillCards.Count; j++)
			{
				UnlockCard unlockCard2 = this.ChillCards[j] as UnlockCard;
				if (unlockCard2 != null)
				{
					unlockCard2.HeatCardDisplayedNumber = -j - 1;
				}
			}
		}

		// Token: 0x06000145 RID: 325 RVA: 0x000077E8 File Offset: 0x000059E8
		protected override void InitialiseDefaults()
		{
			if (this.Cards.Count < 15)
			{
				for (int i = this.Cards.Count; i < 15; i++)
				{
					this.Cards[i] = null;
				}
			}
		}

		// Token: 0x0400028F RID: 655
		public bool IsDefaultLevels;

		// Token: 0x04000290 RID: 656
		public List<ICard> Cards = new List<ICard>();

		// Token: 0x04000291 RID: 657
		public List<ICard> ChillCards = new List<ICard>();
	}
}
