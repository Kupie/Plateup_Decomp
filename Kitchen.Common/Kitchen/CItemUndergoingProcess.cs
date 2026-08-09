using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200021F RID: 543
	public struct CItemUndergoingProcess : IComponentData
	{
		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060006A7 RID: 1703 RVA: 0x0001B96A File Offset: 0x00019B6A
		public bool IsBeingSplit
		{
			get
			{
				return this.Process == -1;
			}
		}

		// Token: 0x040005A3 RID: 1443
		public int Process;

		// Token: 0x040005A4 RID: 1444
		public float Progress;

		// Token: 0x040005A5 RID: 1445
		public bool IsBad;

		// Token: 0x040005A6 RID: 1446
		public Entity Actor;

		// Token: 0x040005A7 RID: 1447
		public Entity Appliance;

		// Token: 0x040005A8 RID: 1448
		public bool IsSpecialFinish;

		// Token: 0x040005A9 RID: 1449
		public bool IsAutomatic;

		// Token: 0x040005AA RID: 1450
		public float CurrentChange;
	}
}
