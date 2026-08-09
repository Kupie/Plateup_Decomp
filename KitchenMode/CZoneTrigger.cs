using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200008F RID: 143
	public struct CZoneTrigger : IApplianceProperty, IAttachableProperty, IComponentData
	{
		// Token: 0x04000109 RID: 265
		public FranchiseZone Zone;
	}
}
