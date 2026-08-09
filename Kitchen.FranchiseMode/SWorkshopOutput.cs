using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200009C RID: 156
	public struct SWorkshopOutput : IComponentData
	{
		// Token: 0x0400016D RID: 365
		public bool IsReady;

		// Token: 0x0400016E RID: 366
		public int OutputAppliance;

		// Token: 0x0400016F RID: 367
		public int Nonce;
	}
}
