using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000042 RID: 66
	public struct SSelectedLocation : IComponentData
	{
		// Token: 0x04000048 RID: 72
		public bool Valid;

		// Token: 0x04000049 RID: 73
		public CLocationChoice Selected;
	}
}
