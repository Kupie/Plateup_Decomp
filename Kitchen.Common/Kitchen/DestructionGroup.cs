using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000480 RID: 1152
	[UpdateInGroup(typeof(EndOfFrameGroup), OrderFirst = true)]
	public class DestructionGroup : ComponentSystemGroup
	{
		// Token: 0x06000CB7 RID: 3255 RVA: 0x0001EFAD File Offset: 0x0001D1AD
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
