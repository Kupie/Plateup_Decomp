using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000224 RID: 548
	public struct CItemHolderFilter : IApplianceProperty, IAttachableProperty, IComponentData
	{
		// Token: 0x060006AF RID: 1711 RVA: 0x0001BACD File Offset: 0x00019CCD
		public bool AllowCategory(ItemCategory item)
		{
			return this.AllowAny || (this.Category == ItemCategory.Generic && item == ItemCategory.Generic) || (item & this.Category) > ItemCategory.Generic;
		}

		// Token: 0x040005AE RID: 1454
		public ItemCategory Category;

		// Token: 0x040005AF RID: 1455
		public bool AllowAny;

		// Token: 0x040005B0 RID: 1456
		public bool NoDirectInsertion;
	}
}
