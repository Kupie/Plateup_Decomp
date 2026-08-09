using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020001C5 RID: 453
	public struct CSubcardChoice : IComponentData
	{
		// Token: 0x0400044D RID: 1101
		public int Choice1;

		// Token: 0x0400044E RID: 1102
		public int Choice2;

		// Token: 0x0400044F RID: 1103
		public bool FromFranchise;
	}
}
