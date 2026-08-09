using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000278 RID: 632
	public struct CInteractionTransferProposal : IComponentData
	{
		// Token: 0x040006AD RID: 1709
		public Entity Interactor;

		// Token: 0x040006AE RID: 1710
		public bool AllowGrab;

		// Token: 0x040006AF RID: 1711
		public bool AllowAct;

		// Token: 0x040006B0 RID: 1712
		public bool RequireHeld;

		// Token: 0x040006B1 RID: 1713
		public bool RequirePress;
	}
}
