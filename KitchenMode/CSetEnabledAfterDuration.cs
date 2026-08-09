using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200006C RID: 108
	public struct CSetEnabledAfterDuration : IApplianceProperty, IAttachableProperty, IComponentData
	{
		// Token: 0x040000B8 RID: 184
		public bool Activate;
	}
}
