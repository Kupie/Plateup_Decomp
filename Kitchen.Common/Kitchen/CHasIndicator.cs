using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000197 RID: 407
	public struct CHasIndicator : IComponentData
	{
		// Token: 0x04000480 RID: 1152
		public Entity Indicator;

		// Token: 0x04000481 RID: 1153
		public ViewType IndicatorType;
	}
}
