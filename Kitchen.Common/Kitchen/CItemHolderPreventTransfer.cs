using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000227 RID: 551
	public struct CItemHolderPreventTransfer : IApplianceProperty, IAttachableProperty, IComponentData
	{
		// Token: 0x040005B2 RID: 1458
		public bool PreventInsertingInto;

		// Token: 0x040005B3 RID: 1459
		public bool PreventTakingFrom;
	}
}
