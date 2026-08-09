using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000581 RID: 1409
	public struct CHasItemCollectionIndicator : IComponentData
	{
		// Token: 0x06000FED RID: 4077 RVA: 0x00043DA6 File Offset: 0x00041FA6
		public static implicit operator Entity(CHasItemCollectionIndicator h)
		{
			return h.Indicator;
		}

		// Token: 0x04000F4F RID: 3919
		public Entity Indicator;
	}
}
