using System;

namespace Kitchen
{
	// Token: 0x0200001B RID: 27
	public static class Do
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x0600006E RID: 110 RVA: 0x00005547 File Offset: 0x00003747
		public static TutorialAction Clean
		{
			get
			{
				return new TutorialCleanUp();
			}
		}
	}
}
