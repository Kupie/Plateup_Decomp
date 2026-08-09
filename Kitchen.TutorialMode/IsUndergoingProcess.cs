using System;

namespace Kitchen
{
	// Token: 0x0200002B RID: 43
	public class IsUndergoingProcess : TutorialCondition
	{
		// Token: 0x0600008C RID: 140 RVA: 0x000056B1 File Offset: 0x000038B1
		public IsUndergoingProcess(int process)
		{
			this.Process = process;
		}

		// Token: 0x0400004E RID: 78
		public int Process;
	}
}
