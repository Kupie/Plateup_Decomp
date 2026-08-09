using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200057F RID: 1407
	[InternalBufferCapacity(6)]
	public struct CUnlockSelectPopupOption : IBufferElementData
	{
		// Token: 0x04000F48 RID: 3912
		public Entity Entity;

		// Token: 0x04000F49 RID: 3913
		public int ID;
	}
}
