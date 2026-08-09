using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020001BB RID: 443
	public struct CLetterBlueprint : IComponentData
	{
		// Token: 0x04000444 RID: 1092
		public int BlueprintID;

		// Token: 0x04000445 RID: 1093
		public int ApplianceID;

		// Token: 0x04000446 RID: 1094
		public int Price;

		// Token: 0x04000447 RID: 1095
		public ShoppingTags OriginalTags;
	}
}
