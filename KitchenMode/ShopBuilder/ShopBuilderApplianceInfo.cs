using System;
using KitchenData;

namespace Kitchen.ShopBuilder
{
	// Token: 0x020006E2 RID: 1762
	public struct ShopBuilderApplianceInfo
	{
		// Token: 0x040013A4 RID: 5028
		public int ID;

		// Token: 0x040013A5 RID: 5029
		public ShoppingTags ShoppingTags;

		// Token: 0x040013A6 RID: 5030
		public bool SellOnlyAsDuplicate;

		// Token: 0x040013A7 RID: 5031
		public bool SellOnlyAsUnique;

		// Token: 0x040013A8 RID: 5032
		public DataObjectList RequiresForShop;

		// Token: 0x040013A9 RID: 5033
		public DataObjectList RequiresPhaseForShop;

		// Token: 0x040013AA RID: 5034
		public DataObjectList RequiresProcessForShop;

		// Token: 0x040013AB RID: 5035
		public DataObjectList RequiresIngredientForShop;

		// Token: 0x040013AC RID: 5036
		public bool SellOnlyIfPlatesNeeded;
	}
}
