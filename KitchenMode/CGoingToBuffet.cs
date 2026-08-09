using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000408 RID: 1032
	public struct CGoingToBuffet : IComponentData
	{
		// Token: 0x04000ADC RID: 2780
		public CMoveToLocation PreviousInstruction;

		// Token: 0x04000ADD RID: 2781
		public Entity Buffet;

		// Token: 0x04000ADE RID: 2782
		public bool IsConfirmed;
	}
}
