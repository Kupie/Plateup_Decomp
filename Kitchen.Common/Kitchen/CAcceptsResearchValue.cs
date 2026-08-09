using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200045A RID: 1114
	public struct CAcceptsResearchValue : IApplianceProperty, IAttachableProperty, IComponentData
	{
		// Token: 0x04000B93 RID: 2963
		public int Upgrade;

		// Token: 0x04000B94 RID: 2964
		public int ResearchProvided;
	}
}
