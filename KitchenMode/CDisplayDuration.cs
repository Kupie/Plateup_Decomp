using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000072 RID: 114
	public struct CDisplayDuration : IApplianceProperty, IAttachableProperty, IComponentData
	{
		// Token: 0x040000CA RID: 202
		public bool IsBad;

		// Token: 0x040000CB RID: 203
		public int Process;

		// Token: 0x040000CC RID: 204
		public bool ShowWhenEmpty;
	}
}
