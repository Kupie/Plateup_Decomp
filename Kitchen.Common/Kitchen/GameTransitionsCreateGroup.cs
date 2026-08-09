using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000483 RID: 1155
	[UpdateInGroup(typeof(EndOfFrameGroup))]
	[UpdateAfter(typeof(DestructionGroup))]
	public class GameTransitionsCreateGroup : ComponentSystemGroup
	{
		// Token: 0x06000CBE RID: 3262 RVA: 0x0001EFAD File Offset: 0x0001D1AD
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
