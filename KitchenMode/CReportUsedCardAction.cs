using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200068E RID: 1678
	public struct CReportUsedCardAction : IComponentData
	{
		// Token: 0x040012CE RID: 4814
		public bool UsedSkip;

		// Token: 0x040012CF RID: 4815
		public bool UsedReroll;

		// Token: 0x040012D0 RID: 4816
		public int Day;
	}
}
