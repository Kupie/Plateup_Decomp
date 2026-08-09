using System;

namespace Kitchen
{
	// Token: 0x02000010 RID: 16
	public class AchievementChefSchool : WatchTriggerAchievement<SPracticeMode>
	{
		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000026 RID: 38 RVA: 0x00002827 File Offset: 0x00000A27
		public override bool ClearFlag
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000027 RID: 39 RVA: 0x0000282A File Offset: 0x00000A2A
		protected override string Identifier
		{
			get
			{
				return "CHEF_SCHOOL";
			}
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00002839 File Offset: 0x00000A39
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
