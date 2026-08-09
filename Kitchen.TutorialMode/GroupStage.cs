using System;

namespace Kitchen
{
	// Token: 0x0200002D RID: 45
	public class GroupStage : TutorialCondition
	{
		// Token: 0x0600008E RID: 142 RVA: 0x000056CF File Offset: 0x000038CF
		public GroupStage(Type type)
		{
			this.Stage = type;
		}

		// Token: 0x04000050 RID: 80
		public Type Stage;
	}
}
