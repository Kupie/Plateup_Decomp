using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace KitchenData
{
	// Token: 0x020000B5 RID: 181
	public abstract class Unlock : LocalisedGameDataObject<UnlockInfo>, ICard
	{
		// Token: 0x060001F4 RID: 500 RVA: 0x00009266 File Offset: 0x00007466
		private IEnumerable EditorGUIRewards()
		{
			return EnumHelpers.ListFromEnum<Unlock.RewardLevel>(null);
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x0000926E File Offset: 0x0000746E
		private IEnumerable EditorCustomerMultiplier()
		{
			return EnumHelpers.ListFromEnum<DishCustomerChange>((DishCustomerChange d) => string.Format("{0}", d.Value()));
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x00009294 File Offset: 0x00007494
		private void FixChildren()
		{
			this.OptionCard1.ParentOption = this;
			this.OptionCard2.ParentOption = this;
		}

		// Token: 0x060001F7 RID: 503 RVA: 0x000092AE File Offset: 0x000074AE
		protected override void InitialiseDefaults()
		{
			this.HardcodedRequirements = new List<Unlock>();
			this.HardcodedBlockers = new List<Unlock>();
		}

		// Token: 0x060001F8 RID: 504 RVA: 0x000092C8 File Offset: 0x000074C8
		public override void SetupForGame()
		{
			if (this.HardcodedRequirements == null)
			{
				this.HardcodedRequirements = new List<Unlock>();
			}
			this.Requires = new List<Unlock>(this.HardcodedRequirements);
			if (this.HardcodedBlockers == null)
			{
				this.HardcodedBlockers = new List<Unlock>();
			}
			this.BlockedBy = new List<Unlock>(this.HardcodedBlockers);
			if (this.AllowedFoods == null)
			{
				this.AllowedFoods = new List<Unlock>();
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060001F9 RID: 505 RVA: 0x00009330 File Offset: 0x00007530
		public string Name
		{
			get
			{
				if (!(this.Localisation != null))
				{
					return "?";
				}
				return this.Localisation.Name;
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060001FA RID: 506 RVA: 0x00009351 File Offset: 0x00007551
		public string Description
		{
			get
			{
				if (!(this.Localisation != null))
				{
					return "";
				}
				return this.Localisation.Description;
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060001FB RID: 507 RVA: 0x00009372 File Offset: 0x00007572
		Unlock.RewardLevel ICard.ExpReward
		{
			get
			{
				return this.ExpReward;
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060001FC RID: 508 RVA: 0x0000937A File Offset: 0x0000757A
		int ICard.CardID
		{
			get
			{
				return this.ID;
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060001FD RID: 509 RVA: 0x00009382 File Offset: 0x00007582
		CardType ICard.CardType
		{
			get
			{
				return this.CardType;
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060001FE RID: 510 RVA: 0x0000938A File Offset: 0x0000758A
		public string FlavourText
		{
			get
			{
				if (!(this.Localisation != null))
				{
					return "";
				}
				return this.Localisation.FlavourText;
			}
		}

		// Token: 0x060001FF RID: 511 RVA: 0x000093AC File Offset: 0x000075AC
		protected override void ProcessLocalisation(StringSubstitutor subs)
		{
			this.Localisation.Name = subs.Parse(this.Localisation.Name);
			this.Localisation.Description = subs.Parse(this.Localisation.Description);
			this.Localisation.FlavourText = subs.Parse(this.Localisation.FlavourText);
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x06000200 RID: 512 RVA: 0x00009410 File Offset: 0x00007610
		public virtual string Icon
		{
			get
			{
				if (this.HeatCardDisplayedNumber > 0)
				{
					return string.Format("<sprite name=\"{0}heatcard\">", this.HeatCardDisplayedNumber);
				}
				if (this.HeatCardDisplayedNumber < 0)
				{
					return string.Format("<sprite name=\"{0}chillcard\">", -this.HeatCardDisplayedNumber);
				}
				switch (this.CardType)
				{
				case CardType.Default:
					return "<sprite name=\"star_small\">";
				case CardType.FranchiseTier:
					return "<sprite name=\"franchise_tier\">";
				case CardType.Contract:
					return "<sprite name=\"star_small\">";
				case CardType.ThemeUnlock:
					return "<sprite name=\"franchise\">";
				case CardType.HalloweenTreat:
				case CardType.HalloweenTrick:
					return "<sprite name=\"halloween\">";
				case CardType.Setting:
					return "<sprite name=\"map\">";
				case CardType.Heat:
					return "<sprite name=\"heat\">";
				case CardType.Chill:
					return "<sprite name=\"chill\">";
				default:
					return "";
				}
			}
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x06000201 RID: 513 RVA: 0x000094C4 File Offset: 0x000076C4
		public virtual Color Colour
		{
			get
			{
				switch (this.CardType)
				{
				case CardType.FranchiseTier:
					return new Color(1f, 0.84f, 0.38f);
				case CardType.ThemeUnlock:
					return new Color(1f, 0.57f, 0.58f);
				case CardType.HalloweenTreat:
				case CardType.HalloweenTrick:
					return new Color(1f, 0.62f, 0.09f);
				case CardType.Setting:
					return new Color(0.18f, 0.74f, 0.35f);
				case CardType.Heat:
					return new Color(1f, 0.32f, 0.24f);
				case CardType.Chill:
					return new Color(0.31f, 0.68f, 0.95f);
				}
				if (this is CustomerGroup)
				{
					return new Color(1f, 0.51f, 0.08f);
				}
				Dish dish = this as Dish;
				if (dish == null)
				{
					if (!(this is UnlockCard))
					{
						return new Color(0.72f, 0.4f, 0.46f);
					}
					return new Color(0.62f, 0.34f, 0.71f);
				}
				else
				{
					switch (dish.Type)
					{
					case DishType.Extra:
						return new Color(0.55f, 0.47f, 0.83f);
					case DishType.Side:
						return new Color(0.42f, 0.69f, 0.62f);
					case DishType.Starter:
						return new Color(0.42f, 0.69f, 0.62f);
					case DishType.Dessert:
						return new Color(0.42f, 0.69f, 0.62f);
					default:
						return new Color(0.41f, 0.63f, 0.7f);
					}
				}
			}
		}

		// Token: 0x040003A4 RID: 932
		public Unlock.RewardLevel ExpReward = Unlock.RewardLevel.Medium;

		// Token: 0x040003A5 RID: 933
		public Factor ExpMult = 0f;

		// Token: 0x040003A6 RID: 934
		public DishCustomerChange CustomerMultiplier;

		// Token: 0x040003A7 RID: 935
		public bool IsUnlockable = true;

		// Token: 0x040003A8 RID: 936
		public bool HasSubOptions;

		// Token: 0x040003A9 RID: 937
		public Unlock OptionCard1;

		// Token: 0x040003AA RID: 938
		public Unlock OptionCard2;

		// Token: 0x040003AB RID: 939
		public Unlock ParentOption;

		// Token: 0x040003AC RID: 940
		public UnlockGroup UnlockGroup;

		// Token: 0x040003AD RID: 941
		public CardType CardType;

		// Token: 0x040003AE RID: 942
		public int MinimumFranchiseTier;

		// Token: 0x040003AF RID: 943
		public bool IsSpecificFranchiseTier;

		// Token: 0x040003B0 RID: 944
		public float SelectionBias;

		// Token: 0x040003B1 RID: 945
		[SerializeField]
		private List<Unlock> HardcodedRequirements;

		// Token: 0x040003B2 RID: 946
		[SerializeField]
		private List<Unlock> HardcodedBlockers;

		// Token: 0x040003B3 RID: 947
		[NonSerialized]
		public List<Unlock> Requires;

		// Token: 0x040003B4 RID: 948
		[NonSerialized]
		public List<Unlock> BlockedBy;

		// Token: 0x040003B5 RID: 949
		public bool BlocksAllOtherFood;

		// Token: 0x040003B6 RID: 950
		public List<Unlock> AllowedFoods = new List<Unlock>();

		// Token: 0x040003B7 RID: 951
		public RestaurantSetting ForceFranchiseSetting;

		// Token: 0x040003B8 RID: 952
		public List<Unlock.ItemReward> ItemRewards = new List<Unlock.ItemReward>();

		// Token: 0x040003B9 RID: 953
		public int HeatCardDisplayedNumber;

		// Token: 0x02000126 RID: 294
		public enum RewardLevel
		{
			// Token: 0x04000502 RID: 1282
			None,
			// Token: 0x04000503 RID: 1283
			Small = 50,
			// Token: 0x04000504 RID: 1284
			Medium = 100,
			// Token: 0x04000505 RID: 1285
			Large = 200
		}

		// Token: 0x02000127 RID: 295
		[Serializable]
		public struct ItemReward
		{
			// Token: 0x04000506 RID: 1286
			public Item Item;

			// Token: 0x04000507 RID: 1287
			public int RewardAmount;
		}
	}
}
