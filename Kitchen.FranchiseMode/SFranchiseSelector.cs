using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000018 RID: 24
	public struct SFranchiseSelector : IComponentData
	{
		// Token: 0x04000048 RID: 72
		public int SelectedIndex;

		// Token: 0x04000049 RID: 73
		public Entity SelectedFranchise;

		// Token: 0x0400004A RID: 74
		public bool RequiresAdditionalBase;
	}
}
