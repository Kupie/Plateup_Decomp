using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200057E RID: 1406
	public struct CUnlockSelectAction : IComponentData
	{
		// Token: 0x04000F46 RID: 3910
		public bool RequestReroll;

		// Token: 0x04000F47 RID: 3911
		public bool RequestSkip;
	}
}
