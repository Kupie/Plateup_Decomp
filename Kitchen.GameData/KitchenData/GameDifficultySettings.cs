using System;
using UnityEngine;

namespace KitchenData
{
	// Token: 0x0200007C RID: 124
	[CreateAssetMenu(fileName = "Game Difficulty Settings", menuName = "Kitchen/Difficulty Settings")]
	public class GameDifficultySettings : GameDataObject
	{
		// Token: 0x06000130 RID: 304 RVA: 0x0000733F File Offset: 0x0000553F
		protected override void InitialiseDefaults()
		{
		}

		// Token: 0x0400027B RID: 635
		public bool IsActive;

		// Token: 0x0400027C RID: 636
		public float CustomersPerHourBase = 1f;

		// Token: 0x0400027D RID: 637
		public float CustomersPerHourIncreasePerDay = 0.2f;

		// Token: 0x0400027E RID: 638
		public float CustomerSideChance = 1f;

		// Token: 0x0400027F RID: 639
		public float QueuePatienceTime = 100f;

		// Token: 0x04000280 RID: 640
		public float QueuePatienceBoost = 10f;

		// Token: 0x04000281 RID: 641
		public float CustomerStarterChance = 1f;

		// Token: 0x04000282 RID: 642
		public float GroupDessertChance = 1f;
	}
}
