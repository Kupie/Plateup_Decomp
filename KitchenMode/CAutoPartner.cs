using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020000C2 RID: 194
	public struct CAutoPartner : IApplianceProperty, IAttachableProperty, IComponentData
	{
		// Token: 0x04000171 RID: 369
		public PartnerType Type;

		// Token: 0x04000172 RID: 370
		public Entity Target;

		// Token: 0x04000173 RID: 371
		public int GroupID;
	}
}
