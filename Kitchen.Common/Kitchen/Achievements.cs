using System;
using System.Collections.Generic;
using KitchenData;
using Platforms;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000010 RID: 16
	public static class Achievements
	{
		// Token: 0x06000028 RID: 40 RVA: 0x000027AB File Offset: 0x000009AB
		public static bool Has(string achievement)
		{
			return Achievements.Unlocked.Contains(achievement);
		}

		// Token: 0x06000029 RID: 41 RVA: 0x000027B8 File Offset: 0x000009B8
		public static void Unlock(string achievement, bool should_display = false)
		{
			if (Achievements.Unlocked.Add(achievement) && should_display && PlatformSettings.UseIngameAchievements)
			{
				AchievementUnlockPopup.AchievementQueue.Enqueue(achievement);
			}
			Platform.Current.UnlockAchievement(achievement, Players.Main.LocalUsers);
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600002A RID: 42 RVA: 0x000027F0 File Offset: 0x000009F0
		public static ValueTuple<int, int> Progress
		{
			get
			{
				return new ValueTuple<int, int>(Achievements.Unlocked.Count, Achievements.Total);
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600002B RID: 43 RVA: 0x00002806 File Offset: 0x00000A06
		public static int Total
		{
			get
			{
				return GameData.Main.AchievementConfiguration.Achievements.Count;
			}
		}

		// Token: 0x0600002C RID: 44 RVA: 0x0000281C File Offset: 0x00000A1C
		public static void CopyRemoteUnlocks()
		{
			foreach (AchievementConfiguration.AchievementData achievementData in GameData.Main.AchievementConfiguration.Achievements)
			{
				bool flag = Platform.Current.HasAchievement(achievementData.GameIdentifier);
				bool flag2 = Achievements.Unlocked.Contains(achievementData.GameIdentifier);
				if (flag)
				{
					if (!flag2)
					{
						Achievements.Unlocked.Add(achievementData.GameIdentifier);
					}
				}
				else if (flag2)
				{
					Platform.Current.UnlockAchievement(achievementData.GameIdentifier, Players.Main.LocalUsers);
				}
			}
		}

		// Token: 0x0600002D RID: 45 RVA: 0x000028C8 File Offset: 0x00000AC8
		public static void SetHeat(int dish_id, int level)
		{
			if (dish_id == 0)
			{
				return;
			}
			Achievements.DishHeats[dish_id] = level;
		}

		// Token: 0x0600002E RID: 46 RVA: 0x000028DC File Offset: 0x00000ADC
		public static void IncreaseAllHeat()
		{
			foreach (KeyValuePair<int, int> keyValuePair in Achievements.DishHeats)
			{
				Achievements.DishHeats[keyValuePair.Key] = Achievements.ClampHeat(keyValuePair.Value + 1);
			}
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00002948 File Offset: 0x00000B48
		public static int HasBeatenHeatLevel(int dish_id, int level)
		{
			int num = level + 1;
			Dish dish;
			if (GameData.Main.TryGet<Dish>(dish_id, out dish, false) && dish.ParentOption != null)
			{
				dish_id = dish.ParentOption.ID;
			}
			if (num > Achievements.GetHeat(dish_id))
			{
				Achievements.DishHeats[dish_id] = num;
				if (num <= 10)
				{
					return num;
				}
			}
			return -1;
		}

		// Token: 0x06000030 RID: 48 RVA: 0x000029A4 File Offset: 0x00000BA4
		public static int GetHeat(int dish_id)
		{
			if (dish_id == 0)
			{
				return 0;
			}
			int num;
			Achievements.DishHeats.TryGetValue(dish_id, out num);
			return num;
		}

		// Token: 0x06000031 RID: 49 RVA: 0x000029C8 File Offset: 0x00000BC8
		public static bool HasAnyHeat()
		{
			if (Preferences.Get<bool>(Pref.ShowChillAlways))
			{
				return true;
			}
			foreach (KeyValuePair<int, int> keyValuePair in Achievements.DishHeats)
			{
				if (keyValuePair.Key != 0 && keyValuePair.Value > 0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00002A3C File Offset: 0x00000C3C
		public static bool HasEverHadPlant()
		{
			foreach (KeyValuePair<int, int> keyValuePair in Achievements.DishHeats)
			{
				if (keyValuePair.Key != 0 && keyValuePair.Value > 1)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00002AA4 File Offset: 0x00000CA4
		public static int GetMaxHeat(int dish_id)
		{
			return Achievements.ClampHeat(Achievements.GetHeat(dish_id));
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00002AB1 File Offset: 0x00000CB1
		public static int GetMinHeat(int dish_id)
		{
			if (!Preferences.Get<bool>(Pref.ShowChillAlways) && Achievements.GetHeat(dish_id) <= 0)
			{
				return 0;
			}
			return -3;
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00002ACC File Offset: 0x00000CCC
		public static int ClampHeat(int level)
		{
			return Mathf.Clamp(level, 0, 10);
		}

		// Token: 0x04000016 RID: 22
		public const int MaxSelectableHeat = 10;

		// Token: 0x04000017 RID: 23
		public const int MaxPlayableHeat = 14;

		// Token: 0x04000018 RID: 24
		public static HashSet<string> Unlocked = new HashSet<string>();

		// Token: 0x04000019 RID: 25
		public static Dictionary<int, int> DishHeats = new Dictionary<int, int>();
	}
}
