using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020003A3 RID: 931
	public struct CScheduledCustomer : IComponentData
	{
		// Token: 0x0400098F RID: 2447
		public float TimeOfDay;

		// Token: 0x04000990 RID: 2448
		public int GroupSize;

		// Token: 0x04000991 RID: 2449
		public bool IsCat;
	}
}
