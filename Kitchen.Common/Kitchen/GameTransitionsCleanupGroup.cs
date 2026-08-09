using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000481 RID: 1153
	[UpdateInGroup(typeof(DestructionGroup), OrderFirst = true)]
	public class GameTransitionsCleanupGroup : ComponentSystemGroup
	{
		// Token: 0x06000CB9 RID: 3257 RVA: 0x0001EFAD File Offset: 0x0001D1AD
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
