using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200022C RID: 556
	[UpdateInGroup(typeof(EndOfDayProgressionGroup))]
	public class CreateSpeedrunCompletedPopup : StartOfNightSystem
	{
		// Token: 0x060006B4 RID: 1716 RVA: 0x000214FC File Offset: 0x0001F6FC
		protected override async void OnUpdate()
		{
			CSpeedrun cspeedrun;
			if (base.Require<CSpeedrun>(out cspeedrun))
			{
				SDay sday;
				if (base.Require<SDay>(out sday) && sday.Day == ProgressionHelpers.FinalDay)
				{
					SSpeedrunDuration sspeedrunDuration;
					if (base.Require<SSpeedrunDuration>(out sspeedrunDuration))
					{
						int year = cspeedrun.Year;
						int week = cspeedrun.Week;
						ValueTuple<int, int> valueTuple = SpeedrunHelpers.CurrentLeaderboardYearAndWeek();
						int now_year = valueTuple.Item1;
						int now_week = valueTuple.Item2;
						bool is_still_valid = now_week == week && now_year == year;
						SpeedrunScore score = SpeedrunScore.FromSeconds(sspeedrunDuration.Seconds);
						ValueTuple<SBestSpeedrun, bool> valueTuple2 = await SpeedrunHelpers.GetScore(base.EntityManager, year, week, true);
						SBestSpeedrun previous_best = valueTuple2.Item1;
						bool ok = valueTuple2.Item2;
						if (is_still_valid || base.Has<SIsDebugSpeedrun>())
						{
							await SpeedrunHelpers.SubmitScore(base.EntityManager, now_year, now_week, score);
						}
						try
						{
							base.PopupUtilities.RequestManagedPopup<CPopupSpeedrunCompleted>(PopupType.SpeedrunCompleted, new CPopupSpeedrunCompleted
							{
								ThisRunMilliseconds = score.Milliseconds,
								PreviousBestMilliseconds = (ok ? previous_best.DurationMilliseconds : 0)
							});
						}
						catch (ObjectDisposedException)
						{
						}
					}
				}
			}
		}

		// Token: 0x060006B6 RID: 1718 RVA: 0x00006739 File Offset: 0x00004939
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
