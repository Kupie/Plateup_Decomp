using System;

namespace Kitchen
{
	// Token: 0x02000018 RID: 24
	public class AchievementNewChefPlus : WatchTriggerAchievement<CAchievementNewChefPlusEvent>
	{
		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600003B RID: 59 RVA: 0x00002CA6 File Offset: 0x00000EA6
		protected override string Identifier
		{
			get
			{
				return "NEW_CHEF_PLUS";
			}
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00002CB5 File Offset: 0x00000EB5
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
