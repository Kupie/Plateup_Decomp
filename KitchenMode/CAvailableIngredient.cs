using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020006AA RID: 1706
	public struct CAvailableIngredient : IComponentData
	{
		// Token: 0x06001354 RID: 4948 RVA: 0x00053359 File Offset: 0x00051559
		public CAvailableIngredient(int menu_item, int ingredient)
		{
			this.MenuItem = menu_item;
			this.Ingredient = ingredient;
		}

		// Token: 0x0400131E RID: 4894
		public int MenuItem;

		// Token: 0x0400131F RID: 4895
		public int Ingredient;
	}
}
