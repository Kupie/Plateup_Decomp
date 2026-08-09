using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000485 RID: 1157
	[UpdateInGroup(typeof(GameTransitionsCreateGroup), OrderLast = true)]
	public class PostTransitionGroup : ComponentSystemGroup
	{
		// Token: 0x06000CC2 RID: 3266 RVA: 0x0001EFAD File Offset: 0x0001D1AD
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
