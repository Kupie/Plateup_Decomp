using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200048E RID: 1166
	[UpdateBefore(typeof(PostInteractionBarrier))]
	[UpdateInGroup(typeof(InteractionGroup), OrderLast = true)]
	public class LowPriorityInteractionGroup : ComponentSystemGroup
	{
		// Token: 0x06000CD6 RID: 3286 RVA: 0x0001EFAD File Offset: 0x0001D1AD
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
