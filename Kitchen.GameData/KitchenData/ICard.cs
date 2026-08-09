using System;
using UnityEngine;

namespace KitchenData
{
	// Token: 0x020000B4 RID: 180
	public interface ICard
	{
		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060001EC RID: 492
		string Name { get; }

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060001ED RID: 493
		string FlavourText { get; }

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060001EE RID: 494
		string Description { get; }

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060001EF RID: 495
		Unlock.RewardLevel ExpReward { get; }

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060001F0 RID: 496
		int CardID { get; }

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060001F1 RID: 497
		CardType CardType { get; }

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060001F2 RID: 498
		Color Colour { get; }

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060001F3 RID: 499
		string Icon { get; }
	}
}
