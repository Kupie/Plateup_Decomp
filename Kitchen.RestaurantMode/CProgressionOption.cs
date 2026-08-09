using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020001AD RID: 429
	public struct CProgressionOption : IComponentData
	{
		// Token: 0x04000431 RID: 1073
		public int ID;

		// Token: 0x04000432 RID: 1074
		public bool FromFranchise;

		// Token: 0x020001AE RID: 430
		public struct Selected : IComponentData
		{
		}

		// Token: 0x020001AF RID: 431
		public struct Displayed : IComponentData
		{
		}
	}
}
