using System;
using System.Collections.Generic;
using UnityEngine;

namespace KitchenData
{
	// Token: 0x020000E7 RID: 231
	public class DishTemplate : KitchenObject
	{
		// Token: 0x06000263 RID: 611 RVA: 0x0000A968 File Offset: 0x00008B68
		public void Apply(Dish dish)
		{
			dish.ExpReward = this.ExpReward;
			dish.IsUnlockable = this.IsUnlockable;
			dish.UnlockGroup = this.UnlockGroup;
			dish.CardType = this.CardType;
			dish.MinimumFranchiseTier = this.MinimumFranchiseTier;
			dish.IsSpecificFranchiseTier = this.IsSpecificFranchiseTier;
			dish.CustomerMultiplier = this.CustomerMultiplier;
			dish.SelectionBias = this.SelectionBias;
			dish.Type = this.Type;
			dish.MinimumIngredients = this.MinimumIngredients;
			dish.RequiredProcesses = this.RequiredProcesses;
			dish.BlockProviders = this.BlockProviders;
			dish.IconPrefab = this.IconPrefab;
			dish.DisplayPrefab = this.DisplayPrefab;
		}

		// Token: 0x06000264 RID: 612 RVA: 0x0000AA20 File Offset: 0x00008C20
		public void FromDish(Dish dish)
		{
			this.ExpReward = dish.ExpReward;
			this.IsUnlockable = dish.IsUnlockable;
			this.UnlockGroup = dish.UnlockGroup;
			this.CardType = dish.CardType;
			this.MinimumFranchiseTier = dish.MinimumFranchiseTier;
			this.IsSpecificFranchiseTier = dish.IsSpecificFranchiseTier;
			this.CustomerMultiplier = dish.CustomerMultiplier;
			this.SelectionBias = dish.SelectionBias;
			this.Type = dish.Type;
			this.MinimumIngredients = dish.MinimumIngredients;
			this.RequiredProcesses = dish.RequiredProcesses;
			this.BlockProviders = dish.BlockProviders;
			this.IconPrefab = dish.IconPrefab;
			this.DisplayPrefab = dish.DisplayPrefab;
		}

		// Token: 0x0400043A RID: 1082
		public Unlock.RewardLevel ExpReward = Unlock.RewardLevel.Medium;

		// Token: 0x0400043B RID: 1083
		public bool IsUnlockable = true;

		// Token: 0x0400043C RID: 1084
		public UnlockGroup UnlockGroup;

		// Token: 0x0400043D RID: 1085
		public CardType CardType;

		// Token: 0x0400043E RID: 1086
		public int MinimumFranchiseTier;

		// Token: 0x0400043F RID: 1087
		public bool IsSpecificFranchiseTier;

		// Token: 0x04000440 RID: 1088
		public DishCustomerChange CustomerMultiplier;

		// Token: 0x04000441 RID: 1089
		public float SelectionBias;

		// Token: 0x04000442 RID: 1090
		public DishType Type;

		// Token: 0x04000443 RID: 1091
		public HashSet<Item> MinimumIngredients;

		// Token: 0x04000444 RID: 1092
		public HashSet<Process> RequiredProcesses;

		// Token: 0x04000445 RID: 1093
		public HashSet<Item> BlockProviders;

		// Token: 0x04000446 RID: 1094
		public GameObject IconPrefab;

		// Token: 0x04000447 RID: 1095
		public GameObject DisplayPrefab;
	}
}
