using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200068D RID: 1677
	public struct SCardActionDetails : IComponentData
	{
		// Token: 0x040012CB RID: 4811
		public bool CanReroll;

		// Token: 0x040012CC RID: 4812
		public bool CanSkip;

		// Token: 0x040012CD RID: 4813
		public int RerollIndex;
	}
}
