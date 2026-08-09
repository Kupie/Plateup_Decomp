using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000338 RID: 824
	[InternalBufferCapacity(16)]
	public struct CStartingItem : IBufferElementData
	{
		// Token: 0x060009CB RID: 2507 RVA: 0x0002B5CA File Offset: 0x000297CA
		public static implicit operator int(CStartingItem item)
		{
			return item.ID;
		}

		// Token: 0x060009CC RID: 2508 RVA: 0x0002B5D4 File Offset: 0x000297D4
		public static implicit operator CStartingItem(int item)
		{
			return new CStartingItem
			{
				ID = item
			};
		}

		// Token: 0x040008CA RID: 2250
		public int ID;

		// Token: 0x040008CB RID: 2251
		public bool SkipFirstTimeInfo;
	}
}
