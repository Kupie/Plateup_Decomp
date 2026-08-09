using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200002B RID: 43
	public struct CItemTransferRestrictions : IApplianceProperty, IAttachableProperty, IComponentData
	{
		// Token: 0x0400003E RID: 62
		public bool AllowWhenActive;

		// Token: 0x0400003F RID: 63
		public bool AllowWhenInactive;
	}
}
