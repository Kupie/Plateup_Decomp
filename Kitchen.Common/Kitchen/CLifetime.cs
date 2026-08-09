using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020004C1 RID: 1217
	public struct CLifetime : IComponentData
	{
		// Token: 0x06000DD4 RID: 3540 RVA: 0x0003C467 File Offset: 0x0003A667
		public CLifetime(float duration)
		{
			this.RemainingLife = duration;
		}

		// Token: 0x04000C50 RID: 3152
		public float RemainingLife;
	}
}
