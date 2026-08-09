using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020003B8 RID: 952
	public struct CPlayer : IComponentData
	{
		// Token: 0x04000993 RID: 2451
		public int ID;

		// Token: 0x04000994 RID: 2452
		public int Index;

		// Token: 0x04000995 RID: 2453
		public float Speed;

		// Token: 0x04000996 RID: 2454
		public int InputSource;
	}
}
