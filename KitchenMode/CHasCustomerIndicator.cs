using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000589 RID: 1417
	public struct CHasCustomerIndicator : IComponentData
	{
		// Token: 0x06000FF0 RID: 4080 RVA: 0x00043DBE File Offset: 0x00041FBE
		public static implicit operator Entity(CHasCustomerIndicator h)
		{
			return h.Indicator;
		}

		// Token: 0x04000F60 RID: 3936
		public Entity Indicator;
	}
}
