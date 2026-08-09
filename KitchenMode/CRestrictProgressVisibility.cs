using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000055 RID: 85
	public struct CRestrictProgressVisibility : IApplianceProperty, IAttachableProperty, IComponentData
	{
		// Token: 0x0400009F RID: 159
		public bool HideWhenActive;

		// Token: 0x040000A0 RID: 160
		public bool HideWhenInactive;

		// Token: 0x040000A1 RID: 161
		public bool ObfuscateWhenActive;

		// Token: 0x040000A2 RID: 162
		public bool ObfuscateWhenInactive;
	}
}
