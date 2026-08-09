using System;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020004C6 RID: 1222
	public static class DifficultyHelpers
	{
		// Token: 0x06000DEE RID: 3566 RVA: 0x000399FA File Offset: 0x00037BFA
		public static int TotalShopCount(int day)
		{
			return 5;
		}

		// Token: 0x06000DEF RID: 3567 RVA: 0x0003C6E1 File Offset: 0x0003A8E1
		public static int StapleCount(int day)
		{
			return Mathf.Clamp(4 - Mathf.FloorToInt((float)day / 5f), 2, 4);
		}

		// Token: 0x06000DF0 RID: 3568 RVA: 0x0003C6F9 File Offset: 0x0003A8F9
		public static float BaseUpgradedShopChance(int day)
		{
			return (float)Mathf.FloorToInt((float)day / 5f) * 0.1f;
		}

		// Token: 0x06000DF1 RID: 3569 RVA: 0x0003C70F File Offset: 0x0003A90F
		public static int IncreasedRerollCost(int cost)
		{
			return cost + 10;
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x06000DF2 RID: 3570 RVA: 0x0003C715 File Offset: 0x0003A915
		public static float CustomerChangePerPoint
		{
			get
			{
				return 15f;
			}
		}

		// Token: 0x06000DF3 RID: 3571 RVA: 0x0003C71C File Offset: 0x0003A91C
		public static float CustomerModifierRateModifier(float modifier)
		{
			return Mathf.Pow(1f - DifficultyHelpers.CustomerChangePerPoint / 100f, modifier);
		}

		// Token: 0x06000DF4 RID: 3572 RVA: 0x0003C738 File Offset: 0x0003A938
		public static float MoneyRewardPlayerModifier(int player_count)
		{
			float num;
			switch (player_count)
			{
			case 0:
				num = 1f;
				break;
			case 1:
				num = 1f / DifficultyHelpers.CustomerPlayersRateModifier(1);
				break;
			case 2:
				num = 1.1f;
				break;
			case 3:
				num = 1f;
				break;
			default:
				num = 1f;
				break;
			}
			return num;
		}

		// Token: 0x06000DF5 RID: 3573 RVA: 0x0003C78C File Offset: 0x0003A98C
		public static float PatiencePlayerCountModifier(int player_count)
		{
			float num;
			switch (player_count)
			{
			case 0:
				num = 0.5f;
				break;
			case 1:
				num = 0.65f;
				break;
			case 2:
				num = 1f;
				break;
			case 3:
				num = 1.1f;
				break;
			default:
				num = 1.15f;
				break;
			}
			return num;
		}

		// Token: 0x06000DF6 RID: 3574 RVA: 0x0003C7D8 File Offset: 0x0003A9D8
		public static float FireSpreadModifier(int player_count)
		{
			float num;
			switch (player_count)
			{
			case 0:
				num = 0.5f;
				break;
			case 1:
				num = 0.75f;
				break;
			case 2:
				num = 1f;
				break;
			case 3:
				num = 1.2f;
				break;
			default:
				num = 1.5f;
				break;
			}
			return num;
		}

		// Token: 0x06000DF7 RID: 3575 RVA: 0x0003C824 File Offset: 0x0003AA24
		public static float CustomerPlayersRateModifier(int player_count)
		{
			float num;
			switch (player_count)
			{
			case 0:
				num = 1f;
				break;
			case 1:
				num = 0.8f;
				break;
			case 2:
				num = 1f;
				break;
			case 3:
				num = 1.25f;
				break;
			default:
				num = 1.5f;
				break;
			}
			return num;
		}
	}
}
