using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000106 RID: 262
	public struct CAutomatedInteractor : IApplianceProperty, IAttachableProperty, IComponentData
	{
		// Token: 0x0400029C RID: 668
		public InteractionType Type;

		// Token: 0x0400029D RID: 669
		public bool IsHeld;

		// Token: 0x0400029E RID: 670
		public bool DoNotReceive;

		// Token: 0x0400029F RID: 671
		public bool TransferOnly;

		// Token: 0x040002A0 RID: 672
		public TransferFlags RequiredFlags;
	}
}
