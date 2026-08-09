using System;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000105 RID: 261
	public struct CAttemptingInteraction : IComponentData
	{
		// Token: 0x060002EA RID: 746 RVA: 0x0000C8CE File Offset: 0x0000AACE
		public static implicit operator Entity(CAttemptingInteraction a)
		{
			return a.Target;
		}

		// Token: 0x04000293 RID: 659
		public Entity Target;

		// Token: 0x04000294 RID: 660
		public InteractionType Type;

		// Token: 0x04000295 RID: 661
		public InteractionResult Result;

		// Token: 0x04000296 RID: 662
		public bool IsHeld;

		// Token: 0x04000297 RID: 663
		public Vector3 Location;

		// Token: 0x04000298 RID: 664
		public InteractionMode Mode;

		// Token: 0x04000299 RID: 665
		public bool TransferOnly;

		// Token: 0x0400029A RID: 666
		public int Process;

		// Token: 0x0400029B RID: 667
		public SystemReference PerformedBy;
	}
}
