using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000584 RID: 1412
	public struct CHasProgressIndicator : IComponentData
	{
		// Token: 0x06000FEF RID: 4079 RVA: 0x00043DB6 File Offset: 0x00041FB6
		public static implicit operator Entity(CHasProgressIndicator h)
		{
			return h.Indicator;
		}

		// Token: 0x04000F5A RID: 3930
		public Entity Indicator;
	}
}
