using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200048D RID: 1165
	[UpdateInGroup(typeof(InteractionGroup), OrderFirst = true)]
	[UpdateAfter(typeof(PausedInteractionGroup))]
	public class HighPriorityInteractionGroup : ComponentSystemGroup
	{
		// Token: 0x06000CD4 RID: 3284 RVA: 0x0001EFAD File Offset: 0x0001D1AD
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
