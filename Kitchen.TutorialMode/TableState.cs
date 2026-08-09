using System;

namespace Kitchen
{
	// Token: 0x0200002C RID: 44
	public class TableState : TutorialCondition
	{
		// Token: 0x0600008D RID: 141 RVA: 0x000056C0 File Offset: 0x000038C0
		public TableState(Type type)
		{
			this.State = type;
		}

		// Token: 0x0400004F RID: 79
		public Type State;
	}
}
