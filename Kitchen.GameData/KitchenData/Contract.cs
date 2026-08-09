using System;
using KitchenData.Localisations;
using UnityEngine;

namespace KitchenData
{
	// Token: 0x020000ED RID: 237
	[CreateAssetMenu(fileName = "Contract", menuName = "Kitchen/Upgrades/Contract")]
	public class Contract : ContractLocalisation, IUpgrade, ICard
	{
		// Token: 0x0600026D RID: 621 RVA: 0x0000ACD1 File Offset: 0x00008ED1
		protected override void InitialiseDefaults()
		{
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x0600026E RID: 622 RVA: 0x0000ACD3 File Offset: 0x00008ED3
		int IUpgrade.MaximumUpgradeCount
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x0600026F RID: 623 RVA: 0x0000ACD6 File Offset: 0x00008ED6
		string IUpgrade.UpgradeName
		{
			get
			{
				return this.Name;
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x06000270 RID: 624 RVA: 0x0000ACDE File Offset: 0x00008EDE
		string IUpgrade.UpgradeDescription
		{
			get
			{
				return this.Description;
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x06000271 RID: 625 RVA: 0x0000ACE6 File Offset: 0x00008EE6
		int IUpgrade.ID
		{
			get
			{
				return this.ID;
			}
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000272 RID: 626 RVA: 0x0000ACEE File Offset: 0x00008EEE
		int ICard.CardID
		{
			get
			{
				return this.ID;
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x06000273 RID: 627 RVA: 0x0000ACF6 File Offset: 0x00008EF6
		CardType ICard.CardType
		{
			get
			{
				return CardType.Contract;
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x06000274 RID: 628 RVA: 0x0000ACF9 File Offset: 0x00008EF9
		public Color Colour
		{
			get
			{
				return new Color(0.24f, 0.69f, 0.53f);
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x06000275 RID: 629 RVA: 0x0000AD0F File Offset: 0x00008F0F
		public string Icon
		{
			get
			{
				return "";
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x06000276 RID: 630 RVA: 0x0000AD16 File Offset: 0x00008F16
		string ICard.Name
		{
			get
			{
				return this.Name;
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x06000277 RID: 631 RVA: 0x0000AD1E File Offset: 0x00008F1E
		string ICard.FlavourText
		{
			get
			{
				return "";
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x06000278 RID: 632 RVA: 0x0000AD25 File Offset: 0x00008F25
		string ICard.Description
		{
			get
			{
				return this.Description;
			}
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x06000279 RID: 633 RVA: 0x0000AD2D File Offset: 0x00008F2D
		public Unlock.RewardLevel ExpReward
		{
			get
			{
				return Unlock.RewardLevel.None;
			}
		}

		// Token: 0x0400049A RID: 1178
		public RestaurantStatus Status;

		// Token: 0x0400049B RID: 1179
		public float ExperienceMultiplier = 1f;
	}
}
