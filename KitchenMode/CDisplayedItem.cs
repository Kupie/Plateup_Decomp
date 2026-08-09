using System;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000583 RID: 1411
	[InternalBufferCapacity(4)]
	public struct CDisplayedItem : IBufferElementData
	{
		// Token: 0x04000F51 RID: 3921
		public bool IsComplete;

		// Token: 0x04000F52 RID: 3922
		public Vector3 SeatPosition;

		// Token: 0x04000F53 RID: 3923
		public Vector3 TablePosition;

		// Token: 0x04000F54 RID: 3924
		public Entity Item;

		// Token: 0x04000F55 RID: 3925
		public int ItemID;

		// Token: 0x04000F56 RID: 3926
		public bool IsSide;

		// Token: 0x04000F57 RID: 3927
		public bool ShowExtra;

		// Token: 0x04000F58 RID: 3928
		public int ExtraID;

		// Token: 0x04000F59 RID: 3929
		public bool IsSatisfiedBySharer;
	}
}
