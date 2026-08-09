using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020004E0 RID: 1248
	public struct CExpGrant : IComponentData
	{
		// Token: 0x04000C75 RID: 3189
		public int Amount;

		// Token: 0x04000C76 RID: 3190
		public int ExpIdentifier;

		// Token: 0x04000C77 RID: 3191
		public bool IsGranted;
	}
}
