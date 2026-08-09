using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200058A RID: 1418
	[Serializable]
	public struct CCustomerIndicator : IComponentData
	{
		// Token: 0x04000F61 RID: 3937
		public bool HasPatience;

		// Token: 0x04000F62 RID: 3938
		public float Patience;

		// Token: 0x04000F63 RID: 3939
		public PatienceReason PatienceReason;

		// Token: 0x04000F64 RID: 3940
		public DrinkData Drink;

		// Token: 0x04000F65 RID: 3941
		public bool WantsDrink;

		// Token: 0x04000F66 RID: 3942
		public DisplayedPatienceFactor PatienceFactors;
	}
}
