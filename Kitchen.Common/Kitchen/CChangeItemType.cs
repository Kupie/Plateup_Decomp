using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200021E RID: 542
	public struct CChangeItemType : IComponentData
	{
		// Token: 0x060006A5 RID: 1701 RVA: 0x0001B944 File Offset: 0x00019B44
		public static implicit operator CChangeItemType(int t)
		{
			return new CChangeItemType
			{
				NewID = t
			};
		}

		// Token: 0x060006A6 RID: 1702 RVA: 0x0001B962 File Offset: 0x00019B62
		public static implicit operator int(CChangeItemType h)
		{
			return h.NewID;
		}

		// Token: 0x0400059F RID: 1439
		public int NewID;

		// Token: 0x040005A0 RID: 1440
		public bool CollapseComponents;

		// Token: 0x040005A1 RID: 1441
		public int ApplyProcessToComponents;

		// Token: 0x040005A2 RID: 1442
		public bool MakeSelfSplittable;
	}
}
