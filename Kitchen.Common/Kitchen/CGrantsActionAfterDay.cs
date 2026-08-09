using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200004B RID: 75
	public struct CGrantsActionAfterDay : IApplianceProperty, IAttachableProperty, IComponentData
	{
		// Token: 0x0400005F RID: 95
		public int MinDay;
	}
}
