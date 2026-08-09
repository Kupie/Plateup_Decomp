using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000582 RID: 1410
	public struct CHasExtraCollectionIndicator : IComponentData
	{
		// Token: 0x06000FEE RID: 4078 RVA: 0x00043DAE File Offset: 0x00041FAE
		public static implicit operator Entity(CHasExtraCollectionIndicator h)
		{
			return h.Indicator;
		}

		// Token: 0x04000F50 RID: 3920
		public Entity Indicator;
	}
}
