using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020000A4 RID: 164
	public struct CGrantMoneyAfterDuration : IApplianceProperty, IAttachableProperty, IComponentData
	{
		// Token: 0x0400012B RID: 299
		public int Amount;
	}
}
