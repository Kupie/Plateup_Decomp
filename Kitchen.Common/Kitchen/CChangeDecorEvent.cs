using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000307 RID: 775
	public struct CChangeDecorEvent : IComponentData
	{
		// Token: 0x04000823 RID: 2083
		public int RoomID;

		// Token: 0x04000824 RID: 2084
		public int DecorID;

		// Token: 0x04000825 RID: 2085
		public LayoutMaterialType Type;
	}
}
