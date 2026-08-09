using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000099 RID: 153
	public struct CMessRequest : IComponentData
	{
		// Token: 0x04000113 RID: 275
		public int ID;

		// Token: 0x04000114 RID: 276
		public bool OverwriteOtherMesses;
	}
}
