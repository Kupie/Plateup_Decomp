using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200008D RID: 141
	public struct CCreatesTemporaryAppliances : IApplianceProperty, IAttachableProperty, IComponentData
	{
		// Token: 0x04000103 RID: 259
		public int Range;

		// Token: 0x04000104 RID: 260
		public int Appliance;
	}
}
