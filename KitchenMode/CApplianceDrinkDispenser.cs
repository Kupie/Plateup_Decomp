using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020004F4 RID: 1268
	public struct CApplianceDrinkDispenser : IApplianceProperty, IAttachableProperty, IComponentData
	{
		// Token: 0x04000DCE RID: 3534
		public DrinkType DrinkType;

		// Token: 0x04000DCF RID: 3535
		public bool IsVisible;
	}
}
