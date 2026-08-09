using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200006E RID: 110
	public struct CDurationRequirement : IApplianceProperty, IAttachableProperty, IComponentData
	{
		// Token: 0x040000BB RID: 187
		public bool NeedsScheduledCustomers;

		// Token: 0x040000BC RID: 188
		public bool NeedsBeforeClosing;
	}
}
