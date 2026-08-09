using System;
using System.Collections.Generic;
using UnityEngine;

namespace KitchenData
{
	// Token: 0x020000EF RID: 239
	[CreateAssetMenu(fileName = "LevelUpgradeSet", menuName = "Kitchen/Upgrades/Level Set")]
	public class LevelUpgradeSet : GameDataObject
	{
		// Token: 0x0600027D RID: 637 RVA: 0x0000AD55 File Offset: 0x00008F55
		protected override void InitialiseDefaults()
		{
			this.Upgrades = new List<LevelUpgrade>();
		}

		// Token: 0x0600027E RID: 638 RVA: 0x0000AD62 File Offset: 0x00008F62
		public override void SetupForGame()
		{
			if (this.Upgrades == null)
			{
				this.Upgrades = new List<LevelUpgrade>();
			}
		}

		// Token: 0x0400049E RID: 1182
		public List<LevelUpgrade> Upgrades;
	}
}
