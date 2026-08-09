using System;

namespace Kitchen
{
	// Token: 0x0200003E RID: 62
	public class ReachDayAchievement : AchievementManager
	{
		// Token: 0x17000015 RID: 21
		// (get) Token: 0x060000AB RID: 171 RVA: 0x00003EFA File Offset: 0x000020FA
		protected override string Identifier
		{
			get
			{
				return this.AchievementIdentifier;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x060000AC RID: 172 RVA: 0x00003F02 File Offset: 0x00002102
		protected override bool SkipRateLimit
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060000AD RID: 173 RVA: 0x00003F08 File Offset: 0x00002108
		protected override void OnUpdate()
		{
			SDay sday;
			if (base.Require<SDay>(out sday) && sday.Day != this.CheckedDay)
			{
				if (sday.Day >= ProgressionHelpers.FinalDay + 5)
				{
					this.AchievementIdentifier = "DAY_20";
					base.Unlock(null);
				}
				if (sday.Day >= ProgressionHelpers.FinalDay + 10)
				{
					this.AchievementIdentifier = "DAY_25";
					base.Unlock(null);
				}
				if (sday.Day >= ProgressionHelpers.FinalDay + 15)
				{
					this.AchievementIdentifier = "DAY_30";
					base.Unlock(null);
				}
				this.CheckedDay = sday.Day;
			}
		}

		// Token: 0x060000AF RID: 175 RVA: 0x00003FB8 File Offset: 0x000021B8
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000083 RID: 131
		protected string AchievementIdentifier = string.Empty;

		// Token: 0x04000084 RID: 132
		private int CheckedDay = -1;
	}
}
