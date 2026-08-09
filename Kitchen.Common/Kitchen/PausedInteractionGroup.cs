using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200048C RID: 1164
	[UpdateAfter(typeof(AttemptInteraction))]
	[UpdateInGroup(typeof(InteractionGroup), OrderFirst = true)]
	public class PausedInteractionGroup : ComponentSystemGroup
	{
		// Token: 0x06000CD2 RID: 3282 RVA: 0x0001EFAD File Offset: 0x0001D1AD
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
