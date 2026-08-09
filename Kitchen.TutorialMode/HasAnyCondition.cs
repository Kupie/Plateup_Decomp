using System;

namespace Kitchen
{
	// Token: 0x0200002A RID: 42
	public class HasAnyCondition : TutorialCondition
	{
		// Token: 0x0600008B RID: 139 RVA: 0x000056A2 File Offset: 0x000038A2
		public HasAnyCondition(int item)
		{
			this.Item = item;
		}

		// Token: 0x0400004D RID: 77
		public int Item;
	}
}
