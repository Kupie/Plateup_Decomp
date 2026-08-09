using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200037B RID: 891
	[InternalBufferCapacity(12)]
	public struct CWaitingForItem : IBufferElementData
	{
		// Token: 0x04000965 RID: 2405
		public int ItemID;

		// Token: 0x04000966 RID: 2406
		public Entity Item;

		// Token: 0x04000967 RID: 2407
		public bool Satisfied;

		// Token: 0x04000968 RID: 2408
		public int Reward;

		// Token: 0x04000969 RID: 2409
		public int MemberIndex;

		// Token: 0x0400096A RID: 2410
		public bool IsSide;

		// Token: 0x0400096B RID: 2411
		public int DirtItem;

		// Token: 0x0400096C RID: 2412
		public int SourceMenuItem;

		// Token: 0x0400096D RID: 2413
		public int Extra;

		// Token: 0x0400096E RID: 2414
		public bool ExtraRequested;

		// Token: 0x0400096F RID: 2415
		public bool ExtraSatisfied;

		// Token: 0x04000970 RID: 2416
		public bool SatisfiedBySharer;

		// Token: 0x0200037C RID: 892
		public struct Marker : IComponentData
		{
		}
	}
}
