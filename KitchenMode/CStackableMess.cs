using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000096 RID: 150
	public struct CStackableMess : IApplianceProperty, IAttachableProperty, IComponentData
	{
		// Token: 0x0400010F RID: 271
		public int BaseMess;

		// Token: 0x04000110 RID: 272
		public int NextMess;
	}
}
