using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using KitchenMods;
using Platforms;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000464 RID: 1124
	public static class SpeedrunHelpers
	{
		// Token: 0x06000C4C RID: 3148 RVA: 0x00037B5E File Offset: 0x00035D5E
		public static bool IsStatsRoomUnlocked(EntityContext ctx)
		{
			return ctx.Has<SPlayerLevel>() && ctx.Get<SPlayerLevel>().Level >= 3;
		}

		// Token: 0x06000C4D RID: 3149 RVA: 0x00037B7D File Offset: 0x00035D7D
		public static string LeaderboardName(int year, int week)
		{
			return string.Format("{0:0000}_{1:00}", year, week);
		}

		// Token: 0x06000C4E RID: 3150 RVA: 0x00037B98 File Offset: 0x00035D98
		[return: TupleElementNames(new string[] { "year", "week" })]
		public static ValueTuple<int, int> CurrentLeaderboardYearAndWeek()
		{
			int num = Mathf.FloorToInt((float)((DateTime.UtcNow - new DateTime(2025, 1, 6, 0, 0, 0, DateTimeKind.Utc)).TotalDays / 7.0));
			return new ValueTuple<int, int>(0, num);
		}

		// Token: 0x06000C4F RID: 3151 RVA: 0x00037BE0 File Offset: 0x00035DE0
		public static bool IsValidSpeedrun(SBestSpeedrun cached_run)
		{
			if (cached_run.DurationMilliseconds == 0)
			{
				return false;
			}
			ValueTuple<int, int> valueTuple = SpeedrunHelpers.CurrentLeaderboardYearAndWeek();
			return cached_run.Year == valueTuple.Item1 && cached_run.Week == valueTuple.Item2;
		}

		// Token: 0x06000C50 RID: 3152 RVA: 0x00037C1C File Offset: 0x00035E1C
		public static LeaderboardKey GetCurrentLeaderboard()
		{
			ValueTuple<int, int> valueTuple = SpeedrunHelpers.CurrentLeaderboardYearAndWeek();
			return new LeaderboardKey(valueTuple.Item1, valueTuple.Item2);
		}

		// Token: 0x06000C51 RID: 3153 RVA: 0x00037C40 File Offset: 0x00035E40
		public static async Task<bool> SubmitScore(EntityContext ctx, int year, int week, SpeedrunScore score)
		{
			SBestSpeedrun sbestSpeedrun;
			if (!ctx.Require<SBestSpeedrun>(out sbestSpeedrun) || year != sbestSpeedrun.Year || week != sbestSpeedrun.Week || sbestSpeedrun.DurationMilliseconds == 0 || score.Milliseconds < sbestSpeedrun.DurationMilliseconds)
			{
				sbestSpeedrun.Year = year;
				sbestSpeedrun.Week = week;
				sbestSpeedrun.DurationMilliseconds = score.Milliseconds;
				sbestSpeedrun.Percentile = 1f;
				Entity entity;
				if (!ctx.RequireEntity<SBestSpeedrun>(out entity))
				{
					entity = ctx.CreateEntity();
					ctx.Add<SBestSpeedrun>(entity);
				}
				ctx.Ensure<CPersistThroughSceneChanges>(entity, true);
				ctx.Set<SBestSpeedrun>(entity, sbestSpeedrun);
			}
			bool flag;
			if (ctx.Has<SModdedRun>())
			{
				flag = true;
			}
			else
			{
				await Platform.Current.SubmitScore(new LeaderboardKey(year, week), score.Milliseconds);
				flag = true;
			}
			return flag;
		}

		// Token: 0x06000C52 RID: 3154 RVA: 0x00037CA0 File Offset: 0x00035EA0
		public static async Task<ValueTuple<SBestSpeedrun, bool>> GetScore(EntityContext ctx)
		{
			ValueTuple<int, int> valueTuple = SpeedrunHelpers.CurrentLeaderboardYearAndWeek();
			int item = valueTuple.Item1;
			int item2 = valueTuple.Item2;
			return await SpeedrunHelpers.GetScore(ctx, item, item2, false);
		}

		// Token: 0x06000C53 RID: 3155 RVA: 0x00037CE8 File Offset: 0x00035EE8
		public static async Task<ValueTuple<SBestSpeedrun, bool>> GetScore(EntityContext ctx, int year, int week, bool skip_percentile = false)
		{
			SBestSpeedrun speedrun = default(SBestSpeedrun);
			SBestSpeedrun sbestSpeedrun;
			if (!ctx.Require<SBestSpeedrun>(out sbestSpeedrun) || sbestSpeedrun.Year != year || sbestSpeedrun.Week != week)
			{
				sbestSpeedrun.DurationMilliseconds = -1;
			}
			ValueTuple<int, float> valueTuple = await Platform.Current.GetScore(new LeaderboardKey(year, week), sbestSpeedrun.DurationMilliseconds, ModPreload.IsModded, skip_percentile);
			ValueTuple<SBestSpeedrun, bool> valueTuple2;
			if (valueTuple.Item1 < 0)
			{
				SBestSpeedrun sbestSpeedrun2;
				if (ctx.IsValid && ctx.Require<SBestSpeedrun>(out sbestSpeedrun2) && sbestSpeedrun2.Year == year && sbestSpeedrun2.Week == week)
				{
					valueTuple2 = new ValueTuple<SBestSpeedrun, bool>(sbestSpeedrun2, true);
				}
				else
				{
					valueTuple2 = new ValueTuple<SBestSpeedrun, bool>(speedrun, false);
				}
			}
			else
			{
				speedrun.Week = week;
				speedrun.Year = year;
				speedrun.DurationMilliseconds = valueTuple.Item1;
				speedrun.Percentile = valueTuple.Item2;
				valueTuple2 = new ValueTuple<SBestSpeedrun, bool>(speedrun, true);
			}
			return valueTuple2;
		}
	}
}
