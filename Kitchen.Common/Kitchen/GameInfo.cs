using System;
using System.Collections.Generic;
using KitchenData;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020000DF RID: 223
	public static class GameInfo
	{
		// Token: 0x06000241 RID: 577 RVA: 0x00009FB0 File Offset: 0x000081B0
		public static Bounds GetCurrentPlayableBounds(bool expand_slightly = true, bool contract_slightly = false)
		{
			Bounds currentGameplayBounds = GameInfo.CurrentGameplayBounds;
			currentGameplayBounds.Encapsulate(currentGameplayBounds.min + new Vector3(0f, 0f, -2f));
			if (expand_slightly)
			{
				currentGameplayBounds.Expand(0.1f);
			}
			if (contract_slightly)
			{
				currentGameplayBounds = new Bounds(currentGameplayBounds.center, new Vector3(currentGameplayBounds.size.x - 0.1f, currentGameplayBounds.size.y, currentGameplayBounds.size.z - 0.1f));
			}
			return currentGameplayBounds;
		}

		// Token: 0x06000242 RID: 578 RVA: 0x0000A040 File Offset: 0x00008240
		public static Vector3 RestrictToPlayableBounds(Vector3 source)
		{
			return GameInfo.GetCurrentPlayableBounds(true, false).ClosestPoint(source);
		}

		// Token: 0x0400020D RID: 525
		public static List<Dish> CurrentlyAvailableDishes = new List<Dish>();

		// Token: 0x0400020E RID: 526
		public static List<ICard> AllCurrentCards = new List<ICard>();

		// Token: 0x0400020F RID: 527
		public static List<Dish> DishUpgrades = new List<Dish>();

		// Token: 0x04000210 RID: 528
		public static SceneType CurrentScene;

		// Token: 0x04000211 RID: 529
		public static int CurrentDay;

		// Token: 0x04000212 RID: 530
		public static bool IsPreparationTime;

		// Token: 0x04000213 RID: 531
		public static RestaurantSetting CurrentSetting;

		// Token: 0x04000214 RID: 532
		public static Bounds CurrentGameplayBounds;
	}
}
