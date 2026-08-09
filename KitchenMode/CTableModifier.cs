using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020001DA RID: 474
	public struct CTableModifier : IEffectType, IAttachableProperty, IComponentData
	{
		// Token: 0x04000437 RID: 1079
		public PatienceValues PatienceModifiers;

		// Token: 0x04000438 RID: 1080
		public OrderingValues OrderingModifiers;

		// Token: 0x04000439 RID: 1081
		public DecorationValues DecorationModifiers;

		// Token: 0x0400043A RID: 1082
		public float Attractiveness;
	}
}
