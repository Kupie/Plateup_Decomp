using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200010E RID: 270
	public struct CIsInteractive : IApplianceProperty, IAttachableProperty, IComponentData
	{
		// Token: 0x040002AD RID: 685
		public bool IsLowPriority;
	}
}
