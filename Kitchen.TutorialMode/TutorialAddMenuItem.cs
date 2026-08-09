using System;
using System.Collections.Generic;
using System.Linq;
using KitchenData;

namespace Kitchen
{
	// Token: 0x02000023 RID: 35
	public class TutorialAddMenuItem : TutorialAction
	{
		// Token: 0x0600007D RID: 125 RVA: 0x00005614 File Offset: 0x00003814
		public TutorialAddMenuItem(int item, MenuPhase phase, params int[] ingredients)
		{
			this.MenuItem = item;
			this.Ingredients = ingredients.ToList<int>();
			this.Phase = phase;
		}

		// Token: 0x04000046 RID: 70
		public int MenuItem;

		// Token: 0x04000047 RID: 71
		public List<int> Ingredients;

		// Token: 0x04000048 RID: 72
		public MenuPhase Phase;
	}
}
