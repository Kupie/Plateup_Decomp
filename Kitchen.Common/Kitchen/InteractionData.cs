using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000121 RID: 289
	public struct InteractionData
	{
		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000327 RID: 807 RVA: 0x0000E0E3 File Offset: 0x0000C2E3
		public Entity Target
		{
			get
			{
				return this.Attempt.Target;
			}
		}

		// Token: 0x040002FD RID: 765
		public Entity Interactor;

		// Token: 0x040002FE RID: 766
		public EntityContext Context;

		// Token: 0x040002FF RID: 767
		public CAttemptingInteraction Attempt;

		// Token: 0x04000300 RID: 768
		public bool ShouldAct;
	}
}
