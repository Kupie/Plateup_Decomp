using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020004AA RID: 1194
	public struct SGameTime : IComponentData
	{
		// Token: 0x06000D6F RID: 3439 RVA: 0x0003B0F8 File Offset: 0x000392F8
		public static SGameTime New()
		{
			return new SGameTime
			{
				GameSpeed = 1f
			};
		}

		// Token: 0x04000C17 RID: 3095
		public float DeltaTime;

		// Token: 0x04000C18 RID: 3096
		public float TotalTime;

		// Token: 0x04000C19 RID: 3097
		public float RealDeltaTime;

		// Token: 0x04000C1A RID: 3098
		public float RealTotalTime;

		// Token: 0x04000C1B RID: 3099
		public float GameSpeed;

		// Token: 0x04000C1C RID: 3100
		public bool IsPaused;
	}
}
