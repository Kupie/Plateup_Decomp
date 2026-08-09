using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020001DB RID: 475
	public struct CTableSetModifier : IComponentData
	{
		// Token: 0x0400043B RID: 1083
		public PatienceValues PatienceModifiers;

		// Token: 0x0400043C RID: 1084
		public OrderingValues OrderingModifiers;

		// Token: 0x0400043D RID: 1085
		public DecorationValues DecorationModifiers;

		// Token: 0x0400043E RID: 1086
		public float Attractiveness;
	}
}
