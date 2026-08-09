using System;

namespace Kitchen
{
	// Token: 0x0200001E RID: 30
	public class AchievementFlawlessTiming : WatchTriggerAchievement<CFlawlessTimingEvent>
	{
		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600004C RID: 76 RVA: 0x00002DE9 File Offset: 0x00000FE9
		protected override string Identifier
		{
			get
			{
				return "FLAWLESS_TIMING";
			}
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00002DF8 File Offset: 0x00000FF8
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x0400003B RID: 59
		public const float RequiredTime = 1f;
	}
}
