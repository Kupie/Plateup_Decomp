using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200007A RID: 122
	public struct CApplianceGhostChair : IApplianceProperty, IAttachableProperty, IComponentData
	{
		// Token: 0x040000E5 RID: 229
		public bool IsPathable;

		// Token: 0x040000E6 RID: 230
		public bool IsDisabled;

		// Token: 0x040000E7 RID: 231
		public int ReplaceWith;

		// Token: 0x040000E8 RID: 232
		public Entity Table;
	}
}
