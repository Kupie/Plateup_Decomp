using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020003A3 RID: 931
	public struct CPersistentItem : IComponentData
	{
		// Token: 0x04000975 RID: 2421
		public PersistentStorageType Type;

		// Token: 0x04000976 RID: 2422
		public int ItemID;
	}
}
