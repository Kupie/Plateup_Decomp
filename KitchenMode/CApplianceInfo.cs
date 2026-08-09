using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000575 RID: 1397
	[Serializable]
	public struct CApplianceInfo : IComponentData
	{
		// Token: 0x04000F36 RID: 3894
		public int ID;

		// Token: 0x04000F37 RID: 3895
		public CApplianceInfo.ApplianceInfoMode Mode;

		// Token: 0x04000F38 RID: 3896
		public int Price;

		// Token: 0x02000576 RID: 1398
		public enum ApplianceInfoMode
		{
			// Token: 0x04000F3A RID: 3898
			Shop,
			// Token: 0x04000F3B RID: 3899
			Garage
		}
	}
}
