using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000066 RID: 102
	public struct CApplyProcessAfterDuration : IApplianceProperty, IAttachableProperty, IComponentData
	{
		// Token: 0x040000B4 RID: 180
		public bool BreakOnFailure;
	}
}
