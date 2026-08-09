using System;
using System.Collections.Generic;
using UnityEngine;

namespace KitchenData
{
	// Token: 0x020000F2 RID: 242
	[CreateAssetMenu(fileName = "UpgradeSet", menuName = "Kitchen/Upgrades/Set")]
	public class RandomUpgradeSet : GameDataObject
	{
		// Token: 0x06000284 RID: 644 RVA: 0x0000AD7F File Offset: 0x00008F7F
		public static UpgradeRewardTier GetTierForDay(int day, int heat)
		{
			if (day >= 15 && heat > 0)
			{
				if (heat < 5)
				{
					return UpgradeRewardTier.LowHeat;
				}
				if (heat < 10)
				{
					return UpgradeRewardTier.MediumHeat;
				}
				if (heat < 15)
				{
					return UpgradeRewardTier.HighHeat;
				}
			}
			if (day >= 15)
			{
				return UpgradeRewardTier.High;
			}
			if (day > 7)
			{
				return UpgradeRewardTier.Medium;
			}
			if (day > 1)
			{
				return UpgradeRewardTier.Low;
			}
			return UpgradeRewardTier.Failure;
		}

		// Token: 0x06000285 RID: 645 RVA: 0x0000ADB2 File Offset: 0x00008FB2
		protected override void InitialiseDefaults()
		{
			this.Rewards = new List<IUpgrade>();
		}

		// Token: 0x06000286 RID: 646 RVA: 0x0000ADBF File Offset: 0x00008FBF
		public override void SetupForGame()
		{
			if (this.Rewards == null)
			{
				this.Rewards = new List<IUpgrade>();
			}
		}

		// Token: 0x040004A7 RID: 1191
		public UpgradeRewardTier Tier;

		// Token: 0x040004A8 RID: 1192
		public List<IUpgrade> Rewards;
	}
}
