using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020006AB RID: 1707
	public struct CPossibleExtra : IComponentData
	{
		// Token: 0x06001355 RID: 4949 RVA: 0x00053369 File Offset: 0x00051569
		public CPossibleExtra(int menu_item, int ingredient)
		{
			this.MenuItem = menu_item;
			this.Ingredient = ingredient;
		}

		// Token: 0x04001320 RID: 4896
		public int MenuItem;

		// Token: 0x04001321 RID: 4897
		public int Ingredient;
	}
}
