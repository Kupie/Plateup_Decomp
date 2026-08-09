using System;
using System.Diagnostics;
using System.Threading.Tasks;
using LiveSplit;

namespace Kitchen
{
	// Token: 0x020000FF RID: 255
	public class LiveSplitIntegration : GenericSystemBase
	{
		// Token: 0x06000368 RID: 872 RVA: 0x0000EFFC File Offset: 0x0000D1FC
		protected override void OnUpdate()
		{
			bool flag = Preferences.Get<bool>(Pref.LiveSplitEnabled);
			SDay sday;
			if (!base.Require<SDay>(out sday))
			{
				return;
			}
			SLiveSplitStartTime sliveSplitStartTime;
			if (base.Require<SLiveSplitStartTime>(out sliveSplitStartTime))
			{
				if (this.AuthoritativeTimestamp > 0L)
				{
					base.Set<SLiveSplitStartTime>(new SLiveSplitStartTime
					{
						StartTime = this.AuthoritativeTimestamp,
						FinishTime = this.AuthoritativeFinishTimestamp
					});
				}
			}
			else
			{
				if (sday.Day != 0)
				{
					return;
				}
				this.Stopwatch.Reset();
				this.AuthoritativeTimestamp = -1L;
				base.Set<SLiveSplitStartTime>(new SLiveSplitStartTime
				{
					StartTime = -1L,
					FinishTime = -1L
				});
			}
			if (base.Has<SIsDayFirstUpdate>() && sday.Day == 1)
			{
				if (flag)
				{
					global::LiveSplit.LiveSplit.SendStart();
				}
				this.StartTimer();
				this.AuthoritativeTimestamp = -1L;
			}
			if (base.Has<SIsNightFirstUpdate>())
			{
				if (sday.Day == ProgressionHelpers.FinalDay)
				{
					this.StopTimer();
					Task.Run(async delegate
					{
						await global::LiveSplit.LiveSplit.SendPause();
						long? num = await global::LiveSplit.LiveSplit.GetFinalTime();
						if (num != null)
						{
							this.AuthoritativeFinishTimestamp = DateTime.UtcNow.Ticks;
							this.AuthoritativeTimestamp = this.AuthoritativeFinishTimestamp - num.Value * 10000L;
						}
					});
				}
				if (flag)
				{
					global::LiveSplit.LiveSplit.SendSplit();
				}
			}
			if (base.Has<SGameOver>())
			{
				this.StopTimer();
				this.AuthoritativeTimestamp = -1L;
				if (flag)
				{
					global::LiveSplit.LiveSplit.SendPause();
				}
			}
		}

		// Token: 0x06000369 RID: 873 RVA: 0x0000F11C File Offset: 0x0000D31C
		private void StopTimer()
		{
			long startTime = base.GetOrDefault<SLiveSplitStartTime>().StartTime;
			base.Set<SLiveSplitStartTime>(new SLiveSplitStartTime
			{
				StartTime = startTime,
				FinishTime = DateTime.UtcNow.Ticks
			});
		}

		// Token: 0x0600036A RID: 874 RVA: 0x0000F164 File Offset: 0x0000D364
		private void StartTimer()
		{
			base.Set<SLiveSplitStartTime>(new SLiveSplitStartTime
			{
				StartTime = DateTime.UtcNow.Ticks,
				FinishTime = -1L
			});
		}

		// Token: 0x0600036D RID: 877 RVA: 0x0000F1F9 File Offset: 0x0000D3F9
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000248 RID: 584
		public Stopwatch Stopwatch = new Stopwatch();

		// Token: 0x04000249 RID: 585
		public long AuthoritativeTimestamp;

		// Token: 0x0400024A RID: 586
		public long AuthoritativeFinishTimestamp;
	}
}
