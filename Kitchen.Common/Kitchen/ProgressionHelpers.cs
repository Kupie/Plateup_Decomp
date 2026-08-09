using System;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000459 RID: 1113
	public static class ProgressionHelpers
	{
		// Token: 0x1700007C RID: 124
		// (get) Token: 0x06000C3A RID: 3130 RVA: 0x00037946 File Offset: 0x00035B46
		public static int FinalDay
		{
			get
			{
				return 15;
			}
		}

		// Token: 0x06000C3B RID: 3131 RVA: 0x0003794A File Offset: 0x00035B4A
		public static float GetDayLength(int day)
		{
			return (float)(100 + day / 3 * 25);
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x06000C3C RID: 3132 RVA: 0x00037956 File Offset: 0x00035B56
		public static float HourLength
		{
			get
			{
				return 25f;
			}
		}

		// Token: 0x06000C3D RID: 3133 RVA: 0x00037960 File Offset: 0x00035B60
		public static ValueTuple<int, int> ExpBreakdownForDay(int day)
		{
			int num = Mathf.FloorToInt((float)(day - 1) / 3f) * 3;
			return new ValueTuple<int, int>(day, 4 * num);
		}

		// Token: 0x06000C3E RID: 3134 RVA: 0x00002676 File Offset: 0x00000876
		public static int ExpRewardForDay(int day)
		{
			return 0;
		}

		// Token: 0x06000C3F RID: 3135 RVA: 0x00037988 File Offset: 0x00035B88
		public static int ExpRequiredForLevel(int level)
		{
			return 100 * (int)Mathf.Pow((float)(level + 1), 1.3f);
		}

		// Token: 0x06000C40 RID: 3136 RVA: 0x0003799C File Offset: 0x00035B9C
		public static void AdvanceByExp(this SPlayerLevel current, int exp)
		{
			current.ExpProgress += exp;
			while (current.ExpProgress >= ProgressionHelpers.ExpRequiredForLevel(current.Level))
			{
				current.ExpProgress -= ProgressionHelpers.ExpRequiredForLevel(current.Level);
				current.Level++;
			}
		}

		// Token: 0x06000C41 RID: 3137 RVA: 0x000379E9 File Offset: 0x00035BE9
		public static float GetProgressPercent(this SPlayerLevel current)
		{
			return ProgressionHelpers.GetProgressPercent(current.Level, current.ExpProgress);
		}

		// Token: 0x06000C42 RID: 3138 RVA: 0x000379FC File Offset: 0x00035BFC
		public static float GetProgressPercent(int level, int exp)
		{
			return (float)exp / (float)ProgressionHelpers.ExpRequiredForLevel(level);
		}
	}
}
