using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000588 RID: 1416
	[Serializable]
	public struct CProgressIndicator : IComponentData
	{
		// Token: 0x04000F5B RID: 3931
		public float Progress;

		// Token: 0x04000F5C RID: 3932
		public bool IsBad;

		// Token: 0x04000F5D RID: 3933
		public int Process;

		// Token: 0x04000F5E RID: 3934
		public bool IsUnknownLength;

		// Token: 0x04000F5F RID: 3935
		public float CurrentChange;
	}
}
