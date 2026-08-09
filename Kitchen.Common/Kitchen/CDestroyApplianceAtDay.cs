using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000022 RID: 34
	public struct CDestroyApplianceAtDay : IApplianceProperty, IAttachableProperty, IComponentData
	{
		// Token: 0x04000038 RID: 56
		public bool HideBin;
	}
}
