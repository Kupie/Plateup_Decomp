using System;
using Kitchen.Layouts;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020004EC RID: 1260
	public struct CApplyInitialDecor : IApplianceProperty, IAttachableProperty, IComponentData
	{
		// Token: 0x04000DC1 RID: 3521
		public RoomType Type;

		// Token: 0x04000DC2 RID: 3522
		public int Decor;
	}
}
