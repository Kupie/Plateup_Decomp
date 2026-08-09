using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000013 RID: 19
	public struct CApplyingProcess : IComponentData
	{
		// Token: 0x0600003B RID: 59 RVA: 0x00002B40 File Offset: 0x00000D40
		public static implicit operator CApplyingProcess(CItemUndergoingProcess item)
		{
			return new CApplyingProcess
			{
				Process = item.Process,
				IsBad = item.IsBad,
				Progress = item.Progress
			};
		}

		// Token: 0x0400001E RID: 30
		public int Process;

		// Token: 0x0400001F RID: 31
		public bool IsBad;

		// Token: 0x04000020 RID: 32
		public float Progress;
	}
}
