using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200058C RID: 1420
	public struct CHasTableSetIndicator : IComponentData
	{
		// Token: 0x06000FF1 RID: 4081 RVA: 0x00043DC6 File Offset: 0x00041FC6
		public static implicit operator Entity(CHasTableSetIndicator h)
		{
			return h.Indicator;
		}

		// Token: 0x04000F6A RID: 3946
		public Entity Indicator;
	}
}
