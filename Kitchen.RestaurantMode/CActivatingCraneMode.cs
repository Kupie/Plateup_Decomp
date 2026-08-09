using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000025 RID: 37
	public struct CActivatingCraneMode : IComponentData
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000060 RID: 96 RVA: 0x00004687 File Offset: 0x00002887
		public bool IsComplete
		{
			get
			{
				return this.Progress > 0.5f;
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000061 RID: 97 RVA: 0x00004696 File Offset: 0x00002896
		public bool IsDeactivated
		{
			get
			{
				return this.Progress < -0.5f;
			}
		}

		// Token: 0x06000062 RID: 98 RVA: 0x000046A5 File Offset: 0x000028A5
		public void Deactivate()
		{
			this.Progress = -1f;
		}

		// Token: 0x06000063 RID: 99 RVA: 0x000046B2 File Offset: 0x000028B2
		public void Reactivate()
		{
			this.Progress = 0f;
		}

		// Token: 0x0400004B RID: 75
		public float Progress;

		// Token: 0x0400004C RID: 76
		public const float TimeDelay = 0.5f;
	}
}
