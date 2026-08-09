using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000486 RID: 1158
	[UpdateInGroup(typeof(EndOfFrameGroup), OrderLast = true)]
	public class CleanUpGroup : ComponentSystemGroup
	{
		// Token: 0x06000CC4 RID: 3268 RVA: 0x0001EFAD File Offset: 0x0001D1AD
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
