using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace KitchenData
{
	// Token: 0x020000E6 RID: 230
	[CreateAssetMenu(fileName = "Dish", menuName = "Kitchen/Unlock/Dish", order = 3)]
	public class Dish : Unlock, IUpgrade
	{
		// Token: 0x1700007F RID: 127
		// (get) Token: 0x06000253 RID: 595 RVA: 0x0000A5A0 File Offset: 0x000087A0
		int IUpgrade.MaximumUpgradeCount
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x06000254 RID: 596 RVA: 0x0000A5A3 File Offset: 0x000087A3
		string IUpgrade.UpgradeName
		{
			get
			{
				return base.Name;
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000255 RID: 597 RVA: 0x0000A5AB File Offset: 0x000087AB
		string IUpgrade.UpgradeDescription
		{
			get
			{
				return base.Description;
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x06000256 RID: 598 RVA: 0x0000A5B3 File Offset: 0x000087B3
		int IUpgrade.ID
		{
			get
			{
				return this.ID;
			}
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x06000257 RID: 599 RVA: 0x0000A5BC File Offset: 0x000087BC
		public bool RequiresCleaning
		{
			get
			{
				using (HashSet<Item>.Enumerator enumerator = this.MinimumIngredients.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current.RequiresCleaning)
						{
							return true;
						}
					}
				}
				return false;
			}
		}

		// Token: 0x06000258 RID: 600 RVA: 0x0000A618 File Offset: 0x00008818
		protected override void InitialiseDefaults()
		{
			base.InitialiseDefaults();
			this.MinimumIngredients = new HashSet<Item>();
			this.BeneficialIngredients = new HashSet<Item>();
			this.UnlocksIngredients = new HashSet<Dish.IngredientUnlock>();
			this.ExtraOrderUnlocks = new HashSet<Dish.IngredientUnlock>();
			this.RequiredProcesses = new HashSet<Process>();
			this.UnlocksMenuItems = new List<Dish.MenuItem>();
			this.BlockProviders = new HashSet<Item>();
			this.AlsoAddRecipes = new List<Dish>();
		}

		// Token: 0x06000259 RID: 601 RVA: 0x0000A684 File Offset: 0x00008884
		public override void SetupForGame()
		{
			base.SetupForGame();
			if (this.ResultingMenuItems == null)
			{
				this.ResultingMenuItems = new List<Dish.MenuItem>();
			}
			if (this.BlockProviders == null)
			{
				this.BlockProviders = new HashSet<Item>();
			}
			if (this.BeneficialIngredients == null)
			{
				this.BeneficialIngredients = new HashSet<Item>();
			}
			if (this.IngredientsUnlocks == null)
			{
				this.IngredientsUnlocks = new HashSet<Dish.IngredientUnlock>();
			}
			if (this.ExtraOrderUnlocks == null)
			{
				this.ExtraOrderUnlocks = new HashSet<Dish.IngredientUnlock>();
			}
			if (this.AlsoAddRecipes == null)
			{
				this.AlsoAddRecipes = new List<Dish>();
			}
			this.UnlocksMenuItems = new List<Dish.MenuItem>(this.ResultingMenuItems);
			this.UnlocksIngredients = new HashSet<Dish.IngredientUnlock>(this.IngredientsUnlocks);
		}

		// Token: 0x0600025A RID: 602 RVA: 0x0000A72B File Offset: 0x0000892B
		private void StartingNamesFromString(string input)
		{
			this.StartingNameSet = input.Split(new char[] { '/' }).ToList<string>();
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x0600025B RID: 603 RVA: 0x0000A749 File Offset: 0x00008949
		public override string Icon
		{
			get
			{
				return "<sprite name=\"food_card\">";
			}
		}

		// Token: 0x0600025C RID: 604 RVA: 0x0000A750 File Offset: 0x00008950
		public bool ProvidesPhase(MenuPhase phase)
		{
			using (List<Dish.MenuItem>.Enumerator enumerator = this.UnlocksMenuItems.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.Phase == phase)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x0600025D RID: 605 RVA: 0x0000A7AC File Offset: 0x000089AC
		public bool HasExtendedInfoPanel
		{
			get
			{
				return (this.UnlocksMenuItems.Count > 0 || this.UnlockItemOverride != null) && !this.HideInfoPanel;
			}
		}

		// Token: 0x0600025E RID: 606 RVA: 0x0000A7D8 File Offset: 0x000089D8
		public int EatingTime()
		{
			float num = 0f;
			if (this.UnlockItemOverride != null)
			{
				num = this.UnlockItemOverride.EatingTime.Value;
			}
			else
			{
				foreach (Dish.MenuItem menuItem in this.UnlocksMenuItems)
				{
					num = Mathf.Max(menuItem.Item.EatingTime.Value, num);
				}
			}
			return IntHelpers.Band(num, Dish.EatingTimeBands);
		}

		// Token: 0x0600025F RID: 607 RVA: 0x0000A86C File Offset: 0x00008A6C
		public int RecipeDifficulty()
		{
			return this.Difficulty;
		}

		// Token: 0x06000260 RID: 608 RVA: 0x0000A874 File Offset: 0x00008A74
		public int DishValue()
		{
			float num = 0f;
			if (this.UnlockItemOverride != null)
			{
				num = (float)this.UnlockItemOverride.Reward;
			}
			else
			{
				if (this.RewardOverride > 0)
				{
					return this.RewardOverride;
				}
				foreach (Dish.MenuItem menuItem in this.UnlocksMenuItems)
				{
					num = Mathf.Max((float)menuItem.Item.Reward, num);
				}
			}
			return IntHelpers.Band(num, Dish.DishValueBands);
		}

		// Token: 0x0400041F RID: 1055
		public DishType Type;

		// Token: 0x04000420 RID: 1056
		[Range(0f, 5f)]
		public int Difficulty;

		// Token: 0x04000421 RID: 1057
		[Range(0f, 5f)]
		public int RewardOverride;

		// Token: 0x04000422 RID: 1058
		public Item UnlockItemOverride;

		// Token: 0x04000423 RID: 1059
		public bool HideInfoPanel;

		// Token: 0x04000424 RID: 1060
		public bool SkipOwnRecipe;

		// Token: 0x04000425 RID: 1061
		public List<Dish> AlsoAddRecipes = new List<Dish>();

		// Token: 0x04000426 RID: 1062
		public GameObject IconPrefab;

		// Token: 0x04000427 RID: 1063
		public GameObject DisplayPrefab;

		// Token: 0x04000428 RID: 1064
		public string ImageKey;

		// Token: 0x04000429 RID: 1065
		[SerializeField]
		private List<Dish.MenuItem> ResultingMenuItems;

		// Token: 0x0400042A RID: 1066
		[NonSerialized]
		public List<Dish.MenuItem> UnlocksMenuItems;

		// Token: 0x0400042B RID: 1067
		[SerializeField]
		private HashSet<Dish.IngredientUnlock> IngredientsUnlocks;

		// Token: 0x0400042C RID: 1068
		[NonSerialized]
		public HashSet<Dish.IngredientUnlock> UnlocksIngredients;

		// Token: 0x0400042D RID: 1069
		public HashSet<Dish.IngredientUnlock> ExtraOrderUnlocks;

		// Token: 0x0400042E RID: 1070
		public bool IsMainThatDoesNotNeedPlates;

		// Token: 0x0400042F RID: 1071
		public List<RestaurantStatus> AddsStatuses;

		// Token: 0x04000430 RID: 1072
		public string AchievementName;

		// Token: 0x04000431 RID: 1073
		public List<string> StartingNameSet = new List<string>();

		// Token: 0x04000432 RID: 1074
		public bool IsSpeedrunDish;

		// Token: 0x04000433 RID: 1075
		public HeatLevels HeatOverride;

		// Token: 0x04000434 RID: 1076
		public HashSet<Item> MinimumIngredients;

		// Token: 0x04000435 RID: 1077
		public HashSet<Process> RequiredProcesses;

		// Token: 0x04000436 RID: 1078
		public HashSet<Item> BlockProviders;

		// Token: 0x04000437 RID: 1079
		public HashSet<Item> BeneficialIngredients = new HashSet<Item>();

		// Token: 0x04000438 RID: 1080
		public static readonly float[] EatingTimeBands = new float[] { -0.5f, 0f, 0.5f, 1f, 1.5f };

		// Token: 0x04000439 RID: 1081
		public static readonly float[] DishValueBands = new float[] { 0f, 3f, 4f, 5f, 6f };

		// Token: 0x02000131 RID: 305
		[Serializable]
		public struct MenuItem
		{
			// Token: 0x0400051A RID: 1306
			public Item Item;

			// Token: 0x0400051B RID: 1307
			public MenuPhase Phase;

			// Token: 0x0400051C RID: 1308
			public float Weight;

			// Token: 0x0400051D RID: 1309
			public DynamicMenuType DynamicMenuType;

			// Token: 0x0400051E RID: 1310
			public Item DynamicMenuIngredient;
		}

		// Token: 0x02000132 RID: 306
		[Serializable]
		public struct IngredientUnlock
		{
			// Token: 0x0400051F RID: 1311
			public ItemGroup MenuItem;

			// Token: 0x04000520 RID: 1312
			public Item Ingredient;
		}
	}
}
