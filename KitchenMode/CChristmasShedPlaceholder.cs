using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200008C RID: 140
	public struct CChristmasShedPlaceholder : IApplianceProperty, IAttachableProperty, IComponentData
	{
		// Token: 0x04000101 RID: 257
		public bool IsOutput;

		// Token: 0x04000102 RID: 258
		public int ShedID;
	}
}
